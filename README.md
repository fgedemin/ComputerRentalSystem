# Computer Rental System
A Windows Forms desktop application for managing computer shop rentals, printing services, and transaction history in one place.

![home](assets/home.png)

## Features

### Computer Management
Manage computers in your shop, monitor their availability, and update their details and remarks.

![computers](assets/computers.png)

### Rental Sessions
Start and End rental session with automatic time tracking and cost calculation. Discounts are applied based on the renter's classification.

|Renter Type|Discount|
|:---|:---|
|Walk-in|None|
|Student|20%|
|Faculty|20%|

![rental-session](assets/rental-session.png)

A Receipt is displayed at the end of each session.
![transaction-details](assets/transaction-details.png)

### Printing Services
Record printing, scanning, and photocopying transactions. Enter the number of pages and the price per page to calculate the total charge.

![services](assets/services.png)

### Transaction History
Review completed rentals and printing service transactions. Filter records by date to find previous transactions.

![transactions](assets/history.png)

## Getting Started

### Requirements
- Windows
- .NET 10 SDK
- Microsoft SQL Server *(optional)*

### Running the Application
1. Build and run the desktop client:
```
dotnet run --project CRS.Client
```
2. On first launch, the application automatically creates and seeds a local SQLite database with the default renter types and printing services.

### Database Configuration
Database profiles are configured in `CRS.Client/appsettings.json`:
```json
{
  "Database": {
    "Provider": "SQLite",
    "AutoMigrate": true
  },
  "ConnectionStrings": {
    "SQLite": "Data Source=crs.db",
    "MSSQL": "Server=localhost;Database=ComputerRentalSystem;Trusted_Connection=true;TrustServerCertificate=True;"
  }
}
```
To use Microsoft SQL Server instead of SQLite, change `Provider` to `"MSSQL"` and update the connection string to match your instance.

## Database Design
![db-diagram](assets/db-diagram.png)

## Limitations
- The hourly rental rate is fixed at 25 per hour and cannot be changed in the app.
- The application does not support user accounts, logins, or access restrictions.
- Payments are simulated.
- Computers with past rental history cannot be deleted.
- Printing services may accept invalid amounts (like zero or negative numbers) and cap the price per page at 99.99.

## Documentation
- [Project Documentation (PDF)](assets/documentation.pdf): Original November 2020 project report, diagram, and step-by-step user manual.

## Background
Originally developed on November 7, 2020, as a school project inspired by the *My Simple CRS* exercise in *Digital Whizkids' Microsoft Access 2003: Proficiency in Database Management*.

The original exercise was designed for Microsoft Access 2003. This implementation adapts the concept into a standalone desktop application.

**Reference**: Innovative Training Works, Inc. *Digital Whizkids' Microsoft Access 2003: Proficiency in Database Management.* REX Book Store. ISBN 978-971-23-5230-0.
