using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Dtos.BaseDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Application.Services.Interfaces
{
    public interface IPostService
    {
        Task<IEnumerable<Post>> GetAllPostsAsync();
        Task<Post?> GetPostByIdAsync(Guid id);
        Task AddPostAsync(Post post);
        Task UpdatePostAsync(Post post);
        Task DeletePostAsync(Guid id);
        Task<List<Post>> GetLatestPosts(int count);
        Task<List<Post>> GetMostViewedPosts(int count);
        Task<IEnumerable<Post>> GetPostsByCategoryAndSortAsync(Guid? categoryId, string sortBy);
        Task<List<Post>> GetPostsByCategoryAsync(Guid categoryId);
        Task<List<Post>> GetPostsByStatusAsync(bool isPublished);
        public Task<bool> SoftDeletePostAsync(Guid postId);

        Task<PageResultDto<PostDto>> GetPostPageAsync(int page, int pageSize);

        Task<PageResultDto<PostDto>> GetPostsByCategoryPagedAsync(Guid categoryId, int page, int pageSize);


    }
}
