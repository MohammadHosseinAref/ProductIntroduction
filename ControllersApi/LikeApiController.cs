using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/LikeApi")]
    public class LikeApiController : ControllerBase
    {
        Services.IUnitOfWork _UOW;
        public LikeApiController(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }


        [HttpGet]
        [Route("Change")]
        public JsonResult Change(int id_post,string userId ,bool isLike)
        {
            try
            {
                _UOW.Likes.Change(id_post, userId, isLike);
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });

            }
        }

    }
}