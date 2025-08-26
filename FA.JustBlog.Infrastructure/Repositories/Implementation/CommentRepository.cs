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
    public class CommentRepository : GenericRepository<Comment>, ICommentRepository
    {
        public CommentRepository(JustBlogDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(Guid postId)
        {
            return await _context.Comments
                .Where(c => c.PostId == postId && !c.IsDeleted)
                .Include(c => c.User)  
                .ToListAsync();
        }
        public async Task SoftDeleteAsync(Comment comment)
        {
            comment.IsDeleted = true;
            _context.Comments.Update(comment);
            await _context.SaveChangesAsync();
        }
    }
}
