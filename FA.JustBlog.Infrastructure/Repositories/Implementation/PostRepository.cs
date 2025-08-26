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
    public class PostRepository : GenericRepository<Post>, IPostRepository
    {
        public PostRepository(JustBlogDbContext context) : base(context)
        {
        }

        public async Task<List<Post>> GetLatestPosts(int count)
        {
            return await _context.Posts
                .OrderByDescending(p => p.PostedOn)
                .Take(count)
                .ToListAsync();
        }

        public async Task<List<Post>> GetMostViewedPosts(int count)
        {
            return await _context.Posts
                .OrderByDescending(p => p.ViewCount)
                .Take(count)
                .ToListAsync();
        }

        public async Task<IEnumerable<Post>> GetPostsByCategoryAndSortAsync(Guid? categoryId, string sortBy)
        {
            var query = _context.Posts.AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            query = sortBy.ToLower() == "desc"
                ? query.OrderByDescending(p => p.PostedOn)
                : query.OrderBy(p => p.PostedOn);

            return await query.ToListAsync();
        }
        public async Task<List<Post>> GetPostsByCategoryAsync(Guid categoryId)
        {
            return await _context.Posts
                .Where(p => p.CategoryId == categoryId)
                .ToListAsync();
        }

        public async Task<List<Post>> GetPostsByStatusAsync(bool isPublished)
        {
            return await _context.Posts
                .Where(p => p.Published == isPublished)
                .ToListAsync();
        }
        public async Task<bool> SoftDeletePostAsync(Guid postId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return false;

            post.IsDeleted = true;
            _context.Posts.Update(post);
            await _context.SaveChangesAsync();
            return true;
        }
        public IQueryable<Post> GetAllForPaging()
        {
            return _context.Posts; 
        }

    }
}
