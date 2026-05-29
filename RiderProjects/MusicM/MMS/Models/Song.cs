using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MMS.Models;

public class Song
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Song title is required.")]
    [MinLength(5, ErrorMessage = "Song title must be at least 5 characters long.")]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lyrics are required.")]
    public string Lyrics { get; set; } = string.Empty;

    [Required(ErrorMessage = "Thumbnail cover art URL is required.")]
    public string ThumbnailUrl { get; set; } = string.Empty;

    public string Mp3Link { get; set; } = string.Empty;

    public DateTime ReleaseDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
    public int SingerId { get; set; }
    [ForeignKey("SingerId")]
    public virtual Singer? Singer { get; set; }
    public int ComposerId { get; set; }
    [ForeignKey("ComposerId")]
    public virtual Composer? Composer { get; set; }

    public int Status { get; set; } = 1;
}
