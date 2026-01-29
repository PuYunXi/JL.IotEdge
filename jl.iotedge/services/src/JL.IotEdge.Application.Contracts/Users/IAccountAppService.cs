using JL.IotEdge.Users.Dtos;

namespace JL.IotEdge.Users
{
    public interface IAccountAppService: IApplicationService
    {
        /// <summary>
        /// 用户名密码登录
        /// </summary>
        Task<LoginOutput> LoginAsync(LoginInput input);

        string TestLocalization();
    }
}
