using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class RefereeConfiguration : IEntityTypeConfiguration<Referee>
    {
        public void Configure(EntityTypeBuilder<Referee> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////     

            #region Properties

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(p => p.IsInternational)
                .HasDefaultValue(false);

            #endregion
        }
    }
}
