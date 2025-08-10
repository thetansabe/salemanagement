USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


CREATE PROC [dbo].[E00S_PriceTable_GetCodeNameBangGia]
	@lang varchar(1)
 
AS
BEGIN
	if isnull(@lang,'')='' set @lang='v'

	select * into #E00S_PriceTable_GetCodeNameBangGia from
	(
	select top 100 percent
		Code=PriceID,
		Name=	case when @lang='v' then
				isnull(PriceName,'')
			else
				case when @lang='e' then
					isnull(PriceNameE,'')
				else
					case when @lang='o' then
						isnull(PriceNameO,'')
					else
						isnull(PriceName,'')
					end
				end
			end
	from 
		E00T.PriceTable_Info 
	order by  
		[Default] desc
	) a

	if ((select count(*) from #E00S_PriceTable_GetCodeNameBangGia)<2)
	begin
		select * from #E00S_PriceTable_GetCodeNameBangGia
		union all
		select Code=convert(nvarchar(50),''),Name=convert(nvarchar(50),'')
	end
	else
	begin
		select * from #E00S_PriceTable_GetCodeNameBangGia
	end

	drop table #E00S_PriceTable_GetCodeNameBangGia

END
GO


