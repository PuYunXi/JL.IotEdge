namespace JL.IotEdge.Data
{
    public interface IIotEdgeDbSchemaMigrator
    {
        Task MigrateAsync();
    }
}
