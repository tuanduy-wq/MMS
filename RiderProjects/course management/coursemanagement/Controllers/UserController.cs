using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using coursemanagement.Data;
using coursemanagement.Models;
using coursemanagement.ViewModels;
using coursemanagement.Helpers;

namespace coursemanagement.Controllers;

public class UserController : Controller
{
    private readonly AppDbContext _context;

    public UserController(AppDbContext context)
    {
        _context = context;
    }

    // GET: /User
    public async Task<IActionResult> Index(UserFilterViewModel filter, int? pageIndex)
    {
        // Chỉ quét các tài khoản ở trạng thái hoạt động (Status == 1)
        var query = _context.Users.Where(u => u.Status == 1).AsQueryable();

        // 1. Lọc theo từ khóa tìm kiếm (Họ tên hoặc Email)
        if (!string.IsNullOrEmpty(filter.Keyword))
        {
            query = query.Where(u => u.FullName.Contains(filter.Keyword) || u.Email.Contains(filter.Keyword));
        }

        // 2. Lọc chính xác khoảng thời gian bằng Daterange Picker
        if (!string.IsNullOrEmpty(filter.DateRange))
        {
            var dates = filter.DateRange.Split(" - ");
            if (dates.Length == 2)
            {
                // Đồng bộ cấu trúc phân tích chuỗi ngày chuẩn hệ thống C#
                if (DateTime.TryParseExact(dates[0], "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate) &&
                    DateTime.TryParseExact(dates[1], "MM/dd/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate))
                {
                    endDate = endDate.AddDays(1); // Tịnh tiến thêm 1 ngày để bao phủ trọn vẹn mốc thời gian 23:59:59
                    query = query.Where(u => u.CreatedAt >= startDate && u.CreatedAt < endDate);
                }
            }
        }

        // 3. Sắp xếp linh hoạt theo nhu cầu
        query = filter.SortOrder switch
        {
            "name_desc" => query.OrderByDescending(u => u.FullName),
            "date_asc" => query.OrderBy(u => u.CreatedAt),
            "date_desc" => query.OrderByDescending(u => u.CreatedAt),
            _ => query.OrderBy(u => u.FullName) // Tiêu chuẩn mặc định
        };

        // 4. Thực thi phân trang thông minh Server-side với AsNoTracking nâng cao tốc độ
        int pageSize = 10;
        filter.Users = await PaginatedList<User>.CreateAsync(query.AsNoTracking(), pageIndex ?? 1, pageSize);

        return View(filter);
    }

    // POST: /User/DeleteSelected
    [HttpPost]
    [ValidateAntiForgeryToken] // Chống giả mạo request tấn công bảo mật
    public async Task<IActionResult> DeleteSelected(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
        {
            return Json(new { success = false, message = "Không có tài khoản nào được lựa chọn." });
        }

        try
        {
            // Truy vấn lấy danh sách thực thể có mã ID nằm trong mảng gửi lên
            var usersToDelete = await _context.Users.Where(u => ids.Contains(u.Id) && u.Status == 1).ToListAsync();
            
            if (usersToDelete.Any())
            {
                // Áp dụng cơ chế xóa mềm Soft Delete chuyên nghiệp
                foreach (var user in usersToDelete)
                {
                    user.Status = 0; 
                }
                
                _context.Users.UpdateRange(usersToDelete);
                await _context.SaveChangesAsync();
                return Json(new { success = true, message = $"Đã thực hiện xóa thành công {usersToDelete.Count} tài khoản." });
            }

            return Json(new { success = false, message = "Không tìm thấy dữ liệu tài khoản phù hợp." });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Phát sinh lỗi hệ thống: " + ex.Message });
        }
    }
}