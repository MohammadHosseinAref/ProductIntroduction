using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _CommentsConfig : IEntityTypeConfiguration<_Comments>
    {
        public void Configure(EntityTypeBuilder<_Comments> builder)
        {
            builder.HasKey(a => a.ID_Co);

            builder.HasMany(a => a.Asnwers)
            .WithOne(a => a.Answer)
            .HasForeignKey(a => a.Answer_id);
        }
    }
}
