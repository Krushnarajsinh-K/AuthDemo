using AuthDemo.Domain.Models;
using AuthDemo.ViewModels;
using AutoMapper;
using static AuthDemo.Domain.DTO;

namespace AuthDemo.Helpers.Mappers
{
    public static class AuthMappers 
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
            return mapper.Map<LoginDTO, LoginViewModel>(entity);
        }

        public static RegisterViewModel ToModel(this RegisterDTO entity)
        {
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<RegisterDTO, RegisterViewModel>()
                    .ForMember(dest => dest.Username, mo => mo.MapFrom(src => src.Username))
                    .ForMember(dest => dest.Email, mo => mo.MapFrom(src => src.Email))
                    .ForMember(dest => dest.Password, mo => mo.MapFrom(src => src.Password));
            });
            IMapper mapper = config.CreateMapper();
            return mapper.Map<RegisterDTO, RegisterViewModel>(entity);
        }
    }
}
