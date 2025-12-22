CREATE TRIGGER [dbo].[UnmetNeedsTrigger]
	ON [dbo].[UnmetNeeds]
	
	FOR  INSERT
	AS
	
--IF @@ROWCOUNT = 1 

BEGIN

if (Select Count(*) From inserted) > 0 and (Select Count(*) From deleted) = 0 --create
		begin
		   insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
			select 'UnmetNeedsStartDate', i.StartDate, i.ClientId, 'UnmetNeeds', i.UpdatedAt, i.UpdatedBy from inserted as i
			
			insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
			select 'UnmetNeedsHours', i.[WeeklyHours], i.ClientId, 'UnmetNeeds', i.UpdatedAt, i.UpdatedBy from inserted as i
			
		end

--insert into dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)
--select 'UnmetNeedsStartDateImport', u.StartDate, u.ClientId, 'UnmetNeeds', u.UpdatedAt, u.UpdatedBy  from UnmetNeeds u where cast(u.UpdatedAt as date) = cast(GETDATE() as date)
--values ('UnmetNeedsStartDateImport', '2023-05-15', 15842, 'UnmetNeeds', '2023-05-16', 8530)

-- insert  dbo.History(FieldName, NewValue, ReferenceId, TableName, UpdateDate, UpdatedBy)

--select 'UnmetNeedsStartDateImport', '2023-05-01', i.ClientId, 'UnmetNeeds', '2023-05-16', 8530 from inserted i 
--where  --inserted as i 
END
	--BEGIN