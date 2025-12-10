using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TaskMVC.Models;

namespace TaskMVC.Configuration
{
    public class TaskCategoryConfiguration : IEntityTypeConfiguration<TaskCategory>
    {
        public void Configure(EntityTypeBuilder<TaskCategory> builder)
        {
            builder.Property(c => c.CreateAt)
                            .HasDefaultValue(DateTime.Now);


            builder.Property(c => c.Name)
                            .IsRequired()
                            .HasMaxLength(50);

        }
    }
}
