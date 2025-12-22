CREATE PROCEDURE [dbo].[ImportRemoveFromBNFMailingProc]
	@ImportId uniqueidentifier,
	@userId int
AS
	

	declare @t table(ClientId int, FirstName [dbo].[mediumString], LastName [dbo].[mediumString], BirthDate datetime,  AgencyId int);

	merge RemoveFromBNFMailing as t

	using (
		
		select ClientId, FirstName, LastName, BirthDate, AgencyId 
		from ImportRemoveFromBNFMailing
		where ImportId = @ImportId
		
	)as s on t.ClientId = s.ClientId

	when matched and isnull(s.ClientId,0) <> isnull(t.ClientId,0) then
		update set	ClientId = s.ClientId,
					FirstName = s.FirstName,
					LastName = s.LastName,
					BirthDate = s.BirthDate,
					AgencyId = s.AgencyId
	--

	--when not matched by target and source.clientid is not null then

	when not matched by target then 
		insert (ClientId, FirstName, LastName, BirthDate,  AgencyId )
		values (s.ClientId, s.FirstName, s.LastName, s.BirthDate,  s.AgencyId )
	output s.ClientId, s.FirstName, s.LastName, s.BirthDate, s.AgencyId into @t;


	delete
	from ImportRemoveFromBNFMailing 
	where ImportId = @ImportId;
--
	--delete from Imports where Id = @ImportId

	

--	exec dbo.ImportGovHcHoursCancelProc @importid

	select @@ROWCOUNT
RETURN 0
GO
