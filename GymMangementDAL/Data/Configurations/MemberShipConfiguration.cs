using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymMangementDAL.Entites;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GymMangementDAL.Data.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Ignore(x => x.Id);

            builder.Property(x => x.CreatedAt)
                           .HasColumnName("StartDate")
                           .HasDefaultValueSql("GETDATE()");

            builder.HasOne(x => x.Member)
                .WithMany(x => x.MembersPlan)
                .HasForeignKey(x => x.MemberId);

            builder.HasOne(x => x.Plan)
                .WithMany(x => x.PlansMember)
                .HasForeignKey(x => x.PlanId);

            builder.HasKey(x => new { x.PlanId, x.MemberId });
        }
    }
}
