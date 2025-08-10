USE [SaleManagement]
GO

/****** Object:  UserDefinedFunction [dbo].[E00F_StringToTable]    Script Date: 3/16/2023 9:29:59 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE FUNCTION [dbo].[E00F_StringToTable] (@Chuoi nvarchar(4000))
RETURNS 
	@RT TABLE([Key] nvarchar(30))
 
AS
BEGIN
	Declare @Table Table(TK nvarchar(30))
	Declare	@Tk nvarchar(30)
	Declare	@Pos int, @len int

	Set @Pos = 0
	Set @Pos = CHARINDEX(',',@Chuoi)
	Set @Len = LEN(@Chuoi)
	Set @Chuoi = LTRIM(RTRIM(@Chuoi))

While @Pos<>0 
	Begin
		Set @Pos = CHARINDEX(',',@Chuoi)
		set @TK = LEFT(@Chuoi,@Pos-1)
		set @TK = LTRIM(RTRIM(@TK))

		Insert into @Table values(@TK)
		
		Set @Chuoi = RIGHT(@Chuoi,@Len-@Pos)
		Set @Chuoi = LTRIM(RTRIM(@Chuoi))
		Set @Pos = CHARINDEX(',',@Chuoi)
		Set @Len = LEN(@Chuoi)
	End
insert into @Table values(@Chuoi)
Insert @RT select * from @Table
Return 
END

GO


