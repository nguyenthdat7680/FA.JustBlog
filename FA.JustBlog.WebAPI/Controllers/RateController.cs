using FA.JustBlog.Application.Dtos.RateDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;

    namespace FA.JustBlog.WebAPI.Controllers
    {
        [Route("api/[controller]")]
        [ApiController]
        public class RateController : ControllerBase
        {
            private readonly IRateService _rateService;

            public RateController(IRateService rateService)
            {
                _rateService = rateService;
            }

        [HttpPost]
        public async Task<IActionResult> RatePost([FromBody] RateDto rateDto)
        {
            if (rateDto == null || rateDto.Score < 1 || rateDto.Score > 5)
            {
                return BadRequest("Điểm đánh giá phải từ 1 đến 5.");
            }

            var rate = new Rate
            {
                UserId = rateDto.UserId,
                PostId = rateDto.PostId,
                Score = rateDto.Score,
                CreatedDate = DateTime.UtcNow
            };

            var success = await _rateService.AddOrUpdateRateAsync(rate);
            return success ? Ok("Đánh giá đã được lưu.") : StatusCode(500, "Không thể lưu đánh giá.");
        }


        [HttpGet("average/{postId}")]
            public async Task<IActionResult> GetAverageScore(Guid postId)
            {
                var averageScore = await _rateService.GetAverageScoreAsync(postId);
                return Ok(averageScore);
            }

            [HttpGet("{userId}/{postId}")]
            public async Task<IActionResult> GetUserRate(Guid userId, Guid postId)
            {
                var rate = await _rateService.GetRateByUserAndPostAsync(userId, postId);
                return rate != null ? Ok(rate) : NotFound("Người dùng chưa đánh giá bài viết này.");
            }
        }
    }
