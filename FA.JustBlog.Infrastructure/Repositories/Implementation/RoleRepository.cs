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
    public class RoleRepository : GenericRepository<Role>, IRoleRepository
    {
        public RoleRepository(JustBlogDbContext context) : base(context)
        {
        }
    }
}
