using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _Comments
    {
        public _Comments()
        {
            this.Asnwers = new HashSet<_Comments>();
        }

        public int ID_Co { get; set; }
        public string Text_Co { get; set; }
        public DateTime Date_Co { get; set; }
        public Nullable<int> Answer_id { get; set; }
        public virtual _Comments Answer { get; set; }
        public virtual ICollection<_Comments> Asnwers { get; set; }
        public string userId { get; set; }
        public virtual ApplicationUser User{ get; set; }
        public bool Accept { get; set; }
        public int whichWrite { get; set; }
        public int ID_P { get; set; }
        public virtual _Posts Post { get; set; }

    }
}
