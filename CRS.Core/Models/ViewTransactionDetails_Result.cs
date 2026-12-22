using System;

namespace CRS.Core;

public class ViewTransactionDetails_Result
{
    public string Computer_Name { get; set; }
    public string Renter_Type { get; set; }
    public DateTime Start_Time { get; set; }
    public DateTime? End_Time { get; set; }
    public TimeSpan? Elapsed_Time { get; set; }
    public double? Total_Cost { get; set; }
}