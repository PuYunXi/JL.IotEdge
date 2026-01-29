namespace JL.IotEdge.Controllers
{
    public class HomeController : AbpController
    {
        public ActionResult Index()
        {      
            //前端发布后将dist里的文件放到wwwroot/Vue下，访问/Vue即可访问前端项目
            return Redirect("/Vue");
        }
        
        public ActionResult Swagger()
        {
            return Redirect("/Login");
        }
    }
}
