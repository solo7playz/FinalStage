using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Configurations
{
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Salary)
                .IsRequired();

            //builder.HasCheckConstraint("CK_Position_Salary_Min", "[Salary] >= 0");
            builder.HasMany(p => p.Employees)
                .WithOne(e => e.Position)
                .HasPrincipalKey(p => p.Id)
                .HasForeignKey(e => e.PositionId);
        }
    }
}
