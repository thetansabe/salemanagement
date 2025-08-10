USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Counter_TraCo] 
(
	@MaCounter nvarchar(50)
)
 
AS
	update Counter.Counter_ set Wait=0
	where MaCounter=@MaCounter


GO

exec Counter_TraCo @MaCounter = 'DMKH'


