namespace JL.IotEdge.Roles.Dtos
{
    public class PermissionOutput
    {
        public List<string> Grants { get; set; } = [];

        public List<string> AllGrants { get; set; } = [];

        public List<PermissionTreeDto> Permissions { get; set; } = [];
    }

    public class PermissionTreeDto
    {
        public string Title { get; set; }

        public string Key { get; set; }

        public List<PermissionTreeDto> Children { get; set; }= [];
    }
}