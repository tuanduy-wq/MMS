using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MMS.Models;

public class SongFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Song title is required.")]
    [MinLength(5, ErrorMessage = "Song title must be at least 5 characters long.")]
    [StringLength(255)]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Lyrics content is required.")]
    public string Lyrics { get; set; } = string.Empty;

    public string? ExistingThumbnailUrl { get; set; }

    [Display(Name = "Cover Image Art")]
    public IFormFile? ImageFile { get; set; }

    [Required(ErrorMessage = "Sound stream link is required.")]
    [Url(ErrorMessage = "Please enter a valid absolute MP3 streaming URL.")]
    public string Mp3Link { get; set; } = string.Empty;

    [Required(ErrorMessage = "Please specify a target publication date.")]
    [DataType(DataType.Date)]
    public DateTime ReleaseDate { get; set; } = DateTime.Today;

    [Required(ErrorMessage = "Please select a vocalist for this track.")]
    [Display(Name = "Singer / Artist")]
    public int SingerId { get; set; }

    [Required(ErrorMessage = "Please assign a composition author.")]
    [Display(Name = "Music Composer")]
    public int ComposerId { get; set; }
    public List<SelectListItem> SingerOptions { get; set; } = new();
    public List<SelectListItem> ComposerOptions { get; set; } = new();
}