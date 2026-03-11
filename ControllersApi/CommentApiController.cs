using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/CommentApi")]
    public class CommentApiController : Controller
    {
        private readonly UserManager<Models.ApplicationUser> _userManager;

        Services.IUnitOfWork _UOW;
        public CommentApiController(Services.IUnitOfWork UOW, UserManager<Models.ApplicationUser> userManager)
        {
            this._userManager = userManager;

            this._UOW = UOW;
        }
        [HttpPost]
        [Route("Save")]
        public JsonResult Save([FromForm] Models.Tables._Comments ViewModel)
        {
            try
            {
                ViewModel.userId = _userManager.GetUserId(HttpContext.User);
                ViewModel.Date_Co = DateTime.Now;
                _UOW.Comment.Save(ViewModel);
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }

        }
    }
}