using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Dtos.ImageFileDto;
using Microsoft.AspNetCore.Http;

namespace FA.JustBlog.Application.Services.Interfaces
{
    public interface IImageFileService
    {
        Task UploadFileAsync(IFormFile file);
        Task<ImageFileDto> DownloadFileAsync(Guid id);
        Task<List<ImageFileDto>> GetAllFileAsync();
    }
}
