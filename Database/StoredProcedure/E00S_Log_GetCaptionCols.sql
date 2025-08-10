USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE procedure [dbo].[E00S_Log_GetCaptionCols]
	@Type nvarchar(50),
	@DT nvarchar(50)
as
BEGIN
	declare @TableName nvarchar(100)
	Create table #LogCaptionCols (ColName nvarchar(50), Caption nvarchar(1000), Format nvarchar(50), Width float)
	
	insert into #LogCaptionCols values ('DateLog',N'Ngày giờ',N'dd/MM/yyyy HH:mm:ss',135)
	insert into #LogCaptionCols values ('ActionLog',N'Thực hiện',N'',80)
	insert into #LogCaptionCols values ('UserLog',N'Người dùng',N'',80)
	insert into #LogCaptionCols values ('HostLog',N'Host',N'',80)
	
	select * from #LogCaptionCols
	
	drop table #LogCaptionCols
END



GO


