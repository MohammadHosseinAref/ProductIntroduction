using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/SubjectCategoriesApi")]
    public class SubjectCategoriesApiController : ControllerBase
    {
        Services.IUnitOfWork _UOW;
        public SubjectCategoriesApiController(Services.IUnitOfWork UOW)
        {
            this._UOW = UOW;
        }
        [HttpPost]
        [Route("Save")]
        public JsonResult Save([FromForm]Models.Tables._SubjectCategories ViewModel)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.SubjectCategories.Add(ViewModel) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
        [HttpDelete]
        [Route("Delete/{id}")]
        public JsonResult Delete(int id)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.SubjectCategories.Delet(id) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
        [HttpPut]
        [Route("Update")]
        public JsonResult Update([FromBody] Models.Tables._SubjectCategories viewmodel)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.SubjectCategories.Update(viewmodel)});
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
    }

}