CREATE TABLE [dbo].[EmergencyTypePurposeOfGrant]
(
	[Id] INT NOT NULL identity(1,1) PRIMARY KEY, 
    [TypeId] INT NOT NULL,
	    constraint fk_emergencytypepurposeofgrant_emergencyreporttypes foreign key (TypeId) references dbo.EmergencyReportTypes(Id),
    [PurposeOfGrantId] INT NOT NULL, 
		constraint fk_emergencytypepurposeofgrant_emergencyreportpurposeofgrant foreign key (PurposeOfGrantId) references dbo.EmergencyReportPurposeOfGrant(Id)
		)

go


