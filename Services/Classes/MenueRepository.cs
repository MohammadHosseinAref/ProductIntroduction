using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class MenueRepository : Interface.IMenueRepository
    {
        Data.ApplicationDbContext _db;
        public MenueRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Add(Models.Tables._Menue viewModel)
        {
            try
            {
                _db.Add(viewModel);
                _db.SaveChanges();
                return true;
            }
            catch
            {

                throw;
            }
        }
        public List<Models.Tables._Menue> List(string op, string[] input)
        {
            int id = 0;
            try
            {
                List<Models.Tables._Menue> List = new List<Models.Tables._Menue>();
                switch (op)
                {
                    case "All":
                        List = _db.Tbl_Menue_.Where(a => a.isShowMenue).ToList();
                        break;
                    case "GrandFather_id":
                        id = int.Parse(input[0]);
                        List = _db.Tbl_Menue_.Where(a => a.GrandFather_id == id && a.Father_id == null).Include(a => a.GrandFather).ToList();
                        break;
                    case "Father_id":
                        id = int.Parse(input[0]);
                        List = _db.Tbl_Menue_.Where(a => a.GrandFather_id != null && a.Father_id == id).ToList();
                        break;
                    case "AllWithGrandFatherAndFatherAndSubCategory":
                        List = _db.Tbl_Menue_.Where(a => a.isShow && a.isShowMenue).Include(a => a.GrandFather).ThenInclude(a => a.Father).Include(a => a.subjectCategories).ToList();
                        break;
                    case "AllWithGrandFatherAndFather":
                        List = _db.Tbl_Menue_.Include(a => a.GrandFather).ThenInclude(a => a.Father).ToList();
                        break;
                    case "GetPostsGroups":
                        id = int.Parse(input[0]);
                        List = _db.Tbl_Menue_.Where(a => (a.GrandFather.ID_Me == id || a.ID_Me == id) && a.isShow && a._Posts.Count > 0 && a._Posts.Any(q => q.Title.Contains(input[1]))).Include(a => a._Posts).ThenInclude(a => a._Images).Include(a => a._Posts).ThenInclude(a => a.like).Include(a => a._Posts).ThenInclude(a => a.comment).ToList();
                        break;
                    case "GetPostsCategory":
                        id = int.Parse(input[0]);
                        List = _db.Tbl_Menue_.Where(a => (a.Father.ID_Me == id || a.ID_Me == id) && a.isShow && a._Posts.Count > 0 && a._Posts.Any(q => q.Title.Contains(input[1]))).Include(a => a._Posts).ThenInclude(a => a._Images).Include(a => a._Posts).ThenInclude(a => a.like).Include(a => a._Posts).ThenInclude(a => a.comment).ToList();
                        break;
                    case "GetPostsSubCategory":
                        id = int.Parse(input[0]);
                        List = _db.Tbl_Menue_.Where(a => a.ID_Me == id && a.isShow && a._Posts.Count > 0 && a._Posts.Any(q => q.Title.Contains(input[1]))).Include(a => a._Posts).ThenInclude(a => a._Images).Include(a => a._Posts).ThenInclude(a => a.like).Include(a => a._Posts).ThenInclude(a => a.comment).ToList();
                        break;
                    case "GetSamePostUnder":
                        id = int.Parse(input[0]);
                        //             List = _db.Tbl_Menue_.Where(a => a.ID_Me == id && a. == (int)TypeMenue.پست).Include(a => a.Posts).ToList();
                        break;
                    case "ListGroupsPost":
                        List = _db.Tbl_Menue_.Where(a => a.GrandFather_id == null && a.Father_id == null).Include(a => a._Posts).ToList();
                        break;
                    case "ListcategoryPost":
                        List = _db.Tbl_Menue_.Where(a => a.GrandFather_id != null && a.Father_id == null).Include(a => a._Posts).ToList();
                        break;
                    case "ListsubCategoryPost":
                        List = _db.Tbl_Menue_.Where(a => a.GrandFather_id != null && a.Father_id != null).Include(a => a._Posts).ToList();
                        break;
                    case "GetSeemPost":
                        id = int.Parse(input[0]);
                        var menue = _db.Tbl_Menue_.Find(id);
                        List = _db.Tbl_Menue_.Where(a => a._Posts.Count > 0 && a.isShowMenue && (a.ID_Me == id || a.GrandFather_id == menue.GrandFather_id || a.Father_id == menue.Father_id)).Include(a => a._Posts).ThenInclude(a => a._Images).Take(5).ToList();
                        break;
                    case "GetSeemArticlePost":
                        id = int.Parse(input[0]);
                        menue = _db.Tbl_Menue_.Find(id);
                        List = _db.Tbl_Menue_.Where(a => a._Posts.Count > 0 && !a.isShowMenue && (a.ID_Me == id || a.GrandFather_id == menue.GrandFather_id || a.Father_id == menue.Father_id)).Include(a => a._Posts).ThenInclude(a => a._Images).Take(5).ToList();
                        break;
                    case "Take5ForFooter":
                        List = _db.Tbl_Menue_.Where(a => a.isShow && a.isShowMenue && a.Father_id == null && a.GrandFather_id == null).Include(a => a.subjectCategories).Take(5).ToList();
                        break;
                    default:
                        break;
                }
                return List;
            }
            catch
            {

                throw;
            }
        }
        public bool Delet(int id)
        {
            try
            {
                Models.Tables._Menue Menue = _db.Tbl_Menue_.Find(id);
                if (Menue != null)
                {
                    _db.Remove(Menue);
                    _db.SaveChanges();
                    return true;
                }
                else
                {
                    return false;
                }

            }
            catch
            {

                throw;
            }
        }
        public bool Update(Models.Tables._Menue viewmodel)
        {
            try
            {
                if (viewmodel.ID_Sc == -1)
                {
                    Models.Tables._Menue menue = _db.Tbl_Menue_.Find(viewmodel.ID_Me);
                    if (menue != null)
                    {
                        menue.isShow = !menue.isShow;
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
