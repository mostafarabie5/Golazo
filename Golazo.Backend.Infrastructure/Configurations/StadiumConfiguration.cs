using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class StadiumConfiguration : IEntityTypeConfiguration<Stadium>
    {
        public void Configure(EntityTypeBuilder<Stadium> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////   

            #region Properties

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(300);

            builder.Property(p => p.NumberOfRows)
                .IsRequired();

            builder.Property(p => p.SeatsPerRow)
                .IsRequired();

            #endregion

            //////////////////////////////////////////////
            ////////////     Constraints    /////////////
            ////////////////////////////////////////////   

            #region Constraints

            builder.ToTable("Stadiums", t =>
            {
                t.HasCheckConstraint("CK_Stadium_Capacity_Range", "\"Capacity\" > 0 AND \"Capacity\" < 180000");
            });

            #endregion
        }
    }
}
