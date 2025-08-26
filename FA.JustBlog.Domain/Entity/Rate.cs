using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Domain.Entity
{
    public class Rate
    {
        public Guid UserId { get; set; }  
        public Guid PostId { get; set; }  
        public int Score { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation Properties
        public User User { get; set; }
        public Post Post { get; set; }
    }
}
