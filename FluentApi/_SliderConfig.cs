using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductIntroduction.Models.Tables;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.FluentApi
{
    public class _SliderConfig : IEntityTypeConfiguration<_Slider>
    {
        public void Configure(EntityTypeBuilder<_Slider> builder)
        {
            builder.HasKey(a => a.ID_SL);
        }
    }
}
