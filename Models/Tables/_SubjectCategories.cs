using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _SubjectCategories
    {
        public _SubjectCategories()
        {
            this.menues = new HashSet<_Menue>();
        }
        public int ID_Sc { get; set; }
        public string Name { get; set; }
        public string Action{ get; set; }
        public string Controller{ get; set; }
        public string Parametr1 { get; set; }
        public string Parametr2{ get; set; }
        public string Parametr3{ get; set; }
        public string Parametr4{ get; set; }
        public bool isShowMenue { get; set; }

        public ICollection<_Menue> menues{ get; set; }
    }
}
