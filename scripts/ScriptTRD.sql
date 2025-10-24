IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'PathInitialValue' AND TABLE_NAME = 'TrdVersions')
BEGIN
	ALTER TABLE [dbo].TrdVersions ADD PathInitialValue nvarchar(max) NULL
END

IF NOT EXISTS (
    SELECT * 
    FROM INFORMATION_SCHEMA.COLUMNS 
    WHERE COLUMN_NAME = 'DateModifiedToEdit' AND TABLE_NAME = 'TrdVersions'
)
BEGIN
    ALTER TABLE [dbo].[TrdVersions] 
    ADD [DateModifiedToEdit] DATETIME NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'XmlTrdInitialValue' AND TABLE_NAME = 'TrdVersions')
BEGIN
	ALTER TABLE [dbo].TrdVersions ADD XmlTrdInitialValue xml NULL
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'PathInitialValue' AND TABLE_NAME = 'TrdVersions')
BEGIN
    ALTER TABLE [dbo].TrdVersions DROP COLUMN PathInitialValue
END


--------------------
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.tables WHERE table_name = 'Trdvalues' AND table_schema = 'dbo')
BEGIN
    PRINT N'Creating [dbo].[Trdvalues]'
    CREATE TABLE [dbo].[Trdvalues] (
        [Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
        [XmlTrd] [xml] NULL,
        [DateCreated] [datetime] NOT NULL,
        [DateModified] [datetime] NOT NULL DEFAULT GETDATE(),
		[Entity] nvarchar(255),
        [TrdVersionsId] [uniqueidentifier] NOT NULL,
        CONSTRAINT [FK_Trdvalues_TrdVersions] FOREIGN KEY ([TrdVersionsId]) REFERENCES [TrdVersions]([Id])
    );
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='Documents' AND COLUMN_NAME ='EntyTypeTrd')
BEGIN
	  ALTER TABLE [dbo].[Documents] ADD [EntyTypeTrd] UNIQUEIDENTIFIER NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='CaseFolders' AND COLUMN_NAME ='EntyTypeTrd')
BEGIN
	  ALTER TABLE [dbo].[CaseFolders] ADD [EntyTypeTrd] UNIQUEIDENTIFIER NULL;
END

If  NOT EXISTS( SELECT * FROM INFORMATION_SCHEMA.TABLES where TABLE_NAME ='TrdPermission')
BEGIN
	CREATE TABLE [dbo].[TrdPermission](
	[Id] UNIQUEIDENTIFIER not null ,
	[Code] NVARCHAR (255) not null,
	[State] NVARCHAR (255) not null,
	[DateCreated] DateTime  not null,
	[Entity] NVARCHAR (255) not null,
	[ContentId] UNIQUEIDENTIFIER not null,
	[RecalculatePermission]  BIT not null,
	[Trd] UNIQUEIDENTIFIER not null,)
END

/*Eliminamos las columnas creadas anteriormente*/
IF EXISTS ( SELECT *  FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_NAME = 'Documents'  AND COLUMN_NAME = 'EntyTypeTrd')
BEGIN
    ALTER TABLE Documents
    DROP COLUMN EntyTypeTrd;
END

IF EXISTS ( SELECT *  FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_NAME = 'CaseFolders'  AND COLUMN_NAME = 'EntyTypeTrd')
BEGIN
    ALTER TABLE CaseFolders
    DROP COLUMN EntyTypeTrd;
END



IF EXISTS ( SELECT *  FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_NAME = 'StaticContents'  AND COLUMN_NAME = 'TrdVersionId')
BEGIN
    ALTER TABLE StaticContents
    DROP COLUMN TrdVersionId;
END


IF EXISTS ( SELECT *  FROM INFORMATION_SCHEMA.COLUMNS  WHERE TABLE_NAME = 'EntityTypes'  AND COLUMN_NAME = 'TrdVersionId')
BEGIN
    ALTER TABLE EntityTypes
    DROP COLUMN TrdVersionId;
END



IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='Documents' AND COLUMN_NAME ='TrdEntityType')
BEGIN
	  ALTER TABLE [dbo].[Documents] ADD [TrdEntityType] UNIQUEIDENTIFIER NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='CaseFolders' AND COLUMN_NAME ='TrdEntityType')
BEGIN
	  ALTER TABLE [dbo].[CaseFolders] ADD [TrdEntityType] UNIQUEIDENTIFIER NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='StaticContents' AND COLUMN_NAME ='TrdVersionId')
BEGIN
	  ALTER TABLE [dbo].[StaticContents] ADD [TrdVersionId] UNIQUEIDENTIFIER NOT NULL  DEFAULT '00000000-0000-0000-0000-000000000000';
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='EntityTypes' AND COLUMN_NAME ='TrdVersionId')
BEGIN
	  ALTER TABLE [dbo].[EntityTypes] ADD [TrdVersionId] UNIQUEIDENTIFIER NOT NULL  DEFAULT '00000000-0000-0000-0000-000000000000';
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'StaticContents' AND COLUMN_NAME = 'TrdVersionId')
BEGIN
    UPDATE [dbo].[StaticContents] 
    SET [TrdVersionId] = trdV.Id
    FROM [dbo].[StaticContents] s INNER JOIN Documents d ON s.Id=d.documentId
    , (SELECT TOP 1 [Id] FROM [dbo].[TrdVersions] WHERE [IsActive]=1 AND [IsValid]=1) trdV
    WHERE s.[TrdVersionId] = '00000000-0000-0000-0000-000000000000'

    UPDATE [dbo].[StaticContents] 
    SET [TrdVersionId] = trdV.Id
    FROM [dbo].[StaticContents] s INNER JOIN CaseFolders c ON s.Id=c.caseFolderId
    , (SELECT TOP 1 [Id] FROM [dbo].[TrdVersions] WHERE [IsActive]=1 AND [IsValid]=1) trdV
    WHERE s.[TrdVersionId] = '00000000-0000-0000-0000-000000000000'

    UPDATE [dbo].[StaticContents] 
    SET [TrdVersionId] = trdV.Id
    FROM [dbo].[StaticContents] s INNER JOIN Organizations o ON s.Id=o.contentId
    , (SELECT TOP 1 [Id] FROM [dbo].[TrdVersions] WHERE [IsActive]=1 AND [IsValid]=1) trdV
    WHERE s.[TrdVersionId] = '00000000-0000-0000-0000-000000000000'

    UPDATE [dbo].[StaticContents] 
    SET [TrdVersionId] = trdV.Id
    FROM [dbo].[StaticContents] s INNER JOIN Folders f ON s.Id=f.folderId
    , (SELECT TOP 1 [Id] FROM [dbo].[TrdVersions] WHERE [IsActive]=1 AND [IsValid]=1) trdV
    WHERE s.[TrdVersionId] = '00000000-0000-0000-0000-000000000000'
	
	UPDATE [dbo].[EntityTypes] 
    SET [TrdVersionId] = trdV.Id
    FROM [dbo].[EntityTypes] e, (SELECT TOP 1 [Id] FROM [dbo].[TrdVersions] WHERE [IsActive]=1 AND [IsValid]=1) trdV
    WHERE e.[TrdVersionId] = '00000000-0000-0000-0000-000000000000' AND e.type IN ('document', 'caseFolder', 'folder')
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Documents' AND COLUMN_NAME = 'TrdEntityType')
BEGIN
    UPDATE [dbo].[CaseFolders] 
    SET [TrdEntityType] = [EntityTypeId]
    WHERE [TrdEntityType] = '00000000-0000-0000-0000-000000000000' AND [EntityTypeId] IS NOT NULL AND [EntityTypeId] <> '00000000-0000-0000-0000-000000000000'
END

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE  TABLE_NAME = 'Documents' AND COLUMN_NAME = 'TrdEntityType')
BEGIN
    UPDATE [dbo].[Documents] 
    SET [TrdEntityType] = [documentTypeId]
    WHERE [TrdEntityType] = '00000000-0000-0000-0000-000000000000' AND [documentTypeId] IS NOT NULL AND [documentTypeId] <> '00000000-0000-0000-0000-000000000000'
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'XmlTrdInitialDescription' AND TABLE_NAME = 'TrdVersions')
BEGIN
	ALTER TABLE [dbo].TrdVersions ADD XmlTrdInitialDescription nvarchar(MAX) NULL
END

/*Script para homologar Eventlog a entero funciona con version de abox TRD 1816 (Modificar el script a su base de datos) 


USE [TMSATRD2]
GO

-- Renombrar el nombre de la tabla
EXEC sp_rename 'EventLog', 'EventLogOLD';

-- Renombrar la llave primaria
EXEC sp_rename 'EventLogOLD.PK_EventLog', 'PK_EventLogOLD';

-- Renombrar un índice
EXEC sp_rename 'EventLogOLD.IX_EventLog_Date', 'IX_EventLogOLD_Date', 'INDEX';
EXEC sp_rename 'EventLogOLD.IX_MAN_EventLog_TargetId', 'IX_MAN_EventLogOLD_TargetId', 'INDEX';


SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[EventLog](
	[id] [bigint] IDENTITY(1,1) NOT NULL,
	[userName] [nvarchar](255) NOT NULL,
	[action] [nvarchar](255) NOT NULL,
	[date] [datetime] NOT NULL,
	[IP] [nvarchar](255) NULL,
	[target] [nvarchar](255) NOT NULL,
	[targetName] [nvarchar](255) NOT NULL,
	[TargetId] [uniqueidentifier] NOT NULL,
	[module] [nvarchar](255) NOT NULL,
	[description] [nvarchar](max) NULL,
	[parameters] [nvarchar](max) NULL,
 CONSTRAINT [PK_EventLog] PRIMARY KEY CLUSTERED 
(
	[id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MAN_EventLog_TargetId] ON [dbo].[EventLog]
(	[TargetId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_EventLog_Date] ON [dbo].[EventLog]
(	[date] DESC
)INCLUDE(TargetId, userName)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

INSERT INTO [dbo].[EventLog]
           ([userName]
           ,[action]
           ,[date]
           ,[IP]
           ,[target]
           ,[targetName]
           ,[TargetId]
           ,[module]
           ,[description]
           ,[parameters])

SELECT     [userName]
           ,[action]
           ,[date]
           ,[IP]
           ,[target]
           ,[targetName]
           ,[TargetId]
           ,[module]
           ,[description]
           ,[parameters]
FROM [dbo].[EventLogOLD]
ORDER BY [date] 
GO

/*Ejecutar cuando el proceso haya finalizado correctamente
	IF( (SELECT COUNT(*) FROM [prod].[dbo].[EventLog] GROUP BY Id  HAVING MAX(Id)
	IN (SELECT COUNT(*) FROM [dbo].[EventLogOLD])) = 1 )
		DROP TABLE [dbo].[EventLogOLD]
	ELSE
		PRINT 'No se puede eliminar la tabla EventLogOLD porque no se pasaron todos los registros a EventLog.'
*/
		
CREATE NONCLUSTERED INDEX [IX_MAN_sentdate] ON [dbo].[MessageLog]
(
	sentdate DESC
)INCLUDE([sender],[recipient],[transport],[status],[subject],[IdContent])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MAN_Date] ON [dbo].[AccessLog]
(
	Date DESC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'LoadignInputTrd' AND TABLE_NAME = 'TrdVersions')
BEGIN
    ALTER TABLE [dbo].TrdVersions 
    ADD LoadignInputTrd bit NOT NULL CONSTRAINT DF_LoadignInputTrd DEFAULT 0;
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AllowEditTrd' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [EntityTypes] ADD AllowEditTrd  VARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AllowEditTrd' AND TABLE_NAME = 'Folders')
BEGIN
	ALTER TABLE [Folders] ADD AllowEditTrd  VARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AllowEditTrd' AND TABLE_NAME = 'Organizations')
BEGIN
	ALTER TABLE [Organizations] ADD AllowEditTrd  VARCHAR(255) NULL;
END

