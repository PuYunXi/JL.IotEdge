using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Auditing;

namespace JL.IotEdge.SignalR;

[HubRoute("SignalR/sys")]
[Authorize]
[DisableAuditing]
public class SystemHub: AbpHub<ISystemHub>
{
    
}
