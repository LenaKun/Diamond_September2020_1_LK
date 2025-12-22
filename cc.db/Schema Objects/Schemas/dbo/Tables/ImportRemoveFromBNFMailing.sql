CREATE TABLE [dbo].[ImportRemoveFromBNFMailing](
	[ImportId] [uniqueidentifier] NOT NULL,
	[RowIndex] [int] NOT NULL,
	[ClientId] [int] NULL,
	[FirstName] [dbo].[mediumString] NULL,
	[LastName] [dbo].[mediumString] NULL,
	[BirthDate] [smalldatetime] NULL,
	[AgencyId] [int] NULL
) ON [PRIMARY]
GO
