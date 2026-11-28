using AutoMapper;
using PrimTakip.Application.DTOs.Employees;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Application.Mappings;

public sealed class EmployeeMappingProfile : Profile
{
    public EmployeeMappingProfile()
    {
        CreateMap<Employee, EmployeeDto>();
    }
}
