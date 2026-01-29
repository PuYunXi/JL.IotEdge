using JL.IotEdge.App;

namespace JL.IotEdge.Extensions;

public static class AppFolderExtensions
{
    public static void ConfigureAppFolders(this ApplicationInitializationContext context)
    {
        var env =context.ServiceProvider.GetService<IWebHostEnvironment>();
        var appFolders =context.ServiceProvider.GetService<AppFolders>();
 
        var tempFileDownloadFolder = Path.Combine(env.WebRootPath, "TempFileDownload");

        if (!Directory.Exists(tempFileDownloadFolder))
        {
            Directory.CreateDirectory(tempFileDownloadFolder);
        }
       
        appFolders.TempFileDownloadFolder = tempFileDownloadFolder;
       
        //其他路径此处添加
    }
}