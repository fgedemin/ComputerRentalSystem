use [ComputerRentalSystem]
go

insert into [dbo].[Renter] ([RenterType], [Discount])
values ('Student', 0.2), ('Faculty', 0.2), ('Walk-in', 0.0)
go

insert into [dbo].[ServiceType] ([Description])
values ('Print'), ('Scan'), ('Photocopy')
go
