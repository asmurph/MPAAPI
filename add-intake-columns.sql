SET XACT_ABORT ON;
BEGIN TRANSACTION;

IF COL_LENGTH('dbo.Cases', 'CaseTitle') IS NULL ALTER TABLE dbo.Cases ADD CaseTitle nvarchar(200) NULL;
IF COL_LENGTH('dbo.Cases', 'RequestSource') IS NULL ALTER TABLE dbo.Cases ADD RequestSource nvarchar(100) NULL;
IF COL_LENGTH('dbo.Cases', 'DateReceived') IS NULL ALTER TABLE dbo.Cases ADD DateReceived date NULL;
IF COL_LENGTH('dbo.Cases', 'RequestedBy') IS NULL ALTER TABLE dbo.Cases ADD RequestedBy nvarchar(100) NULL;
IF COL_LENGTH('dbo.Cases', 'CodeMode') IS NULL ALTER TABLE dbo.Cases ADD CodeMode nvarchar(20) NULL;
IF COL_LENGTH('dbo.Cases', 'Manufacturer') IS NULL ALTER TABLE dbo.Cases ADD Manufacturer nvarchar(200) NULL;
IF COL_LENGTH('dbo.Cases', 'ProductName') IS NULL ALTER TABLE dbo.Cases ADD ProductName nvarchar(200) NULL;
IF COL_LENGTH('dbo.Cases', 'SiteOfService') IS NULL ALTER TABLE dbo.Cases ADD SiteOfService nvarchar(50) NULL;
IF COL_LENGTH('dbo.Cases', 'Urgent') IS NULL ALTER TABLE dbo.Cases ADD Urgent bit NULL;
IF COL_LENGTH('dbo.Cases', 'ClinicalJudgment') IS NULL ALTER TABLE dbo.Cases ADD ClinicalJudgment bit NULL;
IF COL_LENGTH('dbo.Cases', 'NovelTechnology') IS NULL ALTER TABLE dbo.Cases ADD NovelTechnology bit NULL;
IF COL_LENGTH('dbo.Cases', 'MethodologyChanges') IS NULL ALTER TABLE dbo.Cases ADD MethodologyChanges bit NULL;
IF COL_LENGTH('dbo.Cases', 'RoutingRationale') IS NULL ALTER TABLE dbo.Cases ADD RoutingRationale nvarchar(2000) NULL;
IF COL_LENGTH('dbo.Cases', 'NotifyTeams') IS NULL ALTER TABLE dbo.Cases ADD NotifyTeams bit NULL;
IF COL_LENGTH('dbo.Cases', 'LockRouting') IS NULL ALTER TABLE dbo.Cases ADD LockRouting bit NULL;
IF COL_LENGTH('dbo.Cases', 'IssueSummary') IS NULL ALTER TABLE dbo.Cases ADD IssueSummary nvarchar(4000) NULL;

IF OBJECT_ID('dbo.CaseWorkPortions', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CaseWorkPortions (
        CaseId uniqueidentifier NOT NULL,
        PortionNumber int NOT NULL,
        AssignedTeam nvarchar(200) NULL,
        DueDate date NULL,
        CONSTRAINT PK_CaseWorkPortions PRIMARY KEY (CaseId, PortionNumber),
        CONSTRAINT FK_CaseWorkPortions_Cases FOREIGN KEY (CaseId) REFERENCES dbo.Cases(CaseId),
        CONSTRAINT CK_CaseWorkPortions_Number CHECK (PortionNumber BETWEEN 1 AND 8)
    );
END;

IF COL_LENGTH('dbo.CaseWorkPortions', 'AssignedStaff') IS NULL
    ALTER TABLE dbo.CaseWorkPortions ADD AssignedStaff nvarchar(200) NULL;

COMMIT TRANSACTION;
