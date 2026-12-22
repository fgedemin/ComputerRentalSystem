using System;

namespace CRS.Core.Entities;

public class Service
{
    public int ServiceID { get; set; }
    public DateTime ServiceDate { get; set; }
    public int ServiceTypeID { get; set; }
    public int PageCount { get; set; }
    public decimal CostPerPage { get; set; }
    
    public ServiceType ServiceType { get; set; }
}