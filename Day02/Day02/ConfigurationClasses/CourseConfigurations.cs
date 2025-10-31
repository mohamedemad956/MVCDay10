using Day02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Day02.ConfigurationClasses
{
    public class CourseConfigurations : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> C)
        {
            C.ToTable("Course");
            C.HasKey(c => c.Id);

            C.Property(c => c.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            C.HasOne(c => c.Department)
                  .WithMany(d => d.Courses)
                  .HasForeignKey(c => c.DepartmentId);
        }
    }
}
