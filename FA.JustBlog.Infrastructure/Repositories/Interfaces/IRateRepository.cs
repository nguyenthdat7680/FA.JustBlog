using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FA.JustBlog.Domain.Entity;

namespace FA.JustBlog.Infrastructure.Repositories.Interfaces
{
    public interface IRateRepository : IGenericRepository<Rate>
    {
        Task<bool> AddOrUpdateRateAsync(Guid userId, Guid postId, int score);
        Task<double> GetAverageScoreAsync(Guid postId);
        Task<Rate?> GetByUserAndPostAsync(Guid userId, Guid postId);
    }
}
