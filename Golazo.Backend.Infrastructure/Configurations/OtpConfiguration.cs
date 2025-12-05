using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Golazo.Backend.Domain.Entities;

namespace Website.Backend.Infrastructure.Configurations
{
    public class OtpConfiguration : IEntityTypeConfiguration<Otp>
    {
        public void Configure(EntityTypeBuilder<Otp> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////  

            #region Properties

            builder.Property(o => o.Code)
                .IsRequired()
                .HasMaxLength(512);

            builder.Property(o => o.ExpireAt)
                .IsRequired();

            builder.Property(o => o.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(o => o.IsValid)
                .IsRequired()
                .HasDefaultValue(true);

            #endregion

            //////////////////////////////////////////////
            /////////     Relationships    //////////////
            ////////////////////////////////////////////  

            #region Relationships

            builder.HasOne(o => o.User)
                .WithMany(u => u.Otps)
                .HasForeignKey(o => o.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            #endregion

            //////////////////////////////////////////////
            ////////////     Indexes       //////////////
            ////////////////////////////////////////////   

            #region Indexes

            builder.HasIndex(o => o.UserId);
            builder.HasIndex(o => new { o.UserId, o.IsValid });

            #endregion
        }
    }
}
