using FA.JustBlog.Application.Dtos.BaseDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;

namespace FA.JustBlog.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        // Lấy tất cả bài viết
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetAllPosts()
        {
            var posts = await _postService.GetAllPostsAsync();
            return Ok(posts);
        }

        // Lấy bài viết theo ID
        [HttpGet("{id}")]
        public async Task<ActionResult<PostDto>> GetPostById(Guid id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound("Bài viết không tồn tại.");
            }
            return Ok(post);
        }

        // Thêm bài viết mới
        [HttpPost("them-moi")]
        public async Task<ActionResult> CreatePost([FromBody] PostDto postDto)
        {
            if (postDto == null)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var post = new Post
            {
                UserId = postDto.UserId,
                Title = postDto.Title,
                Content = postDto.Content,
                ViewCount = 0,
                IsDeleted = false,
                Published = false,
                CategoryId = postDto.CategoryId
            };

            await _postService.AddPostAsync(post);
            return CreatedAtAction(nameof(GetPostById), new { id = post.Id }, post);
        }

        // Cập nhật bài viết
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePost(Guid id, [FromBody] PostDto postDto)
        {
            if (postDto == null || id != postDto.Id)
            {
                return BadRequest("Dữ liệu không hợp lệ.");
            }

            var existingPost = await _postService.GetPostByIdAsync(id);
            if (existingPost == null)
            {
                return NotFound("Bài viết không tồn tại.");
            }

            existingPost.Title = postDto.Title;
            existingPost.Content = postDto.Content;
            existingPost.Published = postDto.Published;
            existingPost.ViewCount = postDto.ViewCount;

            await _postService.UpdatePostAsync(existingPost);
            return Ok(postDto);
        }

        // Xóa bài viết
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePost(Guid id)
        {
            var post = await _postService.GetPostByIdAsync(id);
            if (post == null)
            {
                return NotFound("Bài viết không tồn tại.");
            }

            await _postService.DeletePostAsync(id);
            return NoContent();
        }
        [HttpDelete("{id}/soft-delete")]
        public async Task<IActionResult> SoftDeletePost(Guid id)
        {
            var success = await _postService.SoftDeletePostAsync(id);
            if (!success) return NotFound(new { Message = "Post not found!" });

            return Ok(new { Message = "Post soft deleted successfully!" });
        }


        // Lấy bài viết mới nhất
        [HttpGet("latest/{count}")]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetLatestPosts(int count)
        {
            var posts = await _postService.GetLatestPosts(count);
            return Ok(posts);
        }

        // Lấy bài viết có lượt xem nhiều nhất
        [HttpGet("most-viewed/{count}")]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetMostViewedPosts(int count)
        {
            var posts = await _postService.GetMostViewedPosts(count);
            return Ok(posts);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetByCategoryAndSort([FromQuery] Guid? categoryId, [FromQuery] string? sortBy)
        {
            var posts = await _postService.GetPostsByCategoryAndSortAsync(categoryId, sortBy);
            return Ok(posts);
        }

        [HttpGet("byCategory/{categoryId}")]
        public async Task<ActionResult<List<PostDto>>> GetPostsByCategory(Guid categoryId)
        {
            var posts = await _postService.GetPostsByCategoryAsync(categoryId);

            return Ok(posts);
        }

        [HttpGet("by-category/{categoryId}")]
        public async Task<ActionResult<PageResultDto<PostDto>>> GetPostsByCategory(Guid categoryId,[FromQuery] int page = 1,[FromQuery] int pageSize = 10)
        {
            var posts = await _postService.GetPostsByCategoryPagedAsync(categoryId, page, pageSize);
            return Ok(posts);
        }

        [HttpGet("filter-status")]
        public async Task<ActionResult<IEnumerable<PostDto>>> GetPostsByStatus([FromQuery] bool isPublished)
        {
            var posts = await _postService.GetPostsByStatusAsync(isPublished);
            return Ok(posts);
        }

        [HttpGet("post_paged")]
        public async Task<IActionResult> GetPostPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var posts = await _postService.GetPostPageAsync(page, pageSize);
            return Ok(posts);
        }

    }
}
