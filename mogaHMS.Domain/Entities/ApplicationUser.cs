using Microsoft.AspNetCore.Identity;
using mogaHMS.Domain.Enums.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaHMS.Domain.Entities;

public class ApplicationUser : IdentityUser
{
    public string? Name { get; set; }
    public string? ProfilePictureUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public UserRole Role { get; set; }

    public ICollection<UserPage> Pages { get; set; } = new List<UserPage>();
}
public class UserPage
{
    public int Id { get; set; }

    public string UserId { get; set; }
    public ApplicationUser User { get; set; }

    public AppPage Page { get; set; }
}
