using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductIntroduction.Extensions.SDK
{
    public static class ReadTextFile
    {

        public static string Read(string ContextFilePath, Microsoft.AspNetCore.Hosting.IHostingEnvironment hostingEnvironment)
        {
            string WebRootPath = hostingEnvironment.WebRootPath;
            string fileLocation = WebRootPath + ContextFilePath.Split("End")[CurrentSetLanguage.Lan].Trim();
            var fileStream = new System.IO.FileStream(fileLocation, FileMode.Open, FileAccess.Read);
            using (var streamReader = new StreamReader(fileStream, Encoding.UTF8))
            {
                return streamReader.ReadToEnd();
            }
        }

    }
}
