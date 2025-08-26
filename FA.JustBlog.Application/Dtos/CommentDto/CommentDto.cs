using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FA.JustBlog.Application.Dtos.CommentDto
{
    public class CommentDto
    {
        public Guid Id { get; set; }
        public string Content { get; set; }
        public string AuthorName { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserName { get; set; }
    }
}
