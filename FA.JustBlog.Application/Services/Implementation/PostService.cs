using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FA.JustBlog.Application.Dtos;
using FA.JustBlog.Application.Dtos.BaseDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.Application.Dtos.UserDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class PostService : IPostService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public PostService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<Post>> GetAllPostsAsync()
        {
            return await _unitOfWork.Posts.GetAllAsync();
        }

        public async Task<Post?> GetPostByIdAsync(Guid id)
        {
            return await _unitOfWork.Posts.GetByIdAsync(id);
        }

        public async Task AddPostAsync(Post post)
        {
            post.Id = Guid.NewGuid();
            post.PostedOn = DateTime.UtcNow;
            await _unitOfWork.Posts.AddAsync(post);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdatePostAsync(Post post)
        {
            await _unitOfWork.Posts.UpdateAsync(post);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeletePostAsync(Guid id)
        {
            var post = await _unitOfWork.Posts.GetByIdAsync(id);
            if (post != null)
            {
                _unitOfWork.Posts.Delete(post);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<List<Post>> GetLatestPosts(int count)
        {
            return await _unitOfWork.Posts.GetLatestPosts(count);
        }

        public async Task<List<Post>> GetMostViewedPosts(int count)
        {
            return await _unitOfWork.Posts.GetMostViewedPosts(count);
        }

        public async Task<IEnumerable<Post>> GetPostsByCategoryAndSortAsync(Guid? categoryId, string sortBy)
        {
            return await _unitOfWork.Posts.GetPostsByCategoryAndSortAsync(categoryId, sortBy);
        }
        public async Task<List<Post>> GetPostsByCategoryAsync(Guid categoryId)
        {
            return await _unitOfWork.Posts.GetPostsByCategoryAsync(categoryId);
        }

        public async Task<List<Post>> GetPostsByStatusAsync(bool isPublished)
        {
            return await _unitOfWork.Posts.GetPostsByStatusAsync(isPublished);
        }

        public async Task<bool> SoftDeletePostAsync(Guid postId)
        {
            return await _unitOfWork.Posts.SoftDeletePostAsync(postId);
        }

        public async Task<PageResultDto<PostDto>> GetPostPageAsync(int page, int pageSize)
        {
            var query = _unitOfWork.Posts.GetAllForPaging()
                .Include(p => p.User) 
                .Include(p => p.Category) 
                .AsQueryable(); 

            var totalItems = await query.CountAsync();

            var posts = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync(); 

            return new PageResultDto<PostDto>
            {
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems,
                Items = _mapper.Map<List<PostDto>>(posts) 
            };
        }

        public async Task<PageResultDto<PostDto>> GetPostsByCategoryPagedAsync(Guid categoryId, int page, int pageSize)
        {
            var query = _unitOfWork.Posts.GetAllForPaging()
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p => p.CreateDate); // Sắp xếp bài viết mới nhất

            int totalItems = await query.CountAsync(); // Đếm tổng số bài viết trong category

            var posts = await query.Skip((page - 1) * pageSize)
                                   .Take(pageSize)
                                   .ToListAsync(); // Lấy dữ liệu theo trang

            return new PageResultDto<PostDto>
            {
                Items = _mapper.Map<List<PostDto>>(posts),
                Page = page,
                PageSize = pageSize,
                TotalItems = totalItems
            };
        }



    }
}
