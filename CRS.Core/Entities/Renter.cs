using System.Collections.Generic;

namespace CRS.Core.Entities;

public class Renter
{
    public int RenterID { get; set; }
    public string RenterType { get; set; }
    public double Discount { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}