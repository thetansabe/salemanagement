USE [SaleManagement]
GO

/****** Object:  StoredProcedure [dbo].[E00S_PriceTable_GetPrice]    Script Date: 3/16/2023 4:02:26 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROC [dbo].[E00S_PriceTable_GetPrice]
	@CustID varchar(50),
	@ProdID varchar(50),
	@UnitID varchar(50)
 
AS
BEGIN
	exec E00S_PriceTable_GetPrice_ByCurrency
	@CustID,
	@ProdID,
	@UnitID,
	'VND'	
END
GO


