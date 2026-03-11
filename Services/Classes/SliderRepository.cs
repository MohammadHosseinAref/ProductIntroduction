using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Classes
{
    public class SliderRepository : Interface.ISliderRepository
    {
        Data.ApplicationDbContext _db;
        public SliderRepository(Data.ApplicationDbContext db)
        {
            _db = db;
        }
        public bool Add(Models.Tables._Slider viewModel)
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

        public bool Delet(int id, string path)
        {
            try
            {
                Models.Tables._Slider slider= _db.Tbl_Sliders.Find(id);
                path += slider.Path_SL;
                if (slider != null)
                {
                    _db.Remove(slider);
                    if (_db.SaveChanges() > 0)
                    {
                        Extensions.UploadFile.UploadFiles _up = new Extensions.UploadFile.UploadFiles();
                     path=   path.Replace("//", "/");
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

        public List<Models.Tables._Slider> List()
        {
            try
            {
                return _db.Tbl_Sliders.ToList();
            }
            catch 
            {

                throw;
            }
        }
    }
}
