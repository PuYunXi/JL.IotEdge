using JL.IotEdge.Localization;
using Volo.Abp.MultiTenancy;

namespace JL.IotEdge.Permissions
{
    public class IotEdgePermissionDefinitionProvider : PermissionDefinitionProvider
    {
        public override void Define(IPermissionDefinitionContext context)
        {
            var iotEdgeGroup = context.AddGroup(IotEdgePermissions.IotEdgeGroupName, L("GatherConfig"));
            var device = iotEdgeGroup.AddPermission(IotEdgePermissions.DeviceManagement.Default, L("DeviceManagement"));
            
            device.AddChild(IotEdgePermissions.DeviceManagement.Operation.Create, L("Permission:Create"));
            device.AddChild(IotEdgePermissions.DeviceManagement.Operation.Update, L("Permission:Update"));
            device.AddChild(IotEdgePermissions.DeviceManagement.Operation.Delete, L("Permission:Delete"));
            
            var variable = iotEdgeGroup.AddPermission(IotEdgePermissions.VariableManagement.Default, L("VariableManagement"));
            
            variable.AddChild(IotEdgePermissions.VariableManagement.Operation.Create, L("Permission:Create"));
            variable.AddChild(IotEdgePermissions.VariableManagement.Operation.Update, L("Permission:Update"));
            variable.AddChild(IotEdgePermissions.VariableManagement.Operation.Delete, L("Permission:Delete"));
            
            var driver = iotEdgeGroup.AddPermission(IotEdgePermissions.DriverManagement.Default, L("DriverManagement"));
            
            driver.AddChild(IotEdgePermissions.DriverManagement.Operation.Create, L("Permission:Create"));
            driver.AddChild(IotEdgePermissions.DriverManagement.Operation.Delete, L("Permission:Delete"));
            
            var handler = iotEdgeGroup.AddPermission(IotEdgePermissions.HandlerManagement.Default, L("HandlerManagement"));
            
            handler.AddChild(IotEdgePermissions.HandlerManagement.Operation.Create, L("Permission:Create"));
            handler.AddChild(IotEdgePermissions.HandlerManagement.Operation.Delete, L("Permission:Delete"));
            
            var rpc = iotEdgeGroup.AddPermission(IotEdgePermissions.RpcRecord.Default, L("RpcRecord"));

            // var dataDictionaryGroup = context.AddGroup(IotEdgePermissions.DataDictionaryGroupName, L("DataDictionaryManagement"));

            var abpIdentityGroup = context.GetGroup(IdentityPermissions.GroupName);
            var dataDictionaryManagement = abpIdentityGroup.AddPermission(IotEdgePermissions.DataDictionaryManagement.Default,L("DataDictionaryManagement"));
            dataDictionaryManagement.AddChild(IotEdgePermissions.DataDictionaryManagement.Create, L("Permission:Create"));
            dataDictionaryManagement.AddChild(IotEdgePermissions.DataDictionaryManagement.Update, L("Permission:Update"));
            dataDictionaryManagement.AddChild(IotEdgePermissions.DataDictionaryManagement.Delete, L("Permission:Delete"));

            var userManagement = abpIdentityGroup.GetPermissionOrNull(IdentityPermissions.Users.Default);
            userManagement.AddChild(IotEdgePermissions.SystemManagement.UserEnable, L("Permission:Enable"));

            abpIdentityGroup.AddPermission(IotEdgePermissions.SystemManagement.AuditLog, L("Permission:AuditLogManagement"));
            abpIdentityGroup.AddPermission(IotEdgePermissions.SystemManagement.Setting, L("Permission:SettingManagement"));
            abpIdentityGroup.AddPermission(IotEdgePermissions.SystemManagement.IdentitySecurityLog, L("Permission:IdentitySecurityLog"));

        }

        private static LocalizableString L(string name)
        {
            return LocalizableString.Create<IotEdgeResource>(name);
        }
    }
}