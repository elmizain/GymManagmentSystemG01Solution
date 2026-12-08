using GymManagmentSystemG01.Services.Interfaces;
using System.Net;
namespace GymManagmentSystemG01.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {

        private const long MaxFileSize = 5 * 1024 * 1024;
        private static readonly string[] AllowedExtentions = [".Jpg", ".Jpeg", ".png"];
        private readonly IWebHostEnvironment _evn;
        private readonly ILogger<AttachmentService> _logger;

        public AttachmentService(IWebHostEnvironment evn,ILogger<AttachmentService> logger)
        {
             _evn = evn;
             _logger = logger;
        }

        public async Task<String?> UploadAsync(Stream fileStream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (fileStream is null || !fileStream.CanRead) return null;

            if (fileStream.Length == 0) return null;

            if(fileStream.Length > MaxFileSize)
            {
                _logger.LogWarning("Rejected Upload file too large");
                return null;
            }

            var extention = Path.GetExtension(fileName).ToLowerInvariant();

            if (string.IsNullOrEmpty(extention) || !AllowedExtentions.Contains(extention))
            {
                _logger.LogWarning("Rejected Upload , Wrong file extention.");
                return null;
            }
            //////////////////////////////////////////////////////////////////////
            var UploadsFolder = GetFolderpath(folderName);
            Directory.CreateDirectory(UploadsFolder);
            /////////////////////////////////////////////////////////////

            var storedFileName = $"{Guid.NewGuid()}{extention}";
            var filepath = Path.Combine(UploadsFolder, storedFileName);
            ///////////////////////////////////////////////////////////////////////
            try
            {
                await using var fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.None);
                await fileStream.CopyToAsync(fs, ct);
                return storedFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to upload file.");
                return null;
            }
        }
        
        public bool Delete(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullpath = Path.Combine(GetFolderpath(folderName), Path.GetFileName(fileName));
                if (!File.Exists(fullpath)) return false;

                File.Delete(fullpath);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete attachment {file}.", fileName);
                return false;
            }
        }
        public (Stream Stream, string ContentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;
            
            var fullpath = Path.Combine(GetFolderpath(folderName), Path.GetFileName(fileName));

            if (!File.Exists(fullpath)) return null;

            var contentType = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream(fullpath, FileMode.Open, FileAccess.Read, FileShare.Read);

            return (stream, contentType);
        }

        private string GetFolderpath(string folderName) => Path.Combine(_evn.ContentRootPath, folderName);
    }
}
