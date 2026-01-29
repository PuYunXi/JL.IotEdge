using JL.IotEdge.Localization;
using Volo.Abp.Identity.Settings;
using Volo.Abp.Timing;

namespace JL.IotEdge.Settings
{
    public class IotEdgeSettingDefinitionProvider : SettingDefinitionProvider
    {
        public override void Define(ISettingDefinitionContext context)
        {
            ConfigEmail(context);
        }

       private static void ConfigEmail(ISettingDefinitionContext context)
        {
            context.Add(
           new SettingDefinition(TimingSettingNames.TimeZone,
                   "China Standard Time",
                   L("DisplayName:Abp.Timing.Timezone"),
                   L("Description:Abp.Timing.Timezone"))
               .WithProperty(IotEdgeSettings.Group.Default,
                   IotEdgeSettings.Group.SystemManagement)
               .WithProperty(IotEdgeSettings.ControlType.Default,
                   IotEdgeSettings.ControlType.TypeText));

            context.GetOrNull(IdentitySettingNames.Password.RequiredLength)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.Number);

            context.GetOrNull(IdentitySettingNames.Password.RequiredUniqueChars)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.Number);

            context.GetOrNull(IdentitySettingNames.Password.RequireNonAlphanumeric)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(IdentitySettingNames.Password.RequireLowercase)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(IdentitySettingNames.Password.RequireUppercase)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(IdentitySettingNames.Password.RequireDigit)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(IdentitySettingNames.Lockout.LockoutDuration)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.Number);

            context.GetOrNull(IdentitySettingNames.Lockout.MaxFailedAccessAttempts)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.SystemManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.Number);
 

            context.GetOrNull(EmailSettingNames.Smtp.Host)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeText);

            context.GetOrNull(EmailSettingNames.Smtp.Port)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.Number);

            context.GetOrNull(EmailSettingNames.Smtp.UserName)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeText);

            context.GetOrNull(EmailSettingNames.Smtp.Password)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeText);
            

            context.GetOrNull(EmailSettingNames.Smtp.EnableSsl)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(EmailSettingNames.Smtp.UseDefaultCredentials)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeCheckBox);

            context.GetOrNull(EmailSettingNames.DefaultFromAddress)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeText);
            
            context.GetOrNull(EmailSettingNames.DefaultFromDisplayName)
                .WithProperty(IotEdgeSettings.Group.Default,
                    IotEdgeSettings.Group.EmailManagement)
                .WithProperty(IotEdgeSettings.ControlType.Default,
                    IotEdgeSettings.ControlType.TypeText);
        }

        private static LocalizableString L(string name)
        {
            return LocalizableString.Create<IotEdgeResource>(name);
        }
    }
}