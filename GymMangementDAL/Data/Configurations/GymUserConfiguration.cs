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
    public class GymUserConfiguration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar(50)");

            builder.Property(x => x.Email)
                .HasColumnType("varchar")
                .HasMaxLength(100);

            builder.Property(x => x.Phone)
                .HasColumnType("varchar")
                .HasMaxLength(11);

            builder.OwnsOne(x => x.Address, Address =>
            {
                Address.Property(x => x.BuildingNumber)
                .HasColumnName("BuildingNumber");

                Address.Property(x => x.Street)
                .HasColumnType("varchar")
                .HasMaxLength(30)
                .HasColumnName("Street");

                Address.Property(x => x.City)
                .HasColumnType("varchar")
                .HasMaxLength(30)
                .HasColumnName("City");
            });

            builder.HasIndex(x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(x =>
            {
            x.HasCheckConstraint("GymUser_EmailCheck", "Email LIKE '_%@_%._%'");
            x.HasCheckConstraint("GymUser_PhoneCheck", "Phone Like '01[0125]_________'");

            });
        }
    }
}
