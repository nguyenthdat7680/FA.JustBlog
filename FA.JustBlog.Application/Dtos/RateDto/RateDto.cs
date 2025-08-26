using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Application.Dtos.RateDto
{
    public class RateDto
    {
        public Guid UserId { get; set; }
        public Guid PostId { get; set; }
        public int Score { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
