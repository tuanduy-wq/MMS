using System;
using System.ComponentModel.DataAnnotations;

namespace coursemanagement.Models;

public class User
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = "Member";

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public int Status { get; set; } = 1; 
}