using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Interface
{
    public interface ILikesRepository
    {
        bool CheckUserLike(int postid,string userId);
        bool Change(int id_post, string userId, bool isLike);
    }
}
