using JL.IotEdge.Localization;
using Volo.Abp.Localization;

namespace JL.IotEdge
{
    /* Inherit your application services from this class.
     */
    public abstract class IotEdgeAppService : ApplicationService
    {
        protected IotEdgeAppService()
        {
            LocalizationResource = typeof(IotEdgeResource);
        }
        
  
   
    }
}
