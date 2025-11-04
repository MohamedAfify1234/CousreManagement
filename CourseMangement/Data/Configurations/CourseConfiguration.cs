using CourseMangement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CourseMangement.Data.Configurations
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.ID);
            builder.Property(c => c.Crs_name)
                   .HasMaxLength(50) 
                   .IsRequired(false);
            builder.Property(c => c.Crs_desc)
                   .HasMaxLength(150) 
                   .IsRequired(false);
            builder.Property(c => c.Duration)
                   .IsRequired(false);
        }
    }
}
