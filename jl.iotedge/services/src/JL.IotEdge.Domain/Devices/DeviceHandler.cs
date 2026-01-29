using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace JL.IotEdge.Devices;

[Table("DeviceHandlers")]
public class DeviceHandler:Entity<Guid>
{
    public Guid DeviceId { get; set; }
    
    public Guid HandlerId { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string HandlerName { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Dll { get; set; }
}