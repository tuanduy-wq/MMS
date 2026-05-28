using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;


namespace coursemanagement.Models;

public class Category
{
    [Key]
    public int Id { get; set; }
    [Required(ErrorMessage = "Category name is required")]
    [StringLength(100, ErrorMessage = "Category name cannot exceed 100 characters")]
    [Display(Name = "Category name")]
    public string Name { get; set; } = string.Empty;
    [Required(ErrorMessage = "Category description is required")]
    [Display(Name = "Category description")]
    public string Description { get; set; } = string.Empty;
    public virtual ICollection<Course> Courses { get; set; } = new Collection<Course>();
}