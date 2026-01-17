using Microsoft.EntityFrameworkCore;
using WebApis.Model;

namespace WebApis.Data
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions options) : base(options)
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed Admin user
            modelBuilder.Entity<UsersEntity>().HasData(
                new UsersEntity
                {
                    UserId = 1, // must be fixed for HasData
                    UserName = "Dhaval",
                    Password = "YourHashedPasswordHere", // constant value required
                    Role = "Admin",
                    IsActive = true,
                    CreatedDate = DateTime.UtcNow // can’t use DateTime.UtcNow directly in HasData
                }
            );
        }

        public DbSet<UsersEntity> tblUserDetails { get; set; }
        public DbSet<AdvisorEntity> tblAdvisorDetails { get; set; }
        public DbSet<ClientEntity> tblClientDetails { get; set; }

    }
}
