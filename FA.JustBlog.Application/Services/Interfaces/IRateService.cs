using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Application.Services.Interfaces
{
    public interface IRateService
    {
        Task<IEnumerable<Rate>> GetAllRatesAsync();
        Task<Rate?> GetRateByUserAndPostAsync(Guid userId, Guid postId);
        Task<bool> AddOrUpdateRateAsync(Rate rate);
        Task<double> GetAverageScoreAsync(Guid postId);
    }
}
