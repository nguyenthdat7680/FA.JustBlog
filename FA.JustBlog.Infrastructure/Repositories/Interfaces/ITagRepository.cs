using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Infrastructure.Repositories.Interfaces
{
    public interface ITagRepository : IGenericRepository<Tag>
    {
        public Task<List<Tag>> GetTop10TagsAsync();
    }
}
