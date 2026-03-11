using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProductIntroduction.Models;

namespace ProductIntroduction.Controllers
{
    public class PostController : Controller
    {
        Services.IUnitOfWork _UOW;
        private readonly UserManager<ApplicationUser> _userManager;

        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;

        public PostController(Services.IUnitOfWork UOW, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment
            , UserManager<ApplicationUser> userManager)
        {
            this._UOW = UOW;
            this._hostingEnvironment = hostingEnvironment;
            this._userManager = userManager;
        }
        public IActionResult Index(int id, string title)
        {
            Models.Tables._Posts post = _UOW.posts.getList(Extensions.Enums.Post.TypeGetPost.گرفتن_یک_پست, new string[] { id.ToString() }) != null ? _UOW.posts.getList(Extensions.Enums.Post.TypeGetPost.گرفتن_یک_پست, new string[] { id.ToString() }).FirstOrDefault() : null;
            _UOW.posts.AddSee(id);
            post.FilePath = Extensions.SDK.ReadTextFile.Read(post.ContextFilePath, _hostingEnvironment);
            List<Models.Tables._Menue> SeemPost = new List<Models.Tables._Menue>();

            if (!title.Contains("_"))
            {
                SeemPost = _UOW.Menue.List("GetSeemPost", new string[] { post.ID_Me.ToString() }).ToList();
            }
            else
            {
                SeemPost = _UOW.Menue.List("GetSeemArticlePost", new string[] { post.ID_Me.ToString() }).ToList();
            }
            ViewBag.SeemPost = SeemPost;
            if (User.Identity.Name != null)
            {
                var userId = _userManager.GetUserId(HttpContext.User);
                ViewBag.isLike = _UOW.Likes.CheckUserLike(post.ID_P, userId);
                ViewBag.userId = userId;
            }
            else
                ViewBag.userId = "";
            List<Models.Tables._Comments> comments = _UOW.Comment.List("GetComment", new string[] { id.ToString() });
            return View(Tuple.Create<Models.Tables._Posts, List<Models.Tables._Comments>>(post, comments));
        }
    }
}