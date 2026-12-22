using System;

namespace CRS.Core;

public class FilterService_Result
{
    public DateTime ServiceDate { get; set; }
    public string Description { get; set; }
    public int PageCount { get; set; }
    public decimal CostPerPage { get; set; }
    public decimal? TotalCost { get; set; }
}