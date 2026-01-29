using JL.IotEdge.Localization;

namespace JL.IotEdge.Controllers
{
    /* Inherit your controllers from this class.
     */
    public abstract class IotEdgeController : AbpController
    {
        protected IotEdgeController()
        {
            LocalizationResource = typeof(IotEdgeResource);
        }
    }
}