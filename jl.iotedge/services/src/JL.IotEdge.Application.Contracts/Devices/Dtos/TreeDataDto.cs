using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JL.IotEdge.Enums;

namespace JL.IotEdge.Devices.Dtos
{
    public class TreeDataDto
    {
        public string Title { get; set; }

        public string Key { get; set; }

        public string Icon { get; set; }

        public bool IsActive { get; set; }

        public bool IsDevice { get; set; }
        
        public EnumCommunicationStatus Status { get; set; } = EnumCommunicationStatus.Stop;

        public List<TreeDataDto> Children { get; set; } = [];
    }
}
