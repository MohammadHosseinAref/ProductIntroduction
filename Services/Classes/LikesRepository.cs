using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class LikesRepository : Interface.ILikesRepository
    {
        Data.ApplicationDbContext _db;
        public LikesRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }

        public bool CheckUserLike(int postid, string userId)
        {
            try
            {
                return _db.Tbl_Likes_.Where(a => a.ID_P == postid && a.userId== userId).Any();
            }
            catch (Exception)
            {

                throw;  
            }
        }
        public bool Change(int id_post,string userId, bool isLike)
        {
            try
            {
                if (isLike)
                {
                   Models.Tables._Likes likes = _db.Tbl_Likes_.Where(a =>a.userId==userId&& a.ID_P== id_post).FirstOrDefault();
                    _db.Remove(likes);
                }
                else
                {
                    _db.Tbl_Likes_.Add(new Models.Tables._Likes
                    {
                        ID_P = id_post,
                        userId=userId
                    });
                }
                _db.SaveChanges();
                return true;
            }
            catch
            {

                throw;
            }
        }
    }
}
