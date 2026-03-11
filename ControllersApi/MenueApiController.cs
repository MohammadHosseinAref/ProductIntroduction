using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/MenueApi")]
    public class MenueApiController : ControllerBase
    {
        Services.IUnitOfWork _UOW;
        public MenueApiController(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }
        [HttpPost]
        [Route("Save")]
        public JsonResult Save([FromForm]Models.Tables._Menue ViewModel)
        {
            try
            {
                ViewModel.isShowMenue = true;
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Menue.Add(ViewModel) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
        [HttpGet]
        [Route("Delete/{id}")]  
        public JsonResult Delete(int id)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Menue.Delet(id) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
        [HttpPost]
        [Route("Update")]
        public JsonResult Update([FromBody] Models.Tables._Menue viewmodel)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Menue.Update(viewmodel) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }

        [HttpGet]
        [Route("Get")]
        public JsonResult Get(string type, int id, int id2)
        {
            try
            {
                switch (type)
                {
                    case "GrandFather_id":
                        return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Menue.List("GrandFather_id", new string[] { id.ToString() }).Select(a => new { ID = a.ID_Me, Name = a.Name }) });
                    case "Father_id":
                        return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Menue.List("Father_id", new string[] { id.ToString() }).Select(a => new { ID = a.ID_Me, Name = a.Name }) });
                    default:
                        break;
                }
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = "null" });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });

            }
        }
    }
}