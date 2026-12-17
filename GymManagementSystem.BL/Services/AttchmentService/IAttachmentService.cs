using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagementSystem.BLL.Services.AttchmentService
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream filestreem, string folderName, string fileName, CancellationToken ct = default);
        bool Delete(string foldername, string fileName);
        (Stream filestreem,string ContentType)?GetFile(string foldername, string fileName);
    }
}
