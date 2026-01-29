namespace JL.IotEdge.Permissions
{
    public static class IotEdgePermissions
    {
        public const string DashboardGroupName = "Dashboard";
        
        public const string IotEdgeGroupName = "IotEdge";

        public const string DataDictionaryGroupName = "DataDictionary";

        public const string SystemGroupName = "AbpIdentity";

        public static class DeviceManagement
        {
            public const string Default = IotEdgeGroupName + ".Device";
            
            public static class Operation
            {
                public const string Create = Default + ".Create";
                public const string Update = Default + ".Update";
                public const string Delete = Default + ".Delete";
            }
        }
        
        public static class DriverManagement
        {
            public const string Default = IotEdgeGroupName + ".Driver";
            
            public static class Operation
            {
                public const string Create = Default + ".Create";
                public const string Delete = Default + ".Delete";
            }
        }
        
        public static class HandlerManagement
        {
            public const string Default = IotEdgeGroupName + ".Handler";
            public static class Operation
            {
                public const string Create = Default + ".Create";
                public const string Delete = Default + ".Delete";
            }
        }
        
        public static class VariableManagement
        {
            public const string Default = IotEdgeGroupName + ".Variable";
            public static class Operation
            {
                public const string Create = Default + ".Create";
                public const string Update = Default + ".Update";
                public const string Delete = Default + ".Delete";
                
            }
        }
        
        public static class RpcRecord
        {
            public const string Default = IotEdgeGroupName + ".Rpc";
        }

        public static class DataDictionaryManagement
        {
            public const string Default = SystemGroupName + ".DataDictionaryManagement";
            public const string Create = Default + ".Create";
            public const string Update = Default + ".Update";
            public const string Delete = Default + ".Delete";
        }

        /// <summary>
        /// 系统管理扩展权限
        /// </summary>
        public static class SystemManagement
        {
            public const string Default = "AbpIdentity";
            public const string UserEnable = Default + ".Users.Enable";
            public const string AuditLog = Default + ".AuditLog";
            public const string Setting = Default + ".Setting";
            public const string IdentitySecurityLog = Default + ".IdentitySecurityLogs";
        }
        
    }
}