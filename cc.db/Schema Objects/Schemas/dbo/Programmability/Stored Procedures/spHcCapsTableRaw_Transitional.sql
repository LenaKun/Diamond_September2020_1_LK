CREATE PROCEDURE [dbo].[spHcCapsTableRaw_Transitional]
	-- Add the parameters for the stored procedure here
	@clientid int,
	@checkPeriodStart date,
	@checkPeriodEnd date,
	@nursingStartDate date
AS
BEGIN
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;

    -- Insert statements for procedure here
	SELECT * FROM dbo.fnHcCapsTableRaw_Transitional(@checkPeriodStart, @checkPeriodEnd, @nursingStartDate )
	where ClientId = @clientid
END

GO



