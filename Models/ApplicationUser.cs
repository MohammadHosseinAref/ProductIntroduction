using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using ProductIntroduction.Models.Tables;

namespace ProductIntroduction.Models
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        public ApplicationUser()
        {
            this.likes = new HashSet<_Likes>();
            this.comments = new HashSet<_Comments>();
        }
        public ICollection<_Likes> likes{ get; set; }
        public ICollection<_Comments> comments{ get; set; }
    }
}
