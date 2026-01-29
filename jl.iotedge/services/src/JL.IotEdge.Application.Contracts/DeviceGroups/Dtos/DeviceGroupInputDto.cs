namespace JL.IotEdge.DeviceGroups.Dtos;

public class DeviceGroupInputDto
{
    public Guid Id { get; set; }
    
    public string DeviceGroupName { get; set; }

    public Guid? ParentId { get; set; }
}