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
    public class DishConfiguration : IEntityTypeConfiguration<Dish>
    {
        public void Configure(EntityTypeBuilder<Dish> builder)
        {
            builder.HasKey(d => d.Id);

            builder.HasMany(d => d.Ingridients)
                .WithOne(i => i.Dish)
                .HasPrincipalKey(d => d.Id)
                .HasForeignKey(i => i.DishId);

            builder.HasOne(d => d.Order)
                .WithMany(o => o.Dishes)
                .HasPrincipalKey(o => o.Id)
                .HasForeignKey(d => d.OrderId);
        }
    }
}
