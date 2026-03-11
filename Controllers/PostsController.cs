using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.Controllers
{
    public class PostsController : Controller
    {
        Services.IUnitOfWork _UOW;
        public PostsController(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }
        const int pagesize = 4;
        const int page = 0;

        public IActionResult Index(int id, int type, string title)
        {
            if (title.Contains("_"))
            {
                ViewBag.ispost = false;//این پست نیست
            }
            else
            {
                ViewBag.ispost = true;//این پست هست

            }
            List<Models.Tables._Menue> datas = new List<Models.Tables._Menue>();
            switch (type)
            {
                case (int)Extensions.Enums.TypeMenue.سر_منو:
                    datas = _UOW.Menue.List("GetPostsGroups", new string[] { id.ToString(), " " });
                    break;
                case (int)Extensions.Enums.TypeMenue.زیر_منو1:
                    datas = _UOW.Menue.List("GetPostsCategory", new string[] { id.ToString(), " " });
                    break;
                case (int)Extensions.Enums.TypeMenue.زیر_منو2:
                    datas = _UOW.Menue.List("GetPostsSubCategory", new string[] { id.ToString(), " " });
                    break;
                default:
                    break;
            }
            int count = datas.Count();
            ViewBag.page = 0;
            ViewBag.count = count;
            ViewBag.pagesize = pagesize;
            ViewBag.idmenue = id;
            ViewBag.type = type;

            int take = page * pagesize;
            int skip = count - (page * pagesize) >= pagesize ? pagesize : count - (page * pagesize);
            datas = datas.GetRange(take, skip < count ? skip : count);
            //datas = datas.Take(pagesize).Skip(page).ToList();//.GetRange(take, skip < count ? skip : count);

            return View(datas);
        }
        public IActionResult Paging(int id, int type, int page, int pagesize, string input)
        {
            if (input == null)
            {
                input = " ";
            }
            List<Models.Tables._Menue> datas = new List<Models.Tables._Menue>();
            switch (type)
            {
                case (int)Extensions.Enums.TypeMenue.سر_منو:
                    datas = _UOW.Menue.List("GetPostsGroups", new string[] { id.ToString(), input });
                    break;
                case (int)Extensions.Enums.TypeMenue.زیر_منو1:
                    datas = _UOW.Menue.List("GetPostsCategory", new string[] { id.ToString(), input });
                    break;
                case (int)Extensions.Enums.TypeMenue.زیر_منو2:
                    datas = _UOW.Menue.List("GetPostsSubCategory", new string[] { id.ToString(), input });
                    break;
                default:
                    break;
            }

            int count = datas.Count();
            ViewBag.page = page;
            ViewBag.count = count;
            ViewBag.pagesize = pagesize;
            int take = page * pagesize;
            int skip = count - (page * pagesize) >= pagesize ? pagesize : count - (page * pagesize);
            datas = datas.GetRange(take, skip < count ? skip : count);
            return View(datas);
        }
    }
}