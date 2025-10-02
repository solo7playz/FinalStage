using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(e => e.Id);

            builder.HasOne(e => e.Position)
                .WithMany(p => p.Employees)
                .HasPrincipalKey(p => p.Id)
                .HasForeignKey(e => e.PositionId);

            builder.HasMany(e => e.Orders)
                .WithOne(o => o.Employee)
                .HasPrincipalKey(e => e.Id)
                .HasForeignKey(o => o.EmployeeId);
        }
    }
}
