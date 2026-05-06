//// AutoMapper profile defines how entities map to DTOs
//// Automatically converts Tenant → TenantResponseDto
//// Automatically converts Campus → CampusResponseDto

//using AutoMapper;
//using MultiTenantAuth.Application.DTOs.Campus;
//using MultiTenantAuth.Application.DTOs.Tenant;
//using MultiTenantAuth.Domain.Entities;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace MultiTenantAuth.Application.Mappings;

//public class MappingProfile : Profile
//{
//    public MappingProfile()
//    {
//        // Tenant mappings
//        CreateMap<Tenant, TenantResponseDto>();

//        // Campus mappings
//        CreateMap<Campus, CampusResponseDto>();
//    }
//}