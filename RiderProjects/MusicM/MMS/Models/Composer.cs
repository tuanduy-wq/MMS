using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MMS.Models;

public class Composer
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Composer name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Biography is required.")]
    public string Biography { get; set; } = string.Empty;
    [Required(ErrorMessage = "Profile image URL is required.")]
    public string ImageUrl { get; set; } = string.Empty;
    public virtual ICollection<Song> Songs { get; set; } = new List<Song>();
}