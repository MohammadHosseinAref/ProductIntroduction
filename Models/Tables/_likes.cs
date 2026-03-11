using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _Likes
    {
        public int ID_li { get; set; }
        public int ID_P { get; set; }
        public _Posts Post{ get; set; }
        public string userId { get; set; }
        public ApplicationUser user{ get; set; }
    }
}
