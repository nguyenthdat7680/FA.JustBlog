using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FA.JustBlog.Application.Dtos.TagDto;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.UnitOfWork;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class TagService : ITagService   
    {
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public TagService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task AddTagAsync(Tag tag)
        {
            await _unitOfWork.Tags.AddAsync(tag);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteTagAsync(Guid id)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(id);
            if (tag != null)
            {
                await _unitOfWork.Tags.Delete(tag);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Tag>> GetAllTagsAsync()
        {
            return await _unitOfWork.Tags.GetAllAsync();
        }

        public async Task<Tag?> GetTagByIdAsync(Guid id)
        {
            return await _unitOfWork.Tags.GetByIdAsync(id);
        }

        public async Task UpdateTagAsync(Tag tag)
        {
            var existingTag = await _unitOfWork.Tags.GetByIdAsync(tag.Id);
            if (existingTag != null)
            {
                existingTag.Name = tag.Name;
                existingTag.Description = tag.Description;

                await _unitOfWork.Tags.UpdateAsync(existingTag);
                await _unitOfWork.SaveChangesAsync();
            }
        }


        public async Task<List<TagDto>> GetTop10TagsAsync()
        {
            var tags = await _unitOfWork.Tags.GetTop10TagsAsync();
            return _mapper.Map<List<TagDto>>(tags);
        }

       
    }
}
