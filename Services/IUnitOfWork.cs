using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services
{
    public interface IUnitOfWork
    {
        Interface.ISubjectCategoriesRepository SubjectCategories { get; }
        Interface.IMenueRepository Menue { get; }
        Interface.IPostsRepository posts{ get; }
        Interface.IImageRepository Image{ get; }
        Interface.ILikesRepository Likes { get; }
        Interface.ICommentRepository Comment{ get; }
        Interface.ISliderRepository Slider{ get; }

    }
}
