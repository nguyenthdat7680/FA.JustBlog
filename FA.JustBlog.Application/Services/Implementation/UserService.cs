using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FA.JustBlog.Application.Dtos.UserDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.Context;
using FA.JustBlog.Infrastructure.UnitOfWork;
using Microsoft.EntityFrameworkCore;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> GetAllUsersAsync()
        {
            var users = await _unitOfWork.Users.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }

        public async Task<UserDto?> GetUserByIdAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            return user == null ? null : _mapper.Map<UserDto>(user);
        }

        
        public async Task AddUserAsync(UserCreateDto userDto)
        {
            var user = _mapper.Map<User>(userDto); 
            user.Id = Guid.NewGuid();
            await _unitOfWork.Users.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateUserAsync(User user)
        {
            await _unitOfWork.Users.UpdateAsync(user);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(Guid id)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id);
            if (user != null)
            {
                _unitOfWork.Users.Delete(user);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<bool> UpdateUserStatusAsync(Guid userId)
        {
            return await _unitOfWork.Users.UpdateUserStatusAsync(userId);
        }


    }
}
