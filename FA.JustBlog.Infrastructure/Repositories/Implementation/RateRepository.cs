using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;
using FA.JustBlog.Infrastructure.Context;
using FA.JustBlog.Infrastructure.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FA.JustBlog.Infrastructure.Repositories.Implementation
{
    public class RateRepository : GenericRepository<Rate>, IRateRepository
    {
        private readonly JustBlogDbContext _context;

        public RateRepository(JustBlogDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> AddOrUpdateRateAsync(Guid userId, Guid postId, int score)
        {
            var existingRate = await _context.Rates
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId);

            if (existingRate != null)
            {
                existingRate.Score = score;
                _context.Rates.Update(existingRate);
            }
            else
            {
                var newRate = new Rate
                {
                    UserId = userId,
                    PostId = postId,
                    Score = score,
                    CreatedDate = DateTime.UtcNow 
                };
                await _context.Rates.AddAsync(newRate);
            }

            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<double> GetAverageScoreAsync(Guid postId)
        {
            var averageScore = await _context.Rates
                .Where(r => r.PostId == postId)
                .Select(r => (double?)r.Score) 
                .AverageAsync();

            return averageScore ?? 0; 
        }
        public async Task<Rate?> GetByUserAndPostAsync(Guid userId, Guid postId)
        {
            return await _context.Rates
                .FirstOrDefaultAsync(r => r.UserId == userId && r.PostId == postId);
        }
    }
}
