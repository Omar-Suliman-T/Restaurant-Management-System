using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using My_Resturant.Entities;

namespace My_Resturant.EntityConfigurationszz
{
    public class IngrediantConfigurations : IEntityTypeConfiguration<Ingrediant>
    {
        public void Configure(EntityTypeBuilder<Ingrediant> builder)
        {
            builder.ToTable("Ingrediants");

            builder.HasKey(x => x.id);

            builder.Property(x => x.id)
                .UseIdentityColumn();

            builder.Property(x => x.name)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.unit)
                .HasMaxLength(50);

            builder.Property(x => x.availableQuantity)
                .HasPrecision(10, 2)
                .HasDefaultValue(0);

            builder.Property(x => x.isActive)
                .HasDefaultValue(true);

            builder.Property(x => x.creationDate)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.image);

            builder.Property(x => x.expiryDate);

            builder.HasIndex(x => x.name).IsUnique();

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Ingrediant_Quantity",
                    "[availableQuantity] >= 0"
                );

                t.HasCheckConstraint(
                    "CK_Ingrediant_ExpiryDate",
                    "[expiryDate] > [creationDate]"
                );
            });

        }
    }
}
           