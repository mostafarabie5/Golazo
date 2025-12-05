using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            //////////////////////////////////////////// 

            #region Properties

            builder.Property(p => p.FirstName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.LastName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Gender)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(p => p.City)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(p => p.Address)
                .HasMaxLength(500);

            #endregion
        }
    }
}
