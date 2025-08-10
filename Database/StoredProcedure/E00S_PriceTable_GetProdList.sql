USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure

CREATE PROC [dbo].[E00S_PriceTable_GetProdList]
 
AS
BEGIN
	select a.ProdID, a.ProdName, ProdCatName = c.Name, b.UnitID, b.UnitName 
	from E00T.Product a 
		left outer join E00T.ProductUnit b on a.ProdID = b.ProdID
		left outer join E00T.Cat c on a.ProdCat = c.Code and c.[Type] = 'Prod'
	where b.ReportUnit =1 and a.IsUse=1
	order by a.ProdID
END
GO


