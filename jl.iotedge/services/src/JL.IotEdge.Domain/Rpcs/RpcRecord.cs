using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace JL.IotEdge.Rpcs;

[Table("RpcRecords")]
public class RpcRecord:Entity<Guid>
{
    public Guid? DeviceId { get; set; }
    
    public DateTime StartTime { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Method { get; set; }
    
    public string Params { get; set; }

    public DateTime EndTime { get; set; }
    
    public bool IsSuccess { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxDesLength)]
    public string Description { get; set; }
}