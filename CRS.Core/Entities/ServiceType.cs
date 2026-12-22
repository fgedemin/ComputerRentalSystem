using System.Collections.Generic;

namespace CRS.Core.Entities;

public class ServiceType
{
    public int ServiceTypeID { get; set; }
    public string Description { get; set; }

    public ICollection<Service> Services { get; set; } = [];
}