using System.Collections.Generic;

namespace CRS.Core.Entities;

public class Computer
{
    public int ComputerID { get; set; }
    public string ComputerName { get; set; }
    public bool IsAvailable { get; set; }
    public string Remarks { get; set; }

    public ICollection<Transaction> Transactions { get; set; } = [];
}