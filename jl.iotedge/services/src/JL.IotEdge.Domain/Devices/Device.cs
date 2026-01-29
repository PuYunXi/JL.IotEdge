using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using JL.IotEdge.Variables;
using Volo.Abp.Domain.Entities.Auditing;

namespace JL.IotEdge.Devices
{
    [Table("Devices")]
    public class Device : AuditedAggregateRoot<Guid>
    {
        [MaxLength(IotEdgeConstants.MaxNameLength)]
        public string Name { get; set; }

        [MaxLength(IotEdgeConstants.MaxCodeLength)]
        public string Code { get; set; }

        public bool AutoStart { get; set; }

        public bool ChangeUpload { get; set; }

        public Guid DeviceGroupId { get; set; }
 
        public uint EnforcePeriod { get; set; }
 
        public uint CmdPeriod { get; set; }

        public List<Variable> Variables { get; set; }
 
        [MaxLength(IotEdgeConstants.MaxDesLength)]
        public string DriverDll { get; set; } 
        
        public string DriverConfigs { get; set; }
    }
}
