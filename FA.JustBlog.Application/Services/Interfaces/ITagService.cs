using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Dtos.TagDto;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Application.Services.Interfaces
{
    public interface ITagService
    {
        Task<IEnumerable<Tag>> GetAllTagsAsync();
        Task<Tag?> GetTagByIdAsync(Guid id);
        Task AddTagAsync(Tag tag);
        Task UpdateTagAsync(Tag tag); 
        Task DeleteTagAsync(Guid id);
        Task<List<TagDto>> GetTop10TagsAsync();

    }
}
