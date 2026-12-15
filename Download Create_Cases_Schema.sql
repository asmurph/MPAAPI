/* SQL Server 2019+ | Pricing Automation case management schema
   Run in the intended database. Tables are created in dbo.
   Files are stored in CaseFileVersions.FileContent; consider external secure blob
   storage for large files, storing a storage key instead of FileContent.
*/
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

CREATE TABLE dbo.Cases (
    CaseId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Cases PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CaseNumber BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT UQ_Cases_CaseNumber UNIQUE,
    [RequestType] NVARCHAR(100) NULL,
    [Priority] NVARCHAR(50) NULL,
    [WorkType] NVARCHAR(150) NULL,
    [CptHcpcsCode] NVARCHAR(5) NULL,
    [Descriptor] NVARCHAR(MAX) NULL,
    [ParentheticalCptInstruction] NVARCHAR(MAX) NULL,
    [EffectiveDate] DATE NULL,
    [RecordAction] NVARCHAR(50) NULL,
    [RevisionDate] DATE NULL,
    [Jurisdiction] NVARCHAR(50) NULL,
    [State] NVARCHAR(50) NULL,
    [AdditionalStates] NVARCHAR(500) NULL,
    [Locality] NVARCHAR(50) NULL,
    [LOB] NVARCHAR(20) NULL,
    [PricingCategory] NVARCHAR(150) NULL,
    [AttachmentReference] NVARCHAR(2048) NULL,
    [AssignedStaff] NVARCHAR(200) NULL,
    [DueDate] DATE NULL,
    [Status] NVARCHAR(150) NULL,
    [FacilityAllowance] NVARCHAR(3) NULL,
    [NonFacilityAllowance] NVARCHAR(3) NULL,
    [Modifier] NVARCHAR(20) NULL,
    [AdditionalModifiers] NVARCHAR(200) NULL,
    [ComparatorCodes] NVARCHAR(500) NULL,
    [WorkRVU] DECIMAL(18,3) NULL,
    [PERVU] DECIMAL(18,3) NULL,
    [MPRVU] DECIMAL(18,3) NULL,
    [GlobalDays] NVARCHAR(10) NULL,
    [CalculationMethodology] NVARCHAR(MAX) NULL,
    [SpecialInstructions] NVARCHAR(MAX) NULL,
    [DecisionDate] DATE NULL,
    [ApprovalStatus] NVARCHAR(50) NULL,
    [ApproverName] NVARCHAR(200) NULL,
    [ApprovalRationale] NVARCHAR(MAX) NULL,
    [ApprovalDate] DATE NULL,
    [Frequency] NVARCHAR(50) NULL,
    [Revision] NVARCHAR(100) NULL,
    -- Workflow state is distinct from the business Status column above.
    SubmissionStatus NVARCHAR(20) NOT NULL CONSTRAINT DF_Cases_SubmissionStatus DEFAULT N'Draft',
    CreatedBy NVARCHAR(256) NOT NULL,
    CreatedAt DATETIME2(3) NOT NULL CONSTRAINT DF_Cases_CreatedAt DEFAULT SYSUTCDATETIME(),
    UpdatedBy NVARCHAR(256) NULL,
    UpdatedAt DATETIME2(3) NULL,
    SubmittedBy NVARCHAR(256) NULL,
    SubmittedAt DATETIME2(3) NULL,
    CurrentVersion INT NOT NULL CONSTRAINT DF_Cases_CurrentVersion DEFAULT (1),
    RowVersion ROWVERSION NOT NULL,
    CONSTRAINT CK_Cases_SubmissionStatus CHECK (SubmissionStatus IN (N'Draft', N'Submitted')),
    CONSTRAINT CK_Cases_SubmissionConsistency CHECK
      ((SubmissionStatus=N'Draft' AND SubmittedAt IS NULL AND SubmittedBy IS NULL) OR
       (SubmissionStatus=N'Submitted' AND SubmittedAt IS NOT NULL AND SubmittedBy IS NOT NULL)),
    CONSTRAINT CK_Cases_CurrentVersion CHECK (CurrentVersion >= 1),
    CONSTRAINT CK_Cases_CptCode CHECK (CptHcpcsCode IS NULL OR LEN(CptHcpcsCode)=5),
    CONSTRAINT CK_Cases_RevisionDate CHECK (RecordAction <> N'Modify/Update' OR RevisionDate IS NOT NULL),
    CONSTRAINT CK_Cases_Facility CHECK (FacilityAllowance IS NULL OR FacilityAllowance IN (N'Yes',N'No')),
    CONSTRAINT CK_Cases_NonFacility CHECK (NonFacilityAllowance IS NULL OR NonFacilityAllowance IN (N'Yes',N'No'))
);
GO

-- Each version is an immutable full snapshot of all 37 business fields and workflow state.
-- Use JSON_VALUE/OPENJSON to query historical individual fields.
CREATE TABLE dbo.CasesVersions (
    CaseVersionId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CasesVersions PRIMARY KEY,
    CaseId UNIQUEIDENTIFIER NOT NULL,
    VersionNumber INT NOT NULL,
    ChangeType NVARCHAR(30) NOT NULL,
    SnapshotJson NVARCHAR(MAX) NOT NULL,
    ChangeReason NVARCHAR(1000) NULL,
    ChangedBy NVARCHAR(256) NOT NULL,
    ChangedAt DATETIME2(3) NOT NULL CONSTRAINT DF_CasesVersions_ChangedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_CasesVersions_Cases FOREIGN KEY (CaseId) REFERENCES dbo.Cases(CaseId),
    CONSTRAINT UQ_CasesVersions_CaseVersion UNIQUE (CaseId, VersionNumber),
    CONSTRAINT CK_CasesVersions_Json CHECK (ISJSON(SnapshotJson)=1),
    CONSTRAINT CK_CasesVersions_ChangeType CHECK (ChangeType IN (N'Created',N'Updated',N'Submitted'))
);
GO

CREATE TABLE dbo.Attachments (
    AttachmentId UNIQUEIDENTIFIER NOT NULL CONSTRAINT PK_Attachments PRIMARY KEY DEFAULT NEWSEQUENTIALID(),
    CaseId UNIQUEIDENTIFIER NOT NULL,
    OriginalFileName NVARCHAR(260) NOT NULL,
    ContentType NVARCHAR(255) NULL,
    CurrentFileVersion INT NOT NULL CONSTRAINT DF_Attachments_CurrentFileVersion DEFAULT (1),
    UploadedBy NVARCHAR(256) NOT NULL,
    UploadedAt DATETIME2(3) NOT NULL CONSTRAINT DF_Attachments_UploadedAt DEFAULT SYSUTCDATETIME(),
    IsDeleted BIT NOT NULL CONSTRAINT DF_Attachments_IsDeleted DEFAULT (0),
    DeletedBy NVARCHAR(256) NULL,
    DeletedAt DATETIME2(3) NULL,
    CONSTRAINT FK_Attachments_Cases FOREIGN KEY (CaseId) REFERENCES dbo.Cases(CaseId),
    CONSTRAINT CK_Attachments_CurrentFileVersion CHECK (CurrentFileVersion >= 1),
    CONSTRAINT CK_Attachments_DeleteConsistency CHECK
      ((IsDeleted=0 AND DeletedAt IS NULL AND DeletedBy IS NULL) OR
       (IsDeleted=1 AND DeletedAt IS NOT NULL AND DeletedBy IS NOT NULL))
);
GO

-- Every replacement is stored as a new immutable binary version, never overwritten.
CREATE TABLE dbo.CaseFileVersions (
    CaseFileVersionId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaseFileVersions PRIMARY KEY,
    AttachmentId UNIQUEIDENTIFIER NOT NULL,
    FileVersionNumber INT NOT NULL,
    FileName NVARCHAR(260) NOT NULL,
    ContentType NVARCHAR(255) NULL,
    FileSizeBytes BIGINT NOT NULL,
    FileSha256 VARBINARY(32) NOT NULL,
    FileContent VARBINARY(MAX) NOT NULL,
    VersionComment NVARCHAR(1000) NULL,
    UploadedBy NVARCHAR(256) NOT NULL,
    UploadedAt DATETIME2(3) NOT NULL CONSTRAINT DF_CaseFileVersions_UploadedAt DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_CaseFileVersions_Attachments FOREIGN KEY (AttachmentId) REFERENCES dbo.Attachments(AttachmentId),
    CONSTRAINT UQ_CaseFileVersions_AttachmentVersion UNIQUE (AttachmentId, FileVersionNumber),
    CONSTRAINT CK_CaseFileVersions_Size CHECK (FileSizeBytes >= 0 AND FileSizeBytes = DATALENGTH(FileContent))
);
GO

-- Records the initial submission event independently of subsequent case edits.
CREATE TABLE dbo.CaseSubmissionHistory (
    SubmissionEventId BIGINT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CaseSubmissionHistory PRIMARY KEY,
    CaseId UNIQUEIDENTIFIER NOT NULL,
    FromStatus NVARCHAR(20) NOT NULL,
    ToStatus NVARCHAR(20) NOT NULL,
    CaseVersionNumber INT NOT NULL,
    PerformedBy NVARCHAR(256) NOT NULL,
    PerformedAt DATETIME2(3) NOT NULL CONSTRAINT DF_CaseSubmissionHistory_PerformedAt DEFAULT SYSUTCDATETIME(),
    Notes NVARCHAR(1000) NULL,
    CONSTRAINT FK_CaseSubmissionHistory_Cases FOREIGN KEY (CaseId) REFERENCES dbo.Cases(CaseId),
    CONSTRAINT FK_CaseSubmissionHistory_CasesVersions FOREIGN KEY (CaseId, CaseVersionNumber)
      REFERENCES dbo.CasesVersions(CaseId, VersionNumber),
    CONSTRAINT CK_CaseSubmissionHistory_Transition CHECK (FromStatus=N'Draft' AND ToStatus=N'Submitted')
);
GO

CREATE INDEX IX_Cases_SubmissionStatus ON dbo.Cases(SubmissionStatus, CreatedAt);
CREATE INDEX IX_Cases_CptHcpcsCode ON dbo.Cases(CptHcpcsCode);
CREATE INDEX IX_CasesVersions_CaseId ON dbo.CasesVersions(CaseId, ChangedAt DESC);
CREATE INDEX IX_Attachments_CaseId ON dbo.Attachments(CaseId, IsDeleted);
CREATE INDEX IX_CaseSubmissionHistory_CaseId ON dbo.CaseSubmissionHistory(CaseId, PerformedAt DESC);
GO

/* IMPORTANT API WORKFLOW
   1. INSERT dbo.Cases with CreatedBy and SubmissionStatus='Draft'.
   2. INSERT dbo.CasesVersions version 1 (ChangeType='Created') with a full JSON
      snapshot of the inserted Cases row, in the SAME database transaction.
   3. For each edit, lock the Cases row, update fields, increment CurrentVersion,
      then INSERT a CasesVersions row containing the updated full JSON snapshot,
      all in one transaction. Never UPDATE/DELETE history rows.
   4. Submit with dbo.SubmitCase below. The procedure records the transition and
      snapshot atomically; submission is one-way in this baseline schema.
   5. On file upload, insert Attachments and CaseFileVersions version 1 in one
      transaction. On replacement, lock Attachment, increment CurrentFileVersion,
      insert another CaseFileVersions row. Keep all prior versions.
   6. Authenticate/authorize users in your API and enforce permissions in SQL;
      CreatedBy/UploadedBy must be taken from verified identity, not user input.
   7. Validate required business fields before submission in the API or a
      dedicated validation procedure. Drafts deliberately allow NULL fields.
   8. For strict audit enforcement, restrict direct DML permissions and expose
      controlled stored procedures for create/update/upload operations.
*/
GO

CREATE OR ALTER PROCEDURE dbo.SubmitCase
    @CaseId UNIQUEIDENTIFIER,
    @PerformedBy NVARCHAR(256),
    @Notes NVARCHAR(1000) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    IF NULLIF(LTRIM(RTRIM(@PerformedBy)), N'') IS NULL
        THROW 50001, 'PerformedBy is required.', 1;
    BEGIN TRY
        BEGIN TRANSACTION;
        DECLARE @Version INT;
        SELECT @Version=CurrentVersion
        FROM dbo.Cases WITH (UPDLOCK, HOLDLOCK)
        WHERE CaseId=@CaseId AND SubmissionStatus=N'Draft';
        IF @Version IS NULL
            THROW 50002, 'Case not found or already submitted.', 1;

        -- Minimal required-field validation; expand to your business rules.
        IF EXISTS (SELECT 1 FROM dbo.Cases WHERE CaseId=@CaseId AND
          (NULLIF(RequestType,N'') IS NULL OR NULLIF(Priority,N'') IS NULL OR
           NULLIF(WorkType,N'') IS NULL OR NULLIF(CptHcpcsCode,N'') IS NULL OR
           NULLIF(Descriptor,N'') IS NULL OR EffectiveDate IS NULL OR
           NULLIF(RecordAction,N'') IS NULL OR NULLIF(Jurisdiction,N'') IS NULL OR
           NULLIF(LOB,N'') IS NULL OR NULLIF(CalculationMethodology,N'') IS NULL))
            THROW 50003, 'Complete required case fields before submission.', 1;

        UPDATE dbo.Cases SET SubmissionStatus=N'Submitted',
            SubmittedBy=@PerformedBy, SubmittedAt=SYSUTCDATETIME(),
            UpdatedBy=@PerformedBy, UpdatedAt=SYSUTCDATETIME(),
            CurrentVersion=CurrentVersion+1
        WHERE CaseId=@CaseId;
        SET @Version=@Version+1;

        INSERT dbo.CasesVersions (CaseId, VersionNumber, ChangeType, SnapshotJson, ChangeReason, ChangedBy)
        SELECT c.CaseId, @Version, N'Submitted',
            (SELECT c.* FOR JSON PATH, WITHOUT_ARRAY_WRAPPER), @Notes, @PerformedBy
        FROM dbo.Cases AS c WHERE c.CaseId=@CaseId;

        INSERT dbo.CaseSubmissionHistory (CaseId, FromStatus, ToStatus, CaseVersionNumber, PerformedBy, Notes)
        VALUES (@CaseId,N'Draft',N'Submitted',@Version,@PerformedBy,@Notes);
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- Example (after creating a draft and its initial CasesVersions snapshot):
-- EXEC dbo.SubmitCase @CaseId='00000000-0000-0000-0000-000000000000',
--     @PerformedBy=N'user@organization.gov', @Notes=N'Initial submission';
