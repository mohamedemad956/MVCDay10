using Day02.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Day02.ConfigurationClasses
{
    public class StuCrsResConfigurations : IEntityTypeConfiguration<StuCrsRes>
    {
        public void Configure(EntityTypeBuilder<StuCrsRes> SC)
        {
            SC.ToTable("StuCrsRes");
            SC.HasKey(sc => new { sc.StudentId, sc.CourseId });

            SC.HasOne(sc => sc.Student)
                  .WithMany(s => s.StuCrsRes)
                  .HasForeignKey(sc => sc.StudentId);

            SC.HasOne(sc => sc.Course)
                  .WithMany(c => c.StuCrsRes)
                  .HasForeignKey(sc => sc.CourseId);
        }
    }
}
