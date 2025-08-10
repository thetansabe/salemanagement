USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Counter_GetNextCode]
(
	@MaCounter nvarchar(50),
	@Key nvarchar(50) output       
 )
 
AS
SET NOCOUNT ON

LayLaiCongTo:

	set @Key = ''
	declare @Sign nvarchar(50), @Suffix int, @nLen SMALLINT, @sudung bit
	SET @Sudung=-1

	if exists (select top 1* from Counter.Counter_ where MaCounter= @MaCounter and Wait=0)
	begin
		update Counter.Counter_ set Wait= 1 where MaCounter= @MaCounter
	
		----------------------------------------------
		--Lấy dữ liệu
		----------------------------------------------
	
		Select @Sign= KyHieu,	@Suffix= SoCuoi , @nLen= ChieuDaiSo, @sudung=SuDung
		from Counter.Counter_ 
		where MaCounter=@MaCounter and Wait=1
	
		if( @Sign is Null )BEGIN
			set @Key = '# Sign is NULL #'
			raisError(N'GetNextCode: không tìm thấy %d',18,1, @MaCounter )
			with SETERROR, LOG
			Return 1
		END
		set @Suffix = @Suffix + 1
	
		----------------------------------------------
		--Ghep cac thanh phan lai de co dang 'KyHieu-SoCuoi'
		----------------------------------------------
		set @Key =  @Sign + right('0000000000' + rtrim(lTrim(str(@Suffix))),@nLen)
		set @Key = replace(@Key,' ','')

		Select * from Counter.Counter_ where MaCounter=@MaCounter
	end
	else 
	begin
		set @Key = '#eVietsoft_Counter_is_Wait#'
		--raisError(N'GetNextCode: Công tơ "%d" đang sử dụng, không được phép lấy',18,1, @MaCongTo )
		--with SETERROR, LOG
		Return 1		
	end

KetThuc:
	return
GO

DECLARE @E VARCHAR(50)
EXEC Counter_GetNextCode 'CK',@E OUTPUT
PRINT @E