using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet("top10")]
        public async Task<IActionResult> GetTop10Tags()
        {
            var tags = await _tagService.GetTop10TagsAsync();
            return Ok(tags);
        }
        // Lấy danh sách tất cả Tag
        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var tags = await _tagService.GetAllTagsAsync();
            return Ok(tags);
        }

        // Lấy Tag theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTagById(Guid id)
        {
            var tag = await _tagService.GetTagByIdAsync(id);
            if (tag == null)
            {
                return NotFound("Tag not found.");
            }
            return Ok(tag);
        }

        // Thêm Tag mới
        [HttpPost]
        public async Task<IActionResult> AddTag([FromBody] Tag tag)
        {
            if (tag == null)
            {
                return BadRequest("Invalid tag data.");
            }

            await _tagService.AddTagAsync(tag);
            return CreatedAtAction(nameof(GetTagById), new { id = tag.Id }, tag);
        }

        // Cập nhật Tag
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTag(Guid id, [FromBody] Tag tag)
        {
            if (tag == null || id != tag.Id)
            {
                return BadRequest("Invalid tag data.");
            }

            var existingTag = await _tagService.GetTagByIdAsync(id);
            if (existingTag == null)
            {
                return NotFound("Tag not found.");
            }

            await _tagService.UpdateTagAsync(tag);
            return NoContent();
        }

        // Xóa Tag
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(Guid id)
        {
            var tag = await _tagService.GetTagByIdAsync(id);
            if (tag == null)
            {
                return NotFound("Tag not found.");
            }

            await _tagService.DeleteTagAsync(id);
            return NoContent();
        }

    }
}
