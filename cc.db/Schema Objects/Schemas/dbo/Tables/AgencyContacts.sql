CREATE TABLE [dbo].[AgencyContacts]
(
	[Id] INT NOT NULL PRIMARY KEY identity,
	ClientId int not null references dbo.clients(id) on delete cascade,
	ContactDate date 
		check(contactDate is null or contactDate <= cast(getDate() as date)),
	ReasonForContact nvarchar(255),
	EntryDate datetime not null default(getdate()),
	UserId int not null references dbo.users(id),
	[Filename] varchar(255)
)
