namespace JL.IotEdge.EntityFrameworkCore
{
    /* This class is needed for EF Core console commands
     * (like Add-Migration and Update-Database commands) */
    public class IotEdgeMigrationsDbContextFactory : IDesignTimeDbContextFactory<IotEdgeDbContext>
    {
        public IotEdgeDbContext CreateDbContext(string[] args)
        {
            IotEdgeEfCoreEntityExtensionMappings.Configure();

            var configuration = BuildConfiguration();

            var builder = new DbContextOptionsBuilder<IotEdgeDbContext>()
                .UseSqlite(configuration.GetConnectionString("Default"));

            return new IotEdgeDbContext(builder.Options);
        }

        private static IConfigurationRoot BuildConfiguration()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath
                (
                    Path.Combine
                    (
                        Directory.GetCurrentDirectory(),
                        "../JL.IotEdge.DbMigrator/"
                    )
                )
                .AddJsonFile
                (
                    "appsettings.json",
                    false
                );

            return builder.Build();
        }
    }
}