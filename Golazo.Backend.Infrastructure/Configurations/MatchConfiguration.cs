using Golazo.Backend.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Golazo.Backend.Infrastructure.Configurations
{
    public class MatchConfiguration : IEntityTypeConfiguration<Match>
    {
        public void Configure(EntityTypeBuilder<Match> builder)
        {
            //////////////////////////////////////////////
            ////////////     Properties    //////////////
            ////////////////////////////////////////////  

            #region Properties

            builder.Property(p => p.HomeTeamId)
                .IsRequired();

            builder.Property(p => p.AwayTeamId)
                .IsRequired();

            builder.Property(p => p.StadiumId)
                 .IsRequired();

            builder.Property(p => p.ScheduledDateTime)
                 .IsRequired();

            builder.Property(p => p.RefereeId)
                 .IsRequired();

            builder.Property(p => p.Linesman1Id)
                 .IsRequired();

            builder.Property(p => p.Linesman2Id)
                 .IsRequired();

            #endregion

            //////////////////////////////////////////////
            /////////     Relationships    //////////////
            ////////////////////////////////////////////  

            #region Relationships

            builder.HasOne(p => p.HomeTeam)
                .WithMany(p => p.HomeMatches)
                .HasForeignKey(p => p.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.AwayTeam)
                .WithMany(p => p.AwayMatches)
                .HasForeignKey(p => p.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Stadium)
                .WithMany(p => p.Matches)
                .HasForeignKey(p => p.StadiumId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Referee)
                .WithMany(p => p.Matches)
                .HasForeignKey(p => p.RefereeId)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(p => p.Linesman1)
                .WithMany()
                .HasForeignKey(p => p.Linesman1Id)
                .OnDelete(DeleteBehavior.Restrict);


            builder.HasOne(p => p.Linesman2)
                .WithMany()
                .HasForeignKey(p => p.Linesman2Id)
                .OnDelete(DeleteBehavior.Restrict);

            #endregion

            //////////////////////////////////////////////
            ////////////     Indexes       //////////////
            ////////////////////////////////////////////   

            #region Indexes

            builder.HasIndex(m => m.HomeTeamId);
            builder.HasIndex(m => m.AwayTeamId);
            builder.HasIndex(m => m.ScheduledDateTime);
            builder.HasIndex(m => m.StadiumId);

            #endregion

            //////////////////////////////////////////////
            ////////////     Constraints    /////////////
            ////////////////////////////////////////////   

            #region Constraints

            builder.ToTable("Matches", t =>
            {
                t.HasCheckConstraint("CK_Match_DifferentTeams", "\"HomeTeamId\" <> \"AwayTeamId\"");
                t.HasCheckConstraint("CK_Match_DifferentLinesmen", "\"Linesman1Id\" <> \"Linesman2Id\"");
            });

            #endregion
        }
    }
}
