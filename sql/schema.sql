USE [master]
GO
/****** Object:  Database [ComputerRentalSystem]    Script Date: 11/7/2020 6:28:48 PM ******/
CREATE DATABASE [ComputerRentalSystem]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'ComputerRentalSystem', FILENAME = N'D:\SQL\MSSQL15.MSSQLSERVER\MSSQL\DATA\ComputerRentalSystem.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'ComputerRentalSystem_log', FILENAME = N'D:\SQL\MSSQL15.MSSQLSERVER\MSSQL\DATA\ComputerRentalSystem_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT
GO
ALTER DATABASE [ComputerRentalSystem] SET COMPATIBILITY_LEVEL = 150
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [ComputerRentalSystem].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [ComputerRentalSystem] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET ARITHABORT OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [ComputerRentalSystem] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [ComputerRentalSystem] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET  DISABLE_BROKER 
GO
ALTER DATABASE [ComputerRentalSystem] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [ComputerRentalSystem] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET RECOVERY FULL 
GO
ALTER DATABASE [ComputerRentalSystem] SET  MULTI_USER 
GO
ALTER DATABASE [ComputerRentalSystem] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [ComputerRentalSystem] SET DB_CHAINING OFF 
GO
ALTER DATABASE [ComputerRentalSystem] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [ComputerRentalSystem] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [ComputerRentalSystem] SET DELAYED_DURABILITY = DISABLED 
GO
EXEC sys.sp_db_vardecimal_storage_format N'ComputerRentalSystem', N'ON'
GO
ALTER DATABASE [ComputerRentalSystem] SET QUERY_STORE = OFF
GO
USE [ComputerRentalSystem]
GO
/****** Object:  UserDefinedFunction [dbo].[MinutesToDuration]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[MinutesToDuration]
(
	@mins INT
)

RETURNS NVARCHAR(30)
AS
BEGIN
	DECLARE @hours NVARCHAR(20)

	SET @hours = 
	CASE WHEN @mins  >= 60 THEN	
		(SELECT CAST((@mins / 60) AS VARCHAR(2)) + 'h' + 
			CASE WHEN (@mins % 60) > 0 THEN
				CAST((@mins % 60) AS VARCHAR(2)) + 'm'
				ELSE
					''
				END)
	ELSE
		CAST((@mins % 60) AS VARCHAR(2)) + 'm'
	END

	-- Return the result of the function
	RETURN @hours

END
GO
/****** Object:  Table [dbo].[Computer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Computer](
	[ComputerID] [int] IDENTITY(1,1) NOT NULL,
	[ComputerName] [varchar](50) NOT NULL,
	[IsAvailable] [bit] NOT NULL,
	[Remarks] [varchar](50) NULL,
 CONSTRAINT [PK_Computer] PRIMARY KEY CLUSTERED 
(
	[ComputerID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[ComputerView]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[ComputerView]
AS
SELECT        ComputerID, ComputerName, IsAvailable, Remarks
FROM            dbo.Computer
GO
/****** Object:  Table [dbo].[ServiceType]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[ServiceType](
	[ServiceTypeID] [int] IDENTITY(1,1) NOT NULL,
	[Description] [varchar](50) NOT NULL,
 CONSTRAINT [PK_ServiceType] PRIMARY KEY CLUSTERED 
(
	[ServiceTypeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Service]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Service](
	[ServiceID] [int] IDENTITY(1,1) NOT NULL,
	[ServiceDate] [datetime] NOT NULL,
	[ServiceTypeID] [int] NOT NULL,
	[PageCount] [int] NOT NULL,
	[CostPerPage] [decimal](4, 2) NOT NULL,
 CONSTRAINT [PK_Service] PRIMARY KEY CLUSTERED 
(
	[ServiceID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[ServiceView]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[ServiceView]
AS
SELECT        dbo.Service.ServiceDate, dbo.ServiceType.Description, dbo.Service.PageCount, dbo.Service.CostPerPage, dbo.Service.CostPerPage * dbo.Service.PageCount AS TotalCost
FROM            dbo.Service INNER JOIN
                         dbo.ServiceType ON dbo.Service.ServiceTypeID = dbo.ServiceType.ServiceTypeID
GO
/****** Object:  Table [dbo].[Renter]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Renter](
	[RenterID] [int] IDENTITY(1,1) NOT NULL,
	[RenterType] [varchar](50) NOT NULL,
	[Discount] [float] NOT NULL,
 CONSTRAINT [PK_UserType] PRIMARY KEY CLUSTERED 
(
	[RenterID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Transaction]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Transaction](
	[TransactionID] [int] IDENTITY(1,1) NOT NULL,
	[RenterID] [int] NOT NULL,
	[ComputerID] [int] NOT NULL,
	[StartTime] [datetime] NOT NULL,
	[EndTime] [datetime] NULL,
	[Remarks] [varchar](50) NULL,
 CONSTRAINT [PK_Transaction] PRIMARY KEY CLUSTERED 
(
	[TransactionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[TransactionView]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE VIEW [dbo].[TransactionView]
AS
SELECT        dbo.Renter.RenterType, dbo.Computer.ComputerName, dbo.[Transaction].StartTime, dbo.[Transaction].EndTime, dbo.MinutesToDuration(DATEDIFF(N, dbo.[Transaction].StartTime, dbo.[Transaction].EndTime)) AS ElapsedTime, 
                         (DATEDIFF(N, dbo.[Transaction].StartTime, dbo.[Transaction].EndTime) * (25.00 / 60.00)) * (1 - dbo.Renter.Discount) AS TotalCost, dbo.[Transaction].Remarks
FROM            dbo.Computer INNER JOIN
                         dbo.[Transaction] ON dbo.Computer.ComputerID = dbo.[Transaction].ComputerID INNER JOIN
                         dbo.Renter ON dbo.[Transaction].RenterID = dbo.Renter.RenterID
GO
ALTER TABLE [dbo].[Service] ADD  CONSTRAINT [DF_Service_ServiceDate]  DEFAULT (getdate()) FOR [ServiceDate]
GO
ALTER TABLE [dbo].[Service]  WITH CHECK ADD  CONSTRAINT [FK_Service_ServiceType] FOREIGN KEY([ServiceTypeID])
REFERENCES [dbo].[ServiceType] ([ServiceTypeID])
GO
ALTER TABLE [dbo].[Service] CHECK CONSTRAINT [FK_Service_ServiceType]
GO
ALTER TABLE [dbo].[Transaction]  WITH CHECK ADD  CONSTRAINT [FK_Transaction_Computer] FOREIGN KEY([ComputerID])
REFERENCES [dbo].[Computer] ([ComputerID])
GO
ALTER TABLE [dbo].[Transaction] CHECK CONSTRAINT [FK_Transaction_Computer]
GO
ALTER TABLE [dbo].[Transaction]  WITH CHECK ADD  CONSTRAINT [FK_Transaction_Renter] FOREIGN KEY([RenterID])
REFERENCES [dbo].[Renter] ([RenterID])
GO
ALTER TABLE [dbo].[Transaction] CHECK CONSTRAINT [FK_Transaction_Renter]
GO
/****** Object:  StoredProcedure [dbo].[AddComputer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[AddComputer]

	@CN varchar(50),
	@IA bit,
	@R  varchar(50)

AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Computer]( ComputerName, IsAvailable,Remarks)
	VALUES (@CN, @IA,@R)
END
GO
/****** Object:  StoredProcedure [dbo].[AddService]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddService]

	@STID  int,
	@PC  int,
	@CPP decimal(4,2)


AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Service]( ServiceTypeID, [PageCount],CostPerPage)
	VALUES ( @STID, @PC, @CPP)
END
GO
/****** Object:  StoredProcedure [dbo].[AddTransaction]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[AddTransaction]

	@RID  int,
	@CID  int,
	@ST datetime,
	@R varchar(50)


AS
BEGIN
	SET NOCOUNT ON;

	INSERT INTO [dbo].[Transaction](RenterID, ComputerID, StartTime, Remarks)
	VALUES ( @RID, @CID, @ST, @R)
END
GO
/****** Object:  StoredProcedure [dbo].[DeleteComputer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DeleteComputer]

	@CID  int

AS
BEGIN
	SET NOCOUNT ON;

	DELETE FROM [dbo].[Computer] 
	WHERE [ComputerID] = @CID
END
GO
/****** Object:  StoredProcedure [dbo].[DisableComputer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[DisableComputer]

	@CID int

AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Computer]
	SET 
		[IsAvailable] =  0

	WHERE [ComputerID] = @CID
END
GO
/****** Object:  StoredProcedure [dbo].[EditComputer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EditComputer]

	@CID int,
	@CN varchar(50),
	@IA bit,
	@R  varchar(50)

AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Computer]
	SET
		[ComputerName] =  @CN,
		[IsAvailable] =   @IA,
		[Remarks] =       @R

	WHERE [ComputerID] = @CID

	
END
GO
/****** Object:  StoredProcedure [dbo].[EditTransaction]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[EditTransaction]

	@TID int,
	@ET datetime = null,
	@R varchar(50)


AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Transaction]
	SET
		[EndTime] = @ET,
		[Remarks] = @R

	WHERE [TransactionID] = @TID
END
GO
/****** Object:  StoredProcedure [dbo].[EnableComputer]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[EnableComputer]

	@CID int

AS
BEGIN
	SET NOCOUNT ON;

	UPDATE [dbo].[Computer]
	SET 
		[IsAvailable] =  1

	WHERE [ComputerID] = @CID
END
GO
/****** Object:  StoredProcedure [dbo].[FilterService]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[FilterService]
	@dt DATE = NULL
AS
BEGIN
	SELECT * FROM [dbo].[ServiceView]
	WHERE @dt IS NULL OR CAST([ServiceDate] AS DATE) = @dt
	ORDER BY CAST([ServiceDate] AS TIME)

END
GO
/****** Object:  StoredProcedure [dbo].[FilterTransaction]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[FilterTransaction]
	@dt DATE = NULL
AS
BEGIN
	SELECT * FROM [dbo].[TransactionView]
	WHERE (@dt IS NULL OR CAST([StartTime] AS DATE) = @dt) AND ([EndTime] IS NOT NULL)
	ORDER BY CAST([StartTime] AS DATE)

END
GO
/****** Object:  StoredProcedure [dbo].[GetComputers]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetComputers]
AS
BEGIN
	SELECT [ComputerID], [ComputerName]
	FROM [dbo].[Computer]
	WHERE [IsAvailable] = 1

END
GO
/****** Object:  StoredProcedure [dbo].[GetRenters]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetRenters]
AS
BEGIN
	SELECT [RenterID], [RenterType]
	FROM [dbo].[Renter]
END
GO
/****** Object:  StoredProcedure [dbo].[GetServiceTypes]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[GetServiceTypes]
AS
BEGIN
	SELECT [ServiceTypeID], [Description]
	FROM [dbo].[ServiceType]

END
GO
/****** Object:  StoredProcedure [dbo].[LoadCurrentTransaction]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[LoadCurrentTransaction]
	@CID int = NULL
AS
BEGIN
	SELECT [t].[TransactionID], [t].[ComputerID], [t].[RenterID], [t].[StartTime], [dbo].[MinutesToDuration](DATEDIFF(N, [t].[StartTime], GetDate())) AS [ElapsedTime]
	FROM [dbo].[Transaction] AS [t]
	INNER JOIN [dbo].[Computer] AS [c]
		ON [t].[ComputerID] = [c].[ComputerID]
	WHERE [c].[ComputerID] = @CID AND [c].[IsAvailable] = 0 AND [t].[EndTime] IS NULL
END
GO
/****** Object:  StoredProcedure [dbo].[ViewTransactionDetails]    Script Date: 11/7/2020 6:28:48 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[ViewTransactionDetails]
	@TID int
AS
BEGIN
	SELECT [a].[ComputerName] AS [Computer Name], 
		   [b].[RenterType] AS [Renter Type], 
		   [c].[StartTime] AS [Start Time], 
		   [c].[EndTime] AS [End Time], 
		   CAST([c].[EndTime] - [c].[StartTime] AS TIME) AS [Elapsed Time], 
		   ((CAST(25 AS FLOAT)/CAST(60 AS FLOAT)) * DATEDIFF(N, [c].[StartTime], [c].[EndTime]) * (1 - [b].[Discount])) AS [Total Cost]
	FROM [dbo].[Transaction] AS [c]
	INNER JOIN [dbo].[Computer] AS [a]
		ON [c].[ComputerID] = [a].[ComputerID]
	INNER JOIN [dbo].[Renter] AS [b]
		ON [c].[RenterID] = [b].[RenterID]
	WHERE [c].[TransactionID] = @TID

END
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Computer"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 213
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 1440
         Alias = 1710
         Table = 1170
         Output = 1425
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ComputerView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ComputerView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[40] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Service"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 150
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "ServiceType"
            Begin Extent = 
               Top = 51
               Left = 412
               Bottom = 147
               Right = 582
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 9
         Width = 284
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 3720
         Alias = 1665
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ServiceView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'ServiceView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPane1', @value=N'[0E232FF0-B466-11cf-A24F-00AA00A3EFFF, 1.00]
Begin DesignProperties = 
   Begin PaneConfigurations = 
      Begin PaneConfiguration = 0
         NumPanes = 4
         Configuration = "(H (1[41] 4[20] 2[20] 3) )"
      End
      Begin PaneConfiguration = 1
         NumPanes = 3
         Configuration = "(H (1 [50] 4 [25] 3))"
      End
      Begin PaneConfiguration = 2
         NumPanes = 3
         Configuration = "(H (1 [50] 2 [25] 3))"
      End
      Begin PaneConfiguration = 3
         NumPanes = 3
         Configuration = "(H (4 [30] 2 [40] 3))"
      End
      Begin PaneConfiguration = 4
         NumPanes = 2
         Configuration = "(H (1 [56] 3))"
      End
      Begin PaneConfiguration = 5
         NumPanes = 2
         Configuration = "(H (2 [66] 3))"
      End
      Begin PaneConfiguration = 6
         NumPanes = 2
         Configuration = "(H (4 [50] 3))"
      End
      Begin PaneConfiguration = 7
         NumPanes = 1
         Configuration = "(V (3))"
      End
      Begin PaneConfiguration = 8
         NumPanes = 3
         Configuration = "(H (1[56] 4[18] 2) )"
      End
      Begin PaneConfiguration = 9
         NumPanes = 2
         Configuration = "(H (1 [75] 4))"
      End
      Begin PaneConfiguration = 10
         NumPanes = 2
         Configuration = "(H (1[66] 2) )"
      End
      Begin PaneConfiguration = 11
         NumPanes = 2
         Configuration = "(H (4 [60] 2))"
      End
      Begin PaneConfiguration = 12
         NumPanes = 1
         Configuration = "(H (1) )"
      End
      Begin PaneConfiguration = 13
         NumPanes = 1
         Configuration = "(V (4))"
      End
      Begin PaneConfiguration = 14
         NumPanes = 1
         Configuration = "(V (2))"
      End
      ActivePaneConfig = 0
   End
   Begin DiagramPane = 
      Begin Origin = 
         Top = 0
         Left = 0
      End
      Begin Tables = 
         Begin Table = "Computer"
            Begin Extent = 
               Top = 93
               Left = 765
               Bottom = 223
               Right = 940
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Transaction"
            Begin Extent = 
               Top = 6
               Left = 38
               Bottom = 136
               Right = 208
            End
            DisplayFlags = 280
            TopColumn = 0
         End
         Begin Table = "Renter"
            Begin Extent = 
               Top = 42
               Left = 69
               Bottom = 155
               Right = 239
            End
            DisplayFlags = 280
            TopColumn = 0
         End
      End
   End
   Begin SQLPane = 
   End
   Begin DataPane = 
      Begin ParameterDefaults = ""
      End
      Begin ColumnWidths = 9
         Width = 284
         Width = 1500
         Width = 1500
         Width = 2430
         Width = 2490
         Width = 2145
         Width = 2475
         Width = 1500
         Width = 1500
      End
   End
   Begin CriteriaPane = 
      Begin ColumnWidths = 11
         Column = 6600
         Alias = 1860
         Table = 1170
         Output = 720
         Append = 1400
         NewValue = 1170
         SortType = 1350
         SortOrder = 1410
         GroupBy = 1350
         Filter = 1350
         Or = 1350
         Or = 1350
         Or = 1350
      End
   End
End
' , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'TransactionView'
GO
EXEC sys.sp_addextendedproperty @name=N'MS_DiagramPaneCount', @value=1 , @level0type=N'SCHEMA',@level0name=N'dbo', @level1type=N'VIEW',@level1name=N'TransactionView'
GO
USE [master]
GO
ALTER DATABASE [ComputerRentalSystem] SET  READ_WRITE 
GO
