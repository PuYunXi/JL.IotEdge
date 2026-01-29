using JL.IotEdge.DataDictionaries.Aggregates;
using JL.IotEdge.DeviceGroups;
using JL.IotEdge.Devices;
using JL.IotEdge.Drivers;
using JL.IotEdge.Handlers;
using JL.IotEdge.Rpcs;
using JL.IotEdge.Variables;

namespace JL.IotEdge.EntityFrameworkCore
{
    /* This is your actual DbContext used on runtime.
     * It includes only your entities.
     * It does not include entities of the used modules, because each module has already
     * its own DbContext class. If you want to share some database tables with the used modules,
     * just create a structure like done for AppUser.
     *
     * Don't use this DbContext for database migrations since it does not contain tables of the
     * used modules (as explained above). See IotEdgeMigrationsDbContext for migrations.
     */
    [ConnectionStringName("Default")]
    public class IotEdgeDbContext : AbpDbContext<IotEdgeDbContext>, IIotEdgeDbContext
    {
        public DbSet<IdentityUser> Users { get; set; }

        public DbSet<IdentityRole> Roles { get; set; }

        public DbSet<IdentityClaimType> ClaimTypes { get; set; }

        public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }

        public DbSet<IdentityLinkUser> LinkUsers { get; set; }

        public DbSet<IdentityUserDelegation> UserDelegations { get; set; }

        public DbSet<PermissionGroupDefinitionRecord> PermissionGroups { get; set; }

        public DbSet<PermissionDefinitionRecord> Permissions { get; set; }

        public DbSet<PermissionGrant> PermissionGrants { get; set; }

        public DbSet<Setting> Settings { get; set; }

        public DbSet<SettingDefinitionRecord> SettingDefinitionRecords { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }

        public DbSet<DeviceGroup> DeviceGroups { get; set; }
        
        public DbSet<Device> Devices { get; set; }
        
        public DbSet<Variable>Variables   { get; set; }
        
        public DbSet<Driver> Drivers { get; set; }
        
        public DbSet<RpcRecord> RpcRecords { get; set; }

        public DbSet<DataDictionary> DataDictionaries { get; set; }
        
        public DbSet<Handler> Handlers { get; set; }
        
        public DbSet<DeviceHandler> DeviceHandlers { get; set; }

        public IotEdgeDbContext(DbContextOptions<IotEdgeDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // 如何设置表前缀
            // Abp框架表前缀 Abp得不建议修改表前缀
            // AbpCommonDbProperties.DbTablePrefix = "xxx";
            
            // 数据字典表前缀
            //DataDictionaryManagementDbProperties=“xxx”
            // 通知模块
            //NotificationManagementDbProperties = "xxx"
            base.OnModelCreating(builder);

            builder.ConfigureIotEdge();

            // 基础模块
            //builder.ConfigureBasicManagement();

            // 数据字典
            // builder.ConfigureDataDictionaryManagement();

            // 消息通知
            //builder.ConfigureNotificationManagement();

            builder.ConfigurePermissionManagement();
            builder.ConfigureSettingManagement();
            builder.ConfigureAuditLogging();
            builder.ConfigureIdentity();
        }

    }
}