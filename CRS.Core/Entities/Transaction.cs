using System;

namespace CRS.Core.Entities;

public class Transaction
{
    public int TransactionID { get; set; }
    public int RenterID { get; set; }
    public int ComputerID { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Remarks { get; set; }

    public Computer Computer { get; set; }
    public Renter Renter { get; set; }
}