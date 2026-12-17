using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.AttchmentService
{
    internal class AttachmentService : IAttachmentService
    {
        private readonly IWebHostEnvironment _env;
        private readonly long filemax_size = 5 * 1024 * 1024;
        private readonly string[] extention = { ".jpg", ".png", ".jpeg" };

        public ILogger<AttachmentService> _logger { get; }

        public AttachmentService(ILogger<AttachmentService> logger,IWebHostEnvironment env)
        {
            _logger = logger;
            _env = env;
        }


        public async Task<string?> UploadAsync(Stream filestreem, string folderName, string fileName, CancellationToken ct = default)
        {
            if (filestreem == null || !filestreem.CanRead)
                return null;
            if (string.IsNullOrEmpty(folderName) || string.IsNullOrEmpty(fileName))
                return null;
            if (filestreem.Length > filemax_size)
                return null;
            var ext= Path.GetExtension(fileName);
            if (!extention.Contains(ext)) {
                _logger.LogWarning($"Extention is not Allowed {fileName}");
                return null;
            }
            string storedfilename = $"{Guid.NewGuid}{ext}";
            string folderpath = Path.Combine(_env.ContentRootPath, folderName);
            Directory.CreateDirectory(folderpath);
            var filepath= Path.Combine(folderpath, storedfilename);
            try {
                await using var fs = new FileStream(filepath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await filestreem.CopyToAsync(fs, ct);
            }
            catch (Exception e){
                _logger.LogError(e, $"Failed to Upload File {fileName}");
                return null;
            }

            return filepath;
            
        }

        public bool Delete(string foldername, string fileName)
        {
            if (string.IsNullOrEmpty(foldername) || string.IsNullOrEmpty(fileName))
                return false;
            var ext = Path.GetExtension(fileName);
            if (!extention.Contains(ext))
            {
                _logger.LogWarning($"Extention is not Allowed {fileName}");
                return false;
            }
            var filepath = Path.Combine(_env.ContentRootPath, foldername, fileName);
            if (!File.Exists(filepath))
                return false;
            File.Delete(filepath);
            return true;
            

        }

        public (Stream filestreem, string ContentType)? GetFile(string foldername, string fileName)
        {
            if (string.IsNullOrEmpty(foldername) || string.IsNullOrEmpty(fileName))
                return (null, null);
            var ext = Path.GetExtension(fileName);
            if (!extention.Contains(ext))
            {
                _logger.LogWarning($"Extention is not Allowed {fileName}");
                return (null, null);
            }
            var filepath = Path.Combine(_env.ContentRootPath, foldername, fileName);
            if (!File.Exists(filepath))
                return (null, null);
            var streem = File.OpenRead(filepath);
            var content = Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/cotet-streem"

            };
            return (streem, content);
        }
    }
}
