CREATE PROCEDURE [dbo].[ImportRemoveFromBNFMailingCancelProc]
	@ImportId uniqueidentifier
AS
	
	delete i
	from ImportRemoveFromBNFMailing as i
	where i.ImportId = @ImportId

	select @@ROWCOUNT
RETURN 0
GO
