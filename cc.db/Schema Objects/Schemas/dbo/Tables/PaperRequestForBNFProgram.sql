CREATE TABLE [dbo].[PaperRequestForBNFProgram]
(
	Id				int IDENTITY (1, 1) NOT NULL  primary key,
	[RegistrationNumber] [int] NOT NULL,
	[FirstName] [dbo].[mediumString]  NOT NULL,
	[LastName] [dbo].[mediumString]  NOT NULL,
	[BirthDate] [datetime] NOT NULL,
	[DateOfRequest]  datetime not null default(getdate()), 
    [BirthDateMonth] INT NULL, 
    [BirthDateDate] INT NULL, 
    [BirthDateYear] INT NULL, 
    [Language] NCHAR(25) NULL
)
GO