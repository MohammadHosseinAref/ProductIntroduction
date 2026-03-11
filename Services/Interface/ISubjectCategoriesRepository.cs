using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Services.Interface
{
    public interface ISubjectCategoriesRepository
    {
        bool Add(Models.Tables._SubjectCategories viewmodel);
        List<Models.Tables._SubjectCategories> List(string op, string[] input);
        bool Delet(int id);
        bool Update(Models.Tables._SubjectCategories viewmodel);
    }
}
