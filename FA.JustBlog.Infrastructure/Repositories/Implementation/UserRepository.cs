using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.Context;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;

namespace FA.JustBlog.Infrastructure.Repositories.Implementation
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(JustBlogDbContext context) : base(context)
        {

        }
        public async Task<bool> UpdateUserStatusAsync(Guid id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false; 
            }          
            user.Status = !user.Status;
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
