using Golazo.Backend.Domain.Entities;
using Golazo.Backend.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Persistence.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            #region Properties

            builder.Property(p => p.MatchId).IsRequired();
            builder.Property(p => p.UserId).IsRequired();
            builder.Property(p => p.SeatId).IsRequired();
            builder.Property(p => p.CreditCardNumber).IsRequired().HasMaxLength(20);
            builder.Property(p => p.PinNumber).IsRequired().HasMaxLength(10);

            #endregion

            #region Relationships

            builder.HasOne<AppUser>()
                .WithMany(p => p.Reservations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(p => p.Seat)
                .WithMany(p => p.Reservations)
                .HasForeignKey(p => p.SeatId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Match)
                .WithMany(p => p.Reservations)
                .HasForeignKey(p => p.MatchId)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            #region Indexes

            builder.HasIndex(r => r.UserId);
            builder.HasIndex(r => r.MatchId);
            builder.HasIndex(r => new { r.MatchId, r.SeatId }).IsUnique();

            #endregion
        }
    }
}
