using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _PostsConfig : IEntityTypeConfiguration<_Posts>
    {
        public void Configure(EntityTypeBuilder<_Posts> builder)
        {
            builder.HasKey(a => a.ID_P);
            builder.Property(a => a.ContextFilePath).HasColumnName("ContextFilePath_P");
            builder.Property(a => a.Date).HasColumnName("Date_P");
            builder.Property(a => a.Description).HasColumnName("Description_P");
            builder.Property(a => a.FilePath).HasColumnName("FilePath_P");
        }
    }
}
