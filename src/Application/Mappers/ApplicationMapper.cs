using AutoMapper;
using Naava.Application.DTO.CommunicationDetail;
using Naava.Application.DTO.EmployeeDetail;
using Naava.Application.DTO.PatientLeadStatus;
using Naava.Application.DTO.Role;
using Naava.Application.DTO.SetUp;
using Naava.Application.DTO.Tenant;
using Naava.Application.DTO.User;
using Naava.Application.DTO.UserAddress;
using Naava.Application.DTO.UserRole;
using Naava.Application.DTO.UserTenant;
using Naava.Core.Entities;

namespace Naava.Application.Mappers
{
    public class ApplicationMapperProfile : Profile
    {
        public ApplicationMapperProfile()
        {
            CreateMap<UserRequest, User>().ReverseMap();
            CreateMap<UpdateUserRequest, User>().ReverseMap();
            CreateMap<User, UserResponse>().IncludeAllDerived().ReverseMap();
            CreateMap<User, PatientLeadUserResponse>().ReverseMap();
            CreateMap<UserEmployeeRequest, User>().ReverseMap();
            CreateMap<UserEmployeeRequest, UserRequest>().ReverseMap();

            CreateMap<RoleRequest, Role>().ReverseMap();
            CreateMap<Role, RoleResponse>().ReverseMap();

            CreateMap<UserDto, User>().ReverseMap();

            CreateMap<UserRoleRequest, UserRole>().ReverseMap();
            CreateMap<UserRoleResponse, UserRole>().ReverseMap();

            CreateMap<EmployeeDetailRequest, EmployeeDetail>().ReverseMap();
            CreateMap<EmployeeDetailUpdateRequest, EmployeeDetail>().ReverseMap();
            CreateMap<EmployeeDetail, EmployeeDetailResponse>().ReverseMap();

            CreateMap<TenantRequest, Tenant>().ReverseMap();
            CreateMap<Tenant, TenantResponse>().ReverseMap();

            CreateMap<UserTenantRequest, UserTenant>().ReverseMap();
            CreateMap<UserTenant, UserTenantResponse>().ReverseMap();

            CreateMap<UserAddressRequest, UserAddress>().ReverseMap();
            CreateMap<UserAddress, UserAddressResponse>().ReverseMap();

            CreateMap<CommunicationDetailRequest, CommunicationDetail>().ReverseMap();
            CreateMap<CommunicationDetail, CommunicationDetailResponse>().ReverseMap();

        }
    }
}
