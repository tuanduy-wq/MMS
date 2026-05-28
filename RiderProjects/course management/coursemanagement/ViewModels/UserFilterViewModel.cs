using System.Collections.Generic;
using coursemanagement.Models;
using coursemanagement.Helpers;

namespace coursemanagement.ViewModels;

public class UserFilterViewModel
{
    public string? Keyword { get; set; }
    public string? DateRange { get; set; } 
    public string? SortOrder { get; set; }
    public int? PageIndex { get; set; }
    
    public PaginatedList<User>? Users { get; set; } 
}