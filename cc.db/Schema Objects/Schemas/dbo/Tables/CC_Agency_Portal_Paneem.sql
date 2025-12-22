CREATE TABLE [dbo].[CC_Agency_Portal_Paneem](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[client_id] [int] NULL,
	[NAME_FIRST] [nvarchar](50) NULL,
	[NAME_LAST] [nvarchar](50) NULL,
	[Paneem_Status] [nvarchar](150) NULL,
	[ADD_POSTCODE] [nvarchar](10) NULL,
	[Claim_type] [nvarchar](50) NULL,
 CONSTRAINT [PK_CC_Agency_Portal_Paneem] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

GO