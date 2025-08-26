using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Infrastructure.Repositories.Interfaces
{
    public interface IImageFileRepository : IGenericRepository<ImageFile>
    {
        //Task<int> AddFileAsync(ImageFile file);
        //Task<ImageFile> GetImageFileById(Guid id);
        Task<List<ImageFile>> GetAllImagesAsync();
    }
}
