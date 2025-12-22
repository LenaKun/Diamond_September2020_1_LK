CREATE TABLE [dbo].[BNFNewClientRequest]
(
	Id				int IDENTITY (1, 1) NOT NULL  primary key,
	[RegistrationNumber] [int] NOT NULL,
	[FirstName] [dbo].[mediumString] NOT NULL,
	[LastName] [dbo].[mediumString] NOT NULL,
	[BirthDate] DATE NOT NULL,
	[DateOfRequest]  datetime not null default(getdate()), 
    [BirthDateMonth] INT NULL, 
    [BirthDateDay] INT NULL, 
    [BirthDateYear] INT NULL
)
