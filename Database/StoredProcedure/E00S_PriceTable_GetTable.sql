USE [SaleManagement]
GO

/****** Object:  StoredProcedure [dbo].[E00S_PriceTable_GetTable]    Script Date: 3/16/2023 4:05:44 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure

CREATE PROC [dbo].[E00S_PriceTable_GetTable]
	@PriceID varchar(50) = ''
 
AS
BEGIN
	Select distinct 
		a.PriceID,a.ProdID,b.ProdID2,
		b.ProdName,
		ProdCatName = d.Name,
		a.CurrencyID,
	 	a.UnitID,c.UnitName,a.VAT,
	 	a.Price1,a.Price2,a.Price3, 	
	 	a.Discount,a.DisPayment,b.ProdCat,a.AllowEdit 
	from E00T.PriceTable_Item a
		left outer join E00T.Product b on a.ProdID = b.ProdID
		left outer join E00T.ProductUnit c on a.ProdID = c.ProdID and a.UnitID = c.UnitID
		left outer join E00T.Cat d on b.ProdCat = d.Code and d.Type = 'Prod'
	where 
		(priceid = @PriceID or @PriceID = '')
END
GO


