using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Http;

namespace ClinicManagementSystem.BLL.Common.Services.AttachmentService
{
    public interface IAttachmentService
    {
        public string? Upload(IFormFile file, string foldername);

        public bool Delete(string filepath);

    }
}
