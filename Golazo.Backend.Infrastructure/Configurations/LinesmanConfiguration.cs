using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class LinesmanConfiguration : IEntityTypeConfiguration<Linesman>
    {
        public void Configure(EntityTypeBuilder<Linesman> builder)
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
