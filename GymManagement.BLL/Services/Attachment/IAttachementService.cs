using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagement.BLL.Services.Attachment
{
    public interface IAttachmentService
    {
        Task<string> UploadFileAsync(Stream fileStream, string folderPath,string fileName, CancellationToken ct=default);
        bool DeleteFile(string folderPath, string fileName);
        (Stream stream,string contentType)? GetFile(string folderPath, string fileName);
    }
}
