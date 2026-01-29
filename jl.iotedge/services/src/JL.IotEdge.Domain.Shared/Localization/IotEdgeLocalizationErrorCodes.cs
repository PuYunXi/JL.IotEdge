using JL.IotEdge.Basic;
using JL.IotEdge.DataDictionaries;

namespace JL.IotEdge.Localization;

public class IotEdgeLocalizationErrorCodes
{
    public const string ErrorCode100001 = IotEdgeLocalizationConsts.NameSpace + ":100001";
    public const string ErrorCode100002 = IotEdgeLocalizationConsts.NameSpace + ":100002";
    public const string ErrorCode100003 = IotEdgeLocalizationConsts.NameSpace + ":100003";

    public const string DataDictionaryExist = DataDictionaryManagementConsts.NameSpace + ":100001";
    public const string DataDictionaryNotExist = DataDictionaryManagementConsts.NameSpace + ":100002";
    public const string DataDictionaryDetailExist = DataDictionaryManagementConsts.NameSpace + ":100003";
    public const string DataDictionaryDetailNotExist = DataDictionaryManagementConsts.NameSpace + ":100004";

   public const string UserLockedOut = BasicManagementConsts.NameSpace + ":100002";
    public const string UserOrPasswordMismatch = BasicManagementConsts.NameSpace + ":100003";
    public const string UserDisabled = BasicManagementConsts.NameSpace + ":100004";
    public const string TenantNotExist = BasicManagementConsts.NameSpace + ":100005";
    public const string NotSupportSetConnectionString = BasicManagementConsts.NameSpace + ":100006";
}