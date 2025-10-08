using Asset_Management_Application.Models.Domains;
using Asset_Management_Application.Models.Domains.AssetModels;
using Microsoft.EntityFrameworkCore;

namespace Asset_Management_Application.Data
{
    public class AssetManagementDbContext: DbContext
    {
        public AssetManagementDbContext(DbContextOptions<AssetManagementDbContext> dbContextOptions) : base(dbContextOptions)
        {
            
        }

        public DbSet<StoreAsset> StoreAssets { get; set; }
        public DbSet<AssetMovement> AssetMovements { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
    }
}
