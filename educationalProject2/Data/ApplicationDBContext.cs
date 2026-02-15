using educationalProject2.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace educationalProject2.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions)
                : base(dbContextOptions)
        {

        }


        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = "8a7d1f1a-1c5b-4f9a-8f01-111111111111",
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    ConcurrencyStamp = "STATIC-ADMIN-001"
                },
                new IdentityRole
                {
                    Id = "8a7d1f1a-1c5b-4f9a-8f01-222222222222",
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = "STATIC-USER-001"
                }
            );
        }

    }
}