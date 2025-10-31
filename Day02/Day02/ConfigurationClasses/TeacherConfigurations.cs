using Day02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Day02.ConfigurationClasses
{
    public class TeacherConfigurations : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> T)
        {
            T.ToTable("Teacher");
            T.HasKey(t => t.Id);

            T.Property(t => t.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            T.Property(t => t.Salary)
                  .HasColumnType("decimal(18,2)");

            T.HasOne(t => t.Department)
                  .WithMany(d => d.Teachers)
                  .HasForeignKey(t => t.DepartmentId);

            T.HasOne(t => t.Course)
                  .WithMany(c => c.Teachers)
                  .HasForeignKey(t => t.CourseId);
        }
    }
}
