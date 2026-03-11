using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly Data.ApplicationDbContext dbContext;
        public UnitOfWork(Data.ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        #region Slider
        public Services.Interface.ISliderRepository _Slider;
        public Services.Interface.ISliderRepository Slider
        {
            get
            {
                if (this._Slider == null)
                {
                    this._Slider = new Services.Classes.SliderRepository(dbContext);
                }
                return _Slider;
            }
        }
        #endregion
        #region Comment
        public Services.Interface.ICommentRepository _Comment;
        public Services.Interface.ICommentRepository Comment
        {
            get
            {
                if (this._Comment == null)
                {
                    this._Comment = new Services.Classes.CommentRepository(dbContext);
                }
                return _Comment;
            }
        }
        #endregion

        #region Subject Categories
        public Services.Interface.ISubjectCategoriesRepository _SubjectCategories;
        public Services.Interface.ISubjectCategoriesRepository SubjectCategories
        {
            get
            {
                if (this._SubjectCategories == null)
                {
                    this._SubjectCategories = new Services.Classes.SubjectCategoriesRepository(dbContext);
                }
                return _SubjectCategories;
            }
        }
        #endregion
        #region Like
        public Interface.ILikesRepository _Likes;
        public Interface.ILikesRepository Likes
        {
            get
            {
                if (this._Likes == null)
                {
                    this._Likes = new Classes.LikesRepository(dbContext);
                }
                return _Likes;
            }
        }

        #endregion
        #region Image
        public Interface.IImageRepository _Image;
        public Interface.IImageRepository Image
        {
            get
            {
                if (this._Image == null)
                {
                    this._Image = new Classes.ImageRepository(dbContext);
                }
                return _Image;
            }
        }

        #endregion
        #region posts
        public Interface.IPostsRepository _posts;
        public Interface.IPostsRepository posts
        {
            get
            {
                if (this._posts == null)
                {
                    this._posts = new Classes.PostsRepository(dbContext);
                }
                return _posts;
            }
        }
        #endregion
        #region Menue
        public Interface.IMenueRepository _Menue;
        public Interface.IMenueRepository Menue
        {
            get
            {
                if (this._Menue == null)
                {
                    this._Menue = new Classes.MenueRepository(dbContext);
                }
                return _Menue;
            }
        }
        #endregion

    }
}
