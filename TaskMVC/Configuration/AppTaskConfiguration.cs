using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection;
using TaskMVC.Models;


namespace TaskMVC.Configuration
{
    public class AppTaskConfiguration : IEntityTypeConfiguration<AppTask>
    {
       public void Configure(EntityTypeBuilder<AppTask> builder)
        {
            builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(70);

            builder.Property(p => p.Description)
                .IsRequired();

            builder.Property(p => p.CreateAt)
                .HasDefaultValue(DateTime.Now);

            builder.Property(p=>p.DeadTime)
                .IsRequired();

            builder.Property(p => p.IsCompleted)
                .HasDefaultValue(false)
                .IsRequired(false);
        }
    } 
}
