using BlazorServer2.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer2.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>   // ← додаємо <ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Робота", Color = "#dc3545", Icon = "💼" },
                new Category { Id = 2, Name = "Навчання", Color = "#198754", Icon = "📚" },
                new Category { Id = 3, Name = "Особисте", Color = "#0d6efd", Icon = "🏠" },
                new Category { Id = 4, Name = "Важливе", Color = "#fd7e14", Icon = "⭐" }
            );
        }
    }
}