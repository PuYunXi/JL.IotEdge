namespace JL.IotEdge.EntityFrameworkCore
{
    public class EntityFrameworkCoreIotEdgeDbSchemaMigrator
        : IIotEdgeDbSchemaMigrator, ITransientDependency
    {
        private readonly IServiceProvider _serviceProvider;

        public EntityFrameworkCoreIotEdgeDbSchemaMigrator(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public async Task MigrateAsync()
        {
            /* We intentionally resolving the IotEdgeMigrationsDbContext
             * from IServiceProvider (instead of directly injecting it)
             * to properly get the connection string of the current tenant in the
             * current scope.
             */

            await _serviceProvider
                .GetRequiredService<IotEdgeDbContext>()
                .Database
                .MigrateAsync();
        }
    }
}