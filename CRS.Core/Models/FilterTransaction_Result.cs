using System;

namespace CRS.Core;

public class FilterTransaction_Result
{
    public string RenterType { get; set; }
    public string ComputerName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string ElapsedTime { get; set; }
    public double? TotalCost { get; set; }
    public string Remarks { get; set; }
}