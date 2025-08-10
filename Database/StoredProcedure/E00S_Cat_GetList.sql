USE [SaleManagement]
GO

SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

-- Stored Procedure

Create proc [dbo].[E00S_Cat_GetList]
	@type varchar(50)
AS
BEGIN
	SELECT *
	FROM E00T.Cat a
	WHERE (a.[type] = @type OR @type = '')
END

GO