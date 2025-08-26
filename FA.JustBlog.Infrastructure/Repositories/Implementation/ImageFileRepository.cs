using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.Context;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FA.JustBlog.Infrastructure.Repositories.Implementation
{
    public class ImageFileRepository : GenericRepository<ImageFile>, IImageFileRepository
    {
        public ImageFileRepository(JustBlogDbContext context) : base(context)
        {
        }

        public async Task<List<ImageFile>> GetAllImagesAsync()
        {
            return await _context.ImageFiles.ToListAsync();
        }

        //public async Task<ImageFile> GetImageFileById(Guid id)
        //{
        //    return await _context.ImageFiles.FindAsync(id);
        //}
    }
}
