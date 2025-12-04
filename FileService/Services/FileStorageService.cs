using FileService.Models;

namespace FileService.Services
{
    public class FileStorageService
    {
        private readonly string _uploadPath;

        public FileStorageService(IWebHostEnvironment env)
        {
            _uploadPath = Path.Combine(env.ContentRootPath, "uploads");
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        public async Task<DocumentMetadata> SaveAsync(IFormFile file)
        {
            var filePath = Path.Combine(_uploadPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await file.CopyToAsync(stream);

            return new DocumentMetadata
            {
                FileName = file.FileName,
                FileSize = file.Length,
                ContentType = file.ContentType
            };
        }
    }
}
