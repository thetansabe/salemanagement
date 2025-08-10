USE [SaleManagement]
GO

/****** Object:  StoredProcedure [dbo].[CongTo_TangSoCuoi]    Script Date: 3/9/2023 7:52:35 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[Counter_TangSoCuoi] 
(
	@MaCounter nvarchar(50)
)
 
AS
	if not exists(select  top 1 * from Counter.Counter_ where MaCounter=@MaCounter)  BEGIN
		raisError(N'Counter_TangSoCuoi: không tìm thấy counter:  %d',18,1, @MaCounter )		
		Return -1
	END
	
	update Counter.Counter_ set SoCuoi=SoCuoi+1 , Wait=0
	where MaCounter = @MaCounter
	
	select * from Counter.Counter_

GO

EXEC Counter_TangSoCuoi 'CK'


