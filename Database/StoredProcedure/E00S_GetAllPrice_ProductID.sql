USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[E00S_GetAllPrice_ProductID]
	@ProdID varchar(50),
	@UnitID varchar(50),
	@Lang varchar(1) = 'v'
 
AS
BEGIN
	select 
		ProdID = @ProdID,
		info.PriceID,
		PriceName = (select top 1 case 
						when @Lang = 'v' then PriceName
						when @Lang = 'e' then PriceNameE
						when @Lang = 'o' then PriceNameO
					  end
			     from E00T.PriceTable_Info where PriceID = info.PriceID),
		Price = (select top 1 case 
						when (select PriceDefault from E00T.PriceTable_Info where PriceID = info.PriceID) = 'Price1' then Price1
						when (select PriceDefault from E00T.PriceTable_Info where PriceID = info.PriceID) = 'Price2' then Price2
						when (select PriceDefault from E00T.PriceTable_Info where PriceID = info.PriceID) = 'Price3' then Price3
					end
			 from E00T.PriceTable_Item where PriceID = info.PriceID and ProdID = @ProdID and UnitID = @UnitID),
		Discount,	DiscPayment = DisPayment
	from E00T.PriceTable_Info info
		left outer join E00T.PriceTable_Item item on info.PriceID = item.PriceID
	where 
		item.ProdID = @ProdID and
		item.UnitID = @UnitID and
		NoUse = 0
END
GO