using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Demo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.Configurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            // تعيين المفتاح الأساسي
            builder.HasKey(e => e.EmpId);

            // تعيين خصائص الحقل EmpName
            builder.Property(e => e.EmpName)
                   .HasColumnName("EmployeeName")
                   .HasColumnType("varchar")
                   .HasMaxLength(50)
                   .IsRequired(false); // هذا يعني أن الحقل يمكن أن يكون null

            builder.OwnsOne(E => E.EmpAddress, Address => Address.WithOwner());
        }
    }
}
