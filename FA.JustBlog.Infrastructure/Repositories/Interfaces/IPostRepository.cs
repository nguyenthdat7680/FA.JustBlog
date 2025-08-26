using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Infrastructure.Repositories.Interfaces
{
    public interface IPostRepository : IGenericRepository<Post>
    {
        Task<List<Post>> GetLatestPosts(int count);
        Task<List<Post>> GetMostViewedPosts(int count);
        Task<List<Post>> GetPostsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Post>> GetPostsByCategoryAndSortAsync(Guid? categoryId, string sortBy);
        Task<List<Post>> GetPostsByStatusAsync(bool isPublished);
        public Task<bool> SoftDeletePostAsync(Guid postId);

        IQueryable<Post> GetAllForPaging();

    }
}
