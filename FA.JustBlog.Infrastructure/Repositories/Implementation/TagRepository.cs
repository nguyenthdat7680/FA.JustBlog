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
    public class TagRepository : GenericRepository<Tag>, ITagRepository
    {
        public TagRepository(JustBlogDbContext context) : base(context)
        {
        }

        
        public async Task<List<Tag>> GetTop10TagsAsync()
        {
            return await _context.Tags
                .OrderByDescending(t => t.PostTags.Count)
                .Take(10)
                .ToListAsync();
        }

    }
}
