using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_Application.Data
{
    public class AuthDbContext : IdentityDbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var approverRoleId = "d6d6184c-695d-40e6-8280-60a907099d9b";
            var leadInitiatorRoleId = "e73e6785-f366-43fd-a6d2-cf27af6f351a";
            var initiatorRoleId = "153cb7d9-edbd-4d01-bac1-3d4864ef0e4f";

            var roles = new List<IdentityRole>
            {
                new IdentityRole
                {
                    Id = approverRoleId,
                    ConcurrencyStamp = approverRoleId,
                    Name = "approver",
                    NormalizedName = "approver".ToUpper()
                },
                new IdentityRole
                {
                    Id = leadInitiatorRoleId,
                    ConcurrencyStamp = leadInitiatorRoleId,
                    Name = "lead initiator",
                    NormalizedName = "lead initiator".ToUpper()
                },
                new IdentityRole
                {
                    Id = initiatorRoleId,
                    ConcurrencyStamp = initiatorRoleId,
                    Name = "initiator",
                    NormalizedName = "initiator".ToUpper()
                }
            };

            builder.Entity<IdentityRole>().HasData(roles);
        }
    }
}
