using Microsoft.AspNetCore.Identity;

namespace TaskMVC.Models.Authintication
{
    public class AppUser : IdentityUser
    {
        public string FName { get; set; }   
        public string LName { get; set; }
        public string surName { get; set; }

        public IEnumerable<AppTask> Tasks =new HashSet<AppTask>();

    }
}
