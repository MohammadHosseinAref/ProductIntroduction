using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductIntroduction.FluentApi;
using ProductIntroduction.Models;
using ProductIntroduction.Models.Tables;

namespace ProductIntroduction.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public virtual DbSet<_Menue> Tbl_Menue_ { get; set; }
        public virtual DbSet<_SubjectCategories> Tbl_SubjectCategories_ { get; set; }
        public virtual DbSet<_Posts> Tbl_Posts_ { get; set; }
        public virtual DbSet<_Images> Tbl_Images_ { get; set; }
        public virtual DbSet<_Comments> Tbl_Comments_ { get; set; }
        public virtual DbSet<_Likes> Tbl_Likes_ { get; set; }
        public virtual DbSet<_Slider> Tbl_Sliders { get; set; }
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new _MenueConfig());
            builder.ApplyConfiguration(new _SubjectCategoriesConfig());
            builder.ApplyConfiguration(new _PostsConfig());
            builder.ApplyConfiguration(new _ImagesConfig());
            builder.ApplyConfiguration(new _LikesConfig());
            builder.ApplyConfiguration(new _CommentsConfig());
            builder.ApplyConfiguration(new _SliderConfig());
            
        }
    }
}
