//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using My_Resturant.Entities;

//namespace My_Resturant.EntityConfigurations
//{
//    public class IngrediantMealConfigurations : IEntityTypeConfiguration<IngrediantMeal>
//    {
//        public void Configure(EntityTypeBuilder<IngrediantMeal> builder)
//        {
//            builder.ToTable("IngrediantMeal");

//            builder.HasKey(x => x.id);

//            builder.Property(x => x.id)
//                .UseIdentityColumn();

//            builder.Property(x => x.isActive)
//                .HasDefaultValue(true);

//            builder.Property(x => x.creationDate)
//                .HasDefaultValueSql("GETDATE()");

//            builder.Property(x => x.quantityRequired)
//                .HasPrecision(10, 2);

//            builder.HasOne(x => x.Ingrediant)
//                .WithMany(i => i.IngrediantMealDetails)
//                .HasForeignKey(x => x.IngrediantId);

//            builder.HasOne(x => x.Meal)
//                .WithMany(m => m.mealIngrediantDetails)
//                .HasForeignKey(x => x.MealId);
//        }

//    }
//}
