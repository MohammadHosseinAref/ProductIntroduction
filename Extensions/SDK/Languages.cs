using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Extensions.SDK
{
    public static class Languages
    {
        public static List<ViewModels.LanguagesViewModel> List()
        {
            return new List<ViewModels.LanguagesViewModel>
            {
                new ViewModels.LanguagesViewModel{fieldName="fa",lable="فارسی", index=0},
                new ViewModels.LanguagesViewModel{fieldName="en",lable="انگلیسی", index=1},
            };
        }
    }
}
