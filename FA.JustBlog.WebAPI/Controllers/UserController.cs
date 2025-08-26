using AutoMapper;
using FA.JustBlog.Application.Dtos.UserDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FA.JustBlog.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UserController(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        // Lấy user theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserByIdAsync(Guid id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
                return NotFound(new { Message = "User not found" });

            var userDto = _mapper.Map<UserDto>(user);
            return Ok(userDto);
        }

        // Thêm mới user
        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserCreateDto userDto)
        {
            if (userDto == null)
                return BadRequest(new { Message = "Invalid user data!" });

            await _userService.AddUserAsync(userDto); 

            return Ok(new { Message = "User created successfully!" });
        }


        // Lấy danh sách user
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            var userDtos = _mapper.Map<IEnumerable<UserDto>>(users);
            return Ok(userDtos);
        }

        // Cập nhật user
        [HttpPut]
        public async Task<ActionResult> UpdateUser(Guid id, UserDto userDto)
        {
            if (id != userDto.Id)
            {
                return BadRequest();
            }
            var user = await _userService.GetUserByIdAsync(userDto.Id);
            if (user == null)
            {
                return BadRequest();
            }
            var userUpdate = _mapper.Map<User>(userDto);
            await _userService.UpdateUserAsync(userUpdate);
            return Ok();
        }

        // Xóa user
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            await _userService.DeleteUserAsync(id);
            return Ok(new { Message = "User deleted successfully!" });
        }

        // Cập nhật trạng thái user
        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateUserStatus(Guid id)
        {
            var success = await _userService.UpdateUserStatusAsync(id);
            if (!success)
                return NotFound(new { Message = "User not found!" });

            return Ok(new { Message = "User status updated successfully!" });
        }


    }
}
