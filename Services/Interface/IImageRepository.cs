using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Interface
{
   public interface IImageRepository
    {
        bool Add(Models.Tables._Images viewmodel);
    }
}
