using Day02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Day02.ConfigurationClasses
{
    public class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> D)
        {
            D.ToTable("Department");
            D.HasKey(d => d.Id);

            D.Property(d => d.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            D.Property(d => d.MgrName)
                  .HasMaxLength(100);
        }
    }
}
