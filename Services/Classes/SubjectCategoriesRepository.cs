using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class SubjectCategoriesRepository : Interface.ISubjectCategoriesRepository
    {
        Data.ApplicationDbContext _db;
        public SubjectCategoriesRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Add(Models.Tables._SubjectCategories viewmodel)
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

        public bool Delet(int id)
        {
            try
            {
                Models.Tables._SubjectCategories subjectCategories= _db.Tbl_SubjectCategories_.Find(id);
                if (subjectCategories != null)
                {
                    _db.Remove(subjectCategories);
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

        public List<Models.Tables._SubjectCategories> List(string op, string[] input)
        {
            List<Models.Tables._SubjectCategories> list = new List<Models.Tables._SubjectCategories>();
            try
            {
                switch (op)
                {
                    case "All":
                        list = _db.Tbl_SubjectCategories_.Where(a=>a.isShowMenue).ToList();
                        break;
                    default:
                        break;
                }
                return list;
            }
            catch
            {

                throw;
            }
        }
        public bool Update(Models.Tables._SubjectCategories viewmodel)
        {
            try
            {
                _db.Attach(viewmodel);
                _db.Entry(viewmodel).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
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
