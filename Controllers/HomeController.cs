using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.Controllers
{
    public class HomeController : Controller
    {
        Services.IUnitOfWork _UOW;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;

        public HomeController(Services.IUnitOfWork UOW, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment)
        {
            _UOW = UOW;
            this._hostingEnvironment = hostingEnvironment;
        }
        public IActionResult Index()
        {
            Extensions.SDK.FirstPage.isHomePage = true;
            int Langulage = 0;
            try
            {

                string lanCooki = Request.Cookies["Lan"];
                if (lanCooki != null)
                {
                    Langulage = int.Parse(lanCooki);
                }
            }
            catch
            {
            }

            ProductIntroduction.Extensions.SDK.CurrentSetLanguage.Lan = Langulage;


            ViewBag.Article= _UOW.posts.getList(Extensions.Enums.Post.TypeGetPost.گرفتن_پست_مقالات, null);
            ViewBag.Sliders = _UOW.Slider.List();
            return View(_UOW.posts.getList(Extensions.Enums.Post.TypeGetPost.گرفتن_4پست_آخر, null));
        }
        [HttpPost]
        public IActionResult SetLanguage(string culture, string returnUrl)
        {
            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1) }
            );

            return LocalRedirect(returnUrl);
        }
        public IActionResult ChangeLan(int item)
        {
            CookieOptions option = new CookieOptions();

            option.Expires = DateTime.Now.AddYears(10);

            Response.Cookies.Append("Lan", item.ToString(), option);
            return RedirectToAction("index", "home");
        }
        public IActionResult About()
        {
            ViewBag.pathAbout= Extensions.SDK.ReadTextFile.Read(Extensions.SDK.AboutFileLocation.path(), _hostingEnvironment);
            return View();
        }
    }
}
