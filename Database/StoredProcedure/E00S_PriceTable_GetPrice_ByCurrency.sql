USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROC [dbo].[E00S_PriceTable_GetPrice_ByCurrency]
	@CustID varchar(50),
	@ProdID varchar(50),
	@UnitID varchar(50),
	@CurrencyID varchar(50)
 
AS
BEGIN
	Declare @CustomerKind nvarchar(50)
	set @CustomerKind = isnull((select top 1 PartnerKind from E00T.Partner where PartnerCode = @CustID),'')

	select top 1
		item.*
	--into #E00S_PriceTable_GetPrice_ByCurrency
	from E00T.PriceTable_Item item
		left outer join E00T.PriceTable_Info info on item.PriceID = info.PriceID
	where 
		item.ProdID = @ProdID and item.UnitID = @UnitID and
		item.CurrencyID = @CurrencyID 
		and
		(isnull(info.ApplyCustKind,'') = '' or isnull(info.ApplyCustKind,'') like N'%;' + @CustomerKind + ';%') 
		and
		Convert(nvarchar(50),getdate(),112) between Convert(nvarchar(50),info.FromDate,112) and Convert(nvarchar(50),info.ToDate,112)	

	--if not exists (select top 1 * from #E00S_PriceTable_GetPrice_ByCurrency)
	--insert into #E00S_PriceTable_GetPrice_ByCurrency values
	--(@ProdID,@UnitID,@CurrencyID,0,0,0,0,0,0,0,0,'00000000-0000-0000-0000-000000000000')

	--select * from #E00S_PriceTable_GetPrice_ByCurrency

	--drop table #E00S_PriceTable_GetPrice_ByCurrency
END

--item.ProdID,		
--		item.UnitID,
--		item.CurrencyID,
--		item.Price1,		
--		Price2 = item.Price1,
--		Price3 = item.Price1,		
--		item.Discount,
--		item.VAT,
--		item.DisPayment,	
--		item.AllowEdit,
--		PriceDefault = item.Price1,	
--		item.PriceID


