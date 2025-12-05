using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
    {
        public void Configure(EntityTypeBuilder<Reservation> builder)
        {
            builder.HasKey(p => new { p.MatchId, p.SeatId });

            #region Properties

            builder.Property(p => p.MatchId).IsRequired();
            builder.Property(p => p.UserId).IsRequired();
            builder.Property(p => p.SeatId).IsRequired();

            #endregion

            #region Relationships

            builder.HasOne(p => p.User)
                .WithMany(p => p.Reservations)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Restrict);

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

            #endregion
        }
    }
}
