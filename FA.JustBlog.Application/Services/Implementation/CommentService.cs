using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Application.Services.Interfaces;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.UnitOfWork;

namespace FA.JustBlog.Application.Services.Implementation
{
    public class CommentService : ICommentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public CommentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Comment>> GetAllCommentsAsync()
        {
            return await _unitOfWork.Comments.GetAllAsync();
        }

        public async Task<Comment?> GetCommentByIdAsync(Guid id)
        {
            return await _unitOfWork.Comments.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Comment>> GetCommentsByPostIdAsync(Guid postId)
        {
            return await _unitOfWork.Comments.GetCommentsByPostIdAsync(postId);
        }

        public async Task AddCommentAsync(Comment comment)
        {
            comment.Id = Guid.NewGuid();
            comment.CommentTime = DateTime.UtcNow;
            await _unitOfWork.Comments.AddAsync(comment);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdateCommentAsync(Comment comment)
        {
            var existingComment = await _unitOfWork.Comments.GetByIdAsync(comment.Id);
            if (existingComment != null)
            {
                existingComment.Content = comment.Content;
                existingComment.UpdateBy = comment.UpdateBy;
                existingComment.UpdateDate = DateTime.UtcNow;
                await _unitOfWork.Comments.UpdateAsync(existingComment);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task DeleteCommentAsync(Guid id)
        {
            var comment = await _unitOfWork.Comments.GetByIdAsync(id);
            if (comment != null)
            {
                await _unitOfWork.Comments.SoftDeleteAsync(comment); 
                await _unitOfWork.SaveChangesAsync();
            }
        }
    }
}
