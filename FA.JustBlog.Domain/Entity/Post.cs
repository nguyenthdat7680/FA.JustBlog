using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure;

namespace FA.JustBlog.Domain.Entity
{
    public class Post : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PostedOn { get; set; }
        public Guid AuthorId { get; set; }
        public int ViewCount { get; set; }
        public bool Published { get; set; }
        public bool IsDeleted { get; set; }

        public Guid CategoryId { get; set; }
        public Category? Category { get; set; }

        public Guid UserId { get; set; }
        public User? User { get; set; }

        public ICollection<PostTag> PostTags { get; set; } = new List<PostTag>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<Rate> Rates { get; set; }
    }
}
