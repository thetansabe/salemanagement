USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Counter_GetCounter]
(
	@MaCounter nvarchar(50),
	@Key nvarchar(50) output       
 )
 
AS
SET NOCOUNT ON
	set @Key = ''
	
	--Neu ky dang mo
	declare @Sign nvarchar(50), @Suffix int, @nLen smallInt

	Select @Sign= KyHieu,	@Suffix= SoCuoi , @nLen= ChieuDaiSo
	from Counter.Counter_ 
	where MaCounter=@MaCounter

	if( @Sign is Null )BEGIN
		set @Key = '# Sign is NULL #'
		raisError(N'GetNextCode: không tìm thấy %d',18,1, @MaCounter )
		with SETERROR, LOG
		Return 1
	END
	set @Suffix = @Suffix + 1

		--Ghep cac thanh phan lai de co dang 'KyHieu-Thang-Nam-SoCuoi'
	set @Key =  @Sign + right('0000000000' + rtrim(lTrim(str(@Suffix))),@nLen)
	set @Key = replace(@Key,' ','')

	select * from Counter.Counter_
KetThuc:
	return
GO

DECLARE @T VARCHAR(50)
EXEC Counter_GetCounter 'CK',@T OUTPUT
PRINT @T


