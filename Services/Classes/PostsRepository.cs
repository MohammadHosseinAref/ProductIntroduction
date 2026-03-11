using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class PostsRepository : Interface.IPostsRepository
    {
        Data.ApplicationDbContext _db;
        public PostsRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Add(Models.Tables._Posts viewmodel)
        {
            try
            {
                _db.Add(viewmodel);
                _db.SaveChanges();
                return true;
            }
            catch
            {
                throw;
            }
        }

        public bool AddSee(int id)
        {
            try
            {
                _db.Tbl_Posts_.Find(id).Seen += 1;
                _db.SaveChanges();
                return true;
            }
            catch 
            {

                throw;
            }
        }

        public bool Delet(int id, string path)
        {
            try
            {
                Models.Tables._Posts post = _db.Tbl_Posts_.Find(id);
                if (post != null)
                {
                    _db.Remove(post);
                    if (_db.SaveChanges() > 0)
                    {
                        Extensions.UploadFile.UploadFiles _up = new Extensions.UploadFile.UploadFiles();
                        _up.Path = path;
                        if (_up.Delete())
                            return true;
                    }
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        public List<Models.Tables._Posts> getList(Extensions.Enums.Post.TypeGetPost typeGetPost, string[] input)
        {
            int id = 0;
            if (input != null)
               id= int.Parse(input[0]);
            List<Models.Tables._Posts> Lst = new List<Models.Tables._Posts>();
            switch (typeGetPost)
            {
                case Extensions.Enums.Post.TypeGetPost.گرفتن_یک_پست:
                    Lst = _db.Tbl_Posts_.Where(a => a.ID_P == id).Include(a => a._Images).Include(a => a.like).ToList();
                    break;
                case Extensions.Enums.Post.TypeGetPost.گرفتن_4پست_آخر:
                    Lst = _db.Tbl_Posts_.Where(a => a.menue.isShowMenue).OrderBy(a => a.Date).Take(4).Include(a => a.menue).Include(a => a._Images).Include(a => a.like).ToList();
                    break;
                case Extensions.Enums.Post.TypeGetPost.گرفتن_پست_مقالات:
                    Lst = _db.Tbl_Posts_.Where(a => !a.menue.isShowMenue && a.isShow).OrderBy(a => a.Date).Take(4).Include(a => a.menue).Include(a => a._Images).Include(a => a.like).Include(a => a.comment).ToList();
                    break;
                default:
                    break;
            }
            return Lst;
        }

        public bool Update(Models.Tables._Posts viewmodel)
        {
            try
            {
                if (viewmodel.ID_Me == -1)
                {
                    Models.Tables._Posts post = _db.Tbl_Posts_.Find(viewmodel.ID_P);
                    if (post != null)
                    {
                        post.isShow = !post.isShow;
                        _db.SaveChanges();
                        return true;
                    }
                    return false;

                }
                else
                {

                    _db.Attach(viewmodel);
                    _db.Entry(viewmodel).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                    _db.SaveChanges();
                    return true;
                }
            }
            catch
            {

                throw;
            }
        }
    }
}
