using AutoMapper;
using PrimTakip.Application.DTOs.Productions;
using PrimTakip.Domain.Entities;

namespace PrimTakip.Application.Mappings;

public sealed class ProductionMappingProfile : Profile
{
    public ProductionMappingProfile()
    {
        CreateMap<ProductionRecord, ProductionRecordDto>()
            .ForCtorParam("employeeFullName", option =>
                option.MapFrom(record => record.Employee.FullName))
            .ForCtorParam("employeeRegistrationNumber", option =>
                option.MapFrom(record => record.Employee.RegistrationNumber));
    }
}
