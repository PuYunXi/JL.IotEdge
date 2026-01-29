using Volo.Abp.EntityFrameworkCore.Sqlite;
using Volo.Abp.Guids;

namespace JL.IotEdge.EntityFrameworkCore
{
    [DependsOn(
        typeof(IotEdgeDomainModule),
        typeof(AbpEntityFrameworkCoreSqliteModule),
        typeof(AbpIdentityEntityFrameworkCoreModule),
        typeof(AbpPermissionManagementEntityFrameworkCoreModule),
        typeof(AbpSettingManagementEntityFrameworkCoreModule),
        typeof(AbpAuditLoggingEntityFrameworkCoreModule)
        )]
    public class IotEdgeEntityFrameworkCoreModule : AbpModule
    {
        public override void PreConfigureServices(ServiceConfigurationContext context)
        {
            IotEdgeEfCoreEntityExtensionMappings.Configure();
        }

        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddAbpDbContext<IotEdgeDbContext>(options =>
            {
                /* Remove "includeAllEntities: true" to create
                 * default repositories only for aggregate roots */
                options.AddDefaultRepositories(includeAllEntities: true);
            });
            
            Configure<AbpDbContextOptions>(options =>
            {
                /* The main point to change your DBMS.
                 * See also IotEdgeMigrationsDbContextFactory for EF Core tooling. */
                options.UseSqlite();
            });
        }
    }
}
