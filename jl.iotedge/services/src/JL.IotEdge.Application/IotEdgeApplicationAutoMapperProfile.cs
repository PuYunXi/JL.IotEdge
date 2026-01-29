using JL.IotEdge.AuditLogs.Dtos;
using JL.IotEdge.DataDictionaries.Aggregates;
using JL.IotEdge.DataDictionaries.Dto;
using JL.IotEdge.DataDictionaries.Dtos;
using JL.IotEdge.DeviceGroups.Dtos;
using JL.IotEdge.Devices;
using JL.IotEdge.Devices.Dtos;
using JL.IotEdge.Drivers;
using JL.IotEdge.Drivers.Dtos;
using JL.IotEdge.Handlers;
using JL.IotEdge.Handlers.Dtos;
using JL.IotEdge.Users.Dtos;
using JL.IotEdge.Variables;
using JL.IotEdge.Variables.Dtos;
using JL.Mes.BasicManagement.IdentitySecurityLogs;
using Volo.Abp.AuditLogging;
using Volo.Abp.Identity;

namespace JL.IotEdge
{
    public class IotEdgeApplicationAutoMapperProfile : Profile
    {
        public IotEdgeApplicationAutoMapperProfile()
        {
            CreateMap<AuditLog, PagingAuditLogOutput>()
    .ForMember(dest => dest.ExecutionTime,
        opt => opt.MapFrom(s => s.ExecutionTime.ToString("O")));
            CreateMap<AuditLogAction, PagingAuditLogActionOutput>()
                .ForMember(dest => dest.ExecutionTime,
                    opt => opt.MapFrom(s => s.ExecutionTime.ToString("O")));

            CreateMap<EntityChange, PagingEntityChangeOutput>()
                .ForMember(dest => dest.ChangeTypeDescription,
                    opt => opt.MapFrom(s => s.ChangeType.ToDescription()))
                .ForMember(dest => dest.ChangeTime,
                    opt => opt.MapFrom(s => s.ChangeTime.ToString("O")));
            CreateMap<EntityPropertyChange, PagingEntityPropertyChangeOutput>();

            CreateMap<Volo.Abp.Identity.IdentityUser, LoginOutput>()
                .ForMember(dest => dest.Token, opt => opt.Ignore());
            CreateMap<IdentitySecurityLog, PagingIdentitySecurityLogOutput>();

            CreateMap<DeviceInputDto, Device>();
            CreateMap<Device, DeviceOutputDto>();
            CreateMap<Driver, DriverOutputDto>();
            CreateMap<Handler, HandlerOutputDto>();
            CreateMap<Variable, VariableOutputDto>();
            CreateMap<VariableInputDto, Variable>();

            CreateMap<DataDictionary, DataDictionaryDto>();
            CreateMap<DataDictionaryDetail, DataDictionaryDetailDto>();
            CreateMap<DataDictionary, PagingDataDictionaryOutput>();
            CreateMap<DataDictionaryDetail, PagingDataDictionaryDetailOutput>();
        }
    }
}
