namespace JL.IotEdge.Devices.Dtos;

public class RpcRecordOutputDto
{
    public Guid Id { get; set; }
 
    public string DeviceName { get; set; }
    
    public DateTime StartTime { get; set; }
    
    public string Method { get; set; }
    
    public string Params { get; set; }

    public DateTime EndTime { get; set; }
    
    public bool IsSuccess { get; set; }

    public string Description { get; set; }
    
    public double Duration { get; set; }

  //  public double Duration => GetDuration(this.StartTime, this.EndTime);

    // private static double GetDuration(DateTime startTime,DateTime endTime)
    // {
    //     var ts1 = new TimeSpan(startTime.Ticks);
    //     var ts2 = new TimeSpan(endTime.Ticks);
    //     var ts = ts1.Subtract(ts2).Duration();
    //     return Math.Round(ts.TotalMilliseconds, 2);
    // }
}