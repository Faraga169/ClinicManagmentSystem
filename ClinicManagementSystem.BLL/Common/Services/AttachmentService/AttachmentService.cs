using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace ClinicManagementSystem.BLL.Common.Services.AttachmentService
{
    public class AttachmentService : IAttachmentService
    {
       private List<string> _Allowedextensions = new List<string>(){ ".png", ".jpg", ".jpeg", ".webp",".avif" };

        private const int _Allowmaxsize = 2_097_152;
        public string? Upload(IFormFile file, string foldername)
        {
            // Get Extension name
            var extension = Path.GetExtension(file.FileName);

            if (!_Allowedextensions.Contains(extension.ToLower()))
                return null;
            if (_Allowmaxsize < file.Length)
                return null;
            // Folder Path
            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\files", foldername);
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);
            // filename
            var filename = $"{Guid.NewGuid().ToString()}{extension}";

            var filepath= Path.Combine(folderPath, filename);

            // Streaming Data per Time
           using var filestream=new FileStream(filepath, FileMode.Create);
            file.CopyTo(filestream);

            return filename;

        }
        public bool Delete(string filepath)
        {
            if (File.Exists(filepath)){ 
            
                File.Delete(filepath);
                return true;
            }
            return false;
        }

        
    }
}
