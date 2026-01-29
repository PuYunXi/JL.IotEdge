using JL.IotEdge.DataDictionaries.Aggregates;

namespace JL.IotEdge.EntityFrameworkCore
{
    public static class IotEdgeDbContextModelCreatingExtensions
    {
        public static void ConfigureIotEdge(this ModelBuilder builder)
        {
            Check.NotNull(builder, nameof(builder));

            builder.ConfigurePermissionManagement();
            builder.ConfigureSettingManagement();
            builder.ConfigureAuditLogging();
            builder.ConfigureIdentity();

            /* Configure your own tables/entities inside here */

            //builder.Entity<YourEntity>(b =>
            //{
            //    b.ToTable(IotEdgeConsts.DbTablePrefix + "YourEntities", IotEdgeConsts.DbSchema);
            //    b.ConfigureByConvention(); //auto configure for the base class props
            //    //...
            //});

            //builder.Entity<DataDictionary>(b =>
            //{
            //    b.ToTable(DataDictionaryManagementDbProperties.DbTablePrefix + "DataDictionaries", DataDictionaryManagementDbProperties.DbSchema);
            //    b.HasMany(e => e.Details).WithOne().HasForeignKey(uc => uc.DataDictionaryId).IsRequired();
            //    b.ConfigureByConvention();
            //});

            //builder.Entity<DataDictionaryDetail>(b =>
            //{
            //    b.ToTable(DataDictionaryManagementDbProperties.DbTablePrefix + "DataDictionaryDetails", DataDictionaryManagementDbProperties.DbSchema);
            //    b.ConfigureByConvention();
            //});

        }
    }
}