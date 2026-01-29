namespace JL.IotEdge.App;

public class AppFolders : IAppFolders, ISingletonDependency
{
    public string TempFileDownloadFolder { get; set; }
}