using AuthDemo.Domain.Models;
using AuthDemo.ViewModels;
using AutoMapper;
using static AuthDemo.Domain.DTO;

namespace AuthDemo.Helpers.Mappers
{
    public static class AuthMapper2
    {
        public static LoginViewModel ToModel(this LoginDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<LoginDTO, LoginViewModel>()
                    .ForMember(dest => dest.Email, mo => mo.MapFrom(src => src.Email))
                    .ForMember(dest => dest.Password, mo => mo.MapFrom(src => src.Password));
            });
            IMapper mapper = config.CreateMapper();
            return mapper.Map<LoginDTO,LoginViewModel>(entity);
        }

        public static UserViewModel ToModel(this UserDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<UserDTO, UserViewModel>()
                    .ForMember(dest => dest.UserId, mo => mo.MapFrom(src => src.UserId))
                    .ForMember(dest => dest.UserName, mo => mo.MapFrom(src => src.Username));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<UserDTO, UserViewModel>(entity);
        }

        public static RoleViewModel ToModel(this RoleDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RoleDTO, RoleViewModel>()
                    .ForMember(dest => dest.RoleId, mo => mo.MapFrom(src => src.RoleId))
                    .ForMember(dest => dest.RoleName, mo => mo.MapFrom(src => src.RoleName));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<RoleDTO, RoleViewModel>(entity);
        }

        public static UserRoleViewModel ToModel(this UserWithRolesDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<UserWithRolesDTO, UserRoleViewModel>()
                    .ForMember(dest => dest.Username, mo => mo.MapFrom(src => src.Username))
                    .ForMember(dest => dest.RoleName, mo => mo.MapFrom(src => string.Join(", ", src.Roles)));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<UserWithRolesDTO, UserRoleViewModel>(entity);
        }

        public static AssignRoleViewModel ToModel(this AssignRolesDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<AssignRolesDTO, AssignRoleViewModel>()
                    .ForMember(dest => dest.UserId, mo => mo.MapFrom(src => src.UserId))
                    .ForMember(dest => dest.RoleId, mo => mo.MapFrom(src => src.RoleId));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<AssignRolesDTO, AssignRoleViewModel>(entity);
        }
    }
}
