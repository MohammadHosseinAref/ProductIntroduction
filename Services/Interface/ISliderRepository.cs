using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Interface
{
   public interface ISliderRepository
    {
        bool Add(Models.Tables._Slider viewModel);
        List<Models.Tables._Slider> List();
        bool Delet(int id, string path);
    }
}
