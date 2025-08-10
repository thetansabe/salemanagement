USE [SaleManagement]
GO

/****** Object:  StoredProcedure [dbo].[E00S_PriceTable_CheckInvalid]    Script Date: 3/16/2023 9:17:16 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROC [dbo].[E00S_PriceTable_CheckInvalid]
	@PriceID nvarchar(50),
	@TuNgay datetime,
	@DenNgay datetime,
	@ApplyCustKind nvarchar(4000),
	@NoUsed bit,
	@lang nvarchar(50) = 'v'
 
AS
BEGIN
	if @NoUsed = 1
	begin
		select 
			PriceID = '',PriceName = '', AllowEdit = 0, VAT = 0, CreatedBy = 0, ModifiedBy = 0, NoUse = 0,
			PriceDefault = 0, ProdCat = '', PriceNameO = '', PriceNameE = '',
			[Default] = 0, CreatedDate = convert(datetime,null), ModifiedDate = convert(datetime,null),
			FromDate = convert(datetime,null), ToDate = convert(datetime,null), 
			ApplyCustKind = ''
	end
	else
	begin	
		select 
			select 
			a.PriceID, a.PriceName, a.AllowEdit, a.VAT, a.CreatedBy, a.ModifiedBy,
			a.PriceDefault, a.ProdCat , a.PriceNameO , a.PriceNameE,
			a.FromDate, a.ToDate, a.CreatedDate, a.ModifiedDate, a.[Default], a.NoUse,
			ApplyCustKind = case when isnull(a.ApplyCustKind,'') = '' then case when @lang = 'v' then N'Tat ca' else 'All' end else a.ApplyCustKind end
		from E00T.PriceTable_Info a
		where 
			a.NoUse = 0 and
			a.PriceID <> @PriceID 
			and
			(
				CONVERT(nvarchar(50),@TuNgay,112) between CONVERT(nvarchar(50),a.FromDate,112) and CONVERT(nvarchar(50),a.ToDate,112)
				or
				CONVERT(nvarchar(50),@DenNgay,112) between CONVERT(nvarchar(50),a.FromDate,112) and CONVERT(nvarchar(50),a.ToDate,112)
				or
				CONVERT(nvarchar(50),a.FromDate,112) between CONVERT(nvarchar(50),@TuNgay,112) and CONVERT(nvarchar(50),@DenNgay,112)
				or
				CONVERT(nvarchar(50),a.ToDate,112) between CONVERT(nvarchar(50),@TuNgay,112) and CONVERT(nvarchar(50),@DenNgay,112)
			) 
			and
			(
				ISNULL(@ApplyCustKind,'') = ''
				or
				ISNULL(a.ApplyCustKind,'') = ''
				or
				exists
				(
					select top 1 * 
					from dbo.E00F_StringToTable(@ApplyCustKind) aa
					where a.ApplyCustKind like N'%,' + aa.[Key] + ',%'
				)	
			)
	end
END

GO


