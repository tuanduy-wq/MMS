using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using coursemanagement.Data;
using coursemanagement.Models;
using coursemanagement.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace coursemanagement.Controllers;

public class CourseController : Controller
{
    private readonly AppDbContext _context;

    public CourseController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /Course hoặc /Course/Index
    public async Task<IActionResult> Index(string searchTitle, int? categoryFilter)
    {
        var courseQuery = _context.Courses
            .Include(c => c.Category)
            .Where(c => c.Status == 1) // Chỉ lấy các bản ghi đang hoạt động
            .AsQueryable();
        
        if (!string.IsNullOrEmpty(searchTitle))
        {
            courseQuery = courseQuery.Where(c => c.Title.Contains(searchTitle));
        }
        
        if (categoryFilter.HasValue)
        {
            courseQuery = courseQuery.Where(c => c.CategoryId == categoryFilter.Value);
        }
        
        var categories = await _context.Categories.ToListAsync();
        ViewBag.CategoryId = new SelectList(categories, "Id", "Name", categoryFilter);
        ViewBag.CurrentSearchTitle = searchTitle;

        var result = await courseQuery.ToListAsync();
        return View(result);
    }

    // =========================================================================
    // 1. LUỒNG CHỨC NĂNG: THÊM MỚI KHÓA HỌC (CREATE - GET & POST)
    // =========================================================================

    // GET: /Course/Create
    public async Task<IActionResult> Create()
    {
        // Khởi tạo ViewModel và nạp danh sách danh mục Strongly-Typed
        var viewModel = new CourseFormViewModel()
        {
            CategoryList = await _context.Categories.Select(c => new SelectListItem {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToListAsync()
        };
        
        // Trả về file giao diện "Form.cshtml" dùng chung để tối ưu mã nguồn
        return View("Form", viewModel); 
    }

    // POST: /Course/Create
    [HttpPost]
    [ValidateAntiForgeryToken] // Bộ lọc chống tấn công giả mạo request XSRF/CSRF
    public async Task<IActionResult> Create(CourseFormViewModel model)
    {
        // Kiểm tra tính hợp lệ dữ liệu phía Server bằng ModelState
        if (ModelState.IsValid)
        {
            var course = new Course
            {
                Title = model.Title,
                Description = model.Description,
                Content = model.Content, // Đã đồng bộ mã HTML sạch từ CKEditor 5
                ImageURL = model.ImageURL, // Nhận URL tuyệt đối lưu từ Cloudinary
                Price = model.Price,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                CategoryId = model.CategoryId,
                Status = 1 // Giá trị mặc định khi tạo mới: 1 là active
            };

            _context.Add(course);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // Nếu dữ liệu không hợp lệ, nạp lại danh sách danh mục
        model.CategoryList = await _context.Categories.Select(c => new SelectListItem {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();
        
        return View("Form", model);
    }

    // =========================================================================
    // 2. LUỒNG CHỨC NĂNG: CẬP NHẬT KHÓA HỌC (EDIT - GET & POST)
    // =========================================================================

    // GET: /Course/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var course = await _context.Courses.FindAsync(id);
        // Không tìm thấy hoặc khóa học ở trạng thái đã xóa mềm (Status == 0)
        if (course == null || course.Status == 0) return NotFound(); 

        // Ánh xạ (Mapping) dữ liệu từ Entity Database sang ViewModel giao diện
        var viewModel = new CourseFormViewModel
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Content = course.Content,
            ImageURL = course.ImageURL,
            Price = course.Price,
            StartDate = course.StartDate,
            EndDate = course.EndDate,
            CategoryId = course.CategoryId,
            CategoryList = await _context.Categories.Select(c => new SelectListItem {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToListAsync()
        };
        
        return View("Form", viewModel); // Dùng chung file giao diện "Form.cshtml"
    }

    // POST: /Course/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CourseFormViewModel model)
    {
        if (id != model.Id) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                var course = await _context.Courses.FindAsync(id);
                if (course == null || course.Status == 0) return NotFound();

                // Cập nhật các trường thông tin thay đổi vào bản ghi thực tế
                course.Title = model.Title;
                course.Description = model.Description;
                course.Content = model.Content;
                course.ImageURL = model.ImageURL;
                course.Price = model.Price;
                course.StartDate = model.StartDate;
                course.EndDate = model.EndDate;
                course.CategoryId = model.CategoryId;

                _context.Update(course);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Courses.Any(e => e.Id == model.Id)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }

        model.CategoryList = await _context.Categories.Select(c => new SelectListItem {
            Value = c.Id.ToString(),
            Text = c.Name
        }).ToListAsync();
        
        return View("Form", model);
    }

    // =========================================================================
    // 3. LUỒNG CHỨC NĂNG: HIỂN THỊ CHI TIẾT KHÓA HỌC (DETAILS)
    // =========================================================================

    // GET: /Course/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        // Sử dụng Eager Loading (.Include) để lấy kèm thông tin bảng danh mục cha
        var course = await _context.Courses
            .Include(c => c.Category)
            .FirstOrDefaultAsync(m => m.Id == id);
            
        if (course == null || course.Status == 0) return NotFound();

        return View(course);
    }

    // =========================================================================
    // 4. LUỒNG CHỨC NĂNG: XÓA MỀM BẰNG JAVASCRIPT CALL (AJAX)
    // =========================================================================

    // POST: /Course/DeleteCourse
    [HttpPost]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
        {
            return Json(new { success = false, message = "Không tìm thấy khóa học này trên hệ thống." });
        }

        // Chuyển đổi trạng thái khóa học về 0 (Xóa mềm, không xóa vật lý để giữ toàn vẹn dữ liệu)
        course.Status = 0;
        
        _context.Update(course);
        await _context.SaveChangesAsync();

        // Trả về định dạng dữ liệu JSON để phía JavaScript (AJAX) bắt kết quả hiển thị Alert
        return Json(new { success = true, message = "Khóa học đã được xóa thành công!" });
    }
} // Dấu đóng ngoặc chuẩn xác của Class CourseController