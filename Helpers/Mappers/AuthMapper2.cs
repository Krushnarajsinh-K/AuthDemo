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

        public static PermissionViewModel ToModel(this PermissionDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<PermissionDTO, PermissionViewModel>()
                    .ForMember(dest => dest.PermissionId, mo => mo.MapFrom(src => src.PermissionId))
                    .ForMember(dest => dest.PermissionName, mo => mo.MapFrom(src => src.PermissionName));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<PermissionDTO, PermissionViewModel>(entity);
        }

        public static RolePermissionViewModel ToModel(this RolePermissionDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RolePermissionDTO, RolePermissionViewModel>()
                    .ForMember(dest => dest.PermissionId, mo => mo.MapFrom(src => src.PermissionId))
                    .ForMember(dest => dest.RoleId, mo => mo.MapFrom(src => src.RoleId));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<RolePermissionDTO, RolePermissionViewModel>(entity);
        }

        public static RoleWithPermissionsViewModel ToModel(this RoleWithPermissionsDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RoleWithPermissionsDTO, RoleWithPermissionsViewModel>()
                    .ForMember(dest => dest.RoleName, mo => mo.MapFrom(src => src.RoleName))
                    .ForMember(dest => dest.RoleId, mo => mo.MapFrom(src => src.RoleId))
                    .ForMember(dest => dest.SelectedPermissionIds, mo => mo.Ignore())
                    .ForMember(dest => dest.Permissions, mo => mo.MapFrom(src => src.Permissions));
            });

            IMapper mapper = config.CreateMapper();
            return mapper.Map<RoleWithPermissionsDTO, RoleWithPermissionsViewModel>(entity);    
        }
    }
}
