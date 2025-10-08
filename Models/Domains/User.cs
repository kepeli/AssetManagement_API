using System.ComponentModel.DataAnnotations.Schema;

namespace Asset_Management_Application.Models.Domains
{
    public class User
    {
        public Guid Id { get; set; }
        //public string IdentityUserId { get; set; }
        public string Email { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }

        public string RoleId { get; set; }

        //[ForeignKey("RoleId")]
        //public Role Role { get; set; }
    }
}
