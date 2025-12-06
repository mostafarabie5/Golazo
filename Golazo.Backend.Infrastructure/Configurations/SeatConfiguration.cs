using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class SeatConfiguration : IEntityTypeConfiguration<Seat>
    {
        public void Configure(EntityTypeBuilder<Seat> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////     

            #region Properties

            builder.Property(p => p.SeatNumber)
                .IsRequired();
            builder.Property(p => p.RowNumber)
                .IsRequired();

            #endregion 

            #region Relationships
            builder.HasOne(p => p.Stadium)
                .WithMany(p => p.Seats)
                .HasForeignKey(p => p.StadiumId);

            #endregion

            //////////////////////////////////////////////
            ////////////     Indexes       //////////////
            //////////////////////////////////////////// 

            #region Indexes

            builder.HasIndex(p => new { p.StadiumId, p.RowNumber, p.SeatNumber })
                .IsUnique();

            #endregion
        }
    }
}
