using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using My_Resturant.Entities;

namespace My_Resturant.EntityConfigurationszz
{
    public class EmailLogConfigurations : IEntityTypeConfiguration<EmailLog>
    {
        public void Configure(EntityTypeBuilder<EmailLog> builder)
        {
            builder.ToTable("EmailLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Id)
                .UseIdentityColumn();

            builder.Property(x => x.CustomerId)
                .IsRequired();

            builder.Property(x => x.OrderId)
                .IsRequired();

            builder.Property(x => x.Message)
                .HasColumnType("nvarchar(max)");

            builder.Property(x => x.EmailType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.SentAt)
                .HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.RecommendedItems)
                .HasColumnType("nvarchar(max)");

            builder.HasOne(x => x.Customer)
                .WithMany(p => p.EmailLogs)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(x => x.Order)
                .WithMany(o => o.EmailLogs)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}