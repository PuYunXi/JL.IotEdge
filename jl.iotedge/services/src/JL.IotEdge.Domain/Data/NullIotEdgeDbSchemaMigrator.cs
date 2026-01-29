namespace JL.IotEdge.Data
{
    /* This is used if database provider does't define
     * IIotEdgeDbSchemaMigrator implementation.
     */
    public class NullIotEdgeDbSchemaMigrator : IIotEdgeDbSchemaMigrator, ITransientDependency
    {
        public Task MigrateAsync()
        {
            return Task.CompletedTask;
        }
    }
}