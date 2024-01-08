using AutoMapper;
using EmployeeManagement.Database.Models;

namespace EmployeeManagement.DTOs.Employee.MappingProfile
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<CreateEmployeeDto, Employee>()
                .ForMember(dest => dest.Image, opt => opt.Ignore());

            CreateMap<UpdateEmployeeDto, Employee>()
                .ForMember(dest => dest.Image, opt => opt.Ignore());

            CreateMap<Employee, EmployeeResponseDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src =>
                    src.Image != null ? $"/uploads/images/Staff/{src.Image}" : null));
        }
    }
}
