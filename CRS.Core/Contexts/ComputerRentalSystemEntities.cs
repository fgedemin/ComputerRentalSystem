using CRS.Core.Contexts.Configurations;
using CRS.Core.Entities;
using CRS.Core.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CRS.Core;

public class ComputerRentalSystemEntities : DbContext
{
    public DbSet<Computer> Computers { get; set; }
    public DbSet<Renter> Renters { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<Service> Services { get; set; }
    public DbSet<ServiceType> ServiceTypes { get; set; }

    public IQueryable<ComputerView> ComputerViews => Computers
        .AsNoTracking()
        .Select(c => new ComputerView
        {
            ComputerID = c.ComputerID,
            ComputerName = c.ComputerName,
            IsAvailable = c.IsAvailable,
            Remarks = c.Remarks
        });

    public ComputerRentalSystemEntities()
    {
        
    }

    public ComputerRentalSystemEntities(DbContextOptions options) : base(options)
    {
        
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured is false)
        {
            optionsBuilder.UseSqlServer("Server=localhost;Database=ComputerRentalSystem;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ComputerEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new RenterEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceTypeEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TransactionEntityTypeConfiguration());
        modelBuilder.ApplyConfiguration(new ServiceEntityTypeConfiguration());
    }

    public override int SaveChanges()
    {
        try
        {
            return base.SaveChanges();
        }
        finally
        {
            ChangeTracker.Clear();
        }
    }

    public List<GetComputers_Result> GetComputers()
    {
        return Computers
            .AsNoTracking()
            .Where(c => c.IsAvailable)
            .Select(c => new GetComputers_Result
            {
                ComputerID = c.ComputerID,
                ComputerName = c.ComputerName
            })
            .ToList();
    }

    public List<GetRenters_Result> GetRenters()
    {
        return Renters
            .AsNoTracking()
            .Select(r => new GetRenters_Result
            {
                RenterID = r.RenterID,
                RenterType = r.RenterType
            })
            .ToList();
    }

    public List<GetServiceTypes_Result> GetServiceTypes()
    {
        return ServiceTypes
            .AsNoTracking()
            .Select(st => new GetServiceTypes_Result
            {
                ServiceTypeID = st.ServiceTypeID,
                Description = st.Description
            })
            .ToList();
    }

    public void AddComputer(string computerName, bool? isAvailable, string remarks)
    {
        Computers.Add(new Computer
        {
            ComputerName = computerName,
            IsAvailable = isAvailable ?? true,
            Remarks = remarks
        });
    }

    public void EditComputer(int? computerID, string computerName, bool? isAvailable, string remarks)
    {
        var computer = GetRequiredComputer(computerID);
        
        computer.ComputerName = computerName;
        computer.IsAvailable = isAvailable ?? computer.IsAvailable;
        computer.Remarks = remarks;
    }

    public void DeleteComputer(int? computerID)
    {
        Computers.Remove(GetRequiredComputer(computerID));
    }

    public void DisableComputer(int? computerID)
    {
        GetRequiredComputer(computerID).IsAvailable = false;
    }

    public void EnableComputer(int? computerID)
    {
        GetRequiredComputer(computerID).IsAvailable = true;
    }

    public void AddTransaction(int? renterID, int? computerID, DateTime? startTime, string remarks)
    {
        Transactions.Add(new Transaction
        {
            RenterID = renterID ?? throw new InvalidOperationException("Renter ID is required."),
            ComputerID = computerID ?? throw new InvalidOperationException("Computer ID is required."),
            StartTime = startTime ?? throw new InvalidOperationException("Start Time is required."),
            Remarks = remarks
        });
    }

    public void EditTransaction(int? transactionID, DateTime? endTime, string remarks)
    {
        if (transactionID.HasValue is false)
        {
            throw new InvalidOperationException("Transaction ID is required.");
        }

        var transaction = Transactions.Find(transactionID.Value) ?? throw new InvalidOperationException($"Transaction {transactionID.Value} was not found.");

        transaction.EndTime = endTime;
        transaction.Remarks = remarks;
    }

    public List<LoadCurrentTransaction_Result> LoadCurrentTransaction(int? computerID)
    {
        if (computerID is not int id)
        {
            return [];
        }

        var now = DateTime.Now;

        return Transactions
            .AsNoTracking()
            .Where(t => t.ComputerID == id && t.Computer.IsAvailable == false && t.EndTime == null)
            .Select(t => new LoadCurrentTransaction_Result
            {
                TransactionID = t.TransactionID,
                ComputerID = t.ComputerID,
                RenterID = t.RenterID,
                StartTime = t.StartTime,
                ElapsedTime = DurationFormatter.MinutesToDuration(DurationFormatter.GetElapsedMinutes(t.StartTime, now))
            })
            .ToList();
    }

    public List<ViewTransactionDetails_Result> ViewTransactionDetails(int? transactionID)
    {
        if (transactionID.HasValue is false)
        {
            return [];
        }

        var rows = Transactions
            .AsNoTracking()
            .Where(t => t.TransactionID == transactionID.Value)
            .Select(t => new
            {
                t.Computer.ComputerName,
                t.Renter.RenterType,
                t.Renter.Discount,
                t.StartTime,
                t.EndTime
            })
            .AsEnumerable();

        return rows
            .Select(t => new ViewTransactionDetails_Result
            {
                Computer_Name = t.ComputerName,
                Renter_Type = t.RenterType,
                Start_Time = t.StartTime,
                End_Time = t.EndTime,
                Elapsed_Time = t.EndTime - t.StartTime,
                Total_Cost = t.EndTime is { } end ? DurationFormatter.CalculateRentalCost(t.StartTime, end, t.Discount) : null
            })
            .ToList();
    }

    public List<FilterTransaction_Result> FilterTransaction(DateTime? dateTime = null)
    {
        var query = Transactions
            .AsNoTracking()
            .Where(t => t.EndTime != null);

        if (dateTime is { } dt)
        {
            var (day, nextDay) = GetDayBounds(dt);

            query = query.Where(t => t.StartTime >= day && (nextDay == null || t.StartTime < nextDay));
        }

        return query
            .OrderBy(t => t.StartTime)
            .Select(t => new FilterTransaction_Result
            {
                RenterType = t.Renter.RenterType,
                ComputerName = t.Computer.ComputerName,
                StartTime = t.StartTime,
                EndTime = t.EndTime,
                ElapsedTime = DurationFormatter.MinutesToDuration(DurationFormatter.GetElapsedMinutes(t.StartTime, t.EndTime!.Value)),
                TotalCost = DurationFormatter.CalculateRentalCost(t.StartTime, t.EndTime!.Value, t.Renter.Discount),
                Remarks = t.Remarks
            })
            .ToList();
    }

    public void AddService(int? serviceTypeID, int? pageCount, decimal? costPerPage)
    {
        Services.Add(new Service
        {
            ServiceDate = DateTime.Now,
            ServiceTypeID = serviceTypeID ?? throw new InvalidOperationException("Service Type is required."),
            PageCount = pageCount ?? throw new InvalidOperationException("Page Count is required."),
            CostPerPage = costPerPage ?? throw new InvalidOperationException("Cost per Page is required.")
        });
    }

    public List<FilterService_Result> FilterService(DateTime? dateTime = null)
    {
        var query = Services.AsNoTracking();

        if (dateTime is { } dt)
        {
            var (day, nextDay) = GetDayBounds(dt);

            query = query.Where(s => s.ServiceDate >= day && (nextDay == null || s.ServiceDate < nextDay));
        }

        var rows = query
            .OrderBy(s => s.ServiceDate)
            .Select(s => new
            {
                s.ServiceDate,
                s.ServiceType.Description,
                s.PageCount,
                s.CostPerPage
            })
            .AsEnumerable();

        return rows
            .Select(s => new FilterService_Result
            {
                ServiceDate = s.ServiceDate,
                Description = s.Description,
                PageCount = s.PageCount,
                CostPerPage = s.CostPerPage,
                TotalCost = s.CostPerPage * s.PageCount
            })
            .ToList();
    }

    private Computer GetRequiredComputer(int? computerID)
    {
        if (computerID is not int id)
        {
            throw new InvalidOperationException("Computer ID is required.");
        }

        return Computers.Find(id) ?? throw new InvalidOperationException($"Computer {id} was not found.");
    }

    private static (DateTime Day, DateTime? NextDay) GetDayBounds(DateTime date)
    {
        var day = date.Date;

        return (day, day == DateTime.MaxValue.Date ? null : day.AddDays(1));
    }
}