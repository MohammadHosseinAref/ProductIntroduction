using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductIntroduction.Extensions.ViewModels
{
    public class postViewModel
    {
        public int ID_Me { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Body { get; set; }
        public List<Microsoft.AspNetCore.Http.IFormFile> filefield { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile pdfFile{ get; set; }
    }
}
