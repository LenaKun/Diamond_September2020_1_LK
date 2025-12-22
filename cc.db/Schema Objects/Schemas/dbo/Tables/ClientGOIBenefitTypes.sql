CREATE TABLE [dbo].[ClientGOIBenefitTypes]
(
	[ClientId] INT NOT NULL references dbo.Clients(id),
	[GOIBenefitTypeId] int not null references dbo.GOIBenefitTypes(id) on delete cascade,
	constraint PK_ClientGOIBenefitTypes primary key ([ClientId], [GOIBenefitTypeId])
)
