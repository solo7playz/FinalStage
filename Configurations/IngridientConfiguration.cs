using ConsoleApp1.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsoleApp1.Configurations
{
    public class IngridientConfiguration : IEntityTypeConfiguration<Ingridient>
    {
        public void Configure(EntityTypeBuilder<Ingridient> builder)
        {
            builder.HasKey(i => i.Id);

            builder.HasOne(i => i.Dish)
                .WithMany(d => d.Ingridients)
                .HasPrincipalKey(d => d.Id)
                .HasForeignKey(i => i.DishId);
        }
    }
}
