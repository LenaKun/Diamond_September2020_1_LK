CREATE TABLE [dbo].[RemoveFromBNFMailing](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[ClientId] [int] NOT NULL,
	[FirstName] [dbo].[mediumString] NOT NULL,
	[LastName] [dbo].[mediumString] NOT NULL,
	[BirthDate] [datetime] NULL,
	[AgencyId] [int] NOT NULL,
 CONSTRAINT [PK__RemoveFr__3214EC07AE25E171] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = ON, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, FILLFACTOR = 90) ON [PRIMARY]
) ON [PRIMARY]
GO

