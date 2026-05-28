using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace coursemanagement.ViewModels;

public class CourseFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề khóa học")]
    [MinLength(10, ErrorMessage = "Tiêu đề khóa học phải có tối thiểu 10 ký tự")]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mô tả ngắn gọn")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung chi tiết")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng tải lên hình ảnh khóa học từ hệ thống")]
    public string ImageURL { get; set; } = string.Empty; // Chữ URL viết hoa đúng theo Model của bạn

    [Required(ErrorMessage = "Vui lòng nhập học phí")]
    [Range(0, double.MaxValue, ErrorMessage = "Học phí phải lớn hơn hoặc bằng 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày bắt đầu")]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "Vui lòng chọn ngày kết thúc")]
    public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(1);

    [Required(ErrorMessage = "Vui lòng lựa chọn danh mục phân loại")]
    public int CategoryId { get; set; }

    // Danh sách dữ liệu mạnh đổ vào Dropdown Select ngoài View Form
    public IEnumerable<SelectListItem> CategoryList { get; set; } = new List<SelectListItem>();
}