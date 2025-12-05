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

            builder.Property(p => p.Code)
                .IsRequired()
                .HasMaxLength(10);

            builder.HasOne(p => p.Stadium)
                .WithMany(p => p.Seats)
                .HasForeignKey(p => p.StadiumId);

            #endregion

            //////////////////////////////////////////////
            ////////////     Indexes       //////////////
            //////////////////////////////////////////// 

            #region Indexes

            builder.HasIndex(p => new { p.StadiumId, p.Code })
                .IsUnique();

            #endregion
        }
    }
}
