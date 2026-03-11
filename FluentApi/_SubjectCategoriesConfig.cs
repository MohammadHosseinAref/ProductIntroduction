using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _SubjectCategoriesConfig : IEntityTypeConfiguration<_SubjectCategories>
    {
        public void Configure(EntityTypeBuilder<_SubjectCategories> builder)
        {
            builder.HasKey(a => a.ID_Sc);
            builder.Property(a => a.Action).HasColumnName("Action_Sc");
            builder.Property(a => a.Controller).HasColumnName("Controller_Sc");
            builder.Property(a => a.Name).HasColumnName("Name_Sc");
            builder.Property(a => a.Parametr1).HasColumnName("Parametr1_Sc");
            builder.Property(a => a.Parametr2).HasColumnName("Parametr2_Sc");
            builder.Property(a => a.Parametr3).HasColumnName("Parametr3_Sc");
            builder.Property(a => a.Parametr4).HasColumnName("Parametr4_Sc");
        }
    }
}