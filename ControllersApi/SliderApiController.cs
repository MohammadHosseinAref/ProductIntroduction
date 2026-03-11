using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/SliderApi")]
    public class SliderApiController : Controller
    {
        Extensions.UploadFile.UploadFiles _up;
        Services.IUnitOfWork _UOW;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public SliderApiController(Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment,Services.IUnitOfWork UOW)
        {
            _hostingEnvironment = hostingEnvironment;
            _UOW = UOW;
        }
        [HttpPost]
        [Route("Save")]
        public JsonResult Save([FromForm]Extensions.ViewModels.postViewModel ViewModel)
        {
            try
            {
                _up = new Extensions.UploadFile.UploadFiles();

                string WebRootPath = _hostingEnvironment.WebRootPath;
                string folderPost = "/UploadFiles/Sliders";
                #region save Images
                foreach (var item in ViewModel.filefield)
                {
                    if (item != null && item.Length > 0)
                    {
                        var allowExtension = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
                        var Extension = System.IO.Path.GetExtension(item.FileName);
                        if (allowExtension.Contains(Extension.ToLower()) && item != null)
                        {
                            _up.File = item;
                            _up.FileName = item.FileName;
                            _up.Path = WebRootPath + folderPost + "/Images/";
                            _up.Upload();
                            var qq = new Models.Tables._Slider
                            {
                                Path_SL = folderPost + "/Images/" + item.FileName
                            };
                            _UOW.Slider.Add(new Models.Tables._Slider
                            {
                                Path_SL= folderPost + "/Images/" + item.FileName
                            });
                        }
                    }
                }
                #endregion

                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = true });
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
                string WebRootPath = _hostingEnvironment.WebRootPath;
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.Slider.Delet(id, WebRootPath) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }

    }
}