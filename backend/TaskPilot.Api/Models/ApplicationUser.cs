using Microsoft.AspNetCore.Identity;

namespace TaskPilot.Api.Models;

public class ApplicationUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;

    // adding a task collection to our existing user model  1 to many

    public ICollection<TaskItemModel> Tasks {get;set; }
    = new List<TaskItemModel>();
    
}