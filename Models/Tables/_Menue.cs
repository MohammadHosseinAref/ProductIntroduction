using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _Menue
    {
        public _Menue()
        {
            this.GrandFathers = new HashSet<_Menue>();
            this.Fathers = new HashSet<_Menue>();
            this._Posts = new HashSet<_Posts>();
        }
        public int ID_Me { get; set; }
        public string Name { get; set; }
        public int ID_Sc { get; set; }
        public bool isShow { get; set; }
        public bool isShowMenue { get; set; }
        public int order { get; set; }
        public _SubjectCategories subjectCategories{ get; set; }
        public Nullable<int> GrandFather_id { get; set; }
        public virtual _Menue GrandFather { get; set; }
        public virtual ICollection<_Menue> GrandFathers { get; set; }
        public Nullable<int> Father_id { get; set; }
        public virtual _Menue Father { get; set; }
        public virtual ICollection<_Menue> Fathers { get; set; }
        public virtual ICollection<_Posts> _Posts{ get; set; }
    }

}
