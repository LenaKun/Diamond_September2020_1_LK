CREATE TRIGGER [dbo].[UnmetNeedsTriggerInsertImport]
	ON [dbo].[UnmetNeeds]

	After Update AS 
	set nocount on
	
--IF @@ROWCOUNT = 1 

BEGIN

insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
select 'UnmetNeedsStartDateImport', u.StartDate, u.ClientId, 'UnmetNeeds', u.UpdatedAt, u.UpdatedBy  from UnmetNeeds u where cast(u.UpdatedAt as date) = cast(GETDATE() as date)
insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
select 'UnmetNeedsHoursImport', u.WeeklyHours, u.ClientId, 'UnmetNeeds', u.UpdatedAt, u.UpdatedBy  from UnmetNeeds u where cast(u.UpdatedAt as date) = cast(GETDATE() as date)
--values ('UnmetNeedsStartDateImport', '2023-05-15', 15842, 'UnmetNeeds', '2023-05-16', 8530)

-- insert  dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)

--select 'UnmetNeedsStartDateImport', '2023-05-01', i.ClientId, 'UnmetNeeds', '2023-05-16', 8530 from inserted i 
--where  --inserted as i 
END
	--BEGIN
	--SET NOCOUNT ON

--		if (Select Count(*) From inserted) > 0 and (Select Count(*) From deleted) = 0 --create
--		begin
--		   insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
--			select 'UnmetNeedsStartDate', i.StartDate, i.ClientId, 'UnmetNeeds', i.UpdatedAt, i.UpdatedBy from inserted as i
			
--			insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
--			select 'UnmetNeedsHours', i.[WeeklyHours], i.ClientId, 'UnmetNeeds', i.UpdatedAt, i.UpdatedBy from inserted as i
			
--		end
	--END
----ELSE
--BEGIN
--		   insert into dbo.History(TableName, UpdateDate, UpdatedBy)
--		   select 'UnmetNeeds', GetDATE(), 'Import' from inserted as i
--END