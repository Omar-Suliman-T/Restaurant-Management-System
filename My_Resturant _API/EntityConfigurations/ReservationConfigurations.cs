using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using My_Resturant.Entities;

namespace My_Resturant.EntityConfigurations
{
    public class ReservationConfigurations : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.ToTable("Reservations");

            builder.HasKey(x => x.id);

            builder.Property(x => x.id).UseIdentityColumn();
            builder.Property(x => x.isActive).HasDefaultValue(true);
            builder.Property(x => x.creationDate).HasDefaultValueSql("GETDATE()");

            builder.Property(x => x.reservationTime).IsRequired();
            builder.Property(x => x.numberOfPeople).IsRequired();
            builder.Property(x => x.ReservationDate).HasColumnType("date");

            builder.HasOne(r=>r.Person)
                   .WithMany()
                   .HasForeignKey(r => r.Personid)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(r => r.StatusLookup)
                   .WithMany()
                   .HasForeignKey(r => r.status)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}
