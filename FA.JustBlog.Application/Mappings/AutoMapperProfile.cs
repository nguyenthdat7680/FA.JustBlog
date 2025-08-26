using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using FA.JustBlog.Application.Dtos.CommentDto;
using FA.JustBlog.Application.Dtos.ImageFileDto;
using FA.JustBlog.Application.Dtos.PostDto;
using FA.JustBlog.Application.Dtos.RateDto;
using FA.JustBlog.Application.Dtos.TagDto;
using FA.JustBlog.Application.Dtos.UserDto;
using FA.JustBlog.Domain.Entity;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace FA.JustBlog.Application.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            // Mapping for User
            CreateMap<User, UserDto>()
                .ForMember(ud => ud.RoleName, u => u.MapFrom(r => r.RoleId != null ? r.Role.Name : "No Role"));


            CreateMap<UserCreateDto, User>().ReverseMap();

            CreateMap<Post, PostDto>()
                .ForMember(pd => pd.AuthorName, p => p.MapFrom(u => u.User.DisplayName));

            CreateMap<PostCreateDto, Post>().ReverseMap();

            CreateMap<Rate, RateDto>().ReverseMap();

            CreateMap<RateCreateDto, Rate>().ReverseMap();

            CreateMap<Tag, TagDto>().ReverseMap();

            CreateMap<Comment, CommentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.DisplayName : "Unknown"));
            CreateMap<CommentCreateDto, Comment>();

            CreateMap<ImageFile, ImageFileDto>().ReverseMap();
        }
    }
}
