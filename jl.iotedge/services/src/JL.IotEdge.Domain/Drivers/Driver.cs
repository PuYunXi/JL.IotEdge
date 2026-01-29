using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Volo.Abp.Domain.Entities;

namespace JL.IotEdge.Drivers;

[Table("Drivers")]
public class Driver:Entity<Guid>
{
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Name { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string FullName { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxDesLength)]
    public string Description { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Dll { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxNameLength)]
    public string Assembly { get; set; }
    
    [MaxLength(IotEdgeConstants.MaxCodeLength)]
    public string Version { get; set; }
    
    public string Methods { get; set; }
    
    public string Configs { get; set; }
    
    public DateTime UploadTime { get; set; }
}
 