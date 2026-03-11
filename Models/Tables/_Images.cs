using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Models.Tables
{
    public class _Images
    {
        public int ID_Img { get; set; }
        public int ID_P { get; set; }
        public string Path_Img { get; set; }
        public _Posts post { get; set; }
    }
}
