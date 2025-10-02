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
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.HasOne(o => o.Employee)
                .WithMany(e => e.Orders)
                .HasPrincipalKey(e => e.Id)
                .HasForeignKey(o => o.EmployeeId);

            builder.HasOne(o => o.Table)
                .WithOne(t => t.Order)
                .HasPrincipalKey<Table>(t => t.Id)
                .HasForeignKey<Order>(o => o.TableId);

            builder.HasMany(o => o.Dishes)
                .WithOne(d => d.Order)
                .HasPrincipalKey(o => o.Id)
                .HasForeignKey(d => d.OrderId);
        }
    }
}
