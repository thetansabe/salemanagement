USE [SaleManagement]
GO

/****** Object:  StoredProcedure [dbo].[E00S_PriceTable_GetList]    Script Date: 3/16/2023 9:38:09 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[E00S_PriceTable_GetList]
	@FromDate datetime,
	@ToDate datetime,
	@PriceID nvarchar(50) = '',
	@PriceName nvarchar(50) = '',	
	@Lang nvarchar(50) = ''
 
AS
BEGIN
	select a.* 
	from E00T.PriceTable_Info a
	where
		(a.PriceID like '%' + @PriceID + '%' or @PriceID = '') and
		(a.PriceName like '%' + @PriceName + '%' or @PriceName = '') and
		(
			(convert(nvarchar(50),@FromDate,112) between convert(nvarchar(50),a.FromDate,112) and convert(nvarchar(50),a.ToDate,112))
			or
			(convert(nvarchar(50),@ToDate,112) between convert(nvarchar(50),a.FromDate,112) and convert(nvarchar(50),a.ToDate,112))
		)
END
GO


