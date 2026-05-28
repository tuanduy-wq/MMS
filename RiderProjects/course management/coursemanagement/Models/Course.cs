using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace coursemanagement.Models;

public class Course
{
    [Key] public int Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [MinLength(10, ErrorMessage = "Title must be at least 10 characters long")]
    [StringLength(255)]
    [Display(Name = "Title")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Description is required")]
    [Display(Name = "Description")]
    public string Description { get; set; } = string.Empty;

    [Required(ErrorMessage = "Context is required")]
    [Display(Name = "Context")]
    public string Content { get; set; } = string.Empty;

    [Required(ErrorMessage = "Image URL is required")]
    [Display(Name = "Image URL")]
    public string ImageURL { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be a positive number")]
    [Column(TypeName = "decimal(18,2)")]
    [Display(Name = "Tuition Price")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Start Date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.Now;

    [Required(ErrorMessage = "End Date is required")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.Now.AddMonths(1);

    public int Status { get; set; }

    // Thuộc tính khóa ngoại (Foreign Key)
    [Required(ErrorMessage = "Choose a category")]
    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    // Thuộc tính điều hướng: Một khóa học thuộc về một danh mục
    [ForeignKey("CategoryId")] public virtual Category? Category { get; set; }
}

    