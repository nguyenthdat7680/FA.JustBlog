using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Dtos.ImageFileDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.UnitOfWork;
using Microsoft.AspNetCore.Http;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class ImageFileService : IImageFileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ImageFileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ImageFileDto> DownloadFileAsync(Guid id)
        {
            var image = await _unitOfWork.ImageFiles.GetByIdAsync(id);
            if(image == null)
            {
                return null;
            }
            return new ImageFileDto
            {
                FileName = image.FileName,
                FileData = image.FileData,
                ContentType = image.ContentType,
            };
        }

        public async Task<List<ImageFileDto>> GetAllFileAsync()
        {
            var files = await _unitOfWork.ImageFiles.GetAllImagesAsync();
            return files.Select(f => new ImageFileDto
            {
                Id = f.Id,
                FileName = f.FileName,
                FileData= f.FileData,
                ContentType = f.ContentType,

            }).ToList();
        }

        public async Task UploadFileAsync(IFormFile file)
        {
            using var menoryStream = new MemoryStream();
            await file.CopyToAsync(menoryStream);

            var image = new ImageFile
            {
                Id = Guid.NewGuid(),
                FileName = file.FileName,
                FileData = menoryStream.ToArray(),
                ContentType = file.ContentType
            };
            await _unitOfWork.ImageFiles.AddAsync(image);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
