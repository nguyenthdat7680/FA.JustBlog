using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }
        

        
    }
}
