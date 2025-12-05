using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class TeamConfiguration : IEntityTypeConfiguration<Team>
    {
        public void Configure(EntityTypeBuilder<Team> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////   

            #region Properties

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Logo)
                .HasMaxLength(600);

            #endregion

            //////////////////////////////////////////////
            /////////     Relationships    //////////////
            ////////////////////////////////////////////  

            #region Relationships

            builder.HasOne(p => p.Stadium)
                .WithMany(p => p.Teams)
                .HasForeignKey(p => p.StadiumId);

            #endregion
        }
    }
}
