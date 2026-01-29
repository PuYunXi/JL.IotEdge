namespace JL.IotEdge.Localization;

public interface IIotEdgeExceptionConverter
{
    string TryToLocalizeExceptionMessage(Exception exception);
}