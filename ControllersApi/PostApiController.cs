using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ProductIntroduction.ControllersApi
{
    [Produces("application/json")]
    [Route("api/PostApi")]
    public class PostApiController : Controller
    {
        Extensions.UploadFile.UploadFiles _up;
        Services.IUnitOfWork _UOW;
        private readonly Microsoft.AspNetCore.Hosting.IHostingEnvironment _hostingEnvironment;
        public PostApiController(Services.IUnitOfWork UOW, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment)
        {
            this._hostingEnvironment = hostingEnvironment;
            this._UOW = UOW;
        }
        [HttpPost]
        [Route("SaveAbout")]
        public JsonResult SaveAbout([FromForm]Extensions.ViewModels.postViewModel ViewModel)
        {
            try
            {
                _up = new Extensions.UploadFile.UploadFiles();
                string WebRootPath = _hostingEnvironment.WebRootPath;
                if (System.IO.Directory.Exists(WebRootPath+Extensions.SDK.AboutFileLocation.FilePath()))
                {
                    _up.Path = WebRootPath+ Extensions.SDK.AboutFileLocation.FilePath();
                    _up.Delete();
                } 
                string folderPost = "/UploadFiles/About";
                string path = WebRootPath + folderPost;
                _up.Path = path;
                string[] body = ViewModel.Body.Split("__*TheEndFile*__");
                List<Extensions.ViewModels.LanguagesViewModel> languages = Extensions.SDK.Languages.List();
                for (int i = 0; i < body.Length; i++)
                {
                    _up.FileName = "About" + languages[i].fieldName;
                    _up.WriteToFileHTML(body[i]);
                }
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }

        }
        [HttpPost]
        [Route("Save")]
        public JsonResult Save([FromForm]Extensions.ViewModels.postViewModel ViewModel)
        {
            try
            {
                Models.Tables._Posts post = new Models.Tables._Posts
                {
                    Date = DateTime.Now,
                    Description = ViewModel.Description,
                    ID_Me = ViewModel.ID_Me,
                    Seen = 0,
                    Title = ViewModel.Title,
                };
                _UOW.posts.Add(post);
                _up = new Extensions.UploadFile.UploadFiles();

                string WebRootPath = _hostingEnvironment.WebRootPath;
                string folderPost = "/UploadFiles/Posts/Post" + post.ID_P;
                string path = WebRootPath + folderPost + "/TextEdit";

                #region ذخیره پست در فایل اپ تی ام ال

                _up.Path = path;

                string pathbody = "";
                string[] body = ViewModel.Body.Split("__*TheEndFile*__");
                List<Extensions.ViewModels.LanguagesViewModel> languages = Extensions.SDK.Languages.List();
                for (int i = 0; i < body.Length; i++)
                {
                    _up.FileName = languages[i].fieldName + post.ID_P;
                    _up.WriteToFileHTML(body[i]);
                    pathbody += folderPost + "/TextEdit/" + languages[i].fieldName + post.ID_P + ".html" + " End ";
                }
                #endregion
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
                            _UOW.Image.Add(new Models.Tables._Images
                            {
                                ID_P = post.ID_P,
                                Path_Img = folderPost + "/Images/" + item.FileName
                            });
                        }
                    }
                }
                #endregion
                if (ViewModel.pdfFile != null && ViewModel.pdfFile.Length > 0)
                {
                    var allowExtension = new[] { ".pdf", ".png", ".jpg", ".jpeg" };
                    var Extension = System.IO.Path.GetExtension(ViewModel.pdfFile.FileName);
                    if (allowExtension.Contains(Extension.ToLower()) && ViewModel.pdfFile != null)
                    {
                        _up.File = ViewModel.pdfFile;
                        _up.FileName = ViewModel.pdfFile.FileName;
                        _up.Path = WebRootPath + folderPost + "/OutherFile/";
                        _up.Upload();

                        post.FilePath = folderPost + "/OutherFile/" + ViewModel.pdfFile.FileName;
                    }
                }

                post.ContextFilePath = pathbody.Substring(0, pathbody.Length - 4);
                _UOW.posts.Update(post);
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = true });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }
        [HttpPost]
        [Route("Update")]
        public JsonResult Update([FromBody] Models.Tables._Posts viewmodel)
        {
            try
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.posts.Update(viewmodel) });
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
                string WebRootPath = _hostingEnvironment.WebRootPath;
                string path = WebRootPath + "/UploadFiles/Posts/Post" + id;
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.OK, message = _UOW.posts.Delet(id, path) });
            }
            catch (Exception ex)
            {
                return new JsonResult(new { status = (int)System.Net.HttpStatusCode.ExpectationFailed, message = ex.Message });
            }
        }

    }
}