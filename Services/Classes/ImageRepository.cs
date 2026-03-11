using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace ProductIntroduction.Services.Classes
{
    public class ImageRepository : Interface.IImageRepository
    {
        Data.ApplicationDbContext _db;
        public ImageRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Add(Models.Tables._Images viewmodel)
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
    }
}
