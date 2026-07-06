using Microsoft.AspNetCore.Hosting;

namespace GymManagement.BLL.Services.Attachment
{
    public class AttachmentService : IAttachmentService
    {
        private readonly long maxFileSize = 5 * 1024 * 1024; // 5 MB
        private readonly string[] allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
        private readonly IWebHostEnvironment _env;
        public AttachmentService(IWebHostEnvironment env)
        {
            this._env = env;
        }

        public bool DeleteFile(string folderPath, string fileName)
        {
            try
            {
                var filePath = Path.Combine(_env.ContentRootPath, folderPath, fileName);
                if (File.Exists(filePath)) return false;

                File.Delete(filePath);
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }

        public (Stream stream, string contentType)? GetFile(string folderName, string fileName)
        {
            if (string.IsNullOrWhiteSpace(folderName) || string.IsNullOrWhiteSpace(fileName)) return null;

            var filePath=Path.Combine(_env.ContentRootPath,folderName, fileName);
            if (!File.Exists(filePath)) return null;

            var stream=new FileStream(filePath,FileMode.Open,FileAccess.Read);
            var extention=Path.GetExtension(filePath).ToLower();
            var contentType = extention switch
            {
                ".png"=>"image/png",
                "jpg" or "jpeg" =>"image/jpeg",
                _=>"application/octet-stream"
            };

            return (stream, contentType);
        }

        public async Task<string> UploadFileAsync(Stream fileStream, string folderPath, string fileName, CancellationToken ct = default)
        {

            if (fileStream == null || !fileStream.CanRead) return null;
            if (fileStream.Length == 0) return null;
            if (fileStream.Length > maxFileSize) return null; // 5 MB limit

            string fileExtension = Path.GetExtension(fileName);
            if (string.IsNullOrWhiteSpace(fileExtension) || !allowedExtensions.Contains(fileExtension.ToLower())) return null;

            var uploadFolder = Path.Combine(_env.ContentRootPath, folderPath);
            if (!Directory.Exists(uploadFolder))
            {
                Directory.CreateDirectory(uploadFolder);
            }

            var storedFileName = $"{Guid.NewGuid()}{fileName}";

            string filePath = Path.Combine(uploadFolder, storedFileName);

            try
            {
                using (var file = new FileStream(filePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(file);
                }

            }
            catch (Exception)
            {

                throw;
            }


            return storedFileName;
        }
    }
}
