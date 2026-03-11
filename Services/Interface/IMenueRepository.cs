using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductIntroduction.Models.Tables;

namespace ProductIntroduction.Services.Interface
{
    public interface IMenueRepository
    {
        List<Models.Tables._Menue> List(string op, string[] input);
        bool Add(_Menue viewModel);
        bool Delet(int id);
        bool Update(_Menue viewmodel);
    }
}
