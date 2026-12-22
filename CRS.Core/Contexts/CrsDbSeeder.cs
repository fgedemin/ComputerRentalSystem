using CRS.Core.Entities;
using System.Linq;

namespace CRS.Core.Contexts;

public static class CrsDbSeeder
{
    public static void Seed(ComputerRentalSystemEntities db)
    {
        var changed = false;

        if (db.Renters.Any() is false)
        {
            db.Renters.AddRange(
                new Renter { RenterType = "Student", Discount = 0.2d },
                new Renter { RenterType = "Faculty", Discount = 0.2d },
                new Renter { RenterType = "Walk-in", Discount = 0.0d }
                );
            
            changed = true;
        }

        if (db.ServiceTypes.Any() is false)
        {
            db.ServiceTypes.AddRange(
                new ServiceType { Description = "Print" },
                new ServiceType { Description = "Scan" },
                new ServiceType { Description = "Photocopy" }
                );

            changed = true;
        }

        if (changed)
        {
            db.SaveChanges();
        }
    }
}