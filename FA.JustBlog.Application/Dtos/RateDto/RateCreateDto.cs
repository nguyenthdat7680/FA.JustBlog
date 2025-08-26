using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Application.Dtos.RateDto
{
    public class RateCreateDto
    {
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        public int Score { get; set; }
    }
}
