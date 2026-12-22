using System;

namespace CRS.Core;

public class LoadCurrentTransaction_Result
{
    public int TransactionID { get; set; }
    public int ComputerID { get; set; }
    public int RenterID { get; set; }
    public DateTime StartTime { get; set; }
    public string ElapsedTime { get; set; }
}