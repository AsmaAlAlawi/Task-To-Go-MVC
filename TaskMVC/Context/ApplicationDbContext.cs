using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TaskMVC.Models;
using TaskMVC.Models.Authintication;

namespace TaskMVC.Context
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        public DbSet<AppTask> AppTasks { get; set; }
        public DbSet<TaskCategory> TaskCategories { get; set; }

        public DbSet<AppUser> AppUsers { get; set; }

    }
}
