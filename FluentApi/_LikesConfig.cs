using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _LikesConfig : IEntityTypeConfiguration<_Likes>
    {
        public void Configure(EntityTypeBuilder<_Likes> builder)
        {
            builder.HasKey(a => a.ID_li);
        }
    }
}
