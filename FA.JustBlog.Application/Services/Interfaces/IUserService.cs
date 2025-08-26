using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Dtos.UserDto;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Application.Services.Interfaces
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
        Task<UserDto?> GetUserByIdAsync(Guid id);
        Task AddUserAsync(UserCreateDto userDto);
        Task UpdateUserAsync(User user);
        Task DeleteUserAsync(Guid id);
        public Task<bool> UpdateUserStatusAsync(Guid userId);
    }
}
