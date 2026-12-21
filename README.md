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
- Visual Studio 2019 or later
- .NET Framework 4.8 Developer Pack
- Microsoft SQL Server

### Installation
1. Run `schema.sql` to create the database.
2. Run `seed.sql` to populate the default renter types and printing services.
3. Open `CRS.sln` in Visual Studio
4. Restore NuGet packages.
5. Set `CRS.Client` as the startup project and run the application.
> [!NOTE]
> Application connects to `localhost` by default. If you're using a different SQL Server instance, update the connection strings in `CRS.Client/App.config` and `CRS.Core/App.Config`. You may also need to adjust the database file paths in `schema.sql` before running it.

## Database Design

### Database Diagram
![db-diagram](assets/db-diagram.png)
### Entity Framework Model
![ef-model](assets/ef-model.png)
## Limitations
- The hourly rental rate is fixed at 25 per hour and cannot be changed in the app.
- The application does not support user accounts, logins, or access restrictions.
- Payments are simulated.
- Computers with past rental history cannot be deleted.
- Printing services may accept invalid amounts (like zero or negative numbers) and cap the price per page at 99.99.
- Very long rental sessions do not display their full elapsed time on the receipt, and will round up the displayed hours.

## Background
Originally developed on November 7, 2020, as a school project inspired by the *My Simple CRS* exercise in *Digital Whizkids' Microsoft Access 2003: Proficiency in Database Management*.

The original exercise was designed for Microsoft Access 2003. This implementation adapts the concept into a standalone desktop application.

**Reference**: Innovative Training Works, Inc. *Digital Whizkids' Microsoft Access 2003: Proficiency in Database Management.* REX Book Store. ISBN 978-971-23-5230-0.
