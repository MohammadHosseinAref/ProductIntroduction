using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _MenueConfig : IEntityTypeConfiguration<_Menue >
    {
        public void Configure(EntityTypeBuilder<_Menue> builder)
        {
            builder.HasKey(a => a.ID_Me);
            builder.Property(a => a.Name).IsRequired();
            builder.Property(a => a.Name).HasColumnName("Name_Me");
            builder.Property(a => a.Father_id).HasColumnName("Father_id_Me");
            builder.Property(a => a.GrandFather_id).HasColumnName("GrandFather_id_Me");
            builder.HasMany(a => a.Fathers)
              .WithOne(a => a.Father)
              .HasForeignKey(a => a.Father_id);

            builder.HasMany(a => a.GrandFathers)
                .WithOne(a => a.GrandFather)
                .HasForeignKey(a => a.GrandFather_id);
        }
    }
}