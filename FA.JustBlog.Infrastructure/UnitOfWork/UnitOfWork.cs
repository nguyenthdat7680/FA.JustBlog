using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Infrastructure.Context;
using FA.JustBlog.Infrastructure.Repositories.Implementation;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;

namespace FA.JustBlog.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly JustBlogDbContext _context;

        public UnitOfWork(JustBlogDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Roles = new RoleRepository(_context);
            Posts = new PostRepository(_context);
            Categories = new CategoryRepository(_context);
            Comments = new CommentRepository(_context);
            ImageFiles = new ImageFileRepository(_context);
            Tags = new TagRepository(_context);
            Rates = new RateRepository(_context);
        }

        public IUserRepository Users { get; }
        public IRoleRepository Roles { get; }
        public IPostRepository Posts { get; }
        public ICategoryRepository Categories { get; }
        public ICommentRepository Comments { get; }
        public IImageFileRepository ImageFiles { get; }
        public ITagRepository Tags { get; }
        public IRateRepository Rates { get; }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
