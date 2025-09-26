using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.Configurations
{
    internal class DepartmentConfigurations : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(d => d.DeptId);

            builder.Property(d => d.DeptId)
                   .UseIdentityColumn(seed: 10, increment: 10);

            builder.ToTable("Departments", "Sales");

            builder.Property(d => d.DeptName)
                   .HasColumnName("DepartmentsName")
                   .HasColumnType("nvarchar(20)")
                   .IsRequired(false)
                   .HasDefaultValue("HR");

            builder.Property(d => d.DateOfCreation)
                   .HasColumnType("date")
                   .HasDefaultValueSql("GETDATE()");

            builder.Ignore(d => d.Serial);
        }
    }
}
