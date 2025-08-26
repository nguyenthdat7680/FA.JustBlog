using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;

namespace FA.JustBlog.Infrastructure.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IRoleRepository Roles { get; }
        IPostRepository Posts { get; }
        ICategoryRepository Categories { get; }
        ICommentRepository Comments { get; }
        ITagRepository Tags { get; }
        IImageFileRepository ImageFiles { get; }
        IRateRepository Rates { get; }
        Task<int> SaveChangesAsync();
    }
}
