using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _Posts
    {
        public _Posts()
        {
            this.comment = new HashSet<_Comments>();
            this._Images = new HashSet<_Images>();
        }
        public int ID_P { get; set; }
        public int ID_Me { get; set; }
        public int Seen { get; set; }
        public string Title{ get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string ContextFilePath { get; set; }
        public string FilePath { get; set; }
        public bool isShow { get; set; }
        public bool isFree { get; set; }
        public _Menue menue { get; set; }
        public ICollection<_Images> _Images { get; set; }
        public ICollection<_Comments> comment{ get; set; }
        public ICollection<_Likes> like{ get; set; }
    }
}
