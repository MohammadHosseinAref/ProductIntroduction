using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace ProductIntroduction.Extensions.UploadFile
{
    public class UploadFiles
    {
        private string _Path = string.Empty;
        private string _FileName = string.Empty;
        private string _FileType = string.Empty;
        private IFormFile _File = null;
        public string Path
        {
            get { return this._Path; }
            set { this._Path = value; }
        }
        public string FileName
        {
            get { return this._FileName; }
            set { this._FileName = value; }
        }
        public string FileType
        {
            get { return this._FileType; }
            set { this._FileType = value; }
        }
        public IFormFile File
        {
            get { return this._File; }
            set { this._File = value; }
        }

        public bool WriteToFileHTML(string Text)
        {
            try
            {

                //Check Whether directory exist or not if not then create it
                if (!Directory.Exists(_Path))
                {
                    Directory.CreateDirectory(_Path);
                }

                string FilePath = _Path + "\\" + _FileName + ".html";
                //Check Whether file exist or not if not then create it new else append on same file
                if (!System.IO.File.Exists(FilePath))
                {
                    System.IO.File.WriteAllText(FilePath, Text);
                }
                else
                {
                    Text = $"{Environment.NewLine}{Text}";
                    System.IO.File.AppendAllText(FilePath, Text);
                }
                return true;
            }
            catch (Exception)
            {

                throw;
            }

        }

        public bool Upload()
        {
            try
            {
                if (_File.Length > 0)
                {
                    if (!Directory.Exists(_Path))
                    {
                        Directory.CreateDirectory(_Path);
                    }
                    string file = string.Format("{0}{1}", _Path, _FileName);
                    _File.CopyTo(new FileStream(file, FileMode.Create));
                    return true;
                }
                else
                    return false;

            }
            catch
            {
                throw;
            }
        }
        public bool Delete()
        {
            try
            {
                if (Directory.Exists(_Path))
                {
                    Directory.Delete(_Path, true);
                    return true;
                }
                return false;
            }
            catch
            {
                throw;
            }
        }
    }
}
