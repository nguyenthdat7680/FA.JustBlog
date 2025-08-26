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
    public class RateService : IRateService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RateService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<Rate>> GetAllRatesAsync()
        {
            return await _unitOfWork.Rates.GetAllAsync();
        }

        public async Task<Rate?> GetRateByUserAndPostAsync(Guid userId, Guid postId)
        {
            return await _unitOfWork.Rates.GetByUserAndPostAsync(userId, postId);
        }

        public async Task<bool> AddOrUpdateRateAsync(Rate rate)
        {
            if (rate.Score < 1 || rate.Score > 5)
                return false;

            var existingRate = await _unitOfWork.Rates.GetByUserAndPostAsync(rate.UserId, rate.PostId);

            if (existingRate != null)
            {
                existingRate.Score = rate.Score;
                existingRate.CreatedDate = DateTime.UtcNow;
                await _unitOfWork.Rates.UpdateAsync(existingRate);
            }
            else
            {
                rate.CreatedDate = DateTime.UtcNow;
                await _unitOfWork.Rates.AddAsync(rate);
            }

            return await _unitOfWork.SaveChangesAsync() > 0;
        }


        public async Task<double> GetAverageScoreAsync(Guid postId)
        {
            return await _unitOfWork.Rates.GetAverageScoreAsync(postId);
        }
    }
}
