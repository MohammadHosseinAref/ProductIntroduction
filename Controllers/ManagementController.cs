using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProductIntroduction.Models;

namespace ProductIntroduction.Controllers
{
    public class ManagementController : Controller
    {
        Services.IUnitOfWork _UOW;
        private readonly UserManager<ApplicationUser> _userManager;

        public ManagementController(Services.IUnitOfWork UOW, UserManager<ApplicationUser> userManager)
        {
            this._UOW = UOW;
            this._userManager = userManager;

        }
        public async Task<IActionResult> Users()
        {

            return View(_userManager.GetUsersInRoleAsync("Users").Result.ToList());
        }

        public IActionResult About()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Main()
        {
            return View();
        }
        public IActionResult Slider()
        {
            return View(_UOW.Slider.List());
        }
        public IActionResult Menue()
        {
            return View(Tuple.Create<List<Models.Tables._SubjectCategories>, List<Models.Tables._Menue>>(_UOW.SubjectCategories.List("All", null), _UOW.Menue.List("All", null)));
        }
        public IActionResult AcceptComment(int postid, int commentid, string actionPage)
        {
            _UOW.Comment.Accept(commentid);
            return Redirect("Comments?postId=" + postid);
        }
        public IActionResult AnswerComment(int idAnswer, int postId)
        {
            ViewBag.idAnswer = idAnswer;
            ViewBag.postid = postId;
            return View(_UOW.Comment.List("GetAnswerComment", new string[] { postId.ToString(), idAnswer.ToString() }));
        }
        public IActionResult Comments(int postId)
        {
            return View(_UOW.Comment.List("GetAllComment", new string[] { postId.ToString() }));
        }
        public IActionResult SubjectCategories()
        {
            return View(_UOW.SubjectCategories.List("All", null));
        }
        public IActionResult Post(string type)
        {
            ViewBag.type = type;
            List<Models.Tables._Menue> Menues = _UOW.Menue.List("AllWithGrandFatherAndFather", null);
            List<Models.Tables._Menue> posts = new List<Models.Tables._Menue>();

            switch (type)
            {
                case "groups":
                    posts = _UOW.Menue.List("ListGroupsPost", null);
                    break;
                case "category":
                    posts = _UOW.Menue.List("ListcategoryPost", null);
                    break;
                case "subCategory":
                    posts = _UOW.Menue.List("ListsubCategoryPost", null);
                    break;
                default:
                    break;
            }
            return View(Tuple.Create<List<Models.Tables._Menue>, List<Models.Tables._Menue>>(Menues, posts));
        }
    }
}