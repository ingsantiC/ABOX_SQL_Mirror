
/*
*********-----------------------------------------------*********
|																|
|		    © 2000-2015 Adapting S.L. All rights reserved. 		|
|																|
*********-----------------------------------------------*********
*/

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

/*
================================
ESQUEMA - Abox v2.3.3 (rev1562)
================================
*/
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'CaseFolderElements' AND column_name = 'Code')
BEGIN
	ALTER TABLE [dbo].[CaseFolderElements] DROP
	CONSTRAINT [FKAC03BDD2B077066E],
	CONSTRAINT [FKAC03BDD2734A788D]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[CaseFolderHolders] DROP
	CONSTRAINT [FK8437BB27D4387448]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Rebuilding [dbo].[CaseFolderElements]'
	CREATE TABLE [dbo].[tmp_rg_xx_CaseFolderElements]
	(
	   [Id] INT IDENTITY NOT NULL,
       [Code] NVARCHAR(255) not null,
       [Name] NVARCHAR(255) not null,
       [description] NVARCHAR(255) null,
       [mandatory] BIT null,
       [position] INT null,
       [cardinality] INT null,
       [documentTypeId] UNIQUEIDENTIFIER null,
       [caseFolderTypeId] UNIQUEIDENTIFIER null,
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	/*Traspasamos los datos a la tabla temporal*/
	INSERT INTO [dbo].[tmp_rg_xx_CaseFolderElements] ([Code],[Name],[description],[mandatory],[position],[cardinality],[documentTypeId],[caseFolderTypeId]) SELECT [Code],[Name],[description],[mandatory],[position],[cardinality],[documentTypeId],[caseFolderTypeId] FROM [dbo].[CaseFolderElements]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	

	
	/*Borramos la tabla original*/
	DROP TABLE [dbo].[CaseFolderElements]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	/*Renombramos la tabla original*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_CaseFolderElements]', N'CaseFolderElements'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
		
	PRINT N'Altering [dbo].[CaseFolderElements]'
	ALTER TABLE [dbo].[CaseFolderElements] ALTER COLUMN [Name] [nvarchar] (255) NOT NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	DECLARE @id INT
	SET @id = 0
	UPDATE CaseFolderElements
	SET code = convert(nvarchar(10), @id + 1), @id = @id + 1
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[CaseFolderElements]'
	ALTER TABLE [dbo].[CaseFolderElements] ADD CONSTRAINT [PK_CaseFolderElements] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding constraints to [dbo].[CaseFolderElements]'	
		
	ALTER TABLE [dbo].[CaseFolderHolders] ADD
	CONSTRAINT [FK8437BB27D4387448] FOREIGN KEY ([caseFolderElementId]) REFERENCES [dbo].[CaseFolderElements] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[CaseFolderElements] ADD
	CONSTRAINT [FKAC03BDD2B077066E ] FOREIGN KEY ([documentTypeId]) REFERENCES [dbo].[EntityTypes] ([id]),
	CONSTRAINT [FKAC03BDD2734A788D] FOREIGN KEY ([caseFolderTypeId]) REFERENCES [dbo].[EntityTypes] ([id])
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[CaseFolderElements] ADD CONSTRAINT [UQ_CaseFolderElements_Code] UNIQUE NONCLUSTERED ([Code])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/*
==============================
DATOS - Abox v2.3.3 (rev1562)
==============================
*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='54a7807c-0521-49a7-9616-e96a2dee7a64' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('54a7807c-0521-49a7-9616-e96a2dee7a64', N'Network', N'TaskCategoriesCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END


/*
================================
ESQUEMA - Abox v2.4.0 (rev1632)
================================
*/

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AclCacheHierarchies') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[AclCacheHierarchies]'
	CREATE TABLE [dbo].[AclCacheHierarchies]
	(
	[Id] [uniqueidentifier] NOT NULL,
	[ParentId] [uniqueidentifier] NOT NULL,
	[ChildId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_AclCacheHierarchies]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
	BEGIN
	PRINT N'Creating primary key [PK_AclCache_AclCacheHierarchies] on [dbo].[AclCacheHierarchies]'
	ALTER TABLE [dbo].[AclCacheHierarchies] DROP CONSTRAINT [PK_AclCacheHierarchies]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_AclCache_AclCacheHierarchies]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
	BEGIN
	PRINT N'Creating primary key [PK_AclCache_AclCacheHierarchies] on [dbo].[AclCacheHierarchies]'
	ALTER TABLE [dbo].[AclCacheHierarchies] ADD CONSTRAINT [PK_AclCache_AclCacheHierarchies] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclCacheHierarchy_Parent]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AclCacheHierarchies]'
	ALTER TABLE [dbo].[AclCacheHierarchies] ADD
	CONSTRAINT [FK_AclCacheHierarchy_Parent] FOREIGN KEY ([ParentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclCacheHierarchy_Child]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
BEGIN
	ALTER TABLE [dbo].[AclCacheHierarchies] ADD
	CONSTRAINT [FK_AclCacheHierarchy_Child] FOREIGN KEY ([ChildId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Contacts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Contacts]'
	CREATE TABLE [dbo].[Contacts]
	(
	[contactId] [uniqueidentifier] NOT NULL,
	[Email] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[FirstName] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[LastName] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Organization] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Address] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Location] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Province] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Country] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[BirthdayDate] [datetime] NULL,
	[LOPD] [bit] NULL,
	[Origen] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_Contacts]') AND parent_object_id = OBJECT_ID('Contacts'))
BEGIN
	PRINT N'Creating primary key [PK_Contacts] on [dbo].[Contacts]'
	ALTER TABLE [dbo].[Contacts] ADD CONSTRAINT [PK_Contacts] PRIMARY KEY CLUSTERED ([contactId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Contact_Contact]') AND parent_object_id = OBJECT_ID('Contacts'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[Contacts]'
	ALTER TABLE [dbo].[Contacts] ADD
	CONSTRAINT [FK_Contact_Contact] FOREIGN KEY ([contactId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'MailListContacts') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[MailListContacts]'
	CREATE TABLE [dbo].[MailListContacts]
	(
	[MailListId] [uniqueidentifier] NOT NULL,
	[ContactId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MailList_Contact]') AND parent_object_id = OBJECT_ID('MailListContacts'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[MailListContacts]'
	ALTER TABLE [dbo].[MailListContacts] ADD
	CONSTRAINT [FK_MailList_Contact] FOREIGN KEY ([MailListId]) REFERENCES [dbo].[MailLists] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK7590F282EBCBCDC5]') AND parent_object_id = OBJECT_ID('MailListContacts'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[MailListContacts]'
	ALTER TABLE [dbo].[MailListContacts] ADD
	CONSTRAINT [FK7590F282EBCBCDC5] FOREIGN KEY ([ContactId]) REFERENCES [dbo].[Contacts] ([contactId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'WebPageContents') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[WebPageContents]'
	CREATE TABLE [dbo].[WebPageContents]
	(
	[webPageRelationId] [int] NOT NULL,
	[WebPageArea] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
	[webPageId] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_WebPageContents]') AND parent_object_id = OBJECT_ID('WebPageContents'))
BEGIN
	PRINT N'Creating primary key [PK_WebPageContents] on [dbo].[WebPageContents]'
	ALTER TABLE [dbo].[WebPageContents] ADD CONSTRAINT [PK_WebPageContents] PRIMARY KEY CLUSTERED ([webPageRelationId])
	iF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageContentRelation_Webpagerelation]') AND parent_object_id = OBJECT_ID('WebPageContents'))
BEGIN
	PRINT N'Adding foreign key [FK_WebPageContentRelation_Webpagerelation] to [dbo].[WebPageContents]'
	ALTER TABLE [dbo].[WebPageContents] ADD
	CONSTRAINT [FK_WebPageContentRelation_Webpagerelation] FOREIGN KEY ([webPageRelationId]) REFERENCES [dbo].[ContentRelations] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'WebPages') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[WebPages]'
	CREATE TABLE [dbo].[WebPages]
	(
	[webPageId] [uniqueidentifier] NOT NULL,
	[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Body] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[BodyBackup] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[WorkflowStateDate] [datetime] NULL,
	[WorkflowState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
	[IsArchived] [bit] NOT NULL DEFAULT ((0)),
	[templateId] [uniqueidentifier] NULL,
	[webPageTypeId] [uniqueidentifier] NOT NULL,
	[banner] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_WebPages]') AND parent_object_id = OBJECT_ID('WebPages'))
BEGIN
	PRINT N'Creating primary key [PK_WebPages] on [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD CONSTRAINT [PK_WebPages] PRIMARY KEY CLUSTERED ([webPageId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPage_Webpage]') AND parent_object_id = OBJECT_ID('WebPages'))
BEGIN
	PRINT N'Adding foreign key [FK_WebPage_Webpage] to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD
	CONSTRAINT [FK_WebPage_Webpage] FOREIGN KEY ([webPageId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPage_Template]') AND parent_object_id = OBJECT_ID('WebPages'))
BEGIN
	PRINT N'Adding foreign key [FK_WebPage_Template] to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD
	CONSTRAINT [FK_WebPage_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPage_EntityType]') AND parent_object_id = OBJECT_ID('WebPages'))
BEGIN
	PRINT N'Adding foreign key [FK_WebPage_EntityType] to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD
	CONSTRAINT [FK_WebPage_EntityType] FOREIGN KEY ([webPageTypeId]) REFERENCES [dbo].[EntityTypes] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageContentRelations_WebPageContentRelation]') AND parent_object_id = OBJECT_ID('WebPageContents'))
BEGIN
	PRINT N'Adding foreign key [FK_WebPageContentRelations_WebPageContentRelation] to [dbo].[WebPageContents]'
	ALTER TABLE [dbo].[WebPageContents] ADD
	CONSTRAINT [FK_WebPageContentRelations_WebPageContentRelation] FOREIGN KEY ([webPageId]) REFERENCES [dbo].[WebPages] ([webPageId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageTypeChildren_WebPageType]') AND parent_object_id = OBJECT_ID('EntityTypes'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_WebPageTypeChildren_WebPageType] FOREIGN KEY ([parentId]) REFERENCES [dbo].[EntityTypes] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Fields' AND column_name = 'Description')
BEGIN
	PRINT N'Altering [dbo].[Fields]'
	ALTER TABLE [dbo].[Fields] ADD
	[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL CONSTRAINT [DF__Fields__Descript__029022F7] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>') WITH VALUES
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'EntityTypeId')
BEGIN
	PRINT N'Altering [dbo].[Folders]'
	ALTER TABLE [dbo].[Folders] ADD
	[EntityTypeId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Adding foreign keys to [dbo].[Folders]'
	ALTER TABLE [dbo].[Folders] ADD
	CONSTRAINT [FK_Folder_EntityType] FOREIGN KEY ([EntityTypeId]) REFERENCES [dbo].[EntityTypes] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Mailings' AND column_name = 'SentHtml')
BEGIN
	PRINT N'Altering [dbo].[Mailings]'
	ALTER TABLE [dbo].[Mailings] ADD
	[SentHtml] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'staticContentId')
BEGIN
	PRINT N'Altering [dbo].[MenuEntry] Adding [staticContentId]'
	ALTER TABLE [dbo].[MenuEntry] ADD
	[staticContentId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'LinkType')
BEGIN
	PRINT N'Altering [dbo].[MenuEntry] Adding [LinkType]'
	ALTER TABLE [dbo].[MenuEntry] ADD
	[LinkType] [nvarchar] (50) COLLATE Modern_Spanish_CI_AS NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MenuEntry_StaticContent]') AND parent_object_id = OBJECT_ID('MenuEntry'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[MenuEntry]'
	ALTER TABLE [dbo].[MenuEntry] ADD
	CONSTRAINT [FK_MenuEntry_StaticContent] FOREIGN KEY ([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS tc JOIN INFORMATION_SCHEMA.CONSTRAINT_COLUMN_USAGE ccu ON tc.CONSTRAINT_NAME = ccu.CONSTRAINT_NAME WHERE ccu.COLUMN_NAME='roleId' AND ccu.CONSTRAINT_NAME='PK_RolesSiteViews' AND tc.CONSTRAINT_TYPE = 'Primary Key')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] DROP
	CONSTRAINT [FK_SiteView_Role]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Dropping constraints from [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] DROP CONSTRAINT [PK_RolesSiteViews]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Creating primary key [PK_RolesSiteViews] on [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] ADD CONSTRAINT [PK_RolesSiteViews] PRIMARY KEY CLUSTERED ([siteViewId], [roleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Adding foreign keys to [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] ADD
	CONSTRAINT [FK_SiteView_Role] FOREIGN KEY ([siteViewId]) REFERENCES [dbo].[SiteView] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'SourceState')
BEGIN
	PRINT N'Altering [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD
	[SourceState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Workflows' AND column_name = 'Code')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] DROP
	CONSTRAINT [FK_WorkflowEntityTypes_EntityTypeBase]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Dropping foreign keys from [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] DROP
	CONSTRAINT [FK_Workflow_WorkflowFile]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Dropping constraints from [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] DROP CONSTRAINT [PK_Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Dropping constraints from [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] DROP CONSTRAINT [DF_Workflows_IsProtected]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	PRINT N'Rebuilding [dbo].[Workflows]'
	CREATE TABLE [dbo].[tmp_rg_xx_Workflows]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Code] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[IsAvailable] [bit] NOT NULL,
		[IsFrozen] [bit] NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[WorkflowFile] [uniqueidentifier] NULL,
		[isProtected] [bit] NOT NULL CONSTRAINT [DF_Workflows_IsProtected] DEFAULT ((0))
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_Workflows]'
	CREATE TABLE [dbo].[back_rg_xx_Workflows]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[IsAvailable] [bit] NOT NULL,
		[IsFrozen] [bit] NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[WorkflowFile] [uniqueidentifier] NULL,
		[isProtected] [bit] NOT NULL CONSTRAINT [DF_Workflows_IsProtected_back] DEFAULT ((0))
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_Workflows]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	INSERT INTO [dbo].[back_rg_xx_Workflows]([Id], [Name], [IsAvailable], [IsFrozen], [DateCreated], [DateModified],[WorkflowFile],[isProtected]) SELECT [Id], [Name], [IsAvailable], [IsFrozen], [DateCreated], [DateModified],[WorkflowFile],[isProtected] FROM [dbo].[Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[Workflows]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Copy to tmp_rg_xx_workflows'
	/*Copia los datos de la tabla de respaldo a la tabla con la estructura correcta.*/
	
	INSERT INTO [dbo].[tmp_rg_xx_Workflows] ([Id],[Code],[Name], [IsAvailable], [IsFrozen], [DateCreated], [DateModified],[WorkflowFile],[isProtected]) SELECT [Id],'Code',[Name], [IsAvailable], [IsFrozen], [DateCreated], [DateModified],[WorkflowFile],[isProtected] FROM [dbo].[back_rg_xx_Workflows]
	
	DECLARE @id INT
	SET @id = -1
	UPDATE tmp_rg_xx_Workflows
	SET code = convert(nvarchar(10), @id + 1), @id = @id + 1
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_Workflows]', N'Workflows'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PK_Workflows] on [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] ADD CONSTRAINT [PK_Workflows] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_WorkflowEntityTypes_EntityTypeBase] FOREIGN KEY ([WorkflowId]) REFERENCES [dbo].[Workflows] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] ADD
	CONSTRAINT [FK_Workflow_WorkflowFile] FOREIGN KEY ([WorkflowFile]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'spu_mailingContentsProcedure') AND type in (N'P', N'PC'))
DROP PROCEDURE spu_mailingContentsProcedure
GO
CREATE PROCEDURE spu_mailingContentsProcedure
		AS
		BEGIN
			DECLARE @Proc nvarchar(50)
			DECLARE @RowCnt int
			DECLARE @MaxRows int
			DECLARE @ExecSql nvarchar(255)
			SELECT @RowCnt = 1

		CREATE TABLE [dbo].[tmp_rg_xx_MailingContents]
		(
			[mailingRelationId] [int] NOT NULL,
			[MailingArea] [nvarchar] (255) NULL,
			[MailingId] [uniqueidentifier] NULL
		)
		

		CREATE TABLE [dbo].[back_rg_xx_MailingContents]
		(
			[Id] [uniqueidentifier] NOT NULL,
			[MailingArea] [nvarchar] (255) NULL,
			[OrderValue] [int] NULL,
			[ContentId] [uniqueidentifier] NOT NULL,
			[MailingId] [uniqueidentifier] NULL
		)
		
		
		/*Copiamos los datos a una tabla de back de datos*/
		INSERT INTO back_rg_xx_MailingContents SELECT * FROM MailingContents
		
		
		/*Elimina la tabla original.*/
		DROP TABLE [dbo].[MailingContents]

		-- These next two rows are specific to source table or query
		DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
		INSERT INTO @Import (id) SELECT Id FROM back_rg_xx_MailingContents WHERE MailingId IS NOT NULL

		select @MaxRows=count(*) from @Import

		WHILE @RowCnt <= @MaxRows
		BEGIN
			DECLARE @mailingArea varchar(255)
			DECLARE @orderValue int
			DECLARE @contentId uniqueidentifier
			DECLARE @mailingId uniqueidentifier
			DECLARE @contentRelationId int
			
			SELECT @mailingArea = MailingArea, @orderValue= OrderValue, @contentId=ContentId, @mailingId= MailingId FROM back_rg_xx_MailingContents WHERE ID IN (SELECT Id from @Import where rownum = @RowCnt )
			
			INSERT INTO ContentRelations ([source], [target], [position]) VALUES (@mailingId,@contentId,@orderValue)
			
			SELECT @contentRelationId = @@IDENTITY
			
			PRINT @contentRelationId
			INSERT INTO tmp_rg_xx_MailingContents ([mailingRelationId],[MailingArea],[MailingId]) VALUES (@contentRelationId, @mailingArea, @mailingId)
			
			PRINT @mailingArea
			
			Select @RowCnt = @RowCnt + 1
		END
		
	EXEC sp_rename N'[dbo].[tmp_rg_xx_MailingContents]', N'MailingContents'
	
	
	/*Borramos la tabla de respaldo*/
	DROP TABLE [dbo].[back_rg_xx_MailingContents]

END
GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MailingContents' AND column_name = 'mailingRelationId')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[MailingContents]'
	ALTER TABLE [dbo].[MailingContents] DROP
	CONSTRAINT [FK_MailingContentRelation_Content],
	CONSTRAINT [FK_MailingContentRelations_MailingContentRelation]
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Dropping constraints from [dbo].[MailingContents]'
	ALTER TABLE [dbo].[MailingContents] DROP CONSTRAINT [PK_MailingContents]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	/*Ejecutamos el procedimiento almacenado*/
	EXEC spu_mailingContentsProcedure
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PK_MailingContents] on [dbo].[MailingContents]'
    ALTER TABLE [dbo].[MailingContents] ADD CONSTRAINT [PK_MailingContents] PRIMARY KEY CLUSTERED ([mailingRelationId]) ON [PRIMARY]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[MailingContents]'
	ALTER TABLE [dbo].[MailingContents] ADD
	CONSTRAINT [FK_MailingContentRelation_Mailingrelation] FOREIGN KEY ([mailingRelationId]) REFERENCES [dbo].[ContentRelations] ([id]),
	CONSTRAINT [FK_MailingContentRelations_MailingContentRelation] FOREIGN KEY ([MailingId]) REFERENCES [dbo].[Mailings] ([mailingId])
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/*Borramos el procedimiento almacenado*/
DROP PROCEDURE spu_mailingContentsProcedure
IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

/*
==============================
DATOS - Abox v2.4.0 (rev1632)
==============================
*/


IF NOT EXISTS (SELECT * FROM [dbo].[EntityTypes] WHERE [Id]='07459f23-4f75-46a5-a1c4-640c6f3ca0f1' )
BEGIN
	PRINT N'Add rows to [dbo].[EntityTypes]'
	INSERT INTO [dbo].[EntityTypes] ([id], [type], [Name], [code], [Description], [dateCreated], [dateModified], [parentId], [image], [WorkflowId], [IsLocked], [IsProtected], [Passive], [Record], [versionable], [DefaultFolderId]) VALUES ('07459f23-4f75-46a5-a1c4-640c6f3ca0f1', N'folder', N'<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root type</value></string>', N'RootFolderType', N'', '2011-06-09 14:04:16.280', '2011-06-09 14:04:16.280', NULL, NULL, NULL, 0, 0, NULL, 0, 0, NULL)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[EntityTypes] WHERE [Id]='6e1a82d2-2407-4ca3-b158-c5d06fc3049b' )
BEGIN
	INSERT INTO [dbo].[EntityTypes] ([id], [type], [Name], [code], [Description], [dateCreated], [dateModified], [parentId], [image], [WorkflowId], [IsLocked], [IsProtected], [Passive], [Record], [versionable], [DefaultFolderId]) VALUES ('6e1a82d2-2407-4ca3-b158-c5d06fc3049b', N'webPage', N'<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>', N'RootWebPageType', N'', '2011-06-09 14:04:16.063', '2011-06-09 14:04:16.063', NULL, NULL, NULL, 0, 1, NULL, NULL, NULL, NULL)
END
GO
COMMIT TRANSACTION


SET NUMERIC_ROUNDABORT OFF
GO
SET XACT_ABORT, ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS, NOCOUNT ON
GO
SET DATEFORMAT YMD
GO
-- Pointer used for text / image updates. This might not be needed, but is declared here just in case
DECLARE @pv binary(16)

BEGIN TRANSACTION


IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='importId' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('importId','<string default="es-ES"><value lang="es-ES">Código importación</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,13,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='importId' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='registryDate' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryDate','<string default="es-ES"><value lang="es-ES">Fecha registro E/S</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,13,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='registryDate' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='registryDevice' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryDevice','<string default="es-ES"><value lang="es-ES">Dispositivo del registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,14,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='registryDevice' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='registryAuthor' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryAuthor','<string default="es-ES"><value lang="es-ES">Autor del registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,15,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='registryAuthor' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='registryPreviousCode' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryPreviousCode','<string default="es-ES"><value lang="es-ES">Código previo al registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,16,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='registryPreviousCode' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailFrom' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailFrom','<string default="es-ES"><value lang="es-ES">From</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,1,1,'Email',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailFrom' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailTo' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailTo','<string default="es-ES"><value lang="es-ES">To</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,1,2,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailTo' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailCC' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailCC','<string default="es-ES"><value lang="es-ES">Cc</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,0,0,3,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailCC' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailDate' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailDate','<string default="es-ES"><value lang="es-ES">Fecha</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,4,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailDate' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailSize' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailSize','<string default="es-ES"><value lang="es-ES">Tamaño</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,5,'Int',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailSize' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailAllHeaders' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailAllHeaders','<string default="es-ES"><value lang="es-ES">Cabeceras</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,10,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailAllHeaders' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailMessageId' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailMessageId','<string default="es-ES"><value lang="es-ES">Id correo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,7,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailMessageId' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailContentType' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailContentType','<string default="es-ES"><value lang="es-ES">Content-Type</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,8,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailContentType' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailMimeVersion' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailMimeVersion','<string default="es-ES"><value lang="es-ES">Mime version</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,9,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailMimeVersion' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='mailSourceFolder' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailSourceFolder','<string default="es-ES"><value lang="es-ES">Carpeta origen</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,6,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='mailSourceFolder' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='3dbcb021-d1a2-45d1-aebd-15a374462e4b' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('3dbcb021-d1a2-45d1-aebd-15a374462e4b', N'cms', N'WebPageTypesCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='bf6034bc-19ad-4168-a800-297e8c732a30' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('bf6034bc-19ad-4168-a800-297e8c732a30', N'cms', N'HasWebPageRelations', N'1', N'Boolean', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='b60bac35-fa4e-4875-8aff-3d919e67e533' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('b60bac35-fa4e-4875-8aff-3d919e67e533', N'cms', N'HasWebPageWorkflow', N'1', N'Boolean', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='da071846-8757-49cd-9047-44ef51e5d979' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('da071846-8757-49cd-9047-44ef51e5d979', N'cms', N'WebPagesCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='8589dbb1-d11b-4232-8506-4b81b700a583' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('8589dbb1-d11b-4232-8506-4b81b700a583', N'Document', N'IsDocumentRegistryEnabled', N'1', N'Boolean', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='d5b23dcd-3b2f-4f9b-b6a5-a42ecfba4af4' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('d5b23dcd-3b2f-4f9b-b6a5-a42ecfba4af4', N'cms', N'HasWebPageTypes', N'1', N'Boolean', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='27d2ddb1-7a90-46e5-8389-df370a3611b1' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('27d2ddb1-7a90-46e5-8389-df370a3611b1', N'Document', N'HasCaseFolderRelations', N'1', N'Boolean', 0, 1)
END

GO

IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='ae40a735-8d12-4f19-9622-ddf205d1a196' ) AND ((SELECT [keyword] FROM [dbo].[Configuration] WHERE [Id]='ae40a735-8d12-4f19-9622-ddf205d1a196') = 'CaptureDemosAvailable')
BEGIN
	UPDATE [dbo].[Configuration] SET [keyword]='EnableCaptureDownloads' WHERE [Id]='ae40a735-8d12-4f19-9622-ddf205d1a196'
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='ae40a735-8d12-4f19-9622-ddf205d1a196' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('ae40a735-8d12-4f19-9622-ddf205d1a196', N'Network', N'EnableCaptureDownloads', N'0', N'Boolean', 0, 1)
END

GO

PRINT N'Añadimos permisos sobre las nuevas acciones creadas'

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='Contact')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Contact')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='Contact')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Contact')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='Contact')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Contact')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='Contact')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Contact')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='FolderType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','FolderType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='FolderType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','FolderType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='FolderType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','FolderType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='FolderType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','FolderType')
END

GO


IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='WebPageType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPageType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='WebPageType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPageType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='WebPageType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','WebPageType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='WebPageType')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPageType')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPage')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPage')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','WebPage')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPage')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Archive' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Archive','WebPage')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='ResetWorkflow' AND [entity]='WebPage')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','ResetWorkflow','WebPage')
END

GO


IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='Gallery')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Gallery')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='Gallery')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Gallery')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='Gallery')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Gallery')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='Gallery')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Gallery')
END

/*
========================================
ESQUEMA - Abox v2.5.0 (rev1764)
========================================
*/
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SearchEntries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	CREATE TABLE [dbo].[SavedSearches]
	(
	[Id] [uniqueidentifier] NOT NULL,
	[Name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[DateCreated] [datetime] NULL,
	[DateModified] [datetime] NULL,
	[ModuleName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
	[EntityName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
	[Operator] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
	[SearchUrl] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[UserId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	/*Traspasamos los datos a la tabla temporal*/
	INSERT INTO [dbo].[SavedSearches] SELECT * FROM [dbo].[SearchEntries]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	/*Borramos la tabla original*/
	DROP TABLE [dbo].[SearchEntries]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PK_SavedSearches] on [dbo].[SavedSearches]'
	ALTER TABLE [dbo].[SavedSearches] ADD CONSTRAINT [PK_SavedSearches] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[SavedSearches]'
	ALTER TABLE [dbo].[SavedSearches] ADD
	CONSTRAINT [FK_SavedSearch_User] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Downloads') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Downloads]'
	CREATE TABLE [dbo].[Downloads]
	(
	[downloadId] [uniqueidentifier] NOT NULL,
	[Alt] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Filetype] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL
	)
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_Downloads]') AND parent_object_id = OBJECT_ID('Downloads'))
BEGIN
	PRINT N'Creating primary key [PK_Downloads] on [dbo].[Downloads]'
	ALTER TABLE [dbo].[Downloads] ADD CONSTRAINT [PK_Downloads] PRIMARY KEY CLUSTERED ([downloadId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DownloadFile_File]') AND parent_object_id = OBJECT_ID('Downloads'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[Downloads]'
	ALTER TABLE [dbo].[Downloads] ADD
	CONSTRAINT [FK_DownloadFile_File] FOREIGN KEY ([downloadId]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SavedSearchesEditRoles') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[SavedSearchesEditRoles]'
	CREATE TABLE [dbo].[SavedSearchesEditRoles]
	(
	[SavedSearchId] [uniqueidentifier] NOT NULL,
	[roleId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END	
END 

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_SavedSearchesEditRoles]') AND parent_object_id = OBJECT_ID('SavedSearchesEditRoles'))
BEGIN
	PRINT N'Creating primary key [PK_SavedSearchesEditRoles] on [dbo].[SavedSearchesEditRoles]'
	ALTER TABLE [dbo].[SavedSearchesEditRoles] ADD CONSTRAINT [PK_SavedSearchesEditRoles] PRIMARY KEY CLUSTERED ([SavedSearchId], [roleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearchesEditRoles_SearchId]') AND parent_object_id = OBJECT_ID('SavedSearchesEditRoles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[SavedSearchesEditRoles]'
	ALTER TABLE [dbo].[SavedSearchesEditRoles] ADD
	CONSTRAINT [FK_SavedSearchesEditRoles_SearchId] FOREIGN KEY ([SavedSearchId]) REFERENCES [dbo].[SavedSearches] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearchesEditRoles_RoleId]') AND parent_object_id = OBJECT_ID('SavedSearchesEditRoles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[SavedSearchesEditRoles]'
	ALTER TABLE [dbo].[SavedSearchesEditRoles] ADD
	CONSTRAINT [FK_SavedSearchesEditRoles_RoleId] FOREIGN KEY ([roleId]) REFERENCES [dbo].[Roles] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SavedSearchesViewRoles') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[SavedSearchesViewRoles]'
	CREATE TABLE [dbo].[SavedSearchesViewRoles]
	(
	[SavedSearchId] [uniqueidentifier] NOT NULL,
	[roleId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END 

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_SavedSearchesViewRoles]') AND parent_object_id = OBJECT_ID('SavedSearchesViewRoles'))
BEGIN
	PRINT N'Creating primary key [PK_SavedSearchesViewRoles] on [dbo].[SavedSearchesViewRoles]'
	ALTER TABLE [dbo].[SavedSearchesViewRoles] ADD CONSTRAINT [PK_SavedSearchesViewRoles] PRIMARY KEY CLUSTERED ([SavedSearchId], [roleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearchesViewRoles_SearchId]') AND parent_object_id = OBJECT_ID('SavedSearchesViewRoles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[SavedSearchesViewRoles]'
	ALTER TABLE [dbo].[SavedSearchesViewRoles] ADD
	CONSTRAINT [FK_SavedSearchesViewRoles_SearchId] FOREIGN KEY ([SavedSearchId]) REFERENCES [dbo].[SavedSearches] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearchesViewRoles_RoleId]') AND parent_object_id = OBJECT_ID('SavedSearchesViewRoles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[SavedSearchesViewRoles]'
	ALTER TABLE [dbo].[SavedSearchesViewRoles] ADD
	CONSTRAINT [FK_SavedSearchesViewRoles_RoleId] FOREIGN KEY ([roleId]) REFERENCES [dbo].[Roles] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'CaseFolders' AND column_name = 'IsLabeled')
BEGIN
	PRINT N'Altering [dbo].[CaseFolders]'
	ALTER TABLE [dbo].[CaseFolders] ADD
	[IsLabeled] [bit] NOT NULL CONSTRAINT [DF_CaseFolders_IsLabeled] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'TemplateId')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[TemplateId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_Template]') AND parent_object_id = OBJECT_ID('EntityTypes'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_EntityTypeBase_Template] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'NoInheritWorkflow')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[NoInheritWorkflow] [bit] NOT NULL CONSTRAINT [DF_EntityTypes_NoInheritWorkflow] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'NoInheritTemplate')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[NoInheritTemplate] [bit] NOT NULL CONSTRAINT [DF_EntityTypes_NoInheritTemplate] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Menu' AND column_name = 'StaticContentId')
BEGIN
	PRINT N'Altering [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] ADD
	[StaticContentId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Workflows' AND column_name = 'EntityName')
BEGIN
	PRINT N'Altering [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] ADD
	[EntityName] [nvarchar] (80) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF__Workflows__Entit__3786964B] DEFAULT ('Document')
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'StaticContents' AND column_name = 'HasCachedAcl')
BEGIN
	PRINT N'Altering [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] ADD [HasCachedAcl] [bit] NOT NULL CONSTRAINT [DF__StaticCon__HasCa__3C4B4B68] DEFAULT ((1))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'spu_AclCacheEntriesProcedure') AND type in (N'P', N'PC'))
DROP PROCEDURE spu_AclCacheEntriesProcedure
GO
CREATE PROCEDURE spu_AclCacheEntriesProcedure
			AS
			BEGIN
				DECLARE @Proc nvarchar(50)
				DECLARE @RowCnt int
				DECLARE @RowCnt2 int
				DECLARE @RowCnt3 int
			
				DECLARE @MaxRows int
				DECLARE @MaxRows2 int
				DECLARE @MaxRows3 int
			
			
				DECLARE @ExecSql nvarchar(255)
				SELECT @RowCnt = 1
				SELECT @RowCnt2 = 1
				SELECT @RowCnt3 = 1

				CREATE TABLE [dbo].[temp_xx_AclCacheEntries]
				(
					[Id] [uniqueidentifier] NOT NULL,
					[Allow] [bit] NULL,
					[PermissionName] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
					[RoleId] [uniqueidentifier] NULL,
					[contentId] [uniqueidentifier] NULL
				)

			IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
			IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
			

			DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
			INSERT INTO @Import (id) SELECT Id FROM AclCache
		
			select @MaxRows=count(*) from @Import

			WHILE @RowCnt <= @MaxRows
			BEGIN
				DECLARE @cache varchar(max)
				DECLARE @rolCode varchar(255)
				DECLARE @rolId uniqueidentifier
				DECLARE @allpermision varchar(max)
				DECLARE @permissions varchar(255)
				DECLARE @permissionName varchar(255)
				DECLARE @permissionAndAllow varchar(255)
				DECLARE @contentId uniqueidentifier
				DECLARE @allow int
			
				SELECT @cache = Cache, @contentId= ContentId FROM AclCache WHERE ID IN (SELECT Id from @Import where rownum = @RowCnt )
			
				DECLARE @ImportAllPermissions TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
				INSERT INTO @ImportAllPermissions (id) SELECT Id FROM [Split] (@cache, '#') 
			
			
				select @MaxRows2=count(*) from @ImportAllPermissions
			
				WHILE @RowCnt2 <= @MaxRows2
				BEGIN
					SELECT @allpermision = Data FROM [Split] (@cache, '#') WHERE ID IN (SELECT Id from @ImportAllPermissions where rownum = @RowCnt2 )
				
					DECLARE @ImportRoles TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
					INSERT INTO @ImportRoles (id) SELECT Id FROM [Split] (@allpermision, '>') 
			
					SELECT @rolCode= Data FROM [Split] (@allpermision, '>') WHERE  ID IN (SELECT Id from @ImportRoles where rownum = 1 )
				
					SELECT @permissions= Data FROM [Split] (@allpermision, '>') WHERE  ID IN (SELECT Id from @ImportRoles where rownum = 2 )
				
					SELECT @rolId = Id FROM Roles WHERE (code= @rolCode)
				
					DECLARE @ImportAllow TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
					INSERT INTO @ImportAllow (id) SELECT Id FROM [Split] (@permissions, ';')
				
					SELECT @MaxRows3=COUNT(*) FROM @ImportAllow
				
					WHILE @RowCnt3<=@MaxRows3
					BEGIN
					
						SELECT @permissionAndAllow=Data FROM [Split] (@permissions, ';') WHERE  ID IN (SELECT Id from @ImportAllow where rownum = @RowCnt3 )
					
						IF SUBSTRING(@permissionAndAllow,1,1) = '+'
						BEGIN
							SELECT @allow=1
						END
						ELSE
						BEGIN
							SELECT @allow=0
						END
					
						SELECT @permissionName=SUBSTRING(@permissionAndAllow,2,LEN(@permissionAndAllow))
					
					
						INSERT INTO temp_xx_AclCacheEntries ([Id],[Allow],[RoleId],[ContentId],[PermissionName]) VALUES (NEWID(),@allow,@rolId,@contentId,@permissionName)
											
						SELECT @RowCnt3 = @RowCnt3 + 1
					END
									
			
					Select @RowCnt2 = @RowCnt2 + 1
				END
		
				Select @RowCnt = @RowCnt + 1
			END
	END
GO

IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AclCacheEntries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[AclCacheEntries]'
	CREATE TABLE [dbo].[AclCacheEntries]
	(
	[Id] [uniqueidentifier] NOT NULL,
	[Allow] [bit] NULL,
	[PermissionName] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[RoleId] [uniqueidentifier] NULL,
	[contentId] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	
	/*Ejecutamos el procedimiento almacenado*/
	PRINT N'Ejecutamos el procedimiento'
	EXEC spu_AclCacheEntriesProcedure
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	/*Copiamos los datos de temp_xx_AclCacheEntries a AclCacheEntries*/
	INSERT INTO [dbo].[AclCacheEntries] SELECT [Id], [Allow], [PermissionName], [RoleId], [contentId] FROM [dbo].[temp_xx_AclCacheEntries]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Borramos la tabla temporal */
	DROP TABLE [dbo].[temp_xx_AclCacheEntries]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_AclCacheEntries]') AND parent_object_id = OBJECT_ID('AclCacheEntries'))
	BEGIN
		PRINT N'Creating primary key [PK_AclCacheEntries] on [dbo].[AclCacheEntries]'
		ALTER TABLE [dbo].[AclCacheEntries] ADD CONSTRAINT [PK_AclCacheEntries] PRIMARY KEY CLUSTERED ([Id])
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
	
	
	IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclEntry_Role]') AND parent_object_id = OBJECT_ID('AclCacheEntries'))
	BEGIN
		PRINT N'Adding foreign keys to [dbo].[AclCacheEntries]'
		ALTER TABLE [dbo].[AclCacheEntries] ADD
		CONSTRAINT [FK_AclEntry_Role] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([id])
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END

	IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentAclEntries_AclEntry]') AND parent_object_id = OBJECT_ID('AclCacheEntries'))
	BEGIN
		PRINT N'Adding foreign keys to [dbo].[AclCacheEntries]'
		ALTER TABLE [dbo].[AclCacheEntries] ADD
		CONSTRAINT [FK_StaticContentAclEntries_AclEntry] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
END

/*Borramos el procedimiento almacenado*/
DROP PROCEDURE spu_AclCacheEntriesProcedure
IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

/*
=============================
DATOS - Abox v2.5.0 (rev1764)
=============================
*/


IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='6536a5e7-4d93-4d52-9ceb-596c36407ef1' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('6536a5e7-4d93-4d52-9ceb-596c36407ef1', N'Network', N'DownloadsCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='f6cccb03-2694-4b7c-9756-73ce6ced8e2c' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('f6cccb03-2694-4b7c-9756-73ce6ced8e2c', N'Network', N'FileCategoryCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='85fac659-ec90-4b43-ad64-8afadda39ad5' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('85fac659-ec90-4b43-ad64-8afadda39ad5', N'Network', N'OrganizationsCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='25d6eed4-7247-4bf0-8f0b-9592f6303d1a' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('25d6eed4-7247-4bf0-8f0b-9592f6303d1a', N'Network', N'SendNotificationWhenATaskExpires', N'0', N'Boolean', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5e914fbd-2cf4-4ff3-9301-ae37ebb4ff87' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('5e914fbd-2cf4-4ff3-9301-ae37ebb4ff87', N'Document', N'OrganizationFieldCode', N'relatedOrganization', N'String', 0, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='e8b0ac3c-2f9e-4c52-a9ce-b660170229a9' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('e8b0ac3c-2f9e-4c52-a9ce-b660170229a9', N'Network', N'SiteUrlForJobs', N'', N'String', 0, 1)
END

GO

IF EXISTS (SELECT * FROM [dbo].[MenuEntry] WHERE [Id]='f6d6d5e1-d14d-43c5-bd05-2b101a4f1a06' )
BEGIN
	DELETE FROM [dbo].[MenuEntryViewRoles] WHERE [MenuEntryId]='f6d6d5e1-d14d-43c5-bd05-2b101a4f1a06' AND [roleId]='1658fed5-ef2a-40cc-a322-29e170124793'
	DELETE FROM [dbo].[MenuEntry] WHERE [id]='f6d6d5e1-d14d-43c5-bd05-2b101a4f1a06'
END

GO

IF EXISTS (SELECT * FROM [dbo].[MenuEntry] WHERE [Id]='248f0a27-2a9b-4685-b7f4-9ef500c736b0' )
BEGIN
	DELETE FROM [dbo].[MenuEntryViewRoles] WHERE [MenuEntryId]='248f0a27-2a9b-4685-b7f4-9ef500c736b0' AND [roleId]='1658fed5-ef2a-40cc-a322-29e170124793'
	DELETE FROM [dbo].[MenuEntry] WHERE [id]='248f0a27-2a9b-4685-b7f4-9ef500c736b0'
END

GO

IF EXISTS (SELECT * FROM [dbo].[MenuEntry] WHERE [Id]='629930e5-1298-459c-ac36-e350bac604f8' )
BEGIN
	UPDATE [dbo].[MenuEntry] SET [actionName]=N'InitLabeled', [module]=N'Core' WHERE [id]='629930e5-1298-459c-ac36-e350bac604f8'
END

GO

IF EXISTS (SELECT * FROM [dbo].[MenuEntry] WHERE [Id]='17da3ad8-f1e5-465a-82a0-fe623e1a8cfc' )
BEGIN
	UPDATE [dbo].[MenuEntry] SET [name]=N'<string default="es-ES"><value lang="es-ES">Correspondencia</value><value lang="en-GB">I/O Registry</value></string>' WHERE [id]='17da3ad8-f1e5-465a-82a0-fe623e1a8cfc'
END

GO

IF EXISTS (SELECT * FROM [dbo].[MenuEntry] WHERE [Id]='601834f9-c3d7-4ade-8e95-ffd12e8d0377' )
BEGIN
	UPDATE [dbo].[MenuEntry] SET [position]=3 WHERE [id]='601834f9-c3d7-4ade-8e95-ffd12e8d0377'
END

GO



IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='relOrgData' )
BEGIN
	INSERT INTO [Schemas] ([code],[name],[entity],[description],[hidden],[isProtected],[position],[dateCreated],[dateModified])VALUES('relOrgData','<string default="es-ES"><value lang="es-ES">Organización Relacionada</value></string>','folder','',0,0,1,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @idSchema INT
	SET @idSchema = 0
	SET @idSchema = ( 
		  SELECT [id]
		  FROM [dbo].[Schemas]
		  WHERE [code]='relOrgData' )
		  
	INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId])VALUES('07459F23-4F75-46A5-A1C4-640C6F3CA0F1',@idSchema)

	
	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='relatedOrganization' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Organization','relatedOrganization','<string default="es-ES"><value lang="es-ES">Organización</value></string>','<string default="es-ES" />','','','',0,0,0,1,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField INT
		SET @idField = 0
		SET @idField = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='relatedOrganization' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField,'1658FED5-EF2A-40CC-A322-29E170124793')
	END
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='Downloads')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Downloads')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='Downloads')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Downloads')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='Downloads')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Downloads')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='Downloads')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Downloads')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='FileCategories')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','FileCategories')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='FileCategories')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','FileCategories')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='FileCategories')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','FileCategories')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='FileCategories')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','FileCategories')
END

/*
===================================
ESQUEMA - Abox v2.5.1 (rev 1799)
===================================
*/

IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContent_AclCache]') AND parent_object_id = OBJECT_ID('StaticContents'))
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] DROP
	CONSTRAINT [FK_StaticContent_AclCache]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END


IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclCache_Content]') AND parent_object_id = OBJECT_ID('AclCache'))
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[AclCache]'
	ALTER TABLE [dbo].[AclCache] DROP
	CONSTRAINT [FK_AclCache_Content]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_AclCache]') AND parent_object_id = OBJECT_ID('AclCache'))
BEGIN
	PRINT N'Dropping constraints from [dbo].[AclCache]'
	ALTER TABLE [dbo].[AclCache] DROP CONSTRAINT [PK_AclCache]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END


IF EXISTS( SELECT MyIndex.Name AS IndexName, Columns.name AS ColumnName FROM sys.indexes MyIndex INNER JOIN sys.index_columns IndexColumns ON  MyIndex.index_id = IndexColumns.index_id AND MyIndex.object_id = IndexColumns.object_id INNER JOIN sys.columns Columns ON  Columns.column_id = IndexColumns.column_id AND IndexColumns.object_id = Columns.object_id WHERE Columns.name = 'ContentId' AND MyIndex.Name='IX_AclCache_ContentId')
BEGIN
	PRINT N'Dropping index [IX_AclCache_ContentId] from [dbo].[AclCache]'
	DROP INDEX [IX_AclCache_ContentId] ON [dbo].[AclCache]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END


IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AclCache') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Dropping [dbo].[AclCache]'
	DROP TABLE [dbo].[AclCache]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO



/*
=============================
DATOS - Abox v2.5.1 (rev1799)
=============================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='25415848-e244-438b-bdf9-245b03b0e7e4' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('25415848-e244-438b-bdf9-245b03b0e7e4', N'Network', N'ShowCultureSelector', N'0', N'Boolean', 0, 1)
END

GO

/*
=================================
DATOS - Abox v2.5.3 (rev1886)
================================
*/

DECLARE @Documents int

SELECT @Documents=COUNT(Id) FROM StaticContents WHERE (Id IN (SELECT documentId FROM Documents) AND HasCachedAcl = 1)
IF (@Documents>0)
BEGIN
	UPDATE StaticContents SET HasCachedAcl = 0 WHERE(Id IN(SELECT documentId FROM Documents))
END

DECLARE @FileContents int
SELECT @FileContents=COUNT(Id) FROM StaticContents WHERE (Id IN (SELECT contentId FROM FileContents) AND HasCachedAcl = 1)
IF (@FileContents>0)
BEGIN
	UPDATE StaticContents SET HasCachedAcl = 0 WHERE(Id IN(SELECT contentId FROM FileContents))
END

GO

/*
=================================
DATOS - Abox v2.5.5 (rev1996)
================================
*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='a03c3451-4c90-44c4-b715-714ef0bf37a9' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('a03c3451-4c90-44c4-b715-714ef0bf37a9', N'Document', N'NumSubfoldersOnBrowser', N'25', N'Int', 0, 1)
END

GO
		
/*
================================
ESQUEMA - Abox v2.6.0 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Banners') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Banners]'
	CREATE TABLE [dbo].[Banners]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar] (70) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[Name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL
	)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_Banners]') AND parent_object_id = OBJECT_ID('Banners'))
BEGIN
	PRINT N'Creating primary key [PK_Banners] on [dbo].[Banners]'
	ALTER TABLE [dbo].[Banners] ADD CONSTRAINT [PK_Banners] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'BannerFiles') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[BannerFiles]'
	CREATE TABLE [dbo].[BannerFiles]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[Link] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[fileId] [uniqueidentifier] NULL,
		[BannerId] [uniqueidentifier] NULL,
		[NewWindow] [bit] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_BannersFiles]') AND parent_object_id = OBJECT_ID('BannerFiles'))
BEGIN
	PRINT N'Creating primary key [PK_BannersFiles] on [dbo].[BannerFiles]'
	ALTER TABLE [dbo].[BannerFiles] ADD CONSTRAINT [PK_BannersFiles] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_BannerFile_DownloadFile]') AND parent_object_id = OBJECT_ID('BannerFiles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[BannerFiles]'
	ALTER TABLE [dbo].[BannerFiles] ADD
	CONSTRAINT [FK_BannerFile_DownloadFile] FOREIGN KEY ([fileId]) REFERENCES [dbo].[Downloads] ([downloadId])
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_BannerFiles_BannerFile]') AND parent_object_id = OBJECT_ID('BannerFiles'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[BannerFiles]'
	ALTER TABLE [dbo].[BannerFiles] ADD
	CONSTRAINT [FK_BannerFiles_BannerFile] FOREIGN KEY ([BannerId]) REFERENCES [dbo].[Banners] ([Id])
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FriendlyRoutes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FriendlyRoutes]'
	CREATE TABLE [dbo].[FriendlyRoutes]
	(
	[Id] [uniqueidentifier] NOT NULL,
	[Culture] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Area] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Controller] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Action] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[Url] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[UrlParams] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
	[contentId] [uniqueidentifier] NULL,
	[menuId] [uniqueidentifier] NULL
	)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FriendlyRoutes]') AND parent_object_id = OBJECT_ID('FriendlyRoutes'))
BEGIN
	PRINT N'Creating primary key [PK_FriendlyRoutes] on [dbo].[FriendlyRoutes]'
	ALTER TABLE [dbo].[FriendlyRoutes] ADD CONSTRAINT [PK_FriendlyRoutes] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FriendlyRoute_Content]') AND parent_object_id = OBJECT_ID('FriendlyRoutes'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[FriendlyRoutes]'
	ALTER TABLE [dbo].[FriendlyRoutes] ADD
	CONSTRAINT [FK_FriendlyRoute_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FriendlyRoute_MenuEntry]') AND parent_object_id = OBJECT_ID('FriendlyRoutes'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[FriendlyRoutes]'
	ALTER TABLE [dbo].[FriendlyRoutes] ADD
	CONSTRAINT [FK_FriendlyRoute_MenuEntry] FOREIGN KEY ([menuId]) REFERENCES [dbo].[MenuEntry] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Borramos la tabla ArticleCategories y FileCategories, y metemos sus datos en una nueva tabla que auna a todas las Categorías de abox, que se 
llama StaticContentCategories */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'StaticContentCategories') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[StaticContentCategories]'
	CREATE TABLE [dbo].[StaticContentCategories]
	(
		[categoryId] [uniqueidentifier] NOT NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[IsProtected] [bit] NOT NULL CONSTRAINT [DF_StaticContentCategories_IsProtected] DEFAULT ((0)),
		[Entity] [nvarchar] (50) COLLATE Modern_Spanish_CI_AS NOT NULL,
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DECLARE @RowCnt int
	DECLARE @MaxRows int
	
	DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
    INSERT INTO @Import (id) SELECT categoryId FROM [ArticleCategories]
		
	SELECT @MaxRows=COUNT(*) FROM @Import
	SELECT @RowCnt = 1

	WHILE @RowCnt <= @MaxRows
	BEGIN
		DECLARE @categoryId uniqueidentifier
		DECLARE @title varchar(255)
		DECLARE @description varchar(255)
						
		SELECT @categoryId = categoryId, @title= title, @description=description  FROM ArticleCategories WHERE categoryId IN (SELECT Id from @Import where rownum = @RowCnt )
	
	    INSERT INTO StaticContentCategories ([categoryId],[Title],[Description],[Entity]) VALUES (@categoryId,@title,@description,'Category')
	
	SELECT @RowCnt = @RowCnt + 1
	END
	

	IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FileCategories') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
		DECLARE @RowCntFiles int
		DECLARE @MaxRowsFiles int
	
		DECLARE @ImportFile TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
		INSERT INTO @ImportFile (id) SELECT categoryId FROM [FileCategories]
		
		SELECT @MaxRowsFiles=COUNT(*) FROM @ImportFile
		SELECT @RowCntFiles = 1

		WHILE @RowCntFiles <= @MaxRowsFiles
		BEGIN
			DECLARE @categoryIdFile uniqueidentifier
			DECLARE @titleFile varchar(255)
			DECLARE @descriptionFile varchar(255)
			DECLARE @isProtected int
						
			SELECT @categoryIdFile = categoryId, @titleFile= title, @descriptionFile=description,  @isProtected=isProtected  FROM FileCategories WHERE categoryId IN (SELECT Id from @ImportFile where rownum = @RowCntFiles )
	
			INSERT INTO StaticContentCategories ([categoryId],[Title],[Description],[Entity],[IsProtected]) VALUES (@categoryIdFile,@titleFile,@descriptionFile,'FileCategory',@isProtected)
	
		SELECT @RowCntFiles = @RowCntFiles + 1
		END
	END
	
	PRINT N'Creating primary key [PK_StaticContentCategories] on [dbo].[StaticContentCategories]'
	ALTER TABLE [dbo].[StaticContentCategories] ADD CONSTRAINT [PK_StaticContentCategories] PRIMARY KEY CLUSTERED ([categoryId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[StaticContentCategories]'
	ALTER TABLE [dbo].[StaticContentCategories] ADD
	CONSTRAINT [FK_StaticContentCategory_Category] FOREIGN KEY ([categoryId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys from [dbo].[ArticleCategories]'
	ALTER TABLE [dbo].[ArticleCategories] DROP
	CONSTRAINT [FK_Category_Category]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[ArticleCategories]'
	ALTER TABLE [dbo].[ArticleCategories] DROP CONSTRAINT [PK_ArticleCategories]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[ArticleCategories]'
	DROP TABLE [dbo].[ArticleCategories]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FileCategories') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
		PRINT N'Dropping foreign keys from [dbo].[FileCategories]'
		ALTER TABLE [dbo].[FileCategories] DROP
		CONSTRAINT [FK_FileCategory_Category]
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
		IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FileCategory_ParentCategory]') AND parent_object_id = OBJECT_ID('FileCategories'))
		BEGIN
			PRINT N'Dropping foreign keys from [dbo].[FileCategories]'
			ALTER TABLE [dbo].[FileCategories] DROP
			CONSTRAINT [FK_FileCategory_ParentCategory]
			IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
			IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		END


		PRINT N'Dropping constraints from [dbo].[FileCategories]'
		ALTER TABLE [dbo].[FileCategories] DROP CONSTRAINT [PK_FileCategories]
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


		PRINT N'Dropping constraints from [dbo].[FileCategories]'
		ALTER TABLE [dbo].[FileCategories] DROP CONSTRAINT [DF_FileCategories_IsProtected]
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

		PRINT N'Dropping [dbo].[FileCategories]'
		DROP TABLE [dbo].[FileCategories]
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	END

END

GO

/* Cambiamos en la tabla Comments, la fila articleId a staticContentId, puesto que ahora se pueden hacer comentarios a todos los contenidos*/
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Comments' AND column_name = 'articleId')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[Comments]'
	IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ArticleComments_Comment]') AND parent_object_id = OBJECT_ID('Comments'))
	BEGIN
		ALTER TABLE [dbo].[Comments] DROP
		CONSTRAINT [FK_ArticleComments_Comment]
		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END

	PRINT N'Altering [dbo].[Comments]'
	
	IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Comments' AND column_name = 'ContentId')
	BEGIN
		ALTER TABLE [dbo].[Comments] ADD [ContentId] [uniqueidentifier] NULL
	END

	IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Comments' AND column_name = 'staticContentId')
	BEGIN
		ALTER TABLE [dbo].[Comments] ADD [staticContentId] [uniqueidentifier] NULL
	END
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Comments] DROP
	COLUMN [articleId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Comments] ALTER COLUMN [Text] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL
	ALTER TABLE [dbo].[Comments] ALTER COLUMN [Language] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL
	ALTER TABLE [dbo].[Comments] ALTER COLUMN [UserName] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Comments]'
	ALTER TABLE [dbo].[Comments] ADD
	CONSTRAINT [staticContentId] FOREIGN KEY ([ContentId]) REFERENCES [dbo].[StaticContents] ([Id]),
	CONSTRAINT [FK_StaticContentComments_Comment] FOREIGN KEY ([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id])

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Añadimos la propiedad PrerequesitedId a la tabla CaseFolderElements*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'CaseFolderElements' AND column_name = 'PrerequisiteId')
BEGIN
	PRINT N'Altering [dbo].[CaseFolderElements]'
	ALTER TABLE [dbo].[CaseFolderElements] ADD
	[PrerequisiteId] [int] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Adding foreign keys to [dbo].[CaseFolderElements]'
	ALTER TABLE [dbo].[CaseFolderElements] ADD
	CONSTRAINT [FK_CaseFolderElement_Prerequisite] FOREIGN KEY ([PrerequisiteId]) REFERENCES [dbo].[CaseFolderElements] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO
/*Los nombres de los menús, pasan a se cultureStrings*/
DECLARE @charactersName int
SELECT @charactersName=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Menu' AND column_name = 'Name'

IF ( @charactersName = 255)BEGIN
	PRINT N'Creating [dbo].[tmp_rg_xx_Menu]'

	IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'tmp_rg_xx_Menu') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
		CREATE TABLE [dbo].[tmp_rg_xx_Menu]
		(
			[id] [int] NOT NULL IDENTITY(1, 1),
			[code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
			[position] [int] NOT NULL,
			[name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
			[defaultRoute] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
			[defaultRouteTarget] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
			[root] [uniqueidentifier] NULL,
			[SiteViewId] [int] NULL,
			[ModuleName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
			[StaticContentId] [uniqueidentifier] NULL,
			[ShowInSiteMap] [bit] NULL CONSTRAINT [DF_Menu_ShowInSiteMap] DEFAULT ((1))
		)

		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
	
	
	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_Menu]'
	CREATE TABLE [dbo].[back_rg_xx_Menu]
	(
		[id] [int] NOT NULL IDENTITY(1, 1),
		[code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[position] [int] NOT NULL,
		[name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[defaultRoute] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[defaultRouteTarget] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[root] [uniqueidentifier] NULL,
		[SiteViewId] [int] NULL,
		[ModuleName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[StaticContentId] [uniqueidentifier] NULL,
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_Menu]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	INSERT INTO [dbo].[back_rg_xx_Menu]([code],[position],[name],[defaultRoute],[defaultRouteTarget],[root],[SiteViewId],[ModuleName],[StaticContentId]) SELECT [code],[position],[name],[defaultRoute],[defaultRouteTarget],[root],[SiteViewId],[ModuleName],[StaticContentId] FROM [dbo].[Menu]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[Workflows]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[Menu]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Copy to tmp_rg_xx_workflows'
	/*Copia los datos de la tabla de respaldo a la tabla con la estructura correcta.*/
	SET IDENTITY_INSERT [tmp_rg_xx_Menu] ON
	INSERT INTO [dbo].[tmp_rg_xx_Menu] ([id],[code],[position],[name],[defaultRoute],[defaultRouteTarget],[root],[SiteViewId],[ModuleName],[StaticContentId]) SELECT [id],[code],[position],'<string default="es-ES"><value lang="es-ES">'+[name] + '</value></string>',[defaultRoute],[defaultRouteTarget],[root],[SiteViewId],[ModuleName],[StaticContentId] FROM [dbo].[back_rg_xx_Menu]
	SET IDENTITY_INSERT [tmp_rg_xx_Menu] OFF
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_Menu]', N'Menu'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_Menu]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PK_Menu] on [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] ADD CONSTRAINT [PK_Menu] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] ADD
	CONSTRAINT [FK_Menu_RootEntry] FOREIGN KEY ([root]) REFERENCES [dbo].[MenuEntry] ([id]),
	CONSTRAINT [FK_SiteViewMenus_Menu] FOREIGN KEY ([SiteViewId]) REFERENCES [dbo].[SiteView] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


/* Añadimos la propiedad MailingSummaryTemplateId a la tabla EntityTypes*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'MailingSummaryTemplateId')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD [MailingSummaryTemplateId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_EntityTypeBase_MailingSummaryTemplate] FOREIGN KEY ([MailingSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/* Añadimos la propiedad ListSummaryTemplateId a la tabla EntityTypes*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'ListSummaryTemplateId')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD	[ListSummaryTemplateId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD CONSTRAINT [FK_EntityTypeBase_ListSummaryTemplate] FOREIGN KEY ([ListSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/* Añadimos la propiedad NoInheritMailingSummaryTemplate a la tabla EntityTypes*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'NoInheritMailingSummaryTemplate')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD[NoInheritMailingSummaryTemplate] [bit] NOT NULL CONSTRAINT [DF_EntityTypes_NoInheritMailingSummaryTemplate] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/* Añadimos la propiedad NoInheritListSummaryTemplate a la tabla EntityTypes*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'NoInheritListSummaryTemplate')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[NoInheritListSummaryTemplate] [bit] NOT NULL CONSTRAINT [DF_EntityTypes_NoInheritListSummaryTemplate] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Añadimos la propiedad HasFriendlyUrl a la tabla MenuEntry*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'HasFriendlyUrl')
BEGIN
	PRINT N'Altering [dbo].[MenuEntry]'
	ALTER TABLE [dbo].[MenuEntry] ADD
	[HasFriendlyUrl] [bit] NULL CONSTRAINT [DF_MenuEntry_HasFriendlyUrl] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Añadimos la propiedad ShowInSiteMap a la tabla MenuEntry*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'ShowInSiteMap')
BEGIN
	PRINT N'Altering [dbo].[MenuEntry]'
	ALTER TABLE [dbo].[MenuEntry] ADD
	[ShowInSiteMap] [bit] NULL CONSTRAINT [DF_MenuEntry_ShowInSiteMap] DEFAULT ((1))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'SiteView' AND column_name = 'DateCreated')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] DROP
	CONSTRAINT [FK_SiteView_Role]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] DROP
	CONSTRAINT [FK_SiteViewMenus_Menu]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Dropping foreign keys from [dbo].[SiteView]'

	ALTER TABLE [dbo].[SiteView] DROP
	CONSTRAINT [FK_SiteView_Logo]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Dropping constraints from [dbo].[SiteView]'
	ALTER TABLE [dbo].[SiteView] DROP CONSTRAINT [PK_SiteView]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[SiteView]'
	ALTER TABLE [dbo].[SiteView] DROP CONSTRAINT [DF_SiteView_IsProtected]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	PRINT N'Rebuilding [dbo].[SiteView]'

	CREATE TABLE [dbo].[tmp_rg_xx_SiteView]
	(
		[id] [int] NOT NULL IDENTITY(1, 1),
		[name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[theme] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[domain] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[defaultRoute] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[defaultLanguage] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[languages] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL,
		[isDefault] [bit] NOT NULL,
		[isProtected] [bit] NOT NULL CONSTRAINT [DF_SiteView_IsProtected] DEFAULT ((0)),
		[LogoId] [uniqueidentifier] NULL,
		[NotFoundImageId] [uniqueidentifier] NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL CONSTRAINT [DF_SiteView_Title] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>'),
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL CONSTRAINT [DF_SiteView_Description] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>')
	)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_SiteView] ON
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	INSERT INTO [dbo].[tmp_rg_xx_SiteView]([id], [name], [theme], [domain], [defaultRoute], [defaultLanguage], [languages], [isDefault], [isProtected], [LogoId], [DateCreated], [DateModified]) SELECT [id], [name], [theme], [domain], [defaultRoute], [defaultLanguage], [languages], [isDefault], [isProtected], [LogoId], GETUTCDATE(), GETUTCDATE() FROM [dbo].[SiteView]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_SiteView] OFF
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[SiteView]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_SiteView]', N'SiteView'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Creating primary key [PK_SiteView] on [dbo].[SiteView]'
	ALTER TABLE [dbo].[SiteView] ADD CONSTRAINT [PK_SiteView] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[RolesSiteViews]'
	ALTER TABLE [dbo].[RolesSiteViews] ADD
	CONSTRAINT [FK_SiteView_Role] FOREIGN KEY ([siteViewId]) REFERENCES [dbo].[SiteView] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Adding foreign keys to [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] ADD
	CONSTRAINT [FK_SiteViewMenus_Menu] FOREIGN KEY ([SiteViewId]) REFERENCES [dbo].[SiteView] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Adding foreign keys to [dbo].[SiteView]'
	ALTER TABLE [dbo].[SiteView] ADD
	CONSTRAINT [FK_SiteView_Logo] FOREIGN KEY ([LogoId]) REFERENCES [dbo].[FileContents] ([contentId]),
	CONSTRAINT [FK_SiteView_NotFoundImage] FOREIGN KEY ([NotFoundImageId]) REFERENCES [dbo].[FileContents] ([contentId])

END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ListElements' AND column_name = 'Type')
BEGIN
	PRINT N'Altering [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	[Type] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_ListElements_Type] DEFAULT ('field')
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ListElements' AND column_name = 'SiteId')
BEGIN
	PRINT N'Altering [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	[SiteId] [int] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ListElements' AND column_name = 'ContentId')
BEGIN
	PRINT N'Altering [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	[ContentId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteViewKeyWords_MetaTagListElement]') AND parent_object_id = OBJECT_ID('ListElements'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	CONSTRAINT [FK_SiteViewKeyWords_MetaTagListElement] FOREIGN KEY ([SiteId]) REFERENCES [dbo].[SiteView] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentMetaKeyWords_MetaTagListElement]') AND parent_object_id = OBJECT_ID('ListElements'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	CONSTRAINT [FK_StaticContentMetaKeyWords_MetaTagListElement] FOREIGN KEY ([ContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_Articles_IsArchived]') AND parent_object_id = OBJECT_ID('Articles'))
BEGIN
	PRINT N'Deleting foreign key to [Articles]'
	ALTER TABLE [dbo].[Articles] DROP
	CONSTRAINT [FK_Article_Article],
	CONSTRAINT [FK_ArticleTypeArticles_Article],
	CONSTRAINT [FK_Article_Image]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Deleting foreign key to [Events]'
	ALTER TABLE [dbo].[Events] DROP	CONSTRAINT [FK_ArticleEvents_Event]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Deleting primary key to [Articles]'
	ALTER TABLE [dbo].[Articles] DROP CONSTRAINT [PK_Articles]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Articles]'
	CREATE TABLE [dbo].[tmp_rg_xx_Articles]
	(
		[articleId] [uniqueidentifier] NOT NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Summary] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[body] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[PublishDate] [datetime] NULL,
		[ExpirationDate] [datetime] NULL,
		[IsArchived] [bit] NOT NULL CONSTRAINT [DF_Articles_IsArchived] DEFAULT ((0)),
		[WorkflowStateDate] [datetime] NULL,
		[WorkflowState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[articleTypeId] [uniqueidentifier] NOT NULL,
		[image] [uniqueidentifier] NULL,
		[idArticleType] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	INSERT INTO [dbo].[tmp_rg_xx_Articles]([articleId],[Title],[Summary],[body],[DateCreated],[DateModified],[PublishDate],[ExpirationDate],[IsArchived],[WorkflowStateDate],[WorkflowState],[articleTypeId],[image],[idArticleType]) SELECT [articleId],[Title],[Summary],[body],[DateCreated],[DateModified],[PublishDate],[ExpirationDate],[IsArchived],[WorkflowStateDate],[WorkflowState],[articleTypeId],[image],[idArticleType] FROM [dbo].[Articles]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[Articles]', N'Articles_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[Articles_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Articles]', N'Articles'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Articles] on [dbo].[Articles]'
	ALTER TABLE [dbo].[Articles] ADD CONSTRAINT [PK_Articles] PRIMARY KEY CLUSTERED ([articleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Articles]'
	ALTER TABLE [dbo].[Articles] ADD
	CONSTRAINT [FK_Article_Article] FOREIGN KEY ([articleId]) REFERENCES [dbo].[StaticContents] ([Id]),
	CONSTRAINT [FK_ArticleTypeArticles_Article] FOREIGN KEY ([articleTypeId]) REFERENCES [dbo].[EntityTypes] ([id]),
	CONSTRAINT [FK_Article_Image] FOREIGN KEY ([image]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Events]'
	ALTER TABLE [dbo].[Events] ADD
	CONSTRAINT [FK_ArticleEvents_Event] FOREIGN KEY ([articleId]) REFERENCES [dbo].[Articles] ([articleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_Fields_Featured]') AND parent_object_id = OBJECT_ID('Fields'))
BEGIN
	PRINT N'Dropping foreign keys to [dbo].[Fields]'
	ALTER TABLE [dbo].[Fields] DROP CONSTRAINT [FK_Field_MasterList]
	ALTER TABLE [dbo].[Fields] DROP CONSTRAINT [FK_SchemaFields_Field]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[FieldViewRoles]'
	ALTER TABLE [dbo].[FieldViewRoles] DROP
	CONSTRAINT [FK_FieldViewRoles_FieldId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[FieldEditRoles]'
	ALTER TABLE [dbo].[FieldEditRoles] DROP
	CONSTRAINT [FK_FieldEditRoles_FieldId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[FieldValues]'
	ALTER TABLE [dbo].[FieldValues] DROP
	CONSTRAINT [FK_FieldFieldValues_FieldValue]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] DROP
	CONSTRAINT [FK_FieldListElements_ListElement]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Deleting primary key to [Fields]'
	ALTER TABLE [dbo].[Fields] DROP CONSTRAINT [PK_Fields]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Fields]'
	CREATE TABLE [dbo].[tmp_rg_xx_Fields]
	(
		[fieldId] [int] NOT NULL IDENTITY(1, 1),
		[type] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL CONSTRAINT [DF_Fields_Description] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>'),
		[defaultValue] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[minValue] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[maxValue] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[compulsory] [bit] NULL,
		[searchable] [bit] NULL,
		[featured] [bit] NOT NULL CONSTRAINT [DF_Fields_Featured] DEFAULT ((0)),
		[position] [int] NOT NULL,
		[schemaId] [int] NULL,
		[masterListId] [uniqueidentifier] NULL,
		[showChildLists] [bit] NULL,
		[dateCreated] [datetime] NULL,
		[dateModified] [datetime] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_Fields] ON
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	INSERT INTO [dbo].[tmp_rg_xx_Fields]([fieldId],[type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified]) SELECT [fieldId],[type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified] FROM [dbo].[Fields]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_Fields] OFF
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[Fields]', N'Fields_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[Fields_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Fields]', N'Fields'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Fields] on [dbo].[Fields]'
	ALTER TABLE [dbo].[Fields] ADD CONSTRAINT [PK_Fields] PRIMARY KEY CLUSTERED ([fieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Fields]'
	ALTER TABLE [dbo].[Fields] ADD CONSTRAINT [FK_Field_MasterList] FOREIGN KEY ([masterListId]) REFERENCES [dbo].[MasterLists] ([id])
	ALTER TABLE [dbo].[Fields] ADD CONSTRAINT [FK_SchemaFields_Field] FOREIGN KEY ([schemaId]) REFERENCES [dbo].[Schemas] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FieldViewRoles]'
	ALTER TABLE [dbo].[FieldViewRoles] ADD
	CONSTRAINT [FK_FieldViewRoles_FieldId] FOREIGN KEY ([fieldId]) REFERENCES [dbo].[Fields] ([fieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FieldEditRoles]'
	ALTER TABLE [dbo].[FieldEditRoles] ADD
	CONSTRAINT [FK_FieldEditRoles_FieldId] FOREIGN KEY ([fieldId]) REFERENCES [dbo].[Fields] ([fieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FieldValues]'
	ALTER TABLE [dbo].[FieldValues] ADD
	CONSTRAINT [FK_FieldFieldValues_FieldValue] FOREIGN KEY ([fieldId]) REFERENCES [dbo].[Fields] ([fieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	CONSTRAINT [FK_FieldListElements_ListElement] FOREIGN KEY ([fieldId]) REFERENCES [dbo].[Fields] ([fieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_Organizations_Enabled]') AND parent_object_id = OBJECT_ID('Organizations'))
BEGIN
	PRINT N'Dropping foreign keys to [dbo].[Organizations]'
	ALTER TABLE [dbo].[Organizations] DROP 
	CONSTRAINT [FK_Organization_Content],
	CONSTRAINT [FK_OrganizationChildren_Organization],
    CONSTRAINT [FK_OrganizationTypeOrganizations_Organization]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
		
	PRINT N'Adding foreign keys to [dbo].[MailListOrganizations]'
	ALTER TABLE [dbo].[MailListOrganizations] DROP
	CONSTRAINT [FK64A38377229C6349]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[OrganizationsOrganizationGroups]'
	ALTER TABLE [dbo].[OrganizationsOrganizationGroups] DROP
	CONSTRAINT [FK_Organization_OrganizationGroup]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[RolesOrganizations]'
	ALTER TABLE [dbo].[RolesOrganizations] DROP
	CONSTRAINT [FK_Organizations_OrganizationId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[UsersOrganizations]'
	ALTER TABLE [dbo].[UsersOrganizations] DROP
	CONSTRAINT [FK_User_Organization]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Deleting primary key to [Organizations]'
	ALTER TABLE [dbo].[Organizations] DROP CONSTRAINT [PK_Organizations]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Organizations]'
	CREATE TABLE [dbo].[tmp_rg_xx_Organizations]
	(
		[id] [uniqueidentifier] NOT NULL,
		[name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[Code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[dateCreated] [datetime] NULL,
		[dateModified] [datetime] NULL,
		[Enabled] [bit] NOT NULL CONSTRAINT [DF_Organizations_Enabled] DEFAULT ((1)),
		[idOrganizationType] [uniqueidentifier] NULL,
		[contentId] [uniqueidentifier] NULL,
		[parentId] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	INSERT INTO [dbo].[tmp_rg_xx_Organizations]([id],[name],[description],[Code],[dateCreated],[dateModified],[Enabled],[idOrganizationType],[contentId],[parentId]) SELECT [id],[name],[description],[Code],[dateCreated],[dateModified],[Enabled],[idOrganizationType],[contentId],[parentId] FROM [dbo].[Organizations]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[Organizations]', N'Organizations_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[Organizations_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Organizations]', N'Organizations'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Organizations] on [dbo].[Organizations]'
	ALTER TABLE [dbo].[Organizations] ADD CONSTRAINT [PK_Organizations] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Organizations] ADD CONSTRAINT [UQ_Organizations_ContentId] UNIQUE NONCLUSTERED ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Organizations]'
	ALTER TABLE [dbo].[Organizations] ADD 
	CONSTRAINT [FK_Organization_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[OrganizationContents] ([organizationContentId]),
	CONSTRAINT [FK_OrganizationChildren_Organization] FOREIGN KEY ([parentId]) REFERENCES [dbo].[Organizations] ([id]),
    CONSTRAINT [FK_OrganizationTypeOrganizations_Organization] FOREIGN KEY ([idOrganizationType]) REFERENCES [dbo].[EntityTypes] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
		
	PRINT N'Adding foreign keys to [dbo].[MailListOrganizations]'
	ALTER TABLE [dbo].[MailListOrganizations] ADD
	CONSTRAINT [FK64A38377229C6349] FOREIGN KEY ([OrganizationId]) REFERENCES [dbo].[Organizations] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[OrganizationsOrganizationGroups]'
	ALTER TABLE [dbo].[OrganizationsOrganizationGroups] ADD
	CONSTRAINT [FK_Organization_OrganizationGroup] FOREIGN KEY ([organizationId]) REFERENCES [dbo].[Organizations] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[RolesOrganizations]'
	ALTER TABLE [dbo].[RolesOrganizations] ADD
	CONSTRAINT [FK_Organizations_OrganizationId] FOREIGN KEY ([organizationId]) REFERENCES [dbo].[Organizations] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[UsersOrganizations]'
	ALTER TABLE [dbo].[UsersOrganizations] ADD
	CONSTRAINT [FK_User_Organization] FOREIGN KEY ([organizationId]) REFERENCES [dbo].[Organizations] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_StaticContentLog_Target]') AND parent_object_id = OBJECT_ID('StaticContentLog'))
BEGIN
	PRINT N'Deleting foreign key to [StaticContentLog]'
	ALTER TABLE [dbo].[StaticContentLog] DROP 
	CONSTRAINT [FK_StaticContentLog_StaticContent],
	CONSTRAINT [FK_StaticContentLog_User]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Deleting primary key to [StaticContentLog]'
	ALTER TABLE [dbo].[StaticContentLog] DROP CONSTRAINT [PK_StaticContentLog]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating [dbo].[tmp_rg_xx_StaticContentLog]'
	CREATE TABLE [dbo].[tmp_rg_xx_StaticContentLog]
	(
		[id] [int] NOT NULL IDENTITY(1, 1),
		[userId] [uniqueidentifier] NULL,
		[staticContentId] [uniqueidentifier] NULL,
		[Target] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_StaticContentLog_Target] DEFAULT ('Adapting.Document.Domain.Document, Adapting.Document'),
		[Module] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_StaticContentLog_Module] DEFAULT ('document'),
		[Date] [datetime] NOT NULL,
		[Ip] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_StaticContentLog] ON
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	INSERT INTO [dbo].[tmp_rg_xx_StaticContentLog]([id],[userId],[staticContentId],[Target],[Module],[Date],[Ip]) SELECT [id],[userId],[staticContentId],[Target],[Module],[Date],[Ip] FROM [dbo].[StaticContentLog]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	SET IDENTITY_INSERT [dbo].[tmp_rg_xx_StaticContentLog] OFF
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[StaticContentLog]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_StaticContentLog]', N'StaticContentLog'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_StaticContentLog] on [dbo].[StaticContentLog]'
	ALTER TABLE [dbo].[StaticContentLog] ADD CONSTRAINT [PK_StaticContentLog] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[StaticContentLog]'
	ALTER TABLE [dbo].[StaticContentLog] ADD 
	CONSTRAINT [FK_StaticContentLog_StaticContent] FOREIGN KEY ([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id]),
	CONSTRAINT [FK_StaticContentLog_User] FOREIGN KEY ([userId]) REFERENCES [dbo].[Users] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_Tasks_Progress]') AND parent_object_id = OBJECT_ID('Tasks'))
BEGIN
	PRINT N'Deleting foreign key to [Tasks]'
	ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [FK_TaskCategoryTasks_Task]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[TasksRoles]'
	ALTER TABLE [dbo].[TasksRoles] DROP CONSTRAINT [FK_Task_Role]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
		
	PRINT N'Dropping default key [DF_Tasks_IsCompleted] on [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [DF_Tasks_IsCompleted]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping default key [DF_Tasks_IsArchived] on [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [DF_Tasks_IsArchived]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Dropping primary key [PK_Tasks] on [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] DROP CONSTRAINT [PK_Tasks]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Tasks]'
	CREATE TABLE [dbo].[tmp_rg_xx_Tasks]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL,
		[ExpirationDate] [datetime] NULL,
		[AlarmDate] [datetime] NULL,
		[Priority] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[SourceController] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[SourceId] [uniqueidentifier] NOT NULL,
		[SourceCode] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[SourceName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[SourceState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[IsArchived] [bit] NOT NULL CONSTRAINT [DF_Tasks_IsArchived] DEFAULT ((0)),
		[ArchivedTime] [datetime] NULL,
		[IsCompleted] [bit] NOT NULL CONSTRAINT [DF_Tasks_IsCompleted] DEFAULT ((0)),
		[CompletedTime] [datetime] NULL,
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[UserCreator] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[WorkflowId] [uniqueidentifier] NULL,
		[TransitionName] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[Progress] [nvarchar] (20) COLLATE Modern_Spanish_CI_AS NULL CONSTRAINT [DF_Tasks_Progress] DEFAULT ('0 %'),
		[CategoryId] [uniqueidentifier] NULL,
		[Link] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	UPDATE [dbo].[Tasks] SET Progress='0 %' WHERE Progress IS NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	INSERT INTO [dbo].[tmp_rg_xx_Tasks]([Id],[Name],[DateCreated],[DateModified],[ExpirationDate],[AlarmDate],[Priority],[SourceController],[SourceId],[SourceCode],[SourceName],[SourceState],[IsArchived],[ArchivedTime],[IsCompleted],[CompletedTime],[Description],[UserCreator],[WorkflowId],[TransitionName],[Progress],[CategoryId],[Link]) SELECT [Id],[Name],[DateCreated],[DateModified],[ExpirationDate],[AlarmDate],[Priority],[SourceController],[SourceId],[SourceCode],[SourceName],[SourceState],[IsArchived],[ArchivedTime],[IsCompleted],[CompletedTime],[Description],[UserCreator],[WorkflowId],[TransitionName],[Progress],[CategoryId],[Link] FROM [dbo].[Tasks]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	EXEC sp_rename N'[dbo].[Tasks]', N'Tasks_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[Tasks_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Tasks]', N'Tasks'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Tasks] on [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD CONSTRAINT [PK_Tasks] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD CONSTRAINT [FK_TaskCategoryTasks_Task] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[TaskCategories] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[TasksRoles]'
	ALTER TABLE [dbo].[TasksRoles] ADD CONSTRAINT [FK_Task_Role] FOREIGN KEY ([TaskId]) REFERENCES [dbo].[Tasks] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_WebPages_IsArchived]') AND parent_object_id = OBJECT_ID('WebPages'))
BEGIN
	PRINT N'Deleting foreign key to [WebPages]'
	ALTER TABLE [dbo].[WebPages] DROP 
	CONSTRAINT [FK_WebPage_EntityType],
	CONSTRAINT [FK_WebPage_Template],
	CONSTRAINT [FK_WebPage_Webpage]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'DROPPING foreign keys to [dbo].[WebPageContents]'
	ALTER TABLE [dbo].[WebPageContents] DROP 
	CONSTRAINT [FK_WebPageContentRelations_WebPageContentRelation] 
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping primary key [PK_WebPages] on [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] DROP CONSTRAINT [PK_WebPages]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_WebPages]'
	CREATE TABLE [dbo].[tmp_rg_xx_WebPages]
	(
		[webPageId] [uniqueidentifier] NOT NULL,
		[Title] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Body] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[BodyBackup] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NULL,
		[WorkflowStateDate] [datetime] NULL,
		[WorkflowState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[IsArchived] [bit] NOT NULL CONSTRAINT [DF_WebPages_IsArchived] DEFAULT ((0)),
		[templateId] [uniqueidentifier] NULL,
		[webPageTypeId] [uniqueidentifier] NOT NULL,
		[banner] [uniqueidentifier] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	INSERT INTO [dbo].[tmp_rg_xx_WebPages]([webPageId],[Title],[Body],[BodyBackup],[WorkflowStateDate],[WorkflowState],[IsArchived],[templateId],[webPageTypeId],[banner]) SELECT [webPageId],[Title],[Body],[BodyBackup],[WorkflowStateDate],[WorkflowState],[IsArchived],[templateId],[webPageTypeId],[banner] FROM [dbo].[WebPages]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	EXEC sp_rename N'[dbo].[WebPages]', N'WebPages_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[WebPages_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_WebPages]', N'WebPages'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_WebPages] on [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD CONSTRAINT [PK_WebPages] PRIMARY KEY CLUSTERED ([webPageId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD 
	CONSTRAINT [FK_WebPage_EntityType] FOREIGN KEY ([webPageTypeId]) REFERENCES [dbo].[EntityTypes] ([id]),
	CONSTRAINT [FK_WebPage_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_WebPage_Webpage] FOREIGN KEY ([webPageId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[WebPageContents]'
	ALTER TABLE [dbo].[WebPageContents] ADD 
	CONSTRAINT [FK_WebPageContentRelations_WebPageContentRelation] FOREIGN KEY ([webPageId]) REFERENCES [dbo].[WebPages] ([webPageId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[DF_Workflows_EntityName]') AND parent_object_id = OBJECT_ID('Workflows'))
BEGIN
	PRINT N'Deleting foreign key to [Workflows]'
	ALTER TABLE [dbo].[Workflows] DROP CONSTRAINT [FK_Workflow_WorkflowFile]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] DROP 
	CONSTRAINT [FK_WorkflowEntityTypes_EntityTypeBase]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping default key [DF_Workflows_IsProtected] on [dbo].[Tasks]'
	ALTER TABLE [dbo].[Workflows] DROP CONSTRAINT [DF_Workflows_IsProtected]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping primary key [PK_Workflows] on [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] DROP CONSTRAINT [PK_Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Workflows]'
	CREATE TABLE [dbo].[tmp_rg_xx_Workflows]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[Code] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[IsAvailable] [bit] NOT NULL,
		[IsFrozen] [bit] NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[WorkflowFile] [uniqueidentifier] NULL,
		[EntityName] [nvarchar] (80) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_Workflows_EntityName] DEFAULT ('Document'),
		[isProtected] [bit] NOT NULL CONSTRAINT [DF_Workflows_IsProtected] DEFAULT ((0))
	)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	INSERT INTO [dbo].[tmp_rg_xx_Workflows]([Id],[Name],[Code],[IsAvailable],[IsFrozen],[DateCreated],[DateModified],[WorkflowFile],[EntityName],[isProtected]) SELECT [Id],[Name],[Code],[IsAvailable],[IsFrozen],[DateCreated],[DateModified],[WorkflowFile],[EntityName],[isProtected] FROM [dbo].[Workflows]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	EXEC sp_rename N'[dbo].[Workflows]', N'Workflows_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[Workflows_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Workflows]', N'Workflows'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Workflows] on [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] ADD CONSTRAINT [PK_Workflows] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Workflows]'
	ALTER TABLE [dbo].[Workflows] ADD CONSTRAINT [FK_Workflow_WorkflowFile] FOREIGN KEY ([WorkflowFile]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD 
	CONSTRAINT [FK_WorkflowEntityTypes_EntityTypeBase] FOREIGN KEY ([workflowId]) REFERENCES [dbo].[Workflows] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'spu_templatesFilesProcedure') AND type in (N'P', N'PC'))
DROP PROCEDURE spu_templatesFilesProcedure
GO
CREATE PROCEDURE spu_templatesFilesProcedure
		AS
		BEGIN
		PRINT N'Rebuilding [dbo].[tmp_rg_xx_Templates]'
		
END

GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION


IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Templates' AND column_name = 'templateFile')
BEGIN	
	PRINT N'Dropping foreign keys from [dbo].[EntityTypes]'

	IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_ListSummaryTemplate]') AND parent_object_id = OBJECT_ID('EntityTypes'))
	BEGIN
		ALTER TABLE [dbo].[EntityTypes] DROP CONSTRAINT [FK_EntityTypeBase_ListSummaryTemplate]
	END

	IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_MailingSummaryTemplate]') AND parent_object_id = OBJECT_ID('EntityTypes'))
	BEGIN
		ALTER TABLE [dbo].[EntityTypes] DROP CONSTRAINT [FK_EntityTypeBase_MailingSummaryTemplate]
	END
	
	IF EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_Template]') AND parent_object_id = OBJECT_ID('EntityTypes'))
	BEGIN
		ALTER TABLE [dbo].[EntityTypes] DROP CONSTRAINT [FK_EntityTypeBase_Template]
	END
	
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[Mailings]'
	ALTER TABLE [dbo].[Mailings] DROP
	CONSTRAINT [FK_Mailing_Template]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] DROP
	CONSTRAINT [FK_WebPage_Template]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[FormEntries]'
	ALTER TABLE [dbo].[FormEntries] DROP
	CONSTRAINT [FKE6F692B1847F670A]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] DROP
	CONSTRAINT [formId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] DROP
	CONSTRAINT [FK_Template_TemplateFile]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] DROP CONSTRAINT [PK_Templates]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	PRINT N'Creating [dbo].[FilesTemplates]'
	CREATE TABLE [dbo].[FilesTemplates]
	(
		[TemplateId] [uniqueidentifier] NOT NULL,
		[FileId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	CREATE TABLE [dbo].[tmp_rg_xx_Templates]
		(
			[Id] [uniqueidentifier] NOT NULL,
			[Name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL,
			[DateCreated] [datetime] NULL,
			[DateModified] [datetime] NULL,
			[IsDefault] [bit] NOT NULL CONSTRAINT [DF_Templates_IsDefault] DEFAULT ((0)),
			[TemplateType] [nvarchar] (50) COLLATE Modern_Spanish_CI_AS NOT NULL,
			[Entity] [nvarchar] (50) COLLATE Modern_Spanish_CI_AS NOT NULL
		)
						
	DECLARE @MaxRows int
	DECLARE @RowCnt int
		
	DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @Import (id) SELECT Id FROM [Templates]
			
	SELECT @MaxRows=COUNT(*) FROM @Import
	SELECT @RowCnt = 1

	EXEC sp_rename N'[dbo].[Templates]', N'Templates_old'
	
	WHILE @RowCnt <= @MaxRows
	BEGIN
		DECLARE @templateFile uniqueidentifier
		DECLARE @templateId uniqueidentifier
		DECLARE @entity varchar(255)
		DECLARE @name varchar(255)
		DECLARE @datecreated varchar(255)
		DECLARE @datemodified varchar(255)
		DECLARE @isdefault varchar(255)
		DECLARE @templateType varchar(255)
				
		 
				
		SELECT @templateFile=templateFile, @templateId=Id, @name=name, @datecreated=datecreated, @datemodified=datemodified, @isdefault=isdefault, @templateType=templateType  FROM Templates_old WHERE Id IN (SELECT Id from @Import where rownum = @RowCnt)
		
		SET @entity=@templateType
		SET @templateType='Content'
		
		IF (@entity='DocumentPresentation')
		BEGIN
			SET @templateType='MailingSummary'
			SET @Entity='Document'
		END
		
		IF (@entity='ArticlePresentation')
		BEGIN
			SET @templateType='MailingSummary'
			SET @Entity='Article'
		END
		
		IF (@entity='CaseFolderPresentation')
		BEGIN
			SET @templateType='MailingSummary'
			SET @Entity='CaseFolder'
		END
		
		INSERT INTO tmp_rg_xx_Templates ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[Entity]) VALUES (@templateId,@name,@datecreated,@datemodified,@isdefault,@templateType,@entity)
			
		IF (@templateFile IS NOT NULL)
		BEGIN
			INSERT INTO FilesTemplates ([templateId],[FileId]) VALUES (@templateId,@templateFile)
		END
		
		SELECT @RowCnt = @RowCnt + 1
	END
	
	
	DROP TABLE [dbo].[Templates_old]

	EXEC sp_rename N'[dbo].[tmp_rg_xx_Templates]', N'Templates'
		
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_Templates] on [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] ADD CONSTRAINT [PK_Templates] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_EntityTypeBase_ListSummaryTemplate] FOREIGN KEY ([ListSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_EntityTypeBase_MailingSummaryTemplate] FOREIGN KEY ([MailingSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_EntityTypeBase_Template] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Mailings]'
	ALTER TABLE [dbo].[Mailings] ADD
	CONSTRAINT [FK_Mailing_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD
	CONSTRAINT [FK_WebPage_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FormEntries]'
	ALTER TABLE [dbo].[FormEntries] ADD
	CONSTRAINT [FKE6F692B1847F670A] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] ADD
	CONSTRAINT [formId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_FilesTemplates] on [dbo].[FilesTemplates]'
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [PK_FilesTemplates] PRIMARY KEY CLUSTERED ([TemplateId], [FileId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FilesTemplates]'
	ALTER TABLE [dbo].[FilesTemplates] ADD
	CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Borramos el procedimiento almacenado*/
	DROP PROCEDURE spu_templatesFilesProcedure
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO
IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'StaticContents' AND column_name = 'MetaTitle')
BEGIN	
	PRINT N'Deleting foreign key to [StaticContents]'
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	ALTER TABLE [dbo].[AclCacheEntries]  DROP  CONSTRAINT [FK_StaticContentAclEntries_AclEntry]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheHierarchies] DROP  CONSTRAINT [FK_AclCacheHierarchy_Child]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheHierarchies] DROP  CONSTRAINT [FK_AclCacheHierarchy_Parent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Articles] DROP  CONSTRAINT [FK_Article_Article]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Comments] DROP CONSTRAINT [FK_StaticContentComments_Comment]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Comments] DROP CONSTRAINT [staticContentId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Contacts] DROP  CONSTRAINT [FK_Contact_Contact]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentPermissions] DROP  CONSTRAINT [FK_ContentPermission_StaticContent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentRelations] DROP  CONSTRAINT [FK_ContentRelation_Source]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentRelations] DROP  CONSTRAINT [FK_ContentRelation_Target]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Documents] DROP  CONSTRAINT [FKC6ACDFB6A7B5A26D]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Events] DROP CONSTRAINT [FK_Event_Event]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FieldValues] DROP  CONSTRAINT [FK_StaticContentFieldValues_FieldValue]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FileContents] DROP  CONSTRAINT [FK_File_Content]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Folders] DROP  CONSTRAINT [FKB45CE2ECC9BEAFFB]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FriendlyRoutes] DROP CONSTRAINT [FK_FriendlyRoute_Content]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ListElements] DROP CONSTRAINT [FK_StaticContentMetaKeyWords_MetaTagListElement]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Mailings] DROP CONSTRAINT [FK123CD8D8FBB31C08]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[MenuEntry] DROP  CONSTRAINT [FK_MenuEntry_StaticContent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[OrganizationContents] DROP  CONSTRAINT [FK_OrganizationContent_Organizationcontent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[StaticContentCategories] DROP  CONSTRAINT [FK_StaticContentCategory_Category]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[StaticContentLog] DROP CONSTRAINT [FK_StaticContentLog_StaticContent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[UserContents] DROP  CONSTRAINT [FK_UserContent_Usercontent]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Users] DROP  CONSTRAINT [FK_User_Content]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[WebPages] DROP  CONSTRAINT [FK_WebPage_Webpage]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping primary key [PK_StaticContents] on [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [PK_StaticContents]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating [dbo].[tmp_rg_xx_StaticContents]'
	CREATE TABLE [dbo].[tmp_rg_xx_StaticContents]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Name] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[Code] [nvarchar] (70) COLLATE Modern_Spanish_CI_AS NOT NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL,
		[NoInheritPermissions] [bit] NOT NULL CONSTRAINT [DF_StaticContents_NoInheritPermissions] DEFAULT ((0)),
		[language] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NULL,
		[HasCachedAcl] [bit] NOT NULL CONSTRAINT [DF_StaticContents_HasCachedAcl] DEFAULT ((1)),
		[parentId] [uniqueidentifier] NULL,
		[MetaTitle] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_StaticContents_MetaTitle] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>'),
		[MetaDescription] [nvarchar] (max) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_StaticContents_MetaDescription] DEFAULT ('<string default="es-ES"><value lang="es-ES"></value></string>')
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	INSERT INTO [dbo].[tmp_rg_xx_StaticContents]([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[HasCachedAcl],[parentId]) SELECT [Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[HasCachedAcl],[parentId] FROM [dbo].[StaticContents]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	EXEC sp_rename N'[dbo].[StaticContents]', N'StaticContents_old'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DROP TABLE [dbo].[StaticContents_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	EXEC sp_rename N'[dbo].[tmp_rg_xx_StaticContents]', N'StaticContents'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_StaticContents] on [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [PK_StaticContents] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheEntries]  ADD  CONSTRAINT [FK_StaticContentAclEntries_AclEntry] FOREIGN KEY([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheHierarchies] ADD  CONSTRAINT [FK_AclCacheHierarchy_Child] FOREIGN KEY([ChildId]) REFERENCES [dbo].[StaticContents] ([Id]) 
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheHierarchies] ADD  CONSTRAINT [FK_AclCacheHierarchy_Parent] FOREIGN KEY([ParentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Articles] ADD  CONSTRAINT [FK_Article_Article] FOREIGN KEY([articleId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Comments] ADD  CONSTRAINT [FK_StaticContentComments_Comment] FOREIGN KEY([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Comments] ADD  CONSTRAINT [staticContentId] FOREIGN KEY([ContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Contacts] ADD  CONSTRAINT [FK_Contact_Contact] FOREIGN KEY([contactId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentPermissions] ADD  CONSTRAINT [FK_ContentPermission_StaticContent] FOREIGN KEY([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id]) ON DELETE CASCADE
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentRelations] ADD  CONSTRAINT [FK_ContentRelation_Source] FOREIGN KEY([source]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentRelations] ADD  CONSTRAINT [FK_ContentRelation_Target] FOREIGN KEY([target]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Documents] ADD  CONSTRAINT [FKC6ACDFB6A7B5A26D] FOREIGN KEY([documentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Events] ADD  CONSTRAINT [FK_Event_Event] FOREIGN KEY([eventId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FieldValues] ADD  CONSTRAINT [FK_StaticContentFieldValues_FieldValue] FOREIGN KEY([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FileContents] ADD  CONSTRAINT [FK_File_Content] FOREIGN KEY([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Folders] ADD  CONSTRAINT [FKB45CE2ECC9BEAFFB] FOREIGN KEY([folderId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FriendlyRoutes] ADD  CONSTRAINT [FK_FriendlyRoute_Content] FOREIGN KEY([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	ALTER TABLE [dbo].[ListElements] ADD  CONSTRAINT [FK_StaticContentMetaKeyWords_MetaTagListElement] FOREIGN KEY([ContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Mailings] ADD  CONSTRAINT [FK123CD8D8FBB31C08] FOREIGN KEY([mailingId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	ALTER TABLE [dbo].[MenuEntry] ADD  CONSTRAINT [FK_MenuEntry_StaticContent] FOREIGN KEY([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[OrganizationContents] ADD  CONSTRAINT [FK_OrganizationContent_Organizationcontent] FOREIGN KEY([organizationContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[StaticContentCategories] ADD  CONSTRAINT [FK_StaticContentCategory_Category] FOREIGN KEY([categoryId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[StaticContentLog] ADD  CONSTRAINT [FK_StaticContentLog_StaticContent] FOREIGN KEY([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[UserContents] ADD  CONSTRAINT [FK_UserContent_Usercontent] FOREIGN KEY([userContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [FK_User_Content] FOREIGN KEY([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[WebPages] ADD  CONSTRAINT [FK_WebPage_Webpage] FOREIGN KEY([webPageId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Annexes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN	
	PRINT N'Creating [dbo].[Annexes]'
	CREATE TABLE [dbo].[Annexes]
	(
		[annexId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Creating primary key [PK_Annexes] on [dbo].[Annexes]'
	ALTER TABLE [dbo].[Annexes] ADD CONSTRAINT [PK_Annexes] PRIMARY KEY CLUSTERED ([annexId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Annexes]'
	ALTER TABLE [dbo].[Annexes] ADD
	CONSTRAINT [FK_Annex_Annex] FOREIGN KEY ([annexId]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DECLARE @MaxRows int
	DECLARE @RowCnt int
		
	DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
			
	INSERT INTO @Import (id) SELECT contentId FROM [FileContents] INNER JOIN StaticContents ON FileContents.contentId = StaticContents.Id WHERE (FileContents.contentId NOT IN(SELECT mainFile FROM Documents)) AND (StaticContents.parentId IS NOT NULL) AND (FileContents.contentId NOT IN (SELECT banner FROM WebPages)) AND (FileContents.contentId NOT IN (SELECT image FROM Articles))
			
	SELECT @MaxRows=COUNT(*) FROM @Import
	SELECT @RowCnt = 1

	WHILE @RowCnt <= @MaxRows
	BEGIN
		DECLARE @fileId uniqueidentifier
		DECLARE @parentId uniqueidentifier

		DECLARE @documentId uniqueidentifier
		DECLARE @articleId uniqueidentifier
		DECLARE @webPageId uniqueidentifier
		
		DECLARE @mainFile uniqueidentifier
		DECLARE @banner uniqueidentifier
		DECLARE @image uniqueidentifier
				
		SELECT @fileId=id, @parentId=parentId FROM [StaticContents] WHERE Id IN (SELECT Id from @Import where rownum = @RowCnt)
			
		SELECT @documentId=documentId, @mainfile=mainFile FROM Documents WHERE documentId=@parentId
		
		IF (@documentId IS NOT NULL) AND @mainFile != @fileId
		BEGIN
			INSERT INTO Annexes ([annexId]) VALUES (@fileId)
		END
		
		SELECT @articleId=articleId, @image=[image] FROM [Articles] WHERE articleId=@parentId
		
		IF (@articleId IS NOT NULL) AND @image != @fileId
		BEGIN
			INSERT INTO Annexes ([annexId]) VALUES (@fileId)
		END
		
		SELECT @webPageId=webPageId, @banner=banner FROM WebPages WHERE webpageId=@parentId
		
		IF (@webPageId IS NOT NULL) AND @banner != @fileId
		BEGIN
			INSERT INTO Annexes ([annexId]) VALUES (@fileId)
		END
						
		SELECT @RowCnt = @RowCnt + 1
	END

END

GO

/*
================================
DATOS - Abox v2.6.0 (rev-)
================================
*/
IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='9b5770f5-0344-4828-b272-c8a07a46edc3' )
BEGIN
	UPDATE [dbo].[Configuration] SET [section]=N'Network' WHERE [Id]='9b5770f5-0344-4828-b272-c8a07a46edc3'
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='4c2610d9-d4df-4f8c-a08b-174995522f8e' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('4c2610d9-d4df-4f8c-a08b-174995522f8e', N'Network', N'ShowOrganizationsTreeDropDownList', N'1', N'Boolean', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='546bce1c-7577-4820-bee4-17b41726b7a5' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('546bce1c-7577-4820-bee4-17b41726b7a5', N'Network', N'MySpace', N'1', N'Boolean', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='7da67221-0df2-4117-870e-76b7a69441e5' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('7da67221-0df2-4117-870e-76b7a69441e5', N'Cms', N'WebPagesCategoryCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1756c000-ea6f-4c3e-9866-ad71728398be' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('1756c000-ea6f-4c3e-9866-ad71728398be', N'Network', N'BannersCodeGenerator', N'BasicCodeGenerator', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='4670808d-3c71-41b3-918f-b4e5fefa81d5' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('4670808d-3c71-41b3-918f-b4e5fefa81d5', N'MailService', N'IsEnableSsl', N'', N'Boolean', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='4cea7a9c-1f29-4f01-a31d-d496cb9af6d5' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('4cea7a9c-1f29-4f01-a31d-d496cb9af6d5', N'Network', N'Error500Image', N'Error500.gif', N'String', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='d41cb41f-8c54-4c27-b37d-f66b1848b9c0' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('d41cb41f-8c54-4c27-b37d-f66b1848b9c0', N'Cms', N'TwitterUser', N'gestdoc', N'String', 1, 0)
END

GO


IF EXISTS (SELECT * FROM [dbo].[StaticContentCategories] WHERE [categoryId]='19d058ca-5a0a-4d89-83e3-a3c26007b335')
BEGIN
	UPDATE [dbo].[StaticContentCategories] SET [IsProtected]=1 WHERE [categoryId]='19d058ca-5a0a-4d89-83e3-a3c26007b335'
END

GO

/*Añadimos el usuario de test que no cuenta para licencia*/
IF NOT EXISTS (SELECT * FROM [dbo].[Users] WHERE [id]='1dd1c3a7-db9d-4ab0-8394-2f3e600db58e')
BEGIN
	-- Drop constraints from [dbo].[Users]
	ALTER TABLE [dbo].[Users] DROP CONSTRAINT [FK_User_Content]
	ALTER TABLE [dbo].[Users] DROP CONSTRAINT [FK_UserTypeUsers_User]
	ALTER TABLE [dbo].[UserContents] DROP CONSTRAINT [FK_UserContent_Usercontent]

	INSERT INTO [dbo].[UserContents] ([userContentId]) VALUES ('74f9a7c7-cf8f-44be-80f1-350e9dfb6656')
	INSERT INTO [dbo].[Users] ([id], [firstName], [lastName], [username], [password], [salt], [email], [photo], [defaultLanguage], [hidden], [enabled], [dateCreated], [dateModified], [lastLogOnDate], [logOnExpirationDate], [userTypeId], [contentId], [fullName], [allowMailing], [isProtected]) VALUES ('1dd1c3a7-db9d-4ab0-8394-2f3e600db58e', N'test', N'', N'test', N'4dIPk0fVHZfl7KRtJuAvcq55jxE=', N'7ifl/+MyK/I=', N'test@adapting.com', NULL, N'es-ES', 1, 1, '2011-12-12 08:31:13.590', '2011-12-12 08:31:13.590', NULL, NULL, 'be89a9ae-dad5-46f2-bf36-8bac080ad49f', '74f9a7c7-cf8f-44be-80f1-350e9dfb6656', N'test', 1, 1)
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId]) VALUES ('74f9a7c7-cf8f-44be-80f1-350e9dfb6656', NULL, N'test', '2011-12-12 08:31:13.590', '2009-12-01 00:00:00.000', 0, NULL, 1, NULL)
		
	ALTER TABLE [dbo].[Users] ADD CONSTRAINT [FK_User_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[Users] ADD CONSTRAINT [FK_UserTypeUsers_User] FOREIGN KEY ([userTypeId]) REFERENCES [dbo].[EntityTypes] ([id])	
	ALTER TABLE [dbo].[UserContents] ADD CONSTRAINT [FK_UserContent_Usercontent] FOREIGN KEY ([userContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	
	/*Le añadimos al usuario test el rol admin por defecto*/
	INSERT INTO [dbo].[RolesUsers] ([userId], [roleId]) VALUES ('1dd1c3a7-db9d-4ab0-8394-2f3e600db58e', 'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc')
END

GO

/*Cambiamos la contraseña a super*/
DECLARE @password varchar(255)
SELECT @password=password FROM [Users] WHERE [id]='7b0f62ad-287a-4e90-9b1b-109e59356132'

IF @password='UtyScRf0brMAp/s7rqLtcA/q1Ak='
BEGIN
	UPDATE [dbo].[Users] SET [password]=N'P49Qa23b2bTC7Adr4PFRtDJuHX0=', [salt]=N'Vor1K0I7rz8=' WHERE [id]='7b0f62ad-287a-4e90-9b1b-109e59356132'
END

GO

/*Añadimos la plantilla básica del listado de noticias*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='1abe574e-f14f-46a3-9299-9f8100b4152d')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [dbo].[Templates] ([Id], [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity]) VALUES ('1abe574e-f14f-46a3-9299-9f8100b4152d', N'Básica listado noticias', '2011-12-12 08:31:14.510', '2011-12-12 08:31:14.510', 1, N'List', 'Article')
	INSERT INTO [dbo].[FilesTemplates] ([TemplateId], [FileId]) VALUES ('1abe574e-f14f-46a3-9299-9f8100b4152d', '653880e4-c01e-40a1-bf11-f755ec6c8975')
	INSERT INTO [dbo].[FileContents] ([contentId], [Name], [Code], [Description], [MimeType], [Hash], [RepositoryName], [Size], [Path]) VALUES ('653880e4-c01e-40a1-bf11-f755ec6c8975', N'Basic_List_Articles.html', N'form_634546371259372691', NULL, N'text/html', N'15E715DC0DFFBC7670C5D16188E13E72BAA17818', N'Templates', 69, N'8c336951-3a3d-468a-97fd-76607c908a79_Basic_List_Articles.html')
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId], [MetaTitle], [MetaDescription]) VALUES ('653880e4-c01e-40a1-bf11-f755ec6c8975', N'Basic_List_Articles.html', N'form_634546371259372691', '2011-12-12 08:31:14.510', '2011-12-12 08:31:14.510', 0, N'es-ES', 0, NULL, N'<string default="es-ES"><value lang="es-ES"></value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>')

	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
END

GO

/*Añadimos la plantilla básica del resumen del listado de noticias*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='07a14f86-ee75-4d6a-ac3d-9fac00936517')
BEGIN
	-- Drop constraints
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [dbo].[Templates] ([Id], [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity]) VALUES ('07a14f86-ee75-4d6a-ac3d-9fac00936517', N'Noticia listado item (básica)', '2011-12-12 08:31:14.510', '2011-12-12 08:31:14.510', 0, N'ListSummary', 'Article')
	INSERT INTO [dbo].[FilesTemplates] ([TemplateId], [FileId]) VALUES ('07a14f86-ee75-4d6a-ac3d-9fac00936517', '915fc900-7d48-45e4-bca1-9fac009364e2')
	INSERT INTO [dbo].[FileContents] ([contentId], [Name], [Code], [Description], [MimeType], [Hash], [RepositoryName], [Size], [Path]) VALUES ('915fc900-7d48-45e4-bca1-9fac009364e2', N'summaryNewsList.html', N'form_634583265986183663', NULL, N'text/html', N'51C533B742152989E08C410F873376946439CECA', N'Templates', 226, N'a7b9d528-f782-4b30-943e-9ff3761590cc_summaryNewsList.html')
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId], [MetaTitle], [MetaDescription]) VALUES ('915fc900-7d48-45e4-bca1-9fac009364e2', N'summaryNewsList.html', N'form_634583265986183663', '2011-12-12 08:31:14.510', '2011-12-12 08:31:14.510', 0, N'es-ES', 0, NULL, N'<string default="es-ES"><value lang="es-ES"></value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>')

	-- Add constraints
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
END

IF NOT EXISTS (SELECT * FROM [dbo].[FileContents] WHERE [contentId]='084f9a66-145a-4e6e-a947-9f9b00a44004')
BEGIN
	-- Drop constraints from [dbo].[FileContents]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Add 3 rows to [dbo].[FileContents]
	INSERT INTO [dbo].[FileContents] ([contentId], [Name], [Code], [Description], [MimeType], [Hash], [RepositoryName], [Size], [Path]) VALUES ('084f9a66-145a-4e6e-a947-9f9b00a44004', N'404.gif', N'404Image_Default_634568614809637247', NULL, N'image/jpeg', NULL, N'SiteViewLogos', 3632, N'e8f53c9f-d24e-4872-a56c-d7f1f10975db_404.gif')
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId], [MetaTitle], [MetaDescription]) VALUES ('084f9a66-145a-4e6e-a947-9f9b00a44004', N'404.gif', N'404Image_Default_634568614809637247', '2011-12-12 08:31:13.713', '2011-12-12 08:31:13.713', 0, N'es-ES', 0, NULL, N'<string default="es-ES"><value lang="es-ES"></value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>')

	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='6f4f557f-fc9e-4e15-8fd8-4091ac8e3e16')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Contact' WHERE [Id]='6f4f557f-fc9e-4e15-8fd8-4091ac8e3e16'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='a60c9d93-ab95-4e81-9dd4-9e7900aafad0')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Mailing' WHERE [Id]='a60c9d93-ab95-4e81-9dd4-9e7900aafad0'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='8f0dd012-7562-4865-b1ab-9e980123d851')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'MailingSummary', [Entity]=N'Document', [IsDefault]=1 WHERE [Id]='8f0dd012-7562-4865-b1ab-9e980123d851'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='520404cd-88be-437e-a646-9e980125c34e')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Mailing' WHERE [Id]='520404cd-88be-437e-a646-9e980125c34e'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='3d6fc0d0-0ae8-49b3-b619-9e9f009aa86c')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Mailing' WHERE [Id]='3d6fc0d0-0ae8-49b3-b619-9e9f009aa86c'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='86bf40d5-985f-4507-ac98-9e9f00b40add')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'MailingSummary', [Entity]=N'CaseFolder', [IsDefault]=1 WHERE [Id]='86bf40d5-985f-4507-ac98-9e9f00b40add'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='c374bad1-4213-45c9-bfaa-9ea7012f2627')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'MailingSummary', [Entity]=N'Article', [IsDefault]=1  WHERE [Id]='c374bad1-4213-45c9-bfaa-9ea7012f2627'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='08623bdb-3827-4ddd-91b7-9eec00b1654e')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'WebPage' WHERE [Id]='08623bdb-3827-4ddd-91b7-9eec00b1654e'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='2e28591b-cd2b-4d2b-8182-9f2000bd334d')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Article' WHERE [Id]='2e28591b-cd2b-4d2b-8182-9f2000bd334d'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='2917c9e0-3f3e-4e17-bb64-9f2700eae14f')
BEGIN
	UPDATE [dbo].[Templates] SET [IsDefault]=1, [TemplateType]=N'Content', [Entity]=N'Event' WHERE [Id]='2917c9e0-3f3e-4e17-bb64-9f2700eae14f'
END

GO

IF EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='af3c8a29-8957-4b6d-b271-a66c95a672c0')
BEGIN
	UPDATE [dbo].[Templates] SET [TemplateType]=N'Content', [Entity]=N'Notify' WHERE [Id]='af3c8a29-8957-4b6d-b271-a66c95a672c0'
END

GO


IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='08623bdb-3827-4ddd-91b7-9eec00b1654e' )
BEGIN
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',NULL,'text/html','E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5','Templates',48,'c3982761-f78c-43f8-86b2-abad9bfb5621_BasicWMTemplate.html')
	INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType])VALUES('08623BDB-3827-4DDD-91B7-9EEC00B1654E','Básico',GETUTCDATE(),GETUTCDATE(),0,'WebPage')
	INSERT INTO FilesTemplates ([templateId],[FileId]) VALUES ('08623BDB-3827-4DDD-91B7-9EEC00B1654E','E8500E59-7D61-43B8-8B06-9EEC00C616FA')
END

IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='2e28591b-cd2b-4d2b-8182-9f2000bd334d' )
BEGIN
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [parentId]) VALUES ('58245a31-93be-4ada-9407-9f2000bd332f', N'BasicArticleTemplate.html', N'form_634462397312597523', '2011-09-01 11:01:28.717', '2011-09-01 11:01:28.717', 0, NULL, NULL)
	INSERT INTO [dbo].[FileContents] ([contentId], [Name], [Code], [Description], [MimeType], [Hash], [RepositoryName], [Size], [Path]) VALUES ('58245a31-93be-4ada-9407-9f2000bd332f', N'BasicArticleTemplate.html', N'form_634462397312597523', NULL, N'text/html', N'E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5', N'Templates', 48, N'0479422a-f2a7-4c19-a607-5eeacbc5b0e8_BasicArticleTemplate.html')
	INSERT INTO [dbo].[Templates] ([Id], [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity]) VALUES ('2e28591b-cd2b-4d2b-8182-9f2000bd334d', N'Básica', '2011-09-01 11:01:28.717', '2011-09-01 11:01:28.717', 0, N'Content', N'Article')
	INSERT INTO FilesTemplates ([templateId],[FileId]) VALUES ('2e28591b-cd2b-4d2b-8182-9f2000bd334d', '58245a31-93be-4ada-9407-9f2000bd332f')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='2917c9e0-3f3e-4e17-bb64-9f2700eae14f' )
BEGIN
	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [parentId]) VALUES ('5ee342ae-a11e-40cf-bc74-9f2700eae12f', N'BasicEventTemplate.html', N'form_634468545101389831', '2011-09-01 11:01:28.717', '2011-09-01 11:01:28.717', 0, NULL, NULL)
	INSERT INTO [dbo].[FileContents] ([contentId], [Name], [Code], [Description], [MimeType], [Hash], [RepositoryName], [Size], [Path]) VALUES ('5ee342ae-a11e-40cf-bc74-9f2700eae12f', N'BasicEventTemplate.html', N'form_634468545101389831', NULL, N'text/html', N'946BD45E514D7528A7CAE2ECCF297FF4AAA5652D', N'Templates', 1097, N'07acd734-f685-42f2-bcec-909ec33f0eba_BasicEventTemplate.html')
	INSERT INTO [dbo].[Templates] ([Id], [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity]) VALUES ('2917c9e0-3f3e-4e17-bb64-9f2700eae14f', N'Básica eventos', '2011-09-01 11:01:28.717', '2011-09-01 11:01:28.717', 0, N'Content', N'Event')
	INSERT INTO FilesTemplates ([templateId],[FileId]) VALUES ('2917c9e0-3f3e-4e17-bb64-9f2700eae14f', '5ee342ae-a11e-40cf-bc74-9f2700eae12f')
END

GO

/*
================================
ESQUEMAS - Abox v2.6.1 (rev-)
================================
*/


IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'StaticContentCategories' AND column_name = 'parentCategory')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[StaticContentCategories]'

	ALTER TABLE [dbo].[StaticContentCategories] DROP CONSTRAINT [FK_StaticContentCategory_ParentCategory]

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Altering [dbo].[StaticContentCategories]'

	ALTER TABLE [dbo].[StaticContentCategories] DROP
	COLUMN [parentCategory]

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Templates' AND column_name = 'Code')
BEGIN

	PRINT N'Dropping foreign keys from [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] DROP
	CONSTRAINT [FK_EntityTypeBase_ListSummaryTemplate],
	CONSTRAINT [FK_EntityTypeBase_MailingSummaryTemplate],
	CONSTRAINT [FK_EntityTypeBase_Template]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys from [dbo].[FilesTemplates]'
	ALTER TABLE [dbo].[FilesTemplates] DROP
	CONSTRAINT [FK_FilesTemplates_TemplateId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Dropping foreign keys from [dbo].[Mailings]'
	ALTER TABLE [dbo].[Mailings] DROP
	CONSTRAINT [FK_Mailing_Template]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] DROP CONSTRAINT [FK_WebPage_Template]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[FormEntries]'
	ALTER TABLE [dbo].[FormEntries] DROP CONSTRAINT [FKE6F692B1847F670A]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping foreign keys from [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] DROP	CONSTRAINT [formId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] DROP CONSTRAINT [PK_Templates]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] DROP CONSTRAINT [DF_Templates_IsDefault]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

		
	PRINT N'Rebuilding [dbo].[Templates]'
	CREATE TABLE [dbo].[tmp_rg_xx_Templates_2]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar] (70) NOT NULL,
		[Name] [nvarchar] (255) NOT NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[IsDefault] [bit] NOT NULL CONSTRAINT [DF_Templates_IsDefault] DEFAULT ((0)),
		[TemplateType] [nvarchar] (50) NOT NULL,
		[Entity] [nvarchar] (50) NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	/*Traspasamos los datos a la tabla temporal*/
	INSERT INTO [dbo].[tmp_rg_xx_Templates_2]([Id], [Code], [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity]) SELECT [Id],'code', [Name], [DateCreated], [DateModified], [IsDefault], [TemplateType], [Entity] FROM [dbo].[Templates]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	/*Borramos la tabla original*/
	DROP TABLE [dbo].[Templates]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Altering [dbo].[tmp_rg_xx_Templates_2]'
	DECLARE @id INT
	SET @id = 0
	UPDATE tmp_rg_xx_Templates_2
	SET code = convert(nvarchar(10), @id + 1), @id = @id + 1
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	/*Renombramos la tabla original*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_Templates_2]', N'Templates'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	
	PRINT N'Creating primary key [PK_Templates] on [dbo].[Templates]'
	ALTER TABLE [dbo].[Templates] ADD CONSTRAINT [PK_Templates] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_EntityTypeBase_ListSummaryTemplate] FOREIGN KEY ([ListSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_EntityTypeBase_MailingSummaryTemplate] FOREIGN KEY ([MailingSummaryTemplateId]) REFERENCES [dbo].[Templates] ([Id]),
	CONSTRAINT [FK_EntityTypeBase_Template] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FilesTemplates]'
	ALTER TABLE [dbo].[FilesTemplates] ADD
	CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[Mailings]'
	ALTER TABLE [dbo].[Mailings] ADD
	CONSTRAINT [FK_Mailing_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD
	CONSTRAINT [FK_WebPage_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[FormEntries]'
	ALTER TABLE [dbo].[FormEntries] ADD
	CONSTRAINT [FKE6F692B1847F670A] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] ADD
	CONSTRAINT [formId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO
/*
================================
DATOS - Abox v2.6.2 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Edit' AND [entity]='Template')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Template')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='New' AND [entity]='Template')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Template')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='Delete' AND [entity]='Template')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Template')
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Permissions] WHERE [action]='View' AND [entity]='Template')
BEGIN
	INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Template')
END

GO

/*
================================
ESQUEMA - Abox v2.6.3 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Articles' AND column_name = 'hasFriendlyUrl')
BEGIN
	PRINT N'Altering [dbo].[Articles]'
	ALTER TABLE [dbo].[Articles] ADD [hasFriendlyUrl] [bit] NOT NULL CONSTRAINT [DF_Articles_HasFriendlyUrl] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'WebPages' AND column_name = 'hasFriendlyUrl')
BEGIN
	PRINT N'Altering [dbo].[WebPages]'
	ALTER TABLE [dbo].[WebPages] ADD [hasFriendlyUrl] [bit] NOT NULL CONSTRAINT [DF_WebPages_HasFriendlyUrl] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Comments' AND column_name = 'Subject')
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[Comments]'
	ALTER TABLE [dbo].[Comments] DROP CONSTRAINT [staticContentId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Altering [dbo].[Comments]'
	ALTER TABLE [dbo].[Comments] ADD [Subject] [nvarchar] (max) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Comments]'
	ALTER TABLE [dbo].[Comments] ADD CONSTRAINT [ContentId] FOREIGN KEY ([ContentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION


IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FormComments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[FormComments]'
	ALTER TABLE [dbo].[FormComments] DROP CONSTRAINT [FK_ContactComments_FormComment]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[FormComments]'
	ALTER TABLE [dbo].[FormComments] DROP CONSTRAINT [PK_FormComments]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	DECLARE @RowCnt int
	DECLARE @MaxRows int
		
	SELECT @RowCnt=1
	
	DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @Import (id) SELECT Id FROM FormComments		
				
	SELECT @MaxRows=COUNT(*) FROM FormComments

	WHILE @RowCnt <= @MaxRows
	BEGIN
			
		DECLARE @date nvarchar(max)
		DECLARE @text nvarchar(max)
		DECLARE @subject nvarchar(max)
		DECLARE @contactId uniqueIdentifier
			
		SELECT @date =[Date], @text=[text], @subject=[subject],@contactId=contactId FROM FormComments  WHERE ID IN (SELECT Id from @Import where rownum = @RowCnt )
			
				
		INSERT INTO Comments (Id, [Date],[Text],[Language],[UserName],[Subject],[ContentId],[StaticContentId]) VALUES (NEWID(),@date,@text,'es-ES','userName',@subject,@contactId,@contactId)
		
			
		SELECT @RowCnt = @RowCnt + 1
	END	
	
		
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	PRINT N'Dropping [dbo].[FormComments]'
	DROP TABLE [dbo].[FormComments]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END


--Ya no hace falta porque se quitan los permisos de los Files
 --   DECLARE @RowCntDocuments int
	--DECLARE @MaxRowsDocuments int
		
	--SELECT @RowCntDocuments=1
	
	--DECLARE @ImportDocuments TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	
	--INSERT INTO @ImportDocuments (id) SELECT documentId FROM Documents  WHERE mainFile IS NOT NULL and ( (documentId not in (select parentId From AclCacheHierarchies))	OR mainFile not in (Select contentId FROM AclCacheEntries) )
				
	--SELECT @MaxRowsDocuments=COUNT(*) FROM @ImportDocuments
	
	--WHILE @RowCntDocuments <= @MaxRowsDocuments
	--BEGIN
	--	DECLARE @mainFile uniqueIdentifier
	--	DECLARE @documentId uniqueIdentifier
	--	DECLARE @title nvarchar(max)
					
	--	SELECT @mainFile = mainFile, @documentId = documentId, @title = title FROM Documents WHERE documentId IN (SELECT Id from @ImportDocuments where rownum = @RowCntDocuments)

	--	INSERT INTO AclCacheHierarchies ([Id], [ParentId], [ChildId]) VALUES (NEWID(),@documentId,@mainFile)

	--	DECLARE @RowCntAclCacheEntries int
	--	DECLARE @MaxRowsAclCacheEntries int
		
	--	SELECT @RowCntAclCacheEntries=1
	
	--	DECLARE @ImportAclCacheEntries TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	--	INSERT INTO @ImportAclCacheEntries (id) SELECT Id FROM AclCacheEntries WHERE contentId = 	@documentId	
				
	--	SELECT @MaxRowsAclCacheEntries=COUNT(*) FROM @ImportAclCacheEntries

	--	WHILE @RowCntAclCacheEntries <= @MaxRowsAclCacheEntries
	--	BEGIN
			
	--		DECLARE @roleId uniqueIdentifier
	--		DECLARE @allow bit
	--		DECLARE @permissionName nvarchar(50)
		

	--	    DECLARE @rownumber uniqueIdentifier
			
	--		SELECT @rownumber= Id FROM( SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportAclCacheEntries) foo WHERE ROW_NUMBER = @RowCntAclCacheEntries
						
	--		SELECT @roleId=roleId, @allow= CAST( allow AS BIT), @permissionName=permissionName FROM AclCacheEntries WHERE Id IN (@rownumber)
			
	--		DECLARE @exists int

	--		SELECT @exists=COUNT(*) FROM AclCacheEntries WHERE contentId = @mainFile AND permissionName= @permissionName AND roleId= @roleId	

	--		IF (@exists<=0)
	--		BEGIN
	--			INSERT INTO AclCacheEntries ([Id], [Allow], [PermissionName], [RoleId], [ContentId]) VALUES (NEWID(),CAST( @allow AS BIT),@permissionName, @roleId, @mainFile)
	--		END

	--		SELECT @RowCntAclCacheEntries = @RowCntAclCacheEntries + 1
	--	END	
				
	--	DELETE FROM @ImportAclCacheEntries		
					
	--	SELECT @RowCntDocuments = @RowCntDocuments + 1
	--END	


/*
================================
DATOS - Abox v2.6.3 (rev-)
================================
*/

		-- Trasformamos el valor de los metadatos de tipo Lista Maestra, en vez de la referencia, se debe poner el valor del id.--
	DECLARE @RowCntFields int
	DECLARE @MaxRowsFields int
		
	SET @RowCntFields=1
	
	DECLARE @ImportFields TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
	
	INSERT INTO @ImportFields (id) SELECT fieldId FROM Fields WHERE type = 'MasterList'	
				
	SELECT @MaxRowsFields=COUNT(*) FROM Fields WHERE type = 'MasterList'
	
	WHILE @RowCntFields <= @MaxRowsFields
	BEGIN
		DECLARE @fieldId int
		DECLARE @masterListId uniqueIdentifier		
		DECLARE @globalmasterListId uniqueIdentifier	
		
		--Obtenemos todos los metadatos de tipo MasterList--					
		SELECT @fieldId=fieldId, @masterListId=masterListId FROM Fields WHERE fieldId IN (SELECT Id from @ImportFields where rownum = @RowCntFields)
			
		SET @globalmasterListId= @masterListId
		
		DECLARE @RowCntFieldValue int
		DECLARE @MaxRowsFieldValue int
		
		SET @RowCntFieldValue=1
	
		DECLARE @ImportFieldValue TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
		INSERT INTO @ImportFieldValue (Id) SELECT id FROM FieldValues WHERE fieldId = @fieldId
     	SELECT @MaxRowsFieldValue=COUNT(*) FROM @ImportFieldValue

		WHILE @RowCntFieldValue <= @MaxRowsFieldValue
		BEGIN
			DECLARE @value nvarchar(50)
			DECLARE @fieldValueId int
			DECLARE @listElementId int
			
			DECLARE @rownumberFieldValue int
			
			SELECT @rownumberFieldValue= Id FROM( SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportFieldValue) foo WHERE ROW_NUMBER = @RowCntFieldValue

			SELECT @fieldValueId=id, @value=value FROM FieldValues WHERE id IN (@rownumberFieldValue)

					
			IF (@value != '')
			BEGIN
				DECLARE @RowCntAllMasterListValues int
				DECLARE @MaxAllMasterListValues int
				DECLARE @DefinitiveValue nvarchar(max)
				DECLARE @HELPDefinitiveValue nvarchar(max)
		
				SET @RowCntAllMasterListValues=1
				SET @DefinitiveValue = ''

				DECLARE @ImportAllMasterListValues TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
				INSERT INTO @ImportAllMasterListValues (id) SELECT Id FROM [Split] (@value, ',') 
						
				SELECT @MaxAllMasterListValues=count(*) from @ImportAllMasterListValues

				WHILE @RowCntAllMasterListValues <= @MaxAllMasterListValues
				BEGIN	
					DECLARE @valueMasterList nvarchar(max)
					DECLARE @masterListChild uniqueIdentifier

					DECLARE @rowNumberValueMasterList int

					SELECT @rowNumberValueMasterList= Id FROM( SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportAllMasterListValues) foo WHERE ROW_NUMBER = @RowCntAllMasterListValues
					
					SELECT @valueMasterList = Data FROM [Split] (@value, ',') WHERE ID IN (@rowNumberValueMasterList)

					--Obtenemos el valor del Id para esa referencia y esa lista maestra
					SELECT @listElementId = id,@masterListChild = childMasterId FROM MasterListElements WHERE reference = @valueMasterList AND masterId = @masterListId
					
								
					SET @masterListId= @masterListChild
					
					IF (@masterListId IS NULL)
					BEGIN
						SET @masterListId=@globalmasterListId
					END
					
					SET @DefinitiveValue = @DefinitiveValue + CAST(@listElementId AS nvarchar(max))+','

					SET @listElementId=NULL

					SELECT @RowCntAllMasterListValues = @RowCntAllMasterListValues + 1
				END

				IF (@DefinitiveValue IS NOT NULL)
				BEGIN
					UPDATE FieldValues SET value = @DefinitiveValue WHERE id = @fieldValueId
				END

				

			END			
				
			SET @DefinitiveValue = ''
			
			DELETE FROM @ImportAllMasterListValues	
			SELECT @RowCntFieldValue = @RowCntFieldValue + 1
		
		END	
	
		DELETE FROM @ImportFieldValue		
		SELECT @RowCntFields = @RowCntFields + 1
END	

/*
================================
DATOS - Abox v2.6.4 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='95b41bd8-27a7-4b9c-9758-c547fe4cfa83' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('95b41bd8-27a7-4b9c-9758-c547fe4cfa83', N'Document', N'HideFolderBrowserToRoles', N'__PAS__', N'String', 0, 1)
END


-- Borramos la cache de los permisos de los Files, puesto que ya no son necesarios
DELETE FROM AclCacheEntries WHERE contentId IN (SELECT id FROM StaticContents WHERE parentId IS NOT NULL AND id IN (SELECT contentId FROM FileContents))

--Borramos la jerarquia de los Files, puestoq eu como ya no tienen permisos, ya no es necesario 
DELETE FROM AclCacheHierarchies WHERE ChildId IN (SELECT id FROM StaticContents WHERE parentId IS NOT NULL AND id IN (SELECT contentId FROM FileContents))


-- Conversion del valor por defecto de los metadatos tipo MasterList, de la referencia, al id
DECLARE @defaultValueReference int
SELECT @defaultValueReference=COUNT(*) FROM Fields WHERE type='MasterList' AND defaultValue COLLATE Modern_Spanish_CI_AI IN (SELECT reference FROM MasterListElements)
IF (@defaultValueReference>0)
BEGIN
	DECLARE @RowCntDefaultValue int
	DECLARE @MaxRowsDefaultValue int
		
	SET @RowCntDefaultValue=1
	
	DECLARE @ImportDefaultValue TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
	INSERT INTO @ImportDefaultValue (id) SELECT fieldId FROM Fields WHERE type='MasterList' AND defaultValue COLLATE Modern_Spanish_CI_AI IN (SELECT reference FROM MasterListElements)	
				
	SELECT @MaxRowsDefaultValue=COUNT(*) FROM @ImportDefaultValue
	
	WHILE @RowCntDefaultValue <= @MaxRowsDefaultValue
	BEGIN
		DECLARE @defaultValue nvarchar(50)
		DECLARE @masterListDEfaultValueId nvarchar(50)
		DECLARE @fieldIdDefaultValue int 
		DECLARE @idMasterElementList int

		SELECT @fieldIdDefaultValue=fieldId, @defaultValue=defaultValue, @masterListDEfaultValueId=masterListId FROM Fields WHERE fieldId IN (SELECT Id from @ImportDefaultValue where rownum = @RowCntDefaultValue)

		SELECT @idMasterElementList=id FROM MasterListElements WHERE masterId=@masterListDEfaultValueId AND reference=@defaultValue

		UPDATE Fields SET defaultValue=@idMasterElementList WHERE fieldId=@fieldIdDefaultValue

		SELECT @RowCntDefaultValue = @RowCntDefaultValue + 1
	END


END

/*
================================
ESQUEMA - Abox v2.6.4 (rev-)
================================
*/
--Borramos la columna Customizable de la tabla Menus, porque ya no se utiliza.
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Menu' AND column_name = 'customizable')
BEGIN
	PRINT N'Altering [dbo].[Menu]'
	ALTER TABLE [dbo].[Menu] DROP COLUMN [customizable]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END 

GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ContentPermissions' AND column_name = 'allow')
BEGIN
	CREATE TABLE [dbo].[tmp_rg_xx_ContentPermissions]
	(
		[id] [int] NOT NULL IDENTITY(1, 1),
		[staticContentId] [uniqueidentifier] NULL,
		[roleId] [uniqueidentifier] NULL,
		[ViewPermission] [bit] NULL,
		[EditPermission] [bit] NULL,
		[DeletePermission] [bit] NULL
	)

	EXEC sp_rename N'[dbo].[ContentPermissions]', N'ContentPermissions_old'

	DECLARE @RowCntCP int
	DECLARE @MaxRowsCP int
		
	SELECT @RowCntCP=1
	
	DECLARE @ImportCP TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , staticContentId uniqueIdentifier, RoleId uniqueIdentifier)
	INSERT INTO @ImportCP (staticcontentId, RoleId) SELECT DISTINCT staticContentId, roleId FROM ContentPermissions_old 
					
	SELECT @MaxRowsCP=COUNT(*) FROM @ImportCP
	
	WHILE @RowCntCP <= @MaxRowsCP
	BEGIN
		DECLARE @roleIdCP uniqueIdentifier
		DECLARE @contentIdCP uniqueIdentifier
							
		SELECT @roleIdCP = roleId, @contentIdCP = staticContentId FROM ContentPermissions_old WHERE staticcontentId IN (SELECT staticcontentId from @ImportCP where rownum = @RowCntCP) AND roleId IN (SELECT roleId from @ImportCP where rownum = @RowCntCP)
				
		DECLARE @RowCntPermission int
		DECLARE @MaxRowsPermission int
		
		SELECT @RowCntPermission=1
	
		DECLARE @ImportContentPermission TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
		INSERT INTO @ImportContentPermission (id) SELECT Id FROM ContentPermissions_old WHERE staticcontentId = @contentIdCP AND roleId=@roleIdCP
				
		SELECT @MaxRowsPermission=COUNT(*) FROM @ImportContentPermission

		DECLARE @viewCP bit
		DECLARE @editCP bit
		DECLARE @deleteCP bit

		SET @viewCP=0
		SET @editCP=0
		SET @deleteCP=0

		WHILE @RowCntPermission <= @MaxRowsPermission
		BEGIN
			DECLARE @permissionNameCP nvarchar(50)
			DECLARE @allowCP bit

		    DECLARE @rownumberCP int
			
			SELECT @rownumberCP= Id FROM( SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportContentPermission) foo WHERE ROW_NUMBER = @RowCntPermission
						
			SELECT @permissionNameCP=permission, @allowCP=allow FROM ContentPermissions_old WHERE Id IN (@rownumberCP)
			
			IF @permissionNameCP='View' BEGIN
				SET @viewCP=@allowCP
			END

			IF @permissionNameCP='Edit' BEGIN
				SET @editCP=@allowCP
			END

			IF @permissionNameCP='Delete' BEGIN
				SET @deleteCP=@allowCP
			END

			SELECT @RowCntPermission = @RowCntPermission + 1
		END	
				
		DELETE FROM @ImportContentPermission		
		
		INSERT INTO [dbo].[tmp_rg_xx_ContentPermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES (@contentIdCP,@roleIdCP,@viewCP,@editCP,@deleteCP)
				
				
		SELECT @RowCntCP = @RowCntCP + 1
	END	

	--Borro la tabla antigua
	DROP TABLE [dbo].[ContentPermissions_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_ContentPermissions]', N'ContentPermissions'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	

	--Añadimos las claves
	ALTER TABLE [dbo].[ContentPermissions] ADD CONSTRAINT [PK_ContentPermissions] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentPermissions] ADD CONSTRAINT [FK_ContentPermission_Role] FOREIGN KEY ([roleId]) REFERENCES [dbo].[Roles] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[ContentPermissions] ADD CONSTRAINT [FK_ContentPermission_StaticContent] FOREIGN KEY ([staticContentId]) REFERENCES [dbo].[StaticContents] ([Id]) ON DELETE CASCADE
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AclCacheEntries' AND column_name = 'Allow')
BEGIN

	CREATE TABLE [dbo].[tmp_rg_xx_AclCacheEntries]
	(
		[Id] [uniqueidentifier] NOT NULL,
		[ViewPermission] [bit] NULL,
		[EditPermission] [bit] NULL,
		[DeletePermission] [bit] NULL,
		[RoleId] [uniqueidentifier] NULL,
		[contentId] [uniqueidentifier] NULL
	)

	EXEC sp_rename N'[dbo].[AclCacheEntries]', N'AclCacheEntries_old'

	DECLARE @RowCntACE int
	DECLARE @MaxRowsACE int
		
	SELECT @RowCntACE=1
	
	DECLARE @ImportACE TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , staticContentId uniqueIdentifier, RoleId uniqueIdentifier)
	INSERT INTO @ImportACE (staticcontentId, RoleId) SELECT DISTINCT contentId, roleId FROM AclCacheEntries_old 
					
	SELECT @MaxRowsACE=COUNT(*) FROM @ImportACE
	
	WHILE @RowCntACE <= @MaxRowsACE
	BEGIN
		DECLARE @roleIdACE uniqueIdentifier
		DECLARE @contentIdACE uniqueIdentifier
							
		SELECT @roleIdACE = roleId, @contentIdACE = contentId FROM AclCacheEntries_old WHERE contentId IN (SELECT staticcontentId from @ImportACE where rownum = @RowCntACE) AND roleId IN (SELECT roleId from @ImportACE where rownum = @RowCntACE)
				
		DECLARE @RowCntCache int
		DECLARE @MaxRowsCache int
		
		SELECT @RowCntCache=1
	
		DECLARE @ImportAclCacheEntries TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueidentifier)
		INSERT INTO @ImportAclCacheEntries (id) SELECT Id FROM AclCacheEntries_old WHERE contentId = @contentIdACE AND roleId=@roleIdACE
				
		SELECT @MaxRowsCache=COUNT(*) FROM @ImportAclCacheEntries

		DECLARE @viewACE bit
		DECLARE @editACE bit
		DECLARE @deleteACE bit

		SET @viewACE=0
		SET @editACE=0
		SET @deleteACE=0

		WHILE @RowCntCache <= @MaxRowsCache
		BEGIN
			DECLARE @permissionNameACE nvarchar(50)
			DECLARE @allowACE bit

		    DECLARE @rownumberACE uniqueidentifier
			
			SELECT @rownumberACE= Id FROM( SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportAclCacheEntries) foo WHERE ROW_NUMBER = @RowCntCache
						
			SELECT @permissionNameACE=permissionName, @allowACE=allow FROM AclCacheEntries_old WHERE Id IN (@rownumberACE)
			
			IF @permissionNameACE='View' BEGIN
				SET @viewACE=@allowACE
			END

			IF @permissionNameACE='Edit' BEGIN
				SET @editACE=@allowACE
			END

			IF @permissionNameACE='Delete' BEGIN
				SET @deleteACE=@allowACE
			END

			SELECT @RowCntCache = @RowCntCache + 1
		END	
				
		DELETE FROM @ImportAclCacheEntries		
		
		INSERT INTO [dbo].[tmp_rg_xx_AclCacheEntries] ([id],[contentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES (newId(),@contentIdACE,@roleIdACE,@viewACE,@editACE,@deleteACE)
				
				
		SELECT @RowCntACE = @RowCntACE + 1
	END	

	--Borro la tabla antigua
	DROP TABLE [dbo].[AclCacheEntries_old]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_AclCacheEntries]', N'AclCacheEntries'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	

	--Añadimos las claves
	ALTER TABLE [dbo].[AclCacheEntries] ADD CONSTRAINT [PK_AclCacheEntries] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheEntries] ADD CONSTRAINT [FK_AclEntry_Role] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[AclCacheEntries] ADD CONSTRAINT [FK_StaticContentAclEntries_AclEntry] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

--Cambiamos el length de los campos Culture, Area, Controller y Action, de max, a los nuevos valores
DECLARE @charactersCulture int
SELECT @charactersCulture=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'FriendlyRoutes' AND column_name = 'Culture'
IF ( @charactersCulture = -1) BEGIN

	ALTER TABLE [dbo].[FriendlyRoutes] DROP
	CONSTRAINT [FK_FriendlyRoute_Content],
	CONSTRAINT [FK_FriendlyRoute_MenuEntry]

	PRINT N'Creating [dbo].[tmp_rg_xx_FriendlyRoutes]'
	CREATE TABLE [dbo].[tmp_rg_xx_FriendlyRoutes]
	(	 
       Id UNIQUEIDENTIFIER not null,
       Culture VARCHAR(8) null,
       Area VARCHAR(50) null,
       Controller VARCHAR(50) null,
       Action VARCHAR(100) null,
       Url NVARCHAR(MAX) null,
	   UrlParams NVARCHAR(MAX) null,
       contentId UNIQUEIDENTIFIER null,
	   menuId UNIQUEIDENTIFIER null,
    )


	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_FriendlyRoutes]'
	CREATE TABLE [dbo].[back_rg_xx_FriendlyRoutes]
	(
		Id UNIQUEIDENTIFIER not null,
		Culture VARCHAR(MAX) null,
		Area VARCHAR(MAX) null,
		Controller VARCHAR(MAX) null,
		Action VARCHAR(MAX) null,
		Url NVARCHAR(MAX) null,
		UrlParams NVARCHAR(MAX) null,
		contentId UNIQUEIDENTIFIER null,
		menuId UNIQUEIDENTIFIER null,
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_FriendlyRoutes]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	INSERT INTO [dbo].[back_rg_xx_FriendlyRoutes]([id],[culture],[area],[controller],[action],[url],[urlParams],[contentId],[menuId]) SELECT [id],[culture],[area],[controller],[action],[url],[urlParams],[contentId],[menuId] FROM [dbo].[FriendlyRoutes]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[FriendlyRoutes]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[FriendlyRoutes]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'tmp_rg_xx_FriendlyRoutes'
	/*Copia los datos de la tabla de respaldo a la tabla con la estructura correcta.*/
	INSERT INTO [dbo].[tmp_rg_xx_FriendlyRoutes] ([id],[culture],[area],[controller],[action],[url],[urlParams],[contentId],[menuId]) SELECT [id],[culture],[area],[controller],[action],[url],[urlParams],[contentId],[menuId] FROM [dbo].[back_rg_xx_FriendlyRoutes]
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_FriendlyRoutes]', N'FriendlyRoutes'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_FriendlyRoutes]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PK_Menu] on [dbo].[FriendlyRoutes]'
	ALTER TABLE [dbo].[FriendlyRoutes] ADD CONSTRAINT [PK_FriendlyRoutes] PRIMARY KEY CLUSTERED ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[FriendlyRoutes]'
	ALTER TABLE [dbo].[FriendlyRoutes] ADD
	CONSTRAINT [FK_FriendlyRoute_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([id]),
	CONSTRAINT [FK_FriendlyRoute_MenuEntry] FOREIGN KEY ([menuid]) REFERENCES [dbo].[MenuEntry] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

DECLARE @charactersType int
SELECT @charactersType=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'type'
IF ( @charactersType = 255) 
BEGIN
	ALTER TABLE [dbo].[EntityTypes] ALTER COLUMN [type] [varchar] (50) NOT NULL
END

GO

DECLARE @charactersUserName int
SELECT @charactersUserName=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Comments' AND column_name = 'UserName'
IF ( @charactersUserName = -1)
BEGIN
	ALTER TABLE [dbo].[Comments] ALTER COLUMN [UserName] [varchar] (60) NOT NULL
END

GO


--Creamos los índices en AclCacheEntries y en StaticContent, para que funcionen más rápido
IF NOT EXISTS( SELECT MyIndex.Name AS IndexName, Columns.name AS ColumnName FROM sys.indexes MyIndex INNER JOIN sys.index_columns IndexColumns ON  MyIndex.index_id = IndexColumns.index_id AND MyIndex.object_id = IndexColumns.object_id INNER JOIN sys.columns Columns ON  Columns.column_id = IndexColumns.column_id AND IndexColumns.object_id = Columns.object_id WHERE Columns.name = 'ParentId' AND MyIndex.Name='IX_StaticContents_ParentId')
BEGIN
	PRINT N'Creating index [IX_StaticContents_ParentId] from [dbo].[StaticContents]'
	CREATE NONCLUSTERED INDEX [IX_StaticContents_ParentId] ON [StaticContents] ([parentId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS( SELECT MyIndex.Name AS IndexName, Columns.name AS ColumnName FROM sys.indexes MyIndex INNER JOIN sys.index_columns IndexColumns ON  MyIndex.index_id = IndexColumns.index_id AND MyIndex.object_id = IndexColumns.object_id INNER JOIN sys.columns Columns ON  Columns.column_id = IndexColumns.column_id AND IndexColumns.object_id = Columns.object_id WHERE Columns.name = 'ContentId' AND MyIndex.Name='IX_AclCacheEntries_ContentId')
BEGIN
	PRINT N'Creating index [IX_AclCacheEntries_ContentId] from [dbo].[AclCacheEntries]'
	CREATE NONCLUSTERED INDEX [IX_AclCacheEntries_ContentId] ON [AclCacheEntries] ([contentId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS( SELECT MyIndex.Name AS IndexName, Columns.name AS ColumnName FROM sys.indexes MyIndex INNER JOIN sys.index_columns IndexColumns ON  MyIndex.index_id = IndexColumns.index_id AND MyIndex.object_id = IndexColumns.object_id INNER JOIN sys.columns Columns ON  Columns.column_id = IndexColumns.column_id AND IndexColumns.object_id = Columns.object_id WHERE Columns.name = 'RoleId' AND MyIndex.Name='IX_AclCacheEntries_RoleId')
BEGIN
	PRINT N'Creating index [IX_AclCacheEntries_RoleId] from [dbo].[AclCacheEntries]'
	CREATE NONCLUSTERED INDEX [IX_AclCacheEntries_RoleId] ON [AclCacheEntries] ([RoleId] ASC) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors
GO

SET NUMERIC_ROUNDABORT OFF
GO
SET ANSI_PADDING, ANSI_WARNINGS, CONCAT_NULL_YIELDS_NULL, ARITHABORT, QUOTED_IDENTIFIER, ANSI_NULLS ON
GO
IF EXISTS (SELECT * FROM tempdb..sysobjects WHERE id=OBJECT_ID('tempdb..#tmpErrors')) DROP TABLE #tmpErrors
GO
CREATE TABLE #tmpErrors (Error int)
GO
SET XACT_ABORT ON
GO
SET TRANSACTION ISOLATION LEVEL SERIALIZABLE
GO
BEGIN TRANSACTION

/*
======================================================================================================
Vienen de la 2.4.0, pero están aqui por tema de estructura de tabla
======================================================================================================
*/


IF NOT EXISTS (SELECT * FROM [dbo].[Contacts] WHERE [contactId]='40c504bc-220e-4d17-b1af-a3b31a2605ce' )
BEGIN
	PRINT N'Adding root Contact'
	ALTER TABLE [dbo].[Contacts] DROP CONSTRAINT [FK_Contact_Contact]
	INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','rootContact',GETUTCDATE(),'01/12/2009',NULL)
	INSERT INTO [Contacts] ([contactid],[email],[firstName], [lastName]) VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','contactRoot@adapting.com','Contacto genérico','Contacto genérico')
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','911843F4-C638-4E86-A466-2D7B043AFC39',1,1,1)
	ALTER TABLE [dbo].[Contacts] ADD CONSTRAINT [FK_Contact_Contact] FOREIGN KEY ([contactId]) REFERENCES [dbo].[StaticContents] ([Id])
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[WebPages] WHERE [webPageId]='BE402B88-B72F-4AE0-85EC-1A8844692FAB' )
BEGIN
	PRINT N'Adding root WebPage'
	ALTER TABLE [dbo].[WebPages] DROP CONSTRAINT [FK_WebPage_EntityType]
	ALTER TABLE [dbo].[WebPages] DROP CONSTRAINT [FK_WebPage_Template]
	ALTER TABLE [dbo].[WebPages] DROP CONSTRAINT [FK_WebPage_Webpage]

	INSERT INTO [StaticContents] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','rootWebPage','rootWebPage',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
	INSERT INTO [WebPages] ([webPageId],[title],[body],[bodybackup],[isArchived],[webPageTypeId],[WorkflowStateDate])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>',0,'6E1A82D2-2407-4CA3-B158-C5D06FC3049B',GETUTCDATE())

	INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','1658FED5-EF2A-40CC-A322-29E170124793',1,1,1)

	ALTER TABLE [dbo].[WebPages] ADD CONSTRAINT [FK_WebPage_EntityType] FOREIGN KEY ([webPageTypeId]) REFERENCES [dbo].[EntityTypes] ([id])
	ALTER TABLE [dbo].[WebPages] ADD CONSTRAINT [FK_WebPage_Template] FOREIGN KEY ([templateId]) REFERENCES [dbo].[Templates] ([Id])
	ALTER TABLE [dbo].[WebPages] ADD CONSTRAINT [FK_WebPage_Webpage] FOREIGN KEY ([webPageId]) REFERENCES [dbo].[StaticContents] ([Id])
END

GO


/*
======================================================================================================
 Vienen de la 2.5.1, pero están aqui por tema de estructura de tabla
======================================================================================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[contentpermissions] WHERE [staticContentId]='d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5' AND roleId='1658fed5-ef2a-40cc-a322-29e170124793')
BEGIN
	INSERT INTO [contentpermissions] ([staticContentId],[roleId], [ViewPermission], [EditPermission], [DeletePermission])VALUES('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
	INSERT INTO AclCacheEntries (Id, [ViewPermission], [EditPermission], [DeletePermission], RoleId, contentId) VALUES (NEWID(),1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5')
END 

IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Images') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
		DECLARE @RowCnt int
		DECLARE @MaxRows int
		
		SELECT @RowCnt=1
	
		DECLARE @AllImages TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
		INSERT INTO @AllImages (id) SELECT contentId FROM FileContents WHERE contentId IN (SELECT image FROM Images)
		
		SELECT @MaxRows=COUNT(*) FROM FileContents WHERE contentId IN (SELECT image FROM Images)

		WHILE @RowCnt <= @MaxRows
		BEGIN
			
			DECLARE @contentId uniqueidentifier
			
			SELECT @contentId = Id FROM @AllImages WHERE rownum = @RowCnt
		
			UPDATE FileContents SET [RepositoryName]='Downloads' WHERE contentId = @contentId
			
			UPDATE StaticContents SET parentId='d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5' WHERE Id = @contentId
			
			INSERT INTO AclCacheEntries (Id, ViewPermission, EditPermission, DeletePermission, RoleId, contentId) VALUES (NEWID(),1,1,1,'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc',@contentId)
					
			INSERT INTO AclCacheEntries (Id, ViewPermission, EditPermission, DeletePermission, RoleId, contentId) VALUES (NEWID(),1,1,1,'aedb352c-8132-4df5-80a6-f8efa39ab4bd',@contentId)
			
			INSERT INTO AclCacheEntries (Id, ViewPermission, EditPermission, DeletePermission, RoleId, contentId) VALUES (NEWID(),1,0,0,'911843f4-c638-4e86-a466-2d7b043afc39',@contentId)
			INSERT INTO AclCacheEntries (Id, ViewPermission, EditPermission, DeletePermission, RoleId, contentId) VALUES (NEWID(),1,0,0,'897145ae-ff22-4777-a0ec-607abba64732',@contentId)
					
			Select @RowCnt = @RowCnt + 1
		END	
	
	/*Traspasamos los datos a DOWNLoads*/
	INSERT INTO [dbo].[Downloads] ([downloadId],[Alt],[Title]) SELECT [Image],[Alt],[Title] FROM [dbo].[Images]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
		/*Borramos la tabla original*/
		
	ALTER TABLE [dbo].[Images] DROP
	CONSTRAINT [FK_Image_Ima]
		
	DROP TABLE [dbo].[Images]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	UPDATE [dbo].[Downloads] SET [Filetype] = 'Image'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END	
END

GO

/*
======================================================================================================
 Vienen de la 2.5.5, pero están aqui por tema de estructura de tabla
======================================================================================================
*/
DECLARE @RowCnt3 int
DECLARE @MaxRows3 int
		
SELECT @RowCnt3=1
	
DECLARE @AllCodes TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , code nvarchar(70))
INSERT INTO @AllCodes (code) SELECT code FROM [StaticContents] WHERE code COLLATE Modern_Spanish_CI_AI IN (SELECT username FROM Users) AND id IN (SELECT folderId FROM Folders) AND (parentId IS NULL)
		
SELECT @MaxRows3=COUNT(*) FROM [StaticContents] WHERE code COLLATE Modern_Spanish_CI_AI IN (SELECT username FROM Users) AND id IN (SELECT folderId FROM Folders) AND (parentId IS NULL)

WHILE @RowCnt3 <= @MaxRows3
BEGIN
			
	DECLARE @code nvarchar(50)
	DECLARE @staticContentId uniqueIdentifier
			
	SELECT @code = code FROM @AllCodes WHERE rownum = @RowCnt3
			
	SELECT @staticContentId = id FROM [StaticContents] WHERE code = @code
		
	UPDATE StaticContents SET [code]='_mydocs-'+@code WHERE code = @code	
									
	DECLARE @AllPermissions TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
	INSERT INTO @AllPermissions (id) SELECT Id FROM [ContentPermissions] WHERE staticContentId = @staticContentId
			
	DECLARE @RowCnt2 int
	DECLARE @MaxRows2 int
			
	SELECT @RowCnt2=1
			
			select @MaxRows2=count(*) from @AllPermissions
			
			WHILE @RowCnt2 <= @MaxRows2
			BEGIN
					
					DECLARE @roleId uniqueIdentifier
					DECLARE @permissionId int
					DECLARE @viewpermission bit
					DECLARE @editpermission bit
					DECLARE @deletepermission bit
					
					SELECT @permissionId = Id FROM @AllPermissions WHERE rownum = @RowCnt2
					
					SELECT @roleId=roleId, @viewpermission=viewpermission, @editpermission= editpermission, @deletepermission=deletepermission FROM [ContentPermissions] WHERE id= @permissionId
					
					INSERT INTO AclCacheEntries (Id, ViewPermission,EditPermission,DeletePermission, RoleId, contentId) VALUES (NEWID(),@viewpermission,@editpermission,@deletepermission,@roleId,@staticContentId)
							
				SELECT @RowCnt2 = @RowCnt2 + 1
			END
			
			SELECT @RowCnt3 = @RowCnt3 + 1
		END	

GO

/*
======================================================================================================
 Vienen de la 2.6.0, pero están aqui por tema de estructura de tabla
======================================================================================================
*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [Id]='6f4f557f-fc9e-4e15-8fd8-4091ac8e3e16' ) 
BEGIN
	INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','BasicContactTemplate.html','BasicContactTemplate.html',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
	INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','BasicContactTemplate.html','BasicContactTemplate.html',NULL,'text/html',342,'971D07B8-415A-484E-A9B3-7051FC451C24_BasicContactTemplate.html','Templates')
	INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[TemplateType],[IsDefault])VALUES('6F4F557F-FC9E-4E15-8FD8-4091AC8E3E16','Plantilla genérica para contactos',GETUTCDATE(),GETUTCDATE(),'Contact',1)
	INSERT INTO FilesTemplates ([templateId],[FileId]) VALUES ('6F4F557F-FC9E-4E15-8FD8-4091AC8E3E16','6E124E60-B28D-4B05-8C5E-528637358661')
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
END

GO


IF NOT EXISTS (SELECT * FROM [dbo].[StaticContentCategories] WHERE [categoryId]='95B6B14B-8C44-49A7-8298-FA49B6679987')
BEGIN
	ALTER TABLE [dbo].[StaticContentCategories] DROP CONSTRAINT [FK_StaticContentCategory_Category]

	INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','rootWebPageCategory',GETUTCDATE(),GETUTCDATE(),NULL)
	INSERT INTO [STATICCONTENTCATEGORIES] ([categoryId],[title],[description],[entity],[isProtected])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Category root</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','WebPageCategory',1)

	ALTER TABLE [dbo].[StaticContentCategories] ADD CONSTRAINT [FK_StaticContentCategory_Category] FOREIGN KEY ([categoryId]) REFERENCES [dbo].[StaticContents] ([Id])
		

	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,1,1)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,0,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','897145AE-FF22-4777-A0EC-607ABBA64732',1,0,0)

	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('EC57A9A2-EFEA-4EE2-A6E4-029A3593A4CD',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','95B6B14B-8C44-49A7-8298-FA49B6679987')
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('40C1D1FB-712A-4053-B9DD-353146C9EEF8',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','95B6B14B-8C44-49A7-8298-FA49B6679987')
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('C38163B6-8627-407B-B7BB-BA83056DC289',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','95B6B14B-8C44-49A7-8298-FA49B6679987')
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('1FB77B5C-7C02-4219-99C0-C6954727990B',1,0,0,'897145AE-FF22-4777-A0EC-607ABBA64732','95B6B14B-8C44-49A7-8298-FA49B6679987')
	
	/*Permisos sobre las acciones de categorías de páginas web*/
	INSERT INTO [dbo].[Permissions] ([role], [allow], [module], [action], [entity]) VALUES ('f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, N'News', N'Edit', N'WebPageCategory')
	INSERT INTO [dbo].[Permissions] ([role], [allow], [module], [action], [entity]) VALUES ('f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, N'News', N'View', N'WebPageCategory')
	INSERT INTO [dbo].[Permissions] ([role], [allow], [module], [action], [entity]) VALUES ('f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, N'News', N'New', N'WebPageCategory')
	INSERT INTO [dbo].[Permissions] ([role], [allow], [module], [action], [entity]) VALUES ('f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, N'News', N'Delete', N'WebPageCategory')

	UPDATE StaticContents SET parentId='95B6B14B-8C44-49A7-8298-FA49B6679987' WHERE (Id IN (SELECT webPageId FROM WebPages))
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[StaticContentCategories] WHERE [categoryId]='d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5')
BEGIN
	ALTER TABLE [dbo].[StaticContentCategories] DROP CONSTRAINT [FK_StaticContentCategory_Category]

	INSERT INTO [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId]) VALUES ('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5', NULL, N'RootFileCategory', GETUTCDATE(), GETUTCDATE(), 0, NULL, 0, NULL)
	INSERT INTO [dbo].[StaticContentCategories] ([categoryId], [Title], [Description], [Entity]) VALUES ('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5', N'<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Root Category</value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>', 'FileCategory')
	
	ALTER TABLE [dbo].[StaticContentCategories] ADD CONSTRAINT [FK_StaticContentCategory_Category] FOREIGN KEY ([categoryId]) REFERENCES [dbo].[StaticContents] ([Id])
		
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5','911843f4-c638-4e86-a466-2d7b043afc39',1,0,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5','aedb352c-8132-4df5-80a6-f8efa39ab4bd',1,1,1)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5','f0efd0df-b1ce-438c-829a-e9ee0fa88ffc',1,1,1)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission]) VALUES('d9d47e9f-8c93-4612-b7af-b4d4d55ea5a5','897145ae-ff22-4777-a0ec-607abba64732',1,0,0)
	

	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('D03FC057-0775-4D9C-80D7-9F260095AAB0',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
		
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('97775044-7DD9-4213-BF49-9F260095AAB0',1,0,0,'897145AE-FF22-4777-A0EC-607ABBA64732','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('2E625CAE-F9ED-46E4-954D-9F260095AAB1',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
	
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('6B048186-AA6A-4D1A-B237-9F260095AAB0',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
END


IF NOT EXISTS (SELECT * FROM [dbo].[AclCacheEntries] WHERE [ViewPermission]=1 AND [RoleId]='1658fed5-ef2a-40cc-a322-29e170124793' AND [contentId]='42E83A89-3A26-466B-9E45-EA9D6CFC134B')
BEGIN
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('42E83A89-3A26-466B-9E45-EA9D6CFC134B','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('88C90746-9694-468D-9C50-BF0246ECE867',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','42E83A89-3A26-466B-9E45-EA9D6CFC134B')

	DECLARE @MaxRows2 int
	DECLARE @RowCnt2 int
	SELECT @RowCnt2 = 1

	DECLARE @MaxRowsFiles2 int
	DECLARE @RowCntFiles2 int
	SELECT @RowCntFiles2 = 1

	DECLARE @Import2 TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @Import2 (id) SELECT Id FROM StaticContents WHERE Id IN (SELECT contentId FROM Organizations) AND Id != '42E83A89-3A26-466B-9E45-EA9D6CFC134B'

	SELECT @MaxRows2=count(*) from @Import2

	WHILE @RowCnt2 <= @MaxRows2
	BEGIN
		DECLARE @contentOrganizationId uniqueidentifier
			
		SELECT @contentOrganizationId=id FROM StaticContents WHERE ID IN (SELECT Id from @Import2 where rownum = @RowCnt2 )
			
		UPDATE StaticContents SET parentId='42E83A89-3A26-466B-9E45-EA9D6CFC134B' WHERE id=@contentOrganizationId
		
		INSERT INTO [AclCacheHierarchies] ([Id],[ParentId],[ChildId]) VALUES (NEWID(),'42E83A89-3A26-466B-9E45-EA9D6CFC134B',@contentOrganizationId)
		INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId]) VALUES (NEWID(),1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793',@contentOrganizationId)
		
		DECLARE @ImportFiles2 TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
		INSERT INTO @ImportFiles2 (id) SELECT Id FROM StaticContents WHERE parentId=@contentOrganizationId

		SELECT @MaxRowsFiles2=count(*) from @ImportFiles2

		WHILE @RowCntFiles2 <= @MaxRowsFiles2
		BEGIN
			DECLARE @fileId2 uniqueidentifier

			SELECT @fileId2=id FROM StaticContents WHERE ID IN (SELECT Id from @ImportFiles2 where rownum = @RowCntFiles2 )
			
			INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES(NEWID(),1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793',@fileId2)

			SELECT @RowCntFiles2 = @RowCntFiles2 + 1
		END


		SELECT @RowCnt2 = @RowCnt2 + 1
	END
END

GO

/*
======================================================================================================
 Vienen de la 2.6.0, pero están aqui por tema de estructura de tabla
======================================================================================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[STATICCONTENTS] WHERE [Id]='6262D406-0651-414A-9E28-3EBF978A3111')
BEGIN
	INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('6262D406-0651-414A-9E28-3EBF978A3111','RootUser',GETUTCDATE(),GETUTCDATE(),NULL)

	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6262D406-0651-414A-9E28-3EBF978A3111','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('1738FD55-E4DF-446C-9CBE-F8B6ED1ECCE8',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','6262D406-0651-414A-9E28-3EBF978A3111')

	INSERT INTO [usercontents] ([userContentId])VALUES('6262D406-0651-414A-9E28-3EBF978A3111')

	DECLARE @MaxRows int
	DECLARE @RowCnt int
	SELECT @RowCnt = 1

	DECLARE @MaxRowsFiles int
	DECLARE @RowCntFiles int
	SELECT @RowCntFiles = 1
	
	DECLARE @Import TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @Import (id) SELECT Id FROM StaticContents WHERE Id IN (SELECT contentId FROM Users) AND Id != '6262D406-0651-414A-9E28-3EBF978A3111'

	SELECT @MaxRows=count(*) from @Import

	WHILE @RowCnt <= @MaxRows
	BEGIN
		DECLARE @contentId uniqueidentifier
			
		SELECT @contentId=id FROM StaticContents WHERE ID IN (SELECT Id from @Import where rownum = @RowCnt )
			
		UPDATE StaticContents SET parentId='6262D406-0651-414A-9E28-3EBF978A3111' WHERE id=@contentId
		INSERT INTO [AclCacheHierarchies] ([Id],[ParentId],[ChildId]) VALUES (NEWID(),'6262D406-0651-414A-9E28-3EBF978A3111',@contentId)
		INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES(NEWID(),1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793',@contentId)	
			
		DECLARE @ImportFiles TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
		INSERT INTO @ImportFiles (id) SELECT Id FROM StaticContents WHERE parentId=@contentId

		SELECT @MaxRowsFiles=count(*) from @ImportFiles

		WHILE @RowCntFiles <= @MaxRowsFiles
		BEGIN
			DECLARE @fileId uniqueidentifier

			SELECT @fileId=id FROM StaticContents WHERE ID IN (SELECT Id from @ImportFiles where rownum = @RowCntFiles )
			
			INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES(NEWID(),1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793',@fileId)

			SELECT @RowCntFiles = @RowCntFiles + 1
		END

		SELECT @RowCnt = @RowCnt + 1
	END

END

GO

/*
======================================================================================================
DATOS 2.6.5
======================================================================================================
*/
DECLARE @format nvarchar(max)
SELECT @format=format FROM Configuration WHERE [Id]='fcd4ddac-1783-440c-9427-c07fc77e5ad7'
IF (@format='String')
BEGIN
	UPDATE [dbo].[Configuration] SET [format]=N'Password' WHERE [Id]='fcd4ddac-1783-440c-9427-c07fc77e5ad7'
END

GO

/*
======================================================================================================
DATOS 2.6.6
======================================================================================================
*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='b50e73aa-1f5d-4c5e-b007-6317a9262e29' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('b50e73aa-1f5d-4c5e-b007-6317a9262e29', N'MailService', N'Port', N'25', N'Int', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='55ed0862-bb02-4d7f-98fd-6a97006c0a13' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('55ed0862-bb02-4d7f-98fd-6a97006c0a13', N'Document', N'IsEnabledSeeMoreOnBrowser', N'0', N'Boolean', 0, 1)
END

GO

--Cambiamos el email al usuario admin
DECLARE @emailAdmin nvarchar(max)
SELECT @emailAdmin=email FROM Users WHERE [id]='01fcbfd3-6fad-4ac8-89a5-1542b8ec4262'
IF (@emailAdmin='admin@adapting.com')
BEGIN
	UPDATE [dbo].[Users] SET [email]=N'admin0@adapting.com' WHERE [id]='01fcbfd3-6fad-4ac8-89a5-1542b8ec4262'
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='copySourceId' )
BEGIN
	INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('copySourceId','<string default="es-ES"><value lang="es-ES">Origen de la copia</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,18,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='copySourceId' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
END

GO

/*
================================
ESQUEMA - Abox v2.7.0 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Mailings' AND column_name = 'SenderEmail')
BEGIN
	PRINT N'Altering [dbo].[Mailings]'

	ALTER TABLE [dbo].[Mailings] ADD [SenderEmail] [nvarchar] (max)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Mailings' AND column_name = 'SenderName')
BEGIN
	PRINT N'Altering [dbo].[Mailings]'

	ALTER TABLE [dbo].[Mailings] ADD [SenderName] [nvarchar] (max)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Mailings' AND column_name = 'Errors')
BEGIN
	PRINT N'Altering [dbo].[Mailings]'

	ALTER TABLE [dbo].[Mailings] ADD [Errors] [bit] NULL

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Documents' AND column_name = 'LabeledDate')
BEGIN
	PRINT N'Altering [dbo].[Documents]'

	ALTER TABLE [dbo].[Documents] ADD [LabeledDate] [datetime] NULL

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'CaseFolders' AND column_name = 'LabeledDate')
BEGIN
	PRINT N'Altering [dbo].[CaseFolders]'

	ALTER TABLE [dbo].[CaseFolders] ADD [LabeledDate] [datetime] NULL

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'CaseFolders' AND column_name = 'IsCompleted')
BEGIN
	PRINT N'Altering [dbo].[CaseFolders]'

	ALTER TABLE [dbo].[CaseFolders] ADD [IsCompleted] [bit] NOT NULL CONSTRAINT [DF_CaseFolders_IsCompleted] DEFAULT ((0))

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'SelfArchivedState')
BEGIN
	PRINT N'Altering [dbo].[CaseFolders]'

	ALTER TABLE [dbo].[Tasks] ADD [SelfArchivedState] [nvarchar] (255) COLLATE Modern_Spanish_CI_AI NULL CONSTRAINT [DF_Tasks_SelfArchivedState] DEFAULT ('[OnChangeState]')

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO


--Añadimos la tabla MenuViewRoles
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'MenuViewRoles') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	CREATE TABLE [dbo].[MenuViewRoles]
	(
	[menuId] [int] NOT NULL,
	[roleId] [uniqueidentifier] NOT NULL
	)


	PRINT N'Creating primary key [PK_MenuViewRoles] on [dbo].[MenuViewRoles]'
	ALTER TABLE [dbo].[MenuViewRoles] ADD CONSTRAINT [PK_MenuViewRoles] PRIMARY KEY CLUSTERED ([menuId], [roleId])

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[MenuViewRoles]'
	ALTER TABLE [dbo].[MenuViewRoles] ADD
	CONSTRAINT [FK_Menu_MenuViewRoles] FOREIGN KEY ([menuId]) REFERENCES [dbo].[Menu] ([id]),
	CONSTRAINT [FK_Role_MenuViewRoles] FOREIGN KEY ([roleId]) REFERENCES [dbo].[Roles] ([id])

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

--Por cada menu que no tenga la propiedad hidden a true, se añade una entrada que ese menú lo puedan ver todos.
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Menu' AND column_name = 'Hidden')
BEGIN
	
	DECLARE @MaxRowsMenus int
	DECLARE @RowCntMenus int
	SELECT @RowCntMenus = 1

	DECLARE @ImportMenus TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
		INSERT INTO @ImportMenus (id) SELECT Id FROM Menu

		SELECT @MaxRowsMenus=count(*) from @ImportMenus

		WHILE @RowCntMenus <= @MaxRowsMenus
		BEGIN
			DECLARE @menuId int

			SELECT @menuId=id FROM Menu WHERE ID IN (SELECT Id from @ImportMenus where rownum = @RowCntMenus )
			
			INSERT INTO [MenuViewRoles] ([menuId],[roleId])VALUES(@menuId,'1658fed5-ef2a-40cc-a322-29e170124793')

			SELECT @RowCntMenus = @RowCntMenus + 1
		END

    --Ahora eliminamos la propiedad hidden de los menús
	ALTER TABLE [dbo].[Menu] DROP COLUMN Hidden

END

GO

-- Borramos la tabla FormEntries
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FormEntries') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	ALTER TABLE [dbo].[FormEntries] DROP 
	CONSTRAINT [FKE6F692B1CBCD22E7],
	CONSTRAINT [FKE6F692B1847F670A]

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[FormEntries]'
	ALTER TABLE [dbo].[FormEntries] DROP CONSTRAINT [PK_FormEntries]

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[FormEntries]'
	DROP TABLE [dbo].[FormEntries]

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

-- Borramos la tabla TemplatesForms
IF EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'TemplatesForms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Dropping foreign keys from [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] DROP
	CONSTRAINT [formId],
	CONSTRAINT [templateId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping constraints from [dbo].[TemplatesForms]'
	ALTER TABLE [dbo].[TemplatesForms] DROP CONSTRAINT [PK_TemplatesForms]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[TemplatesForms]'
	DROP TABLE [dbo].[TemplatesForms]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

--Pasamos los forms y los formsfields a Guids, a parte, creamos el campo nuevo.
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Forms' AND column_name = 'FormActionFile')
BEGIN
	
	ALTER TABLE [dbo].[FormFields] DROP
	CONSTRAINT [PK_FormFields] 
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FormFields] DROP
	CONSTRAINT [FKD62C7740CBCD22E7]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Forms] DROP
	CONSTRAINT [PK_Forms]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Forms] DROP
	CONSTRAINT [DF_Forms_IsProtected]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	
	PRINT N'Creating [dbo].[tmp_rg_xx_Forms]'
	IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'tmp_rg_xx_Forms') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
		CREATE TABLE [dbo].[tmp_rg_xx_Forms]
		(
			[Id] [uniqueidentifier] NOT NULL,
			[name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AI NOT NULL,
			[Code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AI NOT NULL,
			[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AI NULL,
			[DateCreated] [datetime] NULL,
			[DateModified] [datetime] NULL,
			[isProtected] [bit] NOT NULL CONSTRAINT [DF_Forms_IsProtected] DEFAULT ((0)),
			[FormActionFile] [uniqueidentifier] NULL
		)

		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
	
	
	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_Forms]'
	
	CREATE TABLE [dbo].[back_rg_xx_Forms]
	(
		[Id] [int] NOT NULL IDENTITY(1, 1),
		[name] [nvarchar] (max) COLLATE Modern_Spanish_CI_AI NOT NULL,
		[Code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AI NOT NULL,
		[Description] [nvarchar] (max) COLLATE Modern_Spanish_CI_AI NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[isProtected] [bit] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_Forms]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	SET IDENTITY_INSERT [back_rg_xx_Forms] ON
	INSERT INTO [dbo].[back_rg_xx_Forms]([Id],[name],[Code],[Description],[DateCreated],[DateModified],[isProtected]) SELECT [Id],[name],[Code],[Description],[DateCreated],[DateModified],[isProtected] FROM [dbo].[Forms]
	SET IDENTITY_INSERT [back_rg_xx_Forms] OFF
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[Forms]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[Forms]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	---------------------------------------------------------------------------------------------------------
		
	PRINT N'Creating [dbo].[tmp_rg_xx_FormFields]'
	IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'tmp_rg_xx_FormFields') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
	    CREATE TABLE [dbo].[tmp_rg_xx_FormFields]
		(
			[Id] [uniqueidentifier] NOT NULL,
			[name] [nvarchar] (max) NOT NULL,
			[Code] [nvarchar] (255) NOT NULL,
			[Description] [nvarchar] (max) NULL,
			[DateCreated] [datetime] NULL,
			[DateModified] [datetime] NULL,
			[Type] [nvarchar] (255) NULL,
			[Value] [nvarchar] (max) NULL,
			[Position] [int] NULL,
			[Compulsory] [bit] NULL,
			[MaxValue] [nvarchar] (255) NULL,
			[MinValue] [nvarchar] (255) NULL,
			[formId] [uniqueidentifier] NULL
		)

		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
	
	
	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_FormFields]'
	CREATE TABLE [dbo].[back_rg_xx_FormFields]
	(
		[Id] [int] NOT NULL IDENTITY(1, 1),
		[name] [nvarchar] (max) NOT NULL,
		[Code] [nvarchar] (255) NOT NULL,
		[Description] [nvarchar] (max) NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[Type] [nvarchar] (255) NULL,
		[Value] [nvarchar] (max) NULL,
		[Position] [int] NULL,
		[Compulsory] [bit] NULL,
		[MaxValue] [nvarchar] (255) NULL,
		[MinValue] [nvarchar] (255) NULL,
		[formId] [int] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_FormFields]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	SET IDENTITY_INSERT [back_rg_xx_FormFields] ON
	INSERT INTO [dbo].[back_rg_xx_FormFields]([Id],[name],[Code],[Description],[DateCreated],[DateModified],[Type],[Value],[Position],[Compulsory],[MaxValue],[MinValue],[formId]) SELECT [Id],[name],[Code],[Description],[DateCreated],[DateModified],[Type],[Value],[Position],[Compulsory],[MaxValue],[MinValue],[formId] FROM [dbo].[FormFields]
	SET IDENTITY_INSERT [back_rg_xx_FormFields] OFF
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[Forms]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[FormFields]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	--------------------------------------------------------------------------------

	DECLARE @MaxRowsForms int
	DECLARE @RowCntForms int
	SELECT @RowCntForms = 1

	DECLARE @ImportForms TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
	INSERT INTO @ImportForms (id) SELECT Id FROM back_rg_xx_Forms

		SELECT @MaxRowsForms=count(*) from @ImportForms

		WHILE @RowCntForms <= @MaxRowsForms
		BEGIN
			DECLARE @formId int
			DECLARE @name nvarchar (max) 
			DECLARE @Code nvarchar (255) 
			DECLARE @Description nvarchar (max) 
			DECLARE @DateCreated datetime 
			DECLARE @DateModified datetime
			DECLARE @isProtected bit

			DECLARE @formGuid uniqueIdentifier
			SET @formGuid = newId()

			SELECT @formId=id, @name=name, @Code=code, @Description=description, @DateCreated=DateCreated, @DateModified=DateModified, @isProtected=isProtected FROM back_rg_xx_Forms WHERE ID IN (SELECT Id from @ImportForms where rownum = @RowCntForms )
			
			INSERT INTO [tmp_rg_xx_Forms] ([Id],[name],[Code],[Description],[DateCreated],[DateModified],[isProtected])VALUES(@formGuid,@name,@Code,@Description,@DateCreated,@DateModified,@isProtected)
			

			DECLARE @RowCntFormField int
			DECLARE @MaxRowsFormField int
		
			SELECT @RowCntFormField=1
	
	    	DECLARE @ImportFormField TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id int)
			INSERT INTO @ImportFormField (id) SELECT Id FROM back_rg_xx_FormFields WHERE formId = @formId	
				
	    	SELECT @MaxRowsFormField=COUNT(*) FROM @ImportFormField

	    	WHILE @RowCntFormField <= @MaxRowsFormField
	    	BEGIN
			
	        	DECLARE @formFieldId int
				DECLARE @nameFormField nvarchar (max)
				DECLARE @CodeFormField nvarchar (255)
				DECLARE @DescriptionFormField nvarchar (max)
				DECLARE @DateCreatedFormField datetime
				DECLARE @DateModifiedFormField datetime
				DECLARE @TypeFormField nvarchar (255)
				DECLARE @ValueFormField nvarchar(max)
				DECLARE @PositionFormField int
				DECLARE @CompulsoryFormField bit
				DECLARE @MaxValueFormField nvarchar (255)
				DECLARE @MinValueFormField nvarchar (255)

			    DECLARE @rownumber int
			
				SELECT @rownumber= Id FROM (SELECT ROW_NUMBER() OVER (ORDER BY id ASC) AS ROW_NUMBER, id FROM @ImportFormField) foo WHERE ROW_NUMBER = @RowCntFormField
						
				SELECT @formFieldId=id, @nameFormField=name, @CodeFormField=code, @DescriptionFormField=Description, @DateCreatedFormField=DateCreated, @DateModifiedFormField=DateModified, @TypeFormField=Type, @ValueFormField=Value, @PositionFormField=Position, @CompulsoryFormField=Compulsory, @MaxValueFormField=MaxValue, @MinValueFormField=MinValue FROM back_rg_xx_FormFields WHERE Id IN (@rownumber)
								
				INSERT INTO [dbo].[tmp_rg_xx_FormFields]([Id],[name],[Code],[Description],[DateCreated],[DateModified],[Type],[Value],[Position],[Compulsory],[MaxValue],[MinValue],[formId]) VALUES (newId(),@nameFormField,@CodeFormField,@DescriptionFormField,@DateCreatedFormField,@DateModifiedFormField, @TypeFormField, @ValueFormField, @PositionFormField, @CompulsoryFormField, @MaxValueFormField, @MinValueFormField, @formGuid)
	
				DELETE FROM @ImportFormField	

				SELECT @RowCntFormField = @RowCntFormField + 1
			END	

		SELECT @RowCntForms = @RowCntForms + 1


	END

	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_Forms]', N'Forms'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_Forms]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Forms] ADD
	CONSTRAINT [PK_Forms] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END


	ALTER TABLE [dbo].[Forms] ADD
	CONSTRAINT [FK_Form_FormActionFile] FOREIGN KEY ([FormActionFile]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_FormFields]', N'FormFields'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_FormFields]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END	

	ALTER TABLE [dbo].[FormFields] ADD
	CONSTRAINT [PK_FormFields] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	ALTER TABLE [dbo].[FormFields] ADD
	CONSTRAINT [FKD62C7740CBCD22E7] FOREIGN KEY ([formId]) REFERENCES [dbo].[Forms] ([Id]) ON DELETE CASCADE
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

END

GO

--Cambiamos parameters de la tabla MenuEntry de 255 a MAX
DECLARE @charactersParameters int
SELECT @charactersParameters=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'parameters'
IF ( @charactersParameters = 255) 
BEGIN
	ALTER TABLE [dbo].[MenuEntry] ALTER COLUMN [parameters] [varchar] (max)
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentTypeFormTemplates') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentTypeFormTemplates]'
	CREATE TABLE [dbo].[DocumentTypeFormTemplates]
	(
	[DocumentTypeId] [uniqueidentifier] NOT NULL,
	[TemplateId] [uniqueidentifier] NOT NULL
	)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[DocumentTypeFormTemplates]'
	ALTER TABLE [dbo].[DocumentTypeFormTemplates] ADD
	CONSTRAINT [templateId] FOREIGN KEY ([DocumentTypeId]) REFERENCES [dbo].[EntityTypes] ([id]),
	CONSTRAINT [id] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/*
================================
DATOS - Abox v2.7.0 (rev-)
================================
*/

DECLARE @section varchar(255)
SELECT @section=section FROM [Configuration] WHERE [id]='d41cb41f-8c54-4c27-b37d-f66b1848b9c0'

IF @section='cms'
BEGIN
	UPDATE [dbo].[Configuration] SET [section]=N'Network' WHERE [Id]='d41cb41f-8c54-4c27-b37d-f66b1848b9c0'
END

GO


--Convertimos el campo description de la tabla Folder en CultureString. Pasamos sus valores al valor correcto
/*Los nombres de los menús, pasan a se cultureStrings*/
DECLARE @charactersFolderDescription int
SELECT @charactersFolderDescription=CHARACTER_MAXIMUM_LENGTH FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'Description'

IF ( @charactersFolderDescription = 255)BEGIN
	
	ALTER TABLE [dbo].[Folders] DROP
	CONSTRAINT [FK_Folder_EntityType]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Folders] DROP
	CONSTRAINT [FKB45CE2ECC9BEAFFB]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[CaseFolders] DROP
	CONSTRAINT [FKF8992C4C31A95ACE]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[EntityTypes] DROP
	CONSTRAINT [FK_DocumentType_DefaultFolder] 
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[KeywordsFolders] DROP
	CONSTRAINT [folderId]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[Folders] DROP
	CONSTRAINT [PK_Folders]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating [dbo].[tmp_rg_xx_Folder]'
	IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'tmp_rg_xx_Folder') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
	BEGIN
		CREATE TABLE [dbo].[tmp_rg_xx_Folder](
			[folderId] [uniqueidentifier] NOT NULL,
			[Title] [nvarchar](max) NOT NULL,
			[Author] [nvarchar](255) NOT NULL,
			[Description] [nvarchar](max) NULL,
			[IsProtected] [bit] NOT NULL,
			[IsClosed] [bit] NOT NULL,
			[IsArchived] [bit] NOT NULL,
			[EntityTypeId] [uniqueidentifier] NULL
		)

		IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
		IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	END
	
	
	/*Crea la tabla donde se va a guardar los datos que tiene actualmente la tabla que se va a modificar.*/
	PRINT N'Creating [dbo].[back_rg_xx_Folder]'
	
	CREATE TABLE [dbo].[back_rg_xx_Folder](
		[folderId] [uniqueidentifier] NOT NULL,
		[Title] [nvarchar](max) NOT NULL,
		[Author] [nvarchar](255) NOT NULL,
		[Description] [nvarchar](255) NULL,
		[IsProtected] [bit] NOT NULL,
		[IsClosed] [bit] NOT NULL,
		[IsArchived] [bit] NOT NULL,
		[EntityTypeId] [uniqueidentifier] NULL,
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Inserting [dbo].[back_rg_xx_Folder]'
	/*Copia todos los datos de la tabla que se va a modificar a la tabla de respaldo*/
	INSERT INTO [dbo].[back_rg_xx_Folder]([folderId],[Title],[Author],[Description],[IsProtected],[IsClosed],[IsArchived],[EntityTypeId]) SELECT [folderId],[Title],[Author],[Description],[IsProtected],[IsClosed],[IsArchived],[EntityTypeId] FROM [dbo].[Folders]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Dropping [dbo].[Folders]'
	/*Elimina la tabla original.*/
	DROP TABLE [dbo].[Folders]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	DECLARE @MaxRowsFolders int
	DECLARE @RowCntFolders int
	SELECT @RowCntFolders = 1

	DECLARE @ImportFolders TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @ImportFolders (id) SELECT folderId FROM [back_rg_xx_Folder]

		SELECT @MaxRowsFolders=count(*) from @ImportFolders

		WHILE @RowCntFolders <= @MaxRowsFolders
		BEGIN
			DECLARE @folderId uniqueIdentifier
			DECLARE @Title nvarchar (max) 
			DECLARE @Author nvarchar (255) 
			DECLARE @Description nvarchar (max) 
			DECLARE @IsProtected bit
			DECLARE @IsClosed bit
			DECLARE @IsArchived bit
			DECLARE @EntityTypeId uniqueIdentifier

			DECLARE @newDescription nvarchar (max)

			SELECT @folderId=folderId, @Title=Title, @Author=Author, @Description=[Description],@IsProtected=IsProtected,@IsClosed=IsClosed,@IsArchived=IsArchived,@EntityTypeId=EntityTypeId FROM back_rg_xx_Folder WHERE folderId IN (SELECT Id from @ImportFolders where rownum = @RowCntFolders )

			IF (@Description IS NULL)
			BEGIN
				SET @newDescription = '<string default="es-ES"><value lang="es-ES"></value></string>' 
			END
			ELSE
			BEGIN
			    SET @newDescription = '<string default="es-ES"><value lang="es-ES">'+ @Description + '</value></string>' 
			END					
						
			INSERT INTO [dbo].[tmp_rg_xx_Folder] (folderId, Title, Author, Description, IsProtected, IsClosed, IsArchived, EntityTypeId) VALUES (@folderId, @Title, @Author, @newDescription, @IsProtected, @IsClosed, @IsArchived, @EntityTypeId)
			
		SELECT @RowCntFolders = @RowCntFolders + 1
	END

	
	/*Renombra la tabla que tiene la estructura correcta con el nombre correcto.*/
	EXEC sp_rename N'[dbo].[tmp_rg_xx_Folder]', N'Folders'
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	DROP TABLE [dbo].[back_rg_xx_Folder]
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	
	PRINT N'Creating primary key [PPK_Folders] on [dbo].[Folders]'
	ALTER TABLE [dbo].[Folders] ADD CONSTRAINT [PK_Folders] PRIMARY KEY CLUSTERED ([folderid])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[Folders]'
	ALTER TABLE [dbo].[Folders] ADD
	CONSTRAINT [FK_Folder_EntityType] FOREIGN KEY ([EntityTypeId]) REFERENCES [dbo].[EntityTypes] ([id]),
	CONSTRAINT [FKB45CE2ECC9BEAFFB] FOREIGN KEY ([folderId]) REFERENCES [dbo].[StaticContents] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[CaseFolders] ADD
	CONSTRAINT [FKF8992C4C31A95ACE] FOREIGN KEY ([caseFolderId]) REFERENCES [dbo].[Folders] ([folderId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[EntityTypes] ADD
	CONSTRAINT [FK_DocumentType_DefaultFolder] FOREIGN KEY ([DefaultFolderId]) REFERENCES [dbo].[Folders] ([folderId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	ALTER TABLE [dbo].[KeywordsFolders] ADD
	CONSTRAINT [folderId] FOREIGN KEY ([folderId]) REFERENCES [dbo].[Folders] ([folderId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

--/* Insertamos plantilla básica de listado de descargables*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='7eca2d91-213d-44a4-85b1-a04e00c316c3')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('7eca2d91-213d-44a4-85b1-a04e00c316c3','tmp-017','Básica listado descargables',GETUTCDATE(),GETUTCDATE(),1,'DownloadFileContent','List')
	INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('26dfa48f-4189-4df1-8007-a04e00c3154c','7eca2d91-213d-44a4-85b1-a04e00c316c3')
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','Basic_List_Downloads.html','form_634723338163996362',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',76,'1c490e47-efdd-4da9-9327-125047988225_Basic_List_Downloads.html')
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','Basic_List_Downloads.html','form_634723338163996362',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('F72309EF-6449-4E26-B738-3D44EB14AFB7',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','26dfa48f-4189-4df1-8007-a04e00c3154c')


	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
END

GO

--/*Insertamos plantilla básica de detalle de listado de descargables*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='74ad8394-fc15-4578-a76d-a04e00cc9d85')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('74ad8394-fc15-4578-a76d-a04e00cc9d85','tmp-018','Básica detalle de listado descargables',GETUTCDATE(),GETUTCDATE(),1,'DownloadFileContent','ListSummary')
	INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','74ad8394-fc15-4578-a76d-a04e00cc9d85')
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','Basic_Details_Downloads.html','form_634725842693863350',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',46,'a817a3fa-94b7-4b8e-90ac-50d347044e40_Basic_Details_Downloads.html')
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','Basic_Details_Downloads.html','form_634725842693863350',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('A1A381F9-2346-4493-AF65-23F546C402A6',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','5d8fa0dc-ceb8-4bff-8710-a051009b0ae2')


	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
END

GO

--/*Plantilla básica de listado de documentos*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='026a8768-1713-4b20-9562-a05100b128e4')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('026a8768-1713-4b20-9562-a05100b128e4','tmp-019','Listado documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','List')
	INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('f459c9d9-9af7-49f3-b48c-a05100b127f0','026a8768-1713-4b20-9562-a05100b128e4')
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','Basic_List_Documents.html','form_634725891002175840',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',4629,'957b6c2b-f64a-4af3-a08c-a9cd7cff5112_Basic_List_Documents.html')
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','Basic_List_Documents.html','form_634725891002175840',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('DC17B1BA-E699-4001-9194-42A32AED03D2',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','f459c9d9-9af7-49f3-b48c-a05100b127f0')


	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
END

GO

--/*Plantilla básica de detalle de listado de documentos*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='7ca9e133-149c-4845-82e1-a05100b2af54')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('7ca9e133-149c-4845-82e1-a05100b2af54','tmp-020','Detalle en listado de documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','ListSummary')
	INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('6adde87d-ca07-4241-a7b8-a05100b2ae61','7ca9e133-149c-4845-82e1-a05100b2af54')
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','Basic_DetailList_Documents.html','form_634725894334058995',NULL,'text/html','23D5713F6DBF1B8D10DD0E6DAD9641107A610105','Templates',1311,'e6f6f5ce-ab8f-4f8b-8d34-49068ff1d5b3_Basic_DetailList_Documents.html')
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','Basic_DetailList_Documents.html','form_634725894334058995',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('2ACF5C0B-CAB4-410E-9C43-61FC604FBD0D',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','6adde87d-ca07-4241-a7b8-a05100b2ae61')


	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])

	/*Añadimos la plantilla básica de resumen del listado al tipo genérico*/
	UPDATE [EntityTypes] SET ListSummaryTemplateId='7ca9e133-149c-4845-82e1-a05100b2af54' WHERE id='aa78dfd7-d166-4596-ba71-fe2748dae5ac'
END

GO


--/*Plantilla básica de detalle de listado de documentos*/
IF NOT EXISTS (SELECT * FROM [dbo].[Templates] WHERE [id]='2256d8b0-846a-4dfd-a5e2-a05100c4d0a8')
BEGIN
	-- Drop constraints from [dbo].[FilesTemplates]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_FileId]
	ALTER TABLE [dbo].[FilesTemplates] DROP CONSTRAINT [FK_FilesTemplates_TemplateId]
	ALTER TABLE [dbo].[FileContents] DROP CONSTRAINT [FK_File_Content]
	ALTER TABLE [dbo].[StaticContents] DROP CONSTRAINT [FK_StaticContentContents_StaticContent]

	-- Insert values
	INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('2256d8b0-846a-4dfd-a5e2-a05100c4d0a8','tmp-021','Básica de documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','Content')
	INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','2256d8b0-846a-4dfd-a5e2-a05100c4d0a8')
	INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','Basic_Document_Template.html','form_634725933936061853',NULL,'text/html','C678E027CDA4D12085E80599869E7D7EC8073217','Templates',66,'a15d9c83-c1c8-468d-8e86-fff9dee79025_Basic_Document_Template.html')
	INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','Basic_Document_Template.html','form_634725933936061853',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
	INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
	INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('524064CB-67EA-4372-AAF5-77E98977E2C9',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42')


	-- Add constraints
	ALTER TABLE [dbo].[FileContents] ADD CONSTRAINT [FK_File_Content] FOREIGN KEY ([contentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[StaticContents] ADD CONSTRAINT [FK_StaticContentContents_StaticContent] FOREIGN KEY ([parentId]) REFERENCES [dbo].[StaticContents] ([Id])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_FileId] FOREIGN KEY ([FileId]) REFERENCES [dbo].[FileContents] ([contentId])
	ALTER TABLE [dbo].[FilesTemplates] ADD CONSTRAINT [FK_FilesTemplates_TemplateId] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])

	/* Asignamos plantilla al tipo raíz de documentos */
	update [EntityTypes] set TemplateId = '2256d8b0-846a-4dfd-a5e2-a05100c4d0a8' where id = 'aa78dfd7-d166-4596-ba71-fe2748dae5ac'

END

GO

--Cambiamos el tema por defecto del sitio web de administración
DECLARE @themeAdmin nvarchar(max)
SELECT @themeAdmin=theme FROM SiteView WHERE [id]=1
IF (@themeAdmin='AdminBlue')
BEGIN
	UPDATE [dbo].[SiteView] SET [theme]=N'Admin' WHERE [id]=1
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='7B716E82-467C-4E04-9C9B-62355B0DB498' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('7B716E82-467C-4E04-9C9B-62355B0DB498','Network','SendAlarmTaskNotification','0','Boolean',0,1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='68253962-415A-4955-88C1-B8FDCFF09372' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('68253962-415A-4955-88C1-B8FDCFF09372','Network','FancyBoxCssId','fancyBoxElastic','String',0,1)
END

GO

--Arreglamos si las páginas web tiene como padre, la root
    DECLARE @MaxRowsWebPages int
	DECLARE @RowCntWebPages int
	SELECT @RowCntWebPages = 1

	DECLARE @ImportWebPages TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , Id uniqueIdentifier)
	INSERT INTO @ImportWebPages (id) SELECT id FROM StaticContents WHERE id IN (SELECT webPageId FROM WebPages) AND (parentId='be402b88-b72f-4ae0-85ec-1a8844692fab' OR parentId IS NULL)

		SELECT @MaxRowsWebPages=count(*) from @ImportWebPages

		WHILE @RowCntWebPages <= @MaxRowsWebPages
		BEGIN
			DECLARE @folderId uniqueIdentifier
			DECLARE @Title nvarchar (max) 
			DECLARE @Author nvarchar (255) 
			DECLARE @Description nvarchar (max) 
			DECLARE @IsProtected bit
			DECLARE @IsClosed bit
			DECLARE @IsArchived bit
			DECLARE @EntityTypeId uniqueIdentifier

			DECLARE @newDescription nvarchar (max)

			UPDATE StaticContents SET parentId='95b6b14b-8c44-49a7-8298-fa49b6679987'  WHERE Id IN (SELECT Id from @ImportWebPages where rownum = @MaxRowsWebPages )
									
		SELECT @RowCntWebPages = @RowCntWebPages + 1
	END

GO

/*
================================
DATOS - Abox v2.7.1 (rev-)
================================
*/
-- Creando roles de organizaciones que no tienen
	DECLARE @RowCntOrg int
	DECLARE @MaxRowsOrg int
	DECLARE @guid uniqueIdentifier
	DECLARE @Org TABLE (rownum int IDENTITY (1, 1) Primary key NOT NULL , id uniqueIdentifier, name varchar(500))
	
	INSERT INTO @Org (id, name) SELECT o.id, o.name FROM Organizations o WHERE o.id not in (SELECT organizationId FROM RolesOrganizations)
	SELECT @MaxRowsOrg=COUNT(*) FROM @Org
	SELECT @RowCntOrg = 1
	
	WHILE @RowCntOrg <= @MaxRowsOrg
		BEGIN
			select @guid = NEWID()
			INSERT INTO Roles (id, name, description, code, hidden, protected, dateCreated, dateModified) SELECT @guid, name, 'Internal Role for o' + LOWER(CAST(id as varchar(100))), 'o'+LOWER(CAST(id as varchar(100))), 1, 0, GETDATE(), GETDATE() FROM @Org WHERE rownum = @RowCntOrg
			INSERT INTO RolesOrganizations (roleId, organizationId) Select @guid, id FROM @Org WHERE rownum = @RowCntOrg
			SELECT @RowCntOrg = @RowCntOrg + 1
		END
GO

-- Asignando a los usuarios al rol de la organización a la que pertenece (En caso de que no esten)
INSERT INTO RolesUsers (userId, roleId) SELECT uo.userId, ro.roleId FROM UsersOrganizations uo inner join RolesOrganizations ro on (uo.organizationId = ro.organizationId) WHERE cast(uo.userId as varchar(100)) + '_' + cast(ro.roleId as varchar(100)) not in (SELECT cast(ru.userId as varchar(100)) + '_' + cast(ru.roleId as varchar(100)) FROM RolesUsers ru)
GO

/*
================================
DATOS - Abox v2.7.2 (rev-)
================================
*/
--Nuevo parámetro de configuración Show404Image
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='6BB9CCCC-8CBD-481D-82CE-201C0AEA4CE4' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6BB9CCCC-8CBD-481D-82CE-201C0AEA4CE4','Network','Show404Image','1','Boolean',1,0)
END

GO

--Nuevo parámetro de configuración ShowLowDiskSpaceMessage
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='06AAF376-7C5D-4867-BAE6-5D92BB49C39D' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('06AAF376-7C5D-4867-BAE6-5D92BB49C39D','Network','ShowLowDiskSpaceMessage','0','Boolean',1,0)
END

GO

/*
================================
ESQUEMA - Abox v2.7.3 (rev-)
================================
*/
--Nuevo campo en la tabla de esquemas de metadatos para indicar si se muestran en un formulario o no
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Schemas' AND column_name = 'showInForm')
BEGIN
	PRINT N'Altering [dbo].[Schemas]'
	ALTER TABLE [dbo].[Schemas] ADD
	[showInForm] [bit] NOT NULL CONSTRAINT [DF_Schemas_showInForm] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/*
================================
DATOS - Abox v2.7.5 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='folderData' )
BEGIN
	INSERT INTO [Schemas] ([code],[name],[entity],[description],[hidden],[isProtected],[position],[dateCreated],[dateModified])VALUES('folderData','<string default="es-ES"><value lang="es-ES">Automatismos de carpeta</value></string>','folder','',0,0,1,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @idSchema INT
	SET @idSchema = 0
	SET @idSchema = ( 
		  SELECT [id]
		  FROM [dbo].[Schemas]
		  WHERE [code]='folderData' )
		  
	INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId])VALUES('07459F23-4F75-46A5-A1C4-640C6F3CA0F1',@idSchema)

	
	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='relatedDocumentType' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','relatedDocumentType','<string default="es-ES"><value lang="es-ES">Tipo documental (mínimo) permitido</value></string>','<string default="es-ES" />','','','',0,0,0,1,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField INT
		SET @idField = 0
		SET @idField = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='relatedDocumentType' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField,'1658FED5-EF2A-40CC-A322-29E170124793')
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='isDocumentTypeFixed' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Boolean','isDocumentTypeFixed','<string default="es-ES"><value lang="es-ES">Sólo tipo documental indicado, sin hijos?</value></string>','<string default="es-ES" />','','','',0,0,0,2,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField2 INT
		SET @idField2 = 0
		SET @idField2 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='isDocumentTypeFixed' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField2,'1658FED5-EF2A-40CC-A322-29E170124793')
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='relatedCaseFolderType' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','relatedCaseFolderType','<string default="es-ES"><value lang="es-ES">Serie/ subserie (mínima) permitida</value></string>','<string default="es-ES" />','','','',0,0,0,3,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField3 INT
		SET @idField3 = 0
		SET @idField3 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='relatedCaseFolderType' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField3,'1658FED5-EF2A-40CC-A322-29E170124793')
	END
END

GO

/*
================================
ESQUEMA - Abox v2.7.5 (rev-)
================================
*/

/* Añadimos la propiedad UserComplete a la tabla Tasks*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'UserComplete')
BEGIN
	PRINT N'Altering [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD
	[UserComplete] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Añadimos la propiedad UserArchive a la tabla Tasks*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'UserArchive')
BEGIN
	PRINT N'Altering [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD
	[UserArchive] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/* Añadimos la propiedad SourceArea a la tabla Tasks*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'SourceArea')
BEGIN
	PRINT N'Altering [dbo].[Tasks]'
	ALTER TABLE [dbo].[Tasks] ADD
	[SourceArea] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/*
================================
DATOS - Abox v2.7.6 (rev-)
================================
*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='B500E8DF-C707-4AB2-B5A1-DF7E71BEF284' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[configuration] ([Id], [section], [keyWord], [value], [format], [admin], [partner])VALUES('B500E8DF-C707-4AB2-B5A1-DF7E71BEF284',N'Document',N'ShowDocumentRenderViewFormOptions',N'1',N'Boolean',0,1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='BD8F606B-1BE3-461C-B95E-10BC6E03D328' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[configuration] ([Id], [section], [keyWord], [value], [format], [admin], [partner])VALUES('BD8F606B-1BE3-461C-B95E-10BC6E03D328',N'Document',N'OrderHoldersListToCreateDocumentDate',N'0',N'Boolean',0,1)
END

-- ================================================================
-- Verifica si los metadatos del esquema mailData estan correctos
-- ================================================================
BEGIN
	DECLARE @TP NVARCHAR(255);

	SELECT @TP = [type] FROM Fields WHERE code like 'mailCC'

	IF @TP IS NOT NULL
	BEGIN
		IF @TP NOT LIKE 'Email'
		BEGIN
			UPDATE Fields
			SET [type] = 'Email'
			WHERE code LIKE 'mailCC';

			PRINT 'ACTUALIZACION DE METADATO CORRECTA';        
		END    
	END
	ELSE
	BEGIN
		PRINT 'NO EXISTE EL ESQUEMA MAILDATA O EL METADATO CON CODIGO mailCC';        
	END

	SELECT @TP = [type] FROM Fields WHERE code like 'mailTo'

	IF @TP IS NOT NULL
	BEGIN
		IF @TP NOT LIKE 'Email'
		BEGIN
			UPDATE Fields
			SET [type] = 'Email'
			WHERE code LIKE 'mailTo'

			PRINT 'ACTUALIZACION DE METADATO CORRECTA';                
		END    
	END
	ELSE
	BEGIN
		PRINT 'NO EXISTE EL ESQUEMA MAILDATA O EL METADATO CON CODIGO mailTo';        
	END

	SELECT @TP = [type] FROM Fields WHERE code like 'mailFrom'

	IF @TP IS NOT NULL
	BEGIN
		IF @TP NOT LIKE 'Email'
		BEGIN
			UPDATE Fields
			SET [type] = 'Email'
			WHERE code LIKE 'mailFrom'    

			PRINT 'ACTUALIZACION DE METADATO CORRECTA';            
		END    
	END
	ELSE
	BEGIN
		PRINT 'NO EXISTE EL ESQUEMA MAILDATA O EL METADATO CON CODIGO mailFrom';        
	END
END

-- ================================================================
-- Fin verificacion metadatos del esquema mailData.
-- ================================================================

/*
================================
DATOS - Abox v2.7.7 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1141F8E4-61A7-4BBD-B15D-432A35F28E73' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('1141F8E4-61A7-4BBD-B15D-432A35F28E73', N'Network', N'AllowChangeEntityTypeUp', N'0', N'Boolean', 0, 1)
END


/*
================================
DATOS - Abox v2.7.8 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='2D230AEA-7D22-403D-9F4A-8EB34848C200' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyWord], [value], [format], [admin], [partner]) VALUES ('2D230AEA-7D22-403D-9F4A-8EB34848C200', N'Network', N'PaginationSizes', N'10,20,50,100', N'String',1,0)
END
GO

/*
================================
ESQUEMA - Abox v2.7.9 (rev-)
================================
*/

/* MODULO INFORMES */

/* AboxReportTypes */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AboxReportTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[AboxReportTypes]'
    CREATE TABLE [dbo].[AboxReportTypes](
		[AboxReportTypeId] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar](max) NOT NULL,
		[Name] [nvarchar](max) NULL,
		[Entity] [nvarchar](max) NOT NULL,
		[Description] [nvarchar](max) NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* AboxReportTypes primary key */
IF NOT EXISTS (select 1 from sys.objects where type = 'PK' AND parent_object_id = OBJECT_ID('AboxReportTypes'))
BEGIN
	PRINT N'Creating primary key [PK_AboxReportTypes] on [dbo].[AboxReportTypes]'
	ALTER TABLE [dbo].[AboxReportTypes] ADD CONSTRAINT [PK_AboxReportTypes] PRIMARY KEY CLUSTERED ([AboxReportTypeId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* AboxReports */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AboxReports') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN	
	PRINT N'Creating [dbo].[AboxReports]'
    CREATE TABLE [dbo].[AboxReports](
		[AboxReportId] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar](max) NOT NULL,
		[Name] [nvarchar](max) NULL,
		[Description] [nvarchar](max) NULL,
		[SavedSearchId] [uniqueidentifier] NOT NULL,
		[AboxReportTypeId] [uniqueidentifier] NOT NULL		
    )	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* AboxReports primary key */
IF NOT EXISTS (select 1 from sys.objects where type = 'PK' AND parent_object_id = OBJECT_ID('AboxReports'))
BEGIN
	PRINT N'Creating primary key [PK_AboxReports] on [dbo].[AboxReports]'
	ALTER TABLE [dbo].[AboxReports] ADD CONSTRAINT [PK_AboxReports] PRIMARY KEY CLUSTERED ([AboxReportId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO
	
/* AboxReportTypeFields */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AboxReportTypeFields') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[AboxReportTypeFields]'
	CREATE TABLE [dbo].[AboxReportTypeFields](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Position] [int] NULL,
		[Hidden] [bit] NOT NULL,
		[AboxReportTypeId] [uniqueidentifier] NULL,
		[FieldId] [int] NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* AboxReportTypeFields primary key */
IF NOT EXISTS (select 1 from sys.objects where type = 'PK' AND parent_object_id = OBJECT_ID('AboxReportTypeFields'))
BEGIN
	PRINT N'Creating primary key [PK_AboxReportTypeFields] on [dbo].[AboxReportTypeFields]'
	ALTER TABLE [dbo].[AboxReportTypeFields] ADD CONSTRAINT [PK_AboxReportTypeFields] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* RowsOrder */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'RowOrders') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[RowOrders]'
    CREATE TABLE [dbo].[RowOrders](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[OrderName] [nvarchar](max) NULL,
		[SortType] [nvarchar](max) NULL,
		[AboxReportId] [uniqueidentifier] NULL,
		[AboxReportTypeFieldId] [int] NULL
    )	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* RowsOrder primary key */
IF NOT EXISTS (select 1 from sys.objects where type = 'PK' AND parent_object_id = OBJECT_ID('RowOrders'))
BEGIN
	PRINT N'Creating primary key [PK_RowOrders] on [dbo].[RowOrders]'
	ALTER TABLE [dbo].[RowOrders] ADD CONSTRAINT [PK_RowOrders] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* FK_AboxReport_SavedSearch */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_SavedSearch]') AND parent_object_id = OBJECT_ID('AboxReports'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReports]'
	ALTER TABLE [dbo].[AboxReports] ADD
	CONSTRAINT [FK_AboxReport_SavedSearch] FOREIGN KEY ([SavedSearchId]) REFERENCES [dbo].[SavedSearches] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO
		
/* FK_AboxReport_AboxReportType */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_AboxReportType]') AND parent_object_id = OBJECT_ID('AboxReports'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReports]'
	ALTER TABLE [dbo].[AboxReports] ADD
	CONSTRAINT [FK_AboxReport_AboxReportType] FOREIGN KEY ([AboxReportTypeId]) REFERENCES [dbo].[AboxReportTypes] ([AboxReportTypeId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END	
GO

/* FK_AboxReportTypeField_AboxReportType */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportTypeField_AboxReportType]') AND parent_object_id = OBJECT_ID('AboxReportTypeFields'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReportTypeFields]'
	ALTER TABLE [dbo].[AboxReportTypeFields] ADD
	CONSTRAINT [FK_AboxReportTypeField_AboxReportType] FOREIGN KEY ([AboxReportTypeId]) REFERENCES [dbo].[AboxReportTypes] ([AboxReportTypeId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* FK_AboxReportTypeField_Field */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportTypeField_Field]') AND parent_object_id = OBJECT_ID('AboxReportTypeFields'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReportTypeFields]'
	ALTER TABLE [dbo].[AboxReportTypeFields] ADD
	CONSTRAINT [FK_AboxReportTypeField_Field] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[Fields] ([FieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* FK_RowOrder_AboxReport */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_RowOrder_AboxReport]') AND parent_object_id = OBJECT_ID('RowOrders'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[RowOrders]'
	ALTER TABLE [dbo].[RowOrders] ADD
	CONSTRAINT [FK_RowOrder_AboxReport] FOREIGN KEY ([AboxReportId]) REFERENCES [dbo].[AboxReports] ([AboxReportId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* FK_RowOrder_AboxReportTypeField */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_RowOrder_AboxReportTypeField]') AND parent_object_id = OBJECT_ID('RowOrders'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[RowOrders]'
	ALTER TABLE [dbo].[RowOrders] ADD
	CONSTRAINT [FK_RowOrder_AboxReportTypeField] FOREIGN KEY ([AboxReportTypeFieldId]) REFERENCES [dbo].[AboxReportTypeFields] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "DocumentTypeId" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'DocumentTypeId')
BEGIN
	ALTER TABLE AboxReports ADD DocumentTypeId UNIQUEIDENTIFIER     
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* FK_AboxReport_EntityType */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_EntityType]') AND parent_object_id = OBJECT_ID('AboxReports'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReports]'
	ALTER TABLE [dbo].[AboxReports] ADD
	CONSTRAINT [FK_AboxReport_EntityType] FOREIGN KEY ([DocumentTypeId]) REFERENCES [dbo].[EntityTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*
================================
DATOS - Abox v2.7.9 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='9154FA21-B705-4BEB-A071-05CDFAA33791' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9154FA21-B705-4BEB-A071-05CDFAA33791','Document','OrderDocumentTypesByName','1','Boolean',0,1)
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData' )
BEGIN
INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'document', N'', 0, 0, 13, CAST(0x0000A0E7011CB974 AS DateTime), CAST(0x0000A0E7011CB974 AS DateTime), 0)

DECLARE @I INT;

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Título</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7011E09C8 AS DateTime), CAST(0x0000A0E7011E09C8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E7011E1580 AS DateTime), CAST(0x0000A0E7011E1580 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Tipo documental</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7011E32CC AS DateTime), CAST(0x0000A0E7011E32CC AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E7011E83A8 AS DateTime), CAST(0x0000A0E7011E83A8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E7011E8E34 AS DateTime), CAST(0x0000A0E7011E8E34 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E7011EA220 AS DateTime), CAST(0x0000A0E7011EA220 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E7011EADD8 AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E7011EB60C AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E7011EC674 AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017F76CC AS DateTime), CAST(0x0000A102017FFA0C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED59B8 AS DateTime), CAST(0x0000A10E00ED59B8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E046D8 AS DateTime), CAST(0x0000A11700E046D8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A118014442F0 AS DateTime), CAST(0x0000A118014442F0 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A118014471D0 AS DateTime), CAST(0x0000A118014471D0 AS DateTime))

END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData' )
BEGIN
INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportCaseFolderBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'casefolder', N'', 0, 0, 4, CAST(0x0000A0E7011F4054 AS DateTime), CAST(0x0000A0E7011F4054 AS DateTime), 0)

DECLARE @I INT;

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Titulo</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7011F4E64 AS DateTime), CAST(0x0000A0E7011F4E64 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E7011F5698 AS DateTime), CAST(0x0000A0E7011F5698 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Serie documental</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7011F6F34 AS DateTime), CAST(0x0000A0E7011F6F34 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E7011FBC8C AS DateTime), CAST(0x0000A0E7011FFD00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E7011F9CE8 AS DateTime), CAST(0x0000A0E7011FFD00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E7011FA3F0 AS DateTime), CAST(0x0000A0E7011FFAA8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E7011FD3FC AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E7011FEB6C AS DateTime), CAST(0x0000A0E7011FF01C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E7011FAD50 AS DateTime), CAST(0x0000A0E7011FF01C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017FB998 AS DateTime), CAST(0x0000A102017FB998 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED4E00 AS DateTime), CAST(0x0000A10E00ED4E00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E04480 AS DateTime), CAST(0x0000A11700E04480 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A11801444674 AS DateTime), CAST(0x0000A11801444674 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A11801447428 AS DateTime), CAST(0x0000A11801447428 AS DateTime))

END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportFolderBasicData' )
BEGIN
INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportFolderBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'folder', N'', 0, 0, 3, CAST(0x0000A0E70120447C AS DateTime), CAST(0x0000A0E70120447C AS DateTime), 0)

DECLARE @I INT;

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Titulo</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7012054E4 AS DateTime), CAST(0x0000A0E7012054E4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E701205E44 AS DateTime), CAST(0x0000A0E701205E44 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Tipo de carpeta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7012067A4 AS DateTime), CAST(0x0000A0E7012067A4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E701207104 AS DateTime), CAST(0x0000A0E701207104 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E701207DE8 AS DateTime), CAST(0x0000A0E701207DE8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E70120861C AS DateTime), CAST(0x0000A0E70120861C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E701209D8C AS DateTime), CAST(0x0000A0E701209D8C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E70120A818 AS DateTime), CAST(0x0000A0E70120A818 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E70120AF20 AS DateTime), CAST(0x0000A0E70120AF20 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017F9C4C AS DateTime), CAST(0x0000A102017FCD84 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED4BA8 AS DateTime), CAST(0x0000A10E00ED4BA8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E04354 AS DateTime), CAST(0x0000A11700E04354 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A118014448CC AS DateTime), CAST(0x0000A118014448CC AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A11801447680 AS DateTime), CAST(0x0000A11801447680 AS DateTime))

END
GO


/*
================================
ESQUEMA - Abox v2.7.10 (rev-)
================================
*/

/*
================================
DATOS - Abox v2.7.10 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='22F92C66-681D-4D49-BD20-BE420E5C771A' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('22F92C66-681D-4D49-BD20-BE420E5C771A','Network','ShowVersion','1','Boolean',0,1)
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='13C8109E-7683-48F3-B817-A83F2B245460' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('13C8109E-7683-48F3-B817-A83F2B245460','Network','FoldersPaginationSizes','10,20,50,100','String',1,0)
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='23DBCBAF-1747-44ED-954B-352360FDFEDA' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('23DBCBAF-1747-44ED-954B-352360FDFEDA','Network','FoldersPageSize','10','String',1,0)
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5C9F529E-FC86-4A57-B80B-3A37D01E7EAE' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5C9F529E-FC86-4A57-B80B-3A37D01E7EAE','Network','FailedAttemptNumber','5','Int',0,1)
END
GO

/* Añadiendo columna "failedLoginAttempt" en Users */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Users' AND column_name = 'failedLoginAttempt')
BEGIN
	ALTER TABLE Users ADD failedLoginAttempt INT     
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "lastLoginAttempt" en Users */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Users' AND column_name = 'lastLoginAttempt')
BEGIN
	ALTER TABLE Users ADD lastLoginAttempt DATETIME     
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='EC010077-06F3-447F-9A80-231B44F8FFA5' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('EC010077-06F3-447F-9A80-231B44F8FFA5','Network','NotSupportedMimeTypes','','String',1,0)
END
GO

/* Añadiendo columna "CheckPermissions" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'CheckPermissions')
BEGIN
	ALTER TABLE AboxReports ADD CheckPermissions BIT NOT NULL DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "AllowSelection" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'AllowSelection')
BEGIN
	ALTER TABLE AboxReports ADD AllowSelection BIT NOT NULL DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "failedLoginAttempt" en Users */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'OnlyForms')
BEGIN
	ALTER TABLE EntityTypes ADD OnlyForms BIT NOT NULL DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "VersionLabel" en Tasks */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Tasks' AND column_name = 'VersionLabel')
BEGIN
	ALTER TABLE Tasks ADD VersionLabel NVARCHAR(255)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS WHERE CONSTRAINT_NAME = 'UQ_Organizations_Code')
BEGIN
	ALTER TABLE [dbo].[Organizations] ADD CONSTRAINT [UQ_Organizations_Code] UNIQUE ([code])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='046691F1-EBE9-4CC9-8E05-95D7FE80BAA9' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('046691F1-EBE9-4CC9-8E05-95D7FE80BAA9','Network','SupportedIndexedExtensions','pdf,doc,docx,xsl,xslx,ppt,pptx,html,htm,txt,xml,csv,rtf,css','String',1,0)
END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SavedSearchCategories') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Rebuilding [dbo].[SavedSearchCategories]'
	CREATE TABLE [dbo].[SavedSearchCategories]
	(
	   [Id] [uniqueidentifier] NOT NULL,
       [Code] NVARCHAR(255) not null,
       [Name] NVARCHAR(255) not null,
       [description] NVARCHAR(255) null,       
	   CONSTRAINT [PK_SavedSearchCategories] primary key (id)
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'SavedSearches' AND column_name = 'SavedSearchCategoryId')
BEGIN
	PRINT N'Altering [dbo].[SavedSearches] Adding [SavedSearchCategoryId]'
	ALTER TABLE [dbo].[SavedSearches] ADD
	[SavedSearchCategoryId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearchCategorySavedSearchs_SavedSearch]') AND parent_object_id = OBJECT_ID('SavedSearches'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[SavedSearches]'
	ALTER TABLE [dbo].[SavedSearches] ADD
	CONSTRAINT [FK_SavedSearchCategorySavedSearchs_SavedSearch] FOREIGN KEY ([SavedSearchCategoryId]) REFERENCES [dbo].[SavedSearchCategories] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

BEGIN	
	DECLARE @fieldId INT
    SET @fieldId = (SELECT fieldId FROM Fields WHERE code = 'relatedOrganization')	
		
	DECLARE @value VARCHAR	
	SET @value = (SELECT DISTINCT 1 FROM FieldValues WHERE contentId = 'B4A9A3A8-8ED7-4609-9A17-1F2B9896262C' AND fieldId = @fieldId) 

	IF (@value = 1)			
		UPDATE FieldValues SET value = '103D09DE-CC6D-42E0-BA7A-9E2F377F4896' WHERE contentId = 'B4A9A3A8-8ED7-4609-9A17-1F2B9896262C' AND fieldId = @fieldId;
	ELSE
		INSERT INTO FieldValues VALUES ('rootOrganization', @fieldId, 'B4A9A3A8-8ED7-4609-9A17-1F2B9896262C')		
    IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='AboxReportBasicData.BarCode' )
BEGIN
	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'AboxReportBasicData')	

	INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.BarCode', N'<string default="es-ES"><value lang="es-ES">Código de barras</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 31, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='AboxReportCaseFolderBasicData.BarCode' )
BEGIN
	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'AboxReportCaseFolderBasicData')	

	INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.BarCode', N'<string default="es-ES"><value lang="es-ES">Código de barras</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 22, @I, NULL, 0, CAST(0x0000A28F014981E8 AS DateTime), CAST(0x0000A28F014981E8 AS DateTime))
END
GO

/*
================================
DATOS - Abox v2.7.11 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5A1B079A-E5B6-407E-A922-02E98B94D13D' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyWord], [value], [format], [admin], [partner]) VALUES ('5A1B079A-E5B6-407E-A922-02E98B94D13D', N'Document', N'ChangeDocTypeOnHolder', N'0', N'Boolean',0,1)
END
GO

/* Categoría inicial*/
IF NOT EXISTS (SELECT * FROM [dbo].[SavedSearchCategories] WHERE [Id]='DBCEECD3-A79A-4000-80D3-CB897A0FEE44' )
BEGIN
	INSERT INTO [dbo].[SavedSearchCategories] ([Id], [Code], [Name], [Description]) VALUES ('DBCEECD3-A79A-4000-80D3-CB897A0FEE44', N'bcat_01', N'<string default="es-ES"><value lang="es-ES">Búsquedas comunes</value></string>', '<string default="es-ES" />')
END
GO

/* Entrada de menú categorías de búsqueda */
/*Primero se valida que exista el padre*/
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='47B592CB-E843-4059-B7BE-A2B9E4B3A859' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='099C7DC1-700C-4D12-9EF1-A5A98BA72184' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module]) VALUES ('099C7DC1-700C-4D12-9EF1-A5A98BA72184','Action','<string default="es-ES"><value lang="es-ES">Categorías de búsquedas</value><value lang="en-GB">Search Categories</value><value lang="de-de">Search Categories</value></string>',1,4,'','47B592CB-E843-4059-B7BE-A2B9E4B3A859',NULL,'SavedSearchCategories','List','Network')
	END
END
GO

/* Rol ver para menú categorías de búsqueda */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='099C7DC1-700C-4D12-9EF1-A5A98BA72184' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='099C7DC1-700C-4D12-9EF1-A5A98BA72184' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('099C7DC1-700C-4D12-9EF1-A5A98BA72184','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Entrada de menú informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='5b717702-d86f-4070-91c0-34481573127a' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('E9FCFB09-2114-48C1-8378-6184EC8BCCDE','Action','<string default="es-ES"><value lang="es-ES">Informes</value><value lang="en-GB">Reports</value><value lang="de-de">Reports</value></string>',1,12,'','5b717702-d86f-4070-91c0-34481573127a',NULL,'AboxReports','List','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E9FCFB09-2114-48C1-8378-6184EC8BCCDE','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO


/* Entrada de menú categorías de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='70E783B1-2669-4D96-959A-C29DA0AA1EF9' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('70E783B1-2669-4D96-959A-C29DA0AA1EF9','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',1,1,'','E9FCFB09-2114-48C1-8378-6184EC8BCCDE',NULL,'AboxReportCategories','List','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú categorías de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='70E783B1-2669-4D96-959A-C29DA0AA1EF9' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='70E783B1-2669-4D96-959A-C29DA0AA1EF9' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('70E783B1-2669-4D96-959A-C29DA0AA1EF9','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Entrada de menú listado de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='91D3BFCF-8006-4E64-AC84-59FF7D2376A7' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('91D3BFCF-8006-4E64-AC84-59FF7D2376A7','Action','<string default="es-ES"><value lang="es-ES">Listado de informes</value><value lang="en-GB">Report List</value></string>',1,2,'','E9FCFB09-2114-48C1-8378-6184EC8BCCDE',NULL,'AboxReports','List','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú listado de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='91D3BFCF-8006-4E64-AC84-59FF7D2376A7' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='91D3BFCF-8006-4E64-AC84-59FF7D2376A7' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('91D3BFCF-8006-4E64-AC84-59FF7D2376A7','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Entrada de menú nuevo informe */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='5CF4D5A2-65A5-4329-A0C9-C7909087A8BA' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('5CF4D5A2-65A5-4329-A0C9-C7909087A8BA','Action','<string default="es-ES"><value lang="es-ES">Nuevo informe</value><value lang="en-GB">New report</value></string>',1,3,'','E9FCFB09-2114-48C1-8378-6184EC8BCCDE',NULL,'AboxReports','New','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú nuevo informe */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='5CF4D5A2-65A5-4329-A0C9-C7909087A8BA' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='5CF4D5A2-65A5-4329-A0C9-C7909087A8BA' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5CF4D5A2-65A5-4329-A0C9-C7909087A8BA','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Entrada de menú tipos de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='1428AF59-9140-40DF-BDE4-FDB8EDFED3E4' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('1428AF59-9140-40DF-BDE4-FDB8EDFED3E4','Action','<string default="es-ES"><value lang="es-ES">Tipos de informes</value><value lang="en-GB">Report types</value></string>',1,4,'','E9FCFB09-2114-48C1-8378-6184EC8BCCDE',NULL,'AboxReportTypes','List','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú tipos de informes */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='1428AF59-9140-40DF-BDE4-FDB8EDFED3E4' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='1428AF59-9140-40DF-BDE4-FDB8EDFED3E4' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('1428AF59-9140-40DF-BDE4-FDB8EDFED3E4','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Entrada de menú nuevo tipo de informe */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='F251F4B8-E0EB-4979-BB73-C18CBAE14A5D' )
	BEGIN
		INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F251F4B8-E0EB-4979-BB73-C18CBAE14A5D','Action','<string default="es-ES"><value lang="es-ES">Nuevo tipo de informe</value><value lang="en-GB">New report type</value></string>',1,5,'','E9FCFB09-2114-48C1-8378-6184EC8BCCDE',NULL,'AboxReportTypes','New','AboxReport','Internal')
	END
END
GO

/* Rol ver para menú nuevo tipo de informe */
IF EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='F251F4B8-E0EB-4979-BB73-C18CBAE14A5D' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='F251F4B8-E0EB-4979-BB73-C18CBAE14A5D' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
	BEGIN
		INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F251F4B8-E0EB-4979-BB73-C18CBAE14A5D','1658FED5-EF2A-40CC-A322-29E170124793')
	END
END
GO

/* Tabla categorias de informes */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AboxReportCategories') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Rebuilding [dbo].[AboxReportCategories]'
	CREATE TABLE [dbo].[AboxReportCategories]
	(
	   [Id] [uniqueidentifier] NOT NULL,
       [Code] NVARCHAR(255) not null,
       [Name] NVARCHAR(255) not null,
       [description] NVARCHAR(255) null,       
	   CONSTRAINT [PK_AboxReportCategories] primary key (id)
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'AboxReportCategoryId')
BEGIN
	PRINT N'Altering [dbo].[AboxReports] Adding [AboxReportCategoryId]'
	ALTER TABLE [dbo].AboxReports ADD
	[AboxReportCategoryId] [uniqueidentifier] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportCategoryAboxReports_AboxReport]') AND parent_object_id = OBJECT_ID('AboxReports'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[AboxReports]'
	ALTER TABLE [dbo].AboxReports ADD
	CONSTRAINT [FK_AboxReportCategoryAboxReports_AboxReport] FOREIGN KEY ([AboxReportCategoryId]) REFERENCES [dbo].[AboxReportCategories] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Parámetro en configuración para mostrar u ocultar opciones de Avanzar y Retroceder estados en el listado de tareas*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='94d4b652-fc16-4175-bbe0-7bc3be528148' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('94D4B652-FC16-4175-BBE0-7BC3BE528148','Network','ShowGoForwardOrBacKToState','0', 'Boolean',0, 1)
END
GO

/*Parámetro en configuración para definir si los ficheros se indexaran en cada evento sobre un documento*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='8DEAA861-9E00-406D-BFD7-68099E988F60' )
BEGIN	
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('8DEAA861-9E00-406D-BFD7-68099E988F60','Network','IndexFilesEver','0', 'Boolean',1, 0)
END
GO

/*
================================
DATOS - Abox v2.7.12 (rev-)
================================
*/

BEGIN
DELETE FROM CaseFolderHolders Where documentId is null
DELETE FROM CaseFolderHolders Where caseFolderId is null
END
GO

IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportBasicData.Result')
	BEGIN
		DECLARE @I INT;		
		SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData';				
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Result', N'<string default="es-ES"><value lang="es-ES">Resultado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 16, @I, NULL, 0, CAST(0x0000A0E7011E09C8 AS DateTime), CAST(0x0000A0E7011E09C8 AS DateTime))
	END
END
GO

IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportCaseFolderBasicData.Result')
	BEGIN
		DECLARE @I INT;		
		SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData';				
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Result', N'<string default="es-ES"><value lang="es-ES">Resultado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 16, @I, NULL, 0, CAST(0x0000A0E7012054E4 AS DateTime), CAST(0x0000A0E7012054E4 AS DateTime))
	END
END
GO

IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportBasicData.Workflow')
	BEGIN
		DECLARE @I INT;		
		SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData';				
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Workflow', N'<string default="es-ES"><value lang="es-ES">Workflow</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 17, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
	END
END
GO

IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData' )
BEGIN
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportCaseFolderBasicData.Workflow')
	BEGIN
		DECLARE @I INT;		
		SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData';				
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Workflow', N'<string default="es-ES"><value lang="es-ES">Workflow</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 17, @I, NULL, 0, CAST(0x0000A28F014981E8 AS DateTime), CAST(0x0000A28F014981E8 AS DateTime))
	END
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5A1E3796-9EEB-4F75-9D86-CC70E60FC803' )
BEGIN	
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('5A1E3796-9EEB-4F75-9D86-CC70E60FC803', N'Network', N'ReportDocumentsCodeBeforeMassiveTransitions', N'', N'String', 0 , 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='39F8F2C6-0253-400C-A5CB-5FEFEE6982CB' )
BEGIN	
	-- Add 1 row to [dbo].[Configuration]	
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('39F8F2C6-0253-400C-A5CB-5FEFEE6982CB', N'Network', N'ReportDocumentsCodeAfterMassiveTransitions', N'', N'String', 0, 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='970A4F97-BDC9-49FA-850D-83245802AF58' )
BEGIN	
	-- Add 1 row to [dbo].[Configuration]		
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('970A4F97-BDC9-49FA-850D-83245802AF58', N'Network', N'ReportCaseFoldersCodeBeforeMassiveTransitions', N'', N'String', 0, 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='0BD6C356-E88C-4F15-8C98-657A0BF0DE39')
BEGIN	
	-- Add 1 row to [dbo].[Configuration]			
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('0BD6C356-E88C-4F15-8C98-657A0BF0DE39', N'Network', N'ReportCaseFoldersCodeAfterMassiveTransitions', N'', N'String', 0, 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='6BE07C4F-6FC7-4387-A459-A22919F734B3' )
BEGIN

	INSERT INTO [dbo].[menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6BE07C4F-6FC7-4387-A459-A22919F734B3','Action','<string default="es-ES"><value lang="es-ES">Informes</value><value lang="en-GB">Reports</value></string>',1,8,'module=document','5B717702-D86F-4070-91C0-34481573127A',NULL,'StaticContentLog','List','Core','Internal')
	INSERT INTO [dbo].[MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6BE07C4F-6FC7-4387-A459-A22919F734B3','1658FED5-EF2A-40CC-A322-29E170124793')

	UPDATE [dbo].[menuentry] SET [parentId] = '6BE07C4F-6FC7-4387-A459-A22919F734B3' WHERE [parentId]='4F0701A0-06AB-4A83-87C4-123432A0FA47' OR [parentId]='E9FCFB09-2114-48C1-8378-6184EC8BCCDE'
	
	DELETE FROM [dbo].[MenuEntryViewRoles] Where [MenuEntryId] = '4F0701A0-06AB-4A83-87C4-123432A0FA47'
	DELETE FROM [dbo].[menuentry] Where [Id] = '4F0701A0-06AB-4A83-87C4-123432A0FA47'

	DELETE FROM [dbo].[MenuEntryViewRoles] Where [MenuEntryId] = 'E9FCFB09-2114-48C1-8378-6184EC8BCCDE'
	DELETE FROM [dbo].[menuentry] Where [Id] = 'E9FCFB09-2114-48C1-8378-6184EC8BCCDE'

END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FileUsersDownloaded') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN	
	PRINT N'Creating [dbo].[FileUsersDownloaded]'
	CREATE TABLE [dbo].FileUsersDownloaded
	(
		[userId] [uniqueidentifier] NOT NULL,
		[contentId] [uniqueidentifier] NOT NULL
	)
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Creating primary key [PK_FileUsersDownloaded] on [dbo].[FileUsersDownloaded]'
	ALTER TABLE [dbo].[FileUsersDownloaded] ADD CONSTRAINT [PK_FileUsersDownloaded] PRIMARY KEY CLUSTERED ([userId], [contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys [FK_User_Filecontent] to [dbo].[FileUsersDownloaded]'
	ALTER TABLE [dbo].[FileUsersDownloaded] ADD
	CONSTRAINT [FK_User_Filecontent] FOREIGN KEY ([contentId]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys [FK_Filecontent_User] to [dbo].[FileUsersDownloaded]'
	ALTER TABLE [dbo].[FileUsersDownloaded] ADD
	CONSTRAINT [FK_Filecontent_User] FOREIGN KEY ([userId]) REFERENCES [dbo].[Users] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*
================================
ESQUEMA - Abox v2.8 (rev-)
================================
*/

/*Columna para indicar si el contenido esta en la papelera de reciclaje*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'StaticContents' AND column_name = 'Removed')
BEGIN
	PRINT N'Altering [dbo].[StaticContents]'
	ALTER TABLE [dbo].[StaticContents] ADD [Removed] [bit] NOT NULL DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/*
================================
DATOS - Abox v2.8 (rev-)
================================
*/

/*Parámetro en configuración para usar o no papelera de reciclaje*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='3AB62AEF-C40F-4826-BED9-D9C571FC1246' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('3AB62AEF-C40F-4826-BED9-D9C571FC1246','Network','UseRecycleBin','0', 'Boolean',0, 1)
END

/*Creación de menus para papelera de reciclaje de documentos y expedientes*/
IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='14987AE4-80D8-4B1A-BEFD-D96C37551CBC' )
BEGIN
	
	DECLARE @I INT;
	SET @I = (select max(position) + 1 from "MenuEntry" where parentid = '5b717702-d86f-4070-91c0-34481573127a')	
	INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[LinkType]) VALUES ('14987AE4-80D8-4B1A-BEFD-D96C37551CBC','Action','<string default="es-ES"><value lang="es-ES">Papelera</value><value lang="en-GB">Recycle bin</value><value lang="de-de">Recycle bin</value></string>',0,@I,'','5b717702-d86f-4070-91c0-34481573127a','http://','NoAction')
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='14987AE4-80D8-4B1A-BEFD-D96C37551CBC' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
BEGIN
	INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('14987AE4-80D8-4B1A-BEFD-D96C37551CBC','1658FED5-EF2A-40CC-A322-29E170124793')
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='4C56A2F2-C325-41D2-8609-CA80C00D45D3' )
BEGIN
	INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[LinkType]) VALUES ('4C56A2F2-C325-41D2-8609-CA80C00D45D3','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value><value lang="de-de">Documents</value></string>',1,1,'includeRemoved=true','14987AE4-80D8-4B1A-BEFD-D96C37551CBC',NULL,'Documents','List','Document','Internal')
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='4C56A2F2-C325-41D2-8609-CA80C00D45D3' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
BEGIN
	INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('4C56A2F2-C325-41D2-8609-CA80C00D45D3','1658FED5-EF2A-40CC-A322-29E170124793')
END
GO

SELECT * FROM [dbo].[menuentry] WHERE [Id]='C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13'

IF NOT EXISTS (SELECT * FROM [dbo].[menuentry] WHERE [Id]='C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13' )
BEGIN
	INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[LinkType]) VALUES ('C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13','Action','<string default="es-ES"><value lang="es-ES">Expedientes</value><value lang="en-GB">Casefolders</value><value lang="de-de">Casefolders</value></string>',1,2,'includeRemoved=true','14987AE4-80D8-4B1A-BEFD-D96C37551CBC',NULL,'CaseFolders','List','Document','Internal')
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].MenuEntryViewRoles WHERE [menuEntryId]='C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13' AND [roleId] = '1658FED5-EF2A-40CC-A322-29E170124793')
BEGIN
	INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13','1658FED5-EF2A-40CC-A322-29E170124793')
END
GO

/*Parámetro en configuración para indicar el metadato del folder en transiciones de documentos*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='657D8AED-A811-4B57-9F5A-C308A8C8B6D5' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('657D8AED-A811-4B57-9F5A-C308A8C8B6D5', N'Document', N'MetadataCodeForDocsTransitions', N'', N'String', 0, 1)
END
---------------------------------


/*creacion de metadato para la parametrizacion de popup de seleccion de carpeta*/
IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='defaultFolderPopupSelected' )
BEGIN
	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'folderdata')	
 
	INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Folder','defaultFolderPopupSelected','<string default="es-ES"><value lang="es-ES">Carpeta por defecto para cargar el popup de seleccion de carpetas (opcional)</value></string>','<string default="es-ES" />','','','',0,0,0,4,@I,NULL,0,GETUTCDATE(),GETUTCDATE())
END

GO
/*---------------------------------------*/

/*Parámetros en configuración que indican las expresiones regulares para tipos documentaleslos en modo Entrada, Salida o normal*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='45D4BE50-29C5-4F4D-8510-8ADAA85891D9' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('45D4BE50-29C5-4F4D-8510-8ADAA85891D9','Document','ModeInRegularExpression','', 'String',0, 1)
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='EDAA5F74-FC5D-4684-AF7F-E9449173243E' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('EDAA5F74-FC5D-4684-AF7F-E9449173243E','Document','ModeOutRegularExpression','', 'String',0, 1)
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='77E050D5-76CE-44EA-8B97-F4E9B23A9980' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('77E050D5-76CE-44EA-8B97-F4E9B23A9980','Document','ModeNormalRegularExpression','', 'String',0, 1)
END
GO

/*----------------------------------------*/

/*Metadato en el esquema de datos básicos del xpediente que indice los tipos documentales que contiene*/
 
 IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='AboxReportCaseFolderBasicData.DocTypeCodesList' )
BEGIN
	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'AboxReportCaseFolderBasicData')	
 
 INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DocTypeCodesList', N'<string default="es-ES"><value lang="es-ES">Lista de tipos documentales</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra en la columna un listado de códigos de tipos documentales (sin repetición) separados por coma y ordenados alfabéticamente por código.</value></string>', N'', N'', N'', 0, 0, 0, 25, @I, NULL, 0, CAST(0x0000A3FD0158A9FC AS DateTime), CAST(0x0000A3FD0158A9FC AS DateTime))
END
GO
 


/*--------------------------------*/

/*Parámetro en configuración que indica si la forma en que se escoge el tipo en el alta masiva es por el árbol*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='952A2F23-7A91-4C91-9085-EB6483179FD4' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('952A2F23-7A91-4C91-9085-EB6483179FD4','Document','ChooseDocumentTypeByTree','0', 'Boolean',0, 1)
END
GO
/*--------------------------------*/

/*Metadato en el esquema de datos básicos del expediente para descargar zip con los documentos*/
 
 IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='AboxReportCaseFolderBasicData.DownloadZip' )
BEGIN
	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'AboxReportCaseFolderBasicData')	
 
 INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DownloadZip', N'<string default="es-ES"><value lang="es-ES">Descargar zip</value></string>', N'<string default="es-ES"><value lang="es-ES">Enlace para descargar el zip de los documentos.</value></string>', N'', N'', N'', 0, 0, 0, 26, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))
END
GO

/*Parámetros en configuración que indican que tipos documentales se pueden exportar en el downloadzip*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='705784D2-2A2F-44CD-9083-0B96A26E7D8A' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('705784D2-2A2F-44CD-9083-0B96A26E7D8A','Document','DocumentTypesListInDownloadZip','', 'String',0, 1)
END
GO

/*
================================
ESQUEMA - Abox v3.0 (rev-)
================================
*/

/*Nueva columna en los reportes que indica si antes de ejecutarse se mostrará la búsqueda*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'EditSearch')
BEGIN
	PRINT N'Altering [dbo].[AboxReports]'
	ALTER TABLE [dbo].[AboxReports] ADD[EditSearch] [bit] NOT NULL CONSTRAINT [DF_AboxReports_EditSearch] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "TypeAnnex" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'TypeAnnex')
BEGIN
	ALTER TABLE AboxReports ADD TypeAnnex NVARCHAR(MAX) null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "AutomaticGenerate" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'AutomaticGenerate')
BEGIN
	ALTER TABLE AboxReports ADD AutomaticGenerate BIT DEFAULT 0 NOT NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "DayWeek" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'DayWeek')
BEGIN
	ALTER TABLE AboxReports ADD DayWeek NVARCHAR(MAX) null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "DayMonth" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'DayMonth')
BEGIN
	ALTER TABLE AboxReports ADD DayMonth NVARCHAR(MAX) null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'TempData') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[TempData]'
	create table [dbo].[TempData] (
        Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(500) not null unique,
       Value NVARCHAR(MAX) null,
       Username NVARCHAR(100) not null,
       [Description] NVARCHAR(MAX) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       DateToExpire DATETIME not null,
       primary key (Id)
    )

	create index IX_TempData_Code on [dbo].[TempData] (Code)
    create index IX_TempData_Username on [dbo].[TempData] (Username)

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Nueva columna para tipos de carpetas que indica si los hijos (subcarpetas o expedientes) se ordenarán por fecha. Por defecto es por código*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'OrderChildrenByDate')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].EntityTypes ADD[OrderChildrenByDate] [bit] NULL CONSTRAINT [DF_EntityTypes_OrderChildrenByDate] DEFAULT ((0))
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO
/*
================================
DATOS - Abox v3.0 (rev-)
================================
*/

/*Actualizar parámetro DocumentTypesListInDownloadZip para que ahora lo vean desde AdminPanel y no PartnerPanel*/
update [Configuration] set admin = 1, partner = 0 where keyword = 'DocumentTypesListInDownloadZip'

/*Parámetro en configuración que indica cuantos días demoran las variables en las cookies*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='BD34103E-E5BF-44CA-9D5C-25D21DABB175' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BD34103E-E5BF-44CA-9D5C-25D21DABB175','Network','DaysToKeepCookies','0','Int',0,1)
END
GO

/*Parámetros en configuración que indican la carpeta padre de las carpetas personales de los usuarios*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='45E8461D-BDEF-4969-BF8F-9E7D311A677C' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('45E8461D-BDEF-4969-BF8F-9E7D311A677C','Document','FolderCodeToUserFolders','', 'String',0, 1)
END
GO

/*Parámetro en configuración que indican si se indezaran diariamente los documentos y expedientes de forma automatica*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='0B64C8D3-17E5-4F1E-B24A-A764B12C9955' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('0B64C8D3-17E5-4F1E-B24A-A764B12C9955','Document','RebuildIndex','0','Boolean',0,1)
END

/*Parámetro en configuración que indican si se generaran reportes automaticos*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='C5FB6B8A-888F-4D15-A8D6-1935FA0A7EF0' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C5FB6B8A-888F-4D15-A8D6-1935FA0A7EF0','Network','ReportAutomatic','0','Boolean',0,1)
END

/*
================================
ESQUEMA - Abox v3.1 (rev-)
================================
*/

/* Añadiendo columna "Code" en SavedSearches */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'SavedSearches' AND column_name = 'Code')
BEGIN
	ALTER TABLE SavedSearches ADD Code NVARCHAR(255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*
================================
DATOS - Abox v3.0 (rev-)
================================
*/
/*Parámetro en configuración que indica si se envia por mail un archivo ical para agendar la tarea*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1BC17923-C12F-40C9-88E9-6FFE36909E9E' )
BEGIN	
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1BC17923-C12F-40C9-88E9-6FFE36909E9E','Network','SendIcsByMailFromTaskNotification','false','Boolean',0,1)
END
GO

/*
================================
INTEGRACIÓN MÓDULO ARCHIVE - Abox v3.1 (rev-)
================================
*/
/* Creación de tablas */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Containers') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Containers]'
	create table dbo.Containers (
		[containerId] [uniqueidentifier] NOT NULL,
		[SignaturaTopografica] [nvarchar](max) NULL,
		[Title] [nvarchar](max) NOT NULL,
		[IsArchived] [bit] NULL,
		[IsClosed] [bit] NULL,
		[Description] [nvarchar](max) NULL,
		[parentContainer] [uniqueidentifier] NULL,
		[EntityTypeId] [uniqueidentifier] NULL,
		[OrganizationId] [uniqueidentifier] NULL,
		[IsLabeled] [bit] NULL,
		[PorcetajeUso] [float] NULL,
		[NDocs] [int] NULL,
		[NFolders] [int] NULL,
		[NCajas] [int] NULL,
		[NFolios] [int] NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_Containers]') AND parent_object_id = OBJECT_ID('Containers'))
BEGIN
	PRINT N'Creating primary key [PK_Containers] on [dbo].[Containers]'
	ALTER TABLE [dbo].[Containers] ADD CONSTRAINT [PK_Containers] PRIMARY KEY CLUSTERED ([containerId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Containers_Containers]') AND parent_object_id = OBJECT_ID('Containers'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[Containers]'
	ALTER TABLE [dbo].[Containers] ADD
	CONSTRAINT [FK_Containers_Containers] FOREIGN KEY ([containerId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Container_ParentContainer]') AND parent_object_id = OBJECT_ID('Containers'))
BEGIN
	PRINT N'Adding foreign keys [FK_Container_ParentContainer] to [dbo].[Containers]'
	ALTER TABLE [dbo].[Containers] ADD
	CONSTRAINT [FK_Container_ParentContainer] FOREIGN KEY ([parentContainer]) REFERENCES [dbo].[Containers] ([containerId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Container_EntityType]') AND parent_object_id = OBJECT_ID('Containers'))
BEGIN
	PRINT N'Adding foreign keys [FK_Container_EntityType] to [dbo].[Containers]'
	ALTER TABLE [dbo].[Containers] ADD
	CONSTRAINT [FK_Container_EntityType] FOREIGN KEY ([EntityTypeId]) REFERENCES [dbo].[EntityTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Container_Organization]') AND parent_object_id = OBJECT_ID('Containers'))
BEGIN
	PRINT N'Adding foreign keys [FK_Container_Organization] to [dbo].[Containers]'
	ALTER TABLE [dbo].[Containers] ADD
	CONSTRAINT [FK_Container_Organization] FOREIGN KEY ([OrganizationId]) REFERENCES [dbo].[Organizations] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END


GO
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Services') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Services]'
	    create table dbo.Services (
        [serviceId] [uniqueidentifier] NOT NULL,
		[FechaInicio] [datetime] NULL,
		[FechaFin] [datetime] NULL,
		[Autor] [nvarchar](max) NULL,
		[WorkFlowState] [nvarchar](max) NULL,
		[WorkFlowStateDate] [datetime] NULL,
		[Motivo] [nvarchar](255) NULL,
		[IsClosed] [bit] NULL,
		[IsArchived] [bit] NULL,
		[EntityTypeId] [uniqueidentifier] NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_Services]') AND parent_object_id = OBJECT_ID('Services'))
BEGIN
	PRINT N'Creating primary key [PK_Services] on [dbo].[Services]'
	ALTER TABLE [dbo].[Services] ADD CONSTRAINT [PK_Services] PRIMARY KEY CLUSTERED ([serviceId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Services_Services]') AND parent_object_id = OBJECT_ID('Services'))
BEGIN
	PRINT N'Adding foreign keys [FK_Services_Services] to [dbo].[Services]'
	ALTER TABLE [dbo].[Services] ADD
	CONSTRAINT [FK_Services_Services] FOREIGN KEY ([serviceId]) REFERENCES [dbo].[StaticContents] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END
		
GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Service_EntityType]') AND parent_object_id = OBJECT_ID('Services'))
BEGIN
	PRINT N'Adding foreign keys [FK_Service_EntityType] to [dbo].[Services]'
	ALTER TABLE [dbo].[Services] ADD
	CONSTRAINT [FK_Service_EntityType] FOREIGN KEY ([EntityTypeId]) REFERENCES [dbo].[EntityTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END		

GO
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ContainersDocuments') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ContainersDocuments]'
    create table dbo.ContainersDocuments (
        [ContainerId] [uniqueidentifier] NOT NULL,
		[DocumentId] [uniqueidentifier] NOT NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContainerId]') AND parent_object_id = OBJECT_ID('ContainersDocuments'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContainerId] to [dbo].[ContainersDocuments]'
	ALTER TABLE [dbo].[ContainersDocuments] ADD
	CONSTRAINT [FK_ContainerId] FOREIGN KEY ([ContainerId]) REFERENCES [dbo].[Containers] ([ContainerId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END	

GO
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentId]') AND parent_object_id = OBJECT_ID('ContainersDocuments'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentId] to [dbo].[ContainersDocuments]'
	ALTER TABLE [dbo].[ContainersDocuments] ADD
	CONSTRAINT [FK_DocumentId] FOREIGN KEY ([DocumentId]) REFERENCES [dbo].[Documents] ([DocumentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END	

GO
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ServiceDocumentState') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ServiceDocumentState]'
    create table dbo.ServiceDocumentState (
    [serviceDocumentStateId] [uniqueidentifier] NOT NULL,
	[state] [nvarchar](max) NULL,
	[IsClosed] [bit] NULL,
	[IsArchived] [bit] NULL,
	[DateCreated] [datetime] NULL,
	[DateModified] [datetime] NULL,
	[Name] [nvarchar](max) NULL,
	[serviceId] [uniqueidentifier] NULL,
	[documentId] [uniqueidentifier] NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_ServiceDocumentState]') AND parent_object_id = OBJECT_ID('ServiceDocumentState'))
BEGIN
	PRINT N'Creating primary key [PK_ServiceDocumentState] on [dbo].[ServiceDocumentState]'
	ALTER TABLE [dbo].[ServiceDocumentState] ADD CONSTRAINT [PK_ServiceDocumentState] PRIMARY KEY CLUSTERED ([serviceDocumentStateId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ServiceDocumentState_Service]') AND parent_object_id = OBJECT_ID('ServiceDocumentState'))
BEGIN
	PRINT N'Adding foreign keys [FK_ServiceDocumentState_Service] to [dbo].[ServiceDocumentState]'
	ALTER TABLE [dbo].[ServiceDocumentState] ADD
	CONSTRAINT [FK_ServiceDocumentState_Service] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END	

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ServiceDocumentState_Document]') AND parent_object_id = OBJECT_ID('ServiceDocumentState'))
BEGIN
	PRINT N'Adding foreign keys [FK_ServiceDocumentState_Document] to [dbo].[ServiceDocumentState]'
	ALTER TABLE [dbo].[ServiceDocumentState] ADD
	CONSTRAINT [FK_ServiceDocumentState_Document] FOREIGN KEY ([DocumentId]) REFERENCES [dbo].[Documents] ([DocumentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END		

GO
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ServiceContainerState') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ServiceContainerState]'
	create table dbo.ServiceContainerState (
        [serviceContianerStateId] [uniqueidentifier] NOT NULL,
		[state] [nvarchar](max) NULL,
		[IsClosed] [bit] NULL,
		[IsArchived] [bit] NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[Name] [nvarchar](max) NULL,
		[serviceId] [uniqueidentifier] NULL,
		[contianerId] [uniqueidentifier] NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_ServiceContainerState]') AND parent_object_id = OBJECT_ID('ServiceContainerState'))
BEGIN
	PRINT N'Creating primary key [PK_ServiceContainerState] on [dbo].[ServiceContainerState]'
	ALTER TABLE [dbo].[ServiceContainerState] ADD CONSTRAINT [PK_ServiceContainerState] PRIMARY KEY CLUSTERED ([serviceContianerStateId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ServiceContainerState_Service]') AND parent_object_id = OBJECT_ID('ServiceContainerState'))
BEGIN
	PRINT N'Adding foreign keys [FK_ServiceContainerState_Service] to [dbo].[ServiceContainerState]'
	ALTER TABLE [dbo].[ServiceContainerState] ADD
	CONSTRAINT [FK_ServiceContainerState_Service] FOREIGN KEY ([ServiceId]) REFERENCES [dbo].[Services] ([ServiceId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END	
GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ServiceContainerState_Container]') AND parent_object_id = OBJECT_ID('ServiceContainerState'))
BEGIN
	PRINT N'Adding foreign keys [FK_ServiceContainerState_Container] to [dbo].[ServiceContainerState]'
	ALTER TABLE [dbo].[ServiceContainerState] ADD
	CONSTRAINT [FK_ServiceContainerState_Container] FOREIGN KEY ([ContianerId]) REFERENCES [dbo].[Containers] ([ContainerId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END	
	
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'AllowsDocument')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes] Adding [AllowsDocument]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[AllowsDocument] [bit] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'CapacityContainer')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes] Adding [CapacityContainer]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[CapacityContainer] [int] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypes' AND column_name = 'CapacityDocument')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes] Adding [CapacityDocument]'
	ALTER TABLE [dbo].[EntityTypes] ADD
	[CapacityDocument] [int] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

/* Datos básicos */

/*ContainerType*/
IF NOT EXISTS (SELECT * FROM [dbo].[EntityTypes] WHERE [Id]='07459f23-4f75-46a5-a1c4-640c6f3ca1e1' )
BEGIN
	PRINT N'Add rows to [dbo].[EntityTypes] '
	INSERT [dbo].[EntityTypes] ([id], [type], [Name], [code], [Description], [dateCreated], [dateModified], [parentId], [image], [WorkflowId], [IsLocked], [IsProtected], [Passive], [Record], [versionable], [DefaultFolderId], [TemplateId], [NoInheritWorkflow], [NoInheritTemplate], [CapacityContainer], [CapacityDocument], [AllowsDocument], [MailingSummaryTemplateId], [ListSummaryTemplateId], [NoInheritMailingSummaryTemplate], [NoInheritListSummaryTemplate]) VALUES (N'07459f23-4f75-46a5-a1c4-640c6f3ca1e1', N'container', N'<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root type</value></string>', N'RootContainerType', N'', CAST(0x00009FB20115D144 AS DateTime), CAST(0x00009FB20115D144 AS DateTime), NULL, NULL, NULL, 0, 1, NULL, 0, 0, NULL, NULL, 0, 0, 100, 0, 0, NULL, NULL, 0, 0)
END
GO
/* RootContainer */
IF NOT EXISTS (SELECT * FROM [dbo].[StaticContents] WHERE [Id]='79f0e435-88ab-4ac4-ac96-4fb74f998e39' )
BEGIN
	PRINT N'Add rows to [dbo].[StaticContents] '
	INSERT [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId], [MetaTitle], [MetaDescription]) VALUES (N'79f0e435-88ab-4ac4-ac96-4fb74f998e39', N'Archivo', N'RootContainer', CAST(0x00009FB20115D144 AS DateTime), CAST(0x00009FB20115D144 AS DateTime), 0, N'es-ES', 1, NULL, N'<string default="es-ES"><value lang="es-ES"></value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>')
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Containers] WHERE [containerId]='79f0e435-88ab-4ac4-ac96-4fb74f998e39' )
BEGIN
	PRINT N'Add rows to [dbo].[Containers] '
	INSERT [dbo].[Containers] ([containerId], [SignaturaTopografica], [Title], [IsArchived], [IsClosed], [Description], [parentContainer], [EntityTypeId], [OrganizationId], [IsLabeled], [PorcetajeUso]) VALUES (N'79f0e435-88ab-4ac4-ac96-4fb74f998e39', N'', N'<string default="es-ES"><value lang="es-ES">Archivo</value></string>', 0, 0, N'', NULL, N'07459f23-4f75-46a5-a1c4-640c6f3ca1e1', NULL, 1, 0)
END
GO
/*Permisos para que admin pueda administrar contenedores*/
IF NOT EXISTS (SELECT * FROM [dbo].[ContentPermissions] WHERE [staticContentId]='79f0e435-88ab-4ac4-ac96-4fb74f998e39' AND [roleId]='f0efd0df-b1ce-438c-829a-e9ee0fa88ffc')
BEGIN
	PRINT N'Add rows to [dbo].[ContentPermissions] '
	INSERT [dbo].[ContentPermissions] ([staticContentId], [roleId], [ViewPermission], [EditPermission], [DeletePermission]) VALUES (N'79f0e435-88ab-4ac4-ac96-4fb74f998e39', N'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, 1, 0)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[AclCacheEntries] WHERE [Id]='3459592b-db17-43ae-8ac5-f551217f1dde' )
BEGIN
	PRINT N'Add rows to [dbo].[AclCacheEntries] '
	INSERT [dbo].[AclCacheEntries] ([Id], [ViewPermission], [EditPermission], [DeletePermission], [RoleId], [contentId]) VALUES (N'3459592b-db17-43ae-8ac5-f551217f1dde', 1, 1, 0, N'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', N'79f0e435-88ab-4ac4-ac96-4fb74f998e39')
END
GO
/*Permisos para que todos puedan ver contenedores*/
IF NOT EXISTS (SELECT * FROM [dbo].[ContentPermissions] WHERE [staticContentId]='79f0e435-88ab-4ac4-ac96-4fb74f998e39' AND [roleId]='1658fed5-ef2a-40cc-a322-29e170124793')
BEGIN
	PRINT N'Add rows to [dbo].[ContentPermissions] '
	INSERT [dbo].[ContentPermissions] ([staticContentId], [roleId], [ViewPermission], [EditPermission], [DeletePermission]) VALUES (N'79f0e435-88ab-4ac4-ac96-4fb74f998e39', N'1658fed5-ef2a-40cc-a322-29e170124793', 1, 0, 0)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[AclCacheEntries] WHERE [Id]='d8324526-85bd-45dc-aa49-7414f039f6b2' )
BEGIN
	PRINT N'Add rows to [dbo].[AclCacheEntries] '
	INSERT [dbo].[AclCacheEntries] ([Id], [ViewPermission], [EditPermission], [DeletePermission], [RoleId], [contentId]) VALUES (N'd8324526-85bd-45dc-aa49-7414f039f6b2', 1, 0, 0, N'1658fed5-ef2a-40cc-a322-29e170124793', N'79f0e435-88ab-4ac4-ac96-4fb74f998e39')
END
GO
/*ServiceType*/
IF NOT EXISTS (SELECT * FROM [dbo].[EntityTypes] WHERE [Id]='86fe9b96-7c8f-44af-a313-c7adbeaf5161' )
BEGIN
	PRINT N'Add rows to [dbo].[EntityTypes] '
	INSERT [dbo].[EntityTypes] ([id], [type], [Name], [code], [Description], [dateCreated], [dateModified], [parentId], [image], [WorkflowId], [IsLocked], [IsProtected], [Passive], [Record], [versionable], [DefaultFolderId], [TemplateId], [NoInheritWorkflow], [NoInheritTemplate], [CapacityContainer], [CapacityDocument], [AllowsDocument], [MailingSummaryTemplateId], [ListSummaryTemplateId], [NoInheritMailingSummaryTemplate], [NoInheritListSummaryTemplate]) VALUES (N'86fe9b96-7c8f-44af-a313-c7adbeaf5161', N'service', N'<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root type</value></string>', N'RootServiceType', N'', CAST(0x00009FE40016F249 AS DateTime), CAST(0x00009FE40016F249 AS DateTime), NULL, NULL, NULL, 0, 0, NULL, NULL, NULL, NULL, NULL, 0, 0, NULL, NULL, NULL, NULL, NULL, 0, 0)
END
GO
/* RootService */
IF NOT EXISTS (SELECT * FROM [dbo].[StaticContents] WHERE [Id]='9d723466-c654-43d6-8c84-d7c53475034d' )
BEGIN
	PRINT N'Add rows to [dbo].[StaticContents] '
	INSERT [dbo].[StaticContents] ([Id], [Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [parentId], [MetaTitle], [MetaDescription]) VALUES (N'9d723466-c654-43d6-8c84-d7c53475034d', N'ServicioPadre', N'RootService', CAST(0x0000A0240120E352 AS DateTime), CAST(0x0000A0240120E352 AS DateTime), 0, N'es-ES', 1, NULL, N'<string default="es-ES"><value lang="es-ES"></value></string>', N'<string default="es-ES"><value lang="es-ES"></value></string>')
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Services] WHERE [serviceId]='9d723466-c654-43d6-8c84-d7c53475034d' )
BEGIN
	PRINT N'Add rows to [dbo].[Services] '
	INSERT [dbo].[Services] ([serviceId], [FechaInicio], [FechaFin], [Autor], [WorkFlowState], [WorkFlowStateDate], [Motivo], [IsClosed], [IsArchived], [EntityTypeId]) VALUES (N'9d723466-c654-43d6-8c84-d7c53475034d', CAST(0x0000A0240120E352 AS DateTime), CAST(0x0000A0240120E352 AS DateTime), N'Admin', N'', CAST(0x0000000000000000 AS DateTime), N'', 0, 0, N'86fe9b96-7c8f-44af-a313-c7adbeaf5161')
END
GO
/*Permisos para que admin pueda administrar servicios*/
IF NOT EXISTS (SELECT * FROM [dbo].[ContentPermissions] WHERE [staticContentId]='9d723466-c654-43d6-8c84-d7c53475034d' AND [roleId]='f0efd0df-b1ce-438c-829a-e9ee0fa88ffc')
BEGIN
	PRINT N'Add rows to [dbo].[ContentPermissions] '
	INSERT [dbo].[ContentPermissions] ([staticContentId], [roleId], [ViewPermission], [EditPermission], [DeletePermission]) VALUES (N'9d723466-c654-43d6-8c84-d7c53475034d', N'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', 1, 1, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[AclCacheEntries] WHERE [Id]='537755cc-9c81-4d99-b833-b249b41c5dba' )
BEGIN
	PRINT N'Add rows to [dbo].[AclCacheEntries] '
	INSERT [dbo].[AclCacheEntries] ([Id], [ViewPermission], [EditPermission], [DeletePermission], [RoleId], [contentId]) VALUES (N'537755cc-9c81-4d99-b833-b249b41c5dba', 1, 1, 1, N'f0efd0df-b1ce-438c-829a-e9ee0fa88ffc', N'9d723466-c654-43d6-8c84-d7c53475034d')
END
GO
/*Permisos para que todos puedan ver servicios*/
IF NOT EXISTS (SELECT * FROM [dbo].[ContentPermissions] WHERE [staticContentId]='9d723466-c654-43d6-8c84-d7c53475034d' AND [roleId]='1658fed5-ef2a-40cc-a322-29e170124793')
BEGIN
	PRINT N'Add rows to [dbo].[ContentPermissions] '
	INSERT [dbo].[ContentPermissions] ([staticContentId], [roleId], [ViewPermission], [EditPermission], [DeletePermission]) VALUES (N'9d723466-c654-43d6-8c84-d7c53475034d', N'1658fed5-ef2a-40cc-a322-29e170124793', 1, 1, 0)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[AclCacheEntries] WHERE [Id]='7958fe07-c39d-45ba-80ce-7a167c583931' )
BEGIN
	PRINT N'Add rows to [dbo].[AclCacheEntries] '
	INSERT [dbo].[AclCacheEntries] ([Id], [ViewPermission], [EditPermission], [DeletePermission], [RoleId], [contentId]) VALUES (N'7958fe07-c39d-45ba-80ce-7a167c583931', 1, 1, 0, N'1658fed5-ef2a-40cc-a322-29e170124793', N'9d723466-c654-43d6-8c84-d7c53475034d')
END
GO
/*Configuration*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1d500eb0-1dd8-4364-b369-97221df5ebf3' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'1d500eb0-1dd8-4364-b369-97221df5ebf3', N'Archivo', N'Services', 'true', 'Boolean',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='E8FD5518-0E15-4D43-801E-7ECBFED9EA6E' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'E8FD5518-0E15-4D43-801E-7ECBFED9EA6E', N'Archivo', N'ServiceCodeGenerator', 'MonthYearCodeGenerator', 'String',1, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='E74521A4-2AC5-4AF0-B88E-BA006573D404' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'E74521A4-2AC5-4AF0-B88E-BA006573D404', N'Archivo', N'ContainerCodeGenerator', 'BasicCodeGenerator', 'String',1, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='E74521A4-2AC5-4AF0-B88E-BA006573D406' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'E74521A4-2AC5-4AF0-B88E-BA006573D406', N'Archivo', N'ContainerTypeCodeGenerator', 'BasicCodeGenerator', 'String',1, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='4359A985-20D4-4DD5-ABA0-D1F1CCE4159F' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'4359A985-20D4-4DD5-ABA0-D1F1CCE4159F', N'Archivo', N'IsEnabledSeeMoreOnContainerBrowser', 'false', 'Boolean',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='C02A4DE8-D6C2-4B1B-BE44-9210A84A4B42' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'C02A4DE8-D6C2-4B1B-BE44-9210A84A4B42', N'Archivo', N'NumSubcontainersOnBrowser', 25, 'Int',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='ECCFC795-8404-44E6-990D-F0F5610A0CDC' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'ECCFC795-8404-44E6-990D-F0F5610A0CDC', N'Network', N'EstadoPrestamoDoc', '', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='9AEB9E93-849F-4B51-89E0-E64B422D2423' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'9AEB9E93-849F-4B51-89E0-E64B422D2423', N'Network', N'EstadoPrestamoExp','', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1A37CA8C-1CFD-46E4-AC46-9EBF0B1E032F' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'1A37CA8C-1CFD-46E4-AC46-9EBF0B1E032F', N'Network', N'TipoAlmacenDoc', '', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='F69566FC-71DA-45D1-B2C3-29EE7B6C402A' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'F69566FC-71DA-45D1-B2C3-29EE7B6C402A', N'Network', N'TipoAlmacenExp','', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='EB7EBD87-CCCF-4573-8DC2-68941A92A7F5' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'EB7EBD87-CCCF-4573-8DC2-68941A92A7F5', N'Network', N'AccesiblePrestamoExp', '', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='8CA33149-5BB4-4E9E-8DA8-9E6745996702' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'8CA33149-5BB4-4E9E-8DA8-9E6745996702', N'Network', N'TipoArchivo','', 'String',0, 1)
END
GO
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='91C508E0-CCF6-44D4-83E7-0F3C9C89CADD' )
BEGIN
	PRINT N'Add rows to [dbo].[Configuration] '
	INSERT [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES (N'91C508E0-CCF6-44D4-83E7-0F3C9C89CADD', N'Network', N'ValidateOrganizationInArchive','true', 'Boolean',0, 1)
END
GO

/*Metadatos del contenedor*/
IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='Schema.Almacen' )
BEGIN
PRINT N'Add rows to [dbo].[Schemas] '
INSERT [dbo].[Schemas] ([code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES (N'Schema.Almacen', N'<string default="es-ES"><value lang="es-ES">Datos Custodia</value></string>', N'container', N'', 0, 1, 2, CAST(0x00009FA3011FDB04 AS DateTime), CAST(0x0000A268011981A0 AS DateTime), 0)

DECLARE @idA INT;

SELECT @idA = MAX([id]) 
FROM [dbo].[Schemas]
PRINT N'Add rows to [dbo].[Fields]'
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'File', N'Schema.Almacen.Imagen', N'<string default="es-ES"><value lang="es-ES">Imagen en PDF del folder digitalizado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @idA, NULL, 0, CAST(0x0000A19E0110D618 AS DateTime), CAST(0x0000A1E300FFEC04 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'List', N'Cod.Archivo.Almacen', N'<string default="es-ES"><value lang="es-ES">Tipo de archivo</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Identifica el tipo de archivo donde se asocia el contenedor de documentos.&amp;lt;/p&amp;gt;&amp;lt;p&amp;gt; &amp;lt;/p&amp;gt;</value></string>', N'140', N'', N'', 1, 0, 0, 2, @idA, NULL, 0, CAST(0x00009FA3012009E4 AS DateTime), CAST(0x0000A1E300FFEC04 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Boolean', N'Cod.Almacen.Prestamo', N'<string default="es-ES"><value lang="es-ES">Contenedor prestado?</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Indica si el contenedor actual se encuentra prestado.&amp;lt;/p&amp;gt;</value></string>', N'false', N'', N'', 0, 0, 0, 3, @idA, NULL, 0, CAST(0x0000A19C00E9BE48 AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'Cod.Almacen.ResuSeries', N'<string default="es-ES"><value lang="es-ES">Resumen de series almacenadas</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Resumen de las series incorporadas dentro del contenedor.&amp;lt;/p&amp;gt;&amp;lt;p&amp;gt; &amp;lt;/p&amp;gt;</value></string>', N'Cod. serie 1  - Nombre serie 1  Tipo doc. 1 - Nombre tipo doc. 1 - Esperado', N'', N'', 0, 0, 1, 4, @idA, NULL, 0, CAST(0x00009FAC01595898 AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'Cod.Almacen.ResuCarpetas', N'<string default="es-ES"><value lang="es-ES">Resumen de carpetas almacenadas</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Resumen de las carpetas incorporadas dentro del contenedor.&amp;lt;/p&amp;gt;</value></string>', N'Cod. Carpeta 1 - Nombre carpeta 1  Cod. tipo doc. 1 - Nombre tipo doc. 1', N'', N'', 0, 0, 1, 5, @idA, NULL, 0, CAST(0x00009FAC0159BD60 AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'Cod.Almacen.FechaExtremaInicial', N'<string default="es-ES"><value lang="es-ES">Fecha extrema inicial</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 1, 6, @idA, NULL, 0, CAST(0x0000A115017F0520 AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'Cod.Almacen.FechaExtremaFinal', N'<string default="es-ES"><value lang="es-ES">Fecha extrema final</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 1, 7, @idA, NULL, 0, CAST(0x0000A115017F2BCC AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Boolean', N'Cod.Almacen.Eliminado', N'<string default="es-ES"><value lang="es-ES">Eliminado físicamente?</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Se marca en el caso de contenedores que ya fueron eliminados con anterioridad (importación O''Neil).&amp;lt;/p&amp;gt;</value></string>', N'false', N'', N'', 0, 0, 0, 8, @idA, NULL, 0, CAST(0x0000A1FE005CB854 AS DateTime), CAST(0x0000A2770151DB68 AS DateTime))

END
GO

/*Metadatos del servicio*/
IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='Dat.Solicitud' )
BEGIN
PRINT N'Add rows to [dbo].[Schemas] '
INSERT [dbo].[Schemas] ([code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES (N'Dat.Solicitud', N'<string default="es-ES"><value lang="es-ES">Datos de solicitud</value></string>', N'service', N'', 0, 0, 1, CAST(0x0000A148017366E8 AS DateTime), CAST(0x0000A149003FBE5C AS DateTime), 0)

DECLARE @idS INT;

SELECT @idS = MAX([id]) 
FROM [dbo].[Schemas]
PRINT N'Add rows to [dbo].[Fields]'
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'User', N'receiveUser', N'<string default="es-ES"><value lang="es-ES">Usuario que autoriza (opc.)</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Usuario que autoriza el préstamo.&amp;lt;/p&amp;gt;</value></string>', N'', N'', N'965f60f2-3c9c-4753-b8ff-9f11008a8c1c', 0, 0, 0, 1, @idS, NULL, 0, CAST(0x00009FE40019FB90 AS DateTime), CAST(0x0000A21601746FC0 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'AdvancedDate', N'deliveryDate', N'<string default="es-ES"><value lang="es-ES">Fecha de entrega solicitada</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;OBLIGATORIO. El plazo máximo de entrega se fija en 1 semana desde el estudio de la solicitud. Este plazo será supervisado por el responsable de Archivos.&amp;lt;/p&amp;gt;</value></string>', N'', N'short||short', N'false||after', 1, 0, 0, 5, @idS, NULL, 0, CAST(0x00009FE4001A5248 AS DateTime), CAST(0x0000A229017A1380 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'realdeliveryDate', N'<string default="es-ES"><value lang="es-ES">Fecha de entrega real</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @idS, NULL, 0, CAST(0x00009FE4001A9C1C AS DateTime), CAST(0x0000A21A01839324 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'returndate', N'<string default="es-ES"><value lang="es-ES">Fecha devolución prevista</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;OBLIGATORIO para realizar la entrega efectiva del préstamo.&amp;lt;/p&amp;gt;</value></string>', N'', N'', N'', 0, 0, 0, 7, @idS, NULL, 0, CAST(0x00009FE4001AC19C AS DateTime), CAST(0x0000A21A0183DBCC AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'prestamo.caracteristicas', N'<string default="es-ES"><value lang="es-ES">Características de la unidad prestada</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @idS, NULL, 0, CAST(0x0000A115016EE244 AS DateTime), CAST(0x0000A21A01839324 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'RoleLink', N'receiveUserOrganization', N'<string default="es-ES"><value lang="es-ES">Usuario/s que solicita/n préstamo</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;OBLIGATORIO. Indicar usuarios que realizan la solicitud. A este/os usuario/s se les enviará notificaciones del servicio. Este campo es el que se analiza para confirmar los permisos de préstamo de las unidades documentales solicitadas.&amp;lt;/p&amp;gt;</value></string>', N'', N'965f60f2-3c9c-4753-b8ff-9f11008a8c1c', N'', 1, 0, 0, 2, @idS, NULL, 0, CAST(0x0000A14A0146769C AS DateTime), CAST(0x0000A21A01841B14 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'String', N'Dat.Solicitud.CodUDocSol', N'<string default="es-ES"><value lang="es-ES">Código/s de las unidades documentales solicitadas</value></string>', N'<string default="es-ES"><value lang="es-ES">&amp;lt;p&amp;gt;Incluya el código de radicado de las unidades documentales solicitadas para facilitar y agilizar el trámite del préstamo al depto. de Archivo.&amp;lt;/p&amp;gt;</value></string>', N'', N'', N'', 0, 0, 0, 4, @idS, NULL, 0, CAST(0x0000A14A0146BA94 AS DateTime), CAST(0x0000A21A01839324 AS DateTime))

END

GO
IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='Dat.Tramite' )
BEGIN
PRINT N'Add rows to [dbo].[Schemas] '
INSERT [dbo].[Schemas] ([code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES (N'Dat.Tramite', N'<string default="es-ES"><value lang="es-ES">Datos de trámite</value></string>', N'service', N'', 0, 0, 2, CAST(0x00009FE40019D610 AS DateTime), CAST(0x0000A149003FBE5C AS DateTime), 0)
DECLARE @IT INT;

SELECT @IT = MAX([id]) 
FROM [dbo].[Schemas]
PRINT N'Add rows to [dbo].[Fields]'
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'realreturndate', N'<string default="es-ES"><value lang="es-ES">Fecha de devolución real</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @IT, NULL, 0, CAST(0x00009FE4001A70C0 AS DateTime), CAST(0x0000A21A0185F934 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'resumen', N'<string default="es-ES"><value lang="es-ES">Resumen de carpetas prestadas</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @IT, NULL, 0, CAST(0x00009FE4001AE140 AS DateTime), CAST(0x0000A21A0185ED7C AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'caseFolderSummary', N'<string default="es-ES"><value lang="es-ES">Resumen de series prestadas</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @IT, NULL, 0, CAST(0x00009FE4001AFC34 AS DateTime), CAST(0x0000A21A0185ED7C AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'prestamo.observaciones', N'<string default="es-ES"><value lang="es-ES">Observaciones durante el préstamo/ devolución</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @IT, NULL, 0, CAST(0x0000A1150143BE84 AS DateTime), CAST(0x0000A21A0185F22C AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Memo', N'prestamo.incidencias', N'<string default="es-ES"><value lang="es-ES">Incidencias de la unidad prestada (si las hay)</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @IT, NULL, 0, CAST(0x0000A1150171798C AS DateTime), CAST(0x0000A21A0185F5B0 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'User', N'returnsUser', N'<string default="es-ES"><value lang="es-ES">Usuario que devuelve</value></string>', N'<string default="es-ES" />', N'', N'', N'965f60f2-3c9c-4753-b8ff-9f11008a8c1c', 0, 0, 0, 5, @IT, NULL, 0, CAST(0x0000A148017AFCB4 AS DateTime), CAST(0x0000A21A0185F934 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'AdvancedDate', N'closedate', N'<string default="es-ES"><value lang="es-ES">Fecha de cierre prevista</value></string>', N'<string default="es-ES" />', N'', N'short||without', N'false||after', 0, 0, 0, 7, @IT, NULL, 0, CAST(0x0000A148017C508C AS DateTime), CAST(0x0000A2290179DFF0 AS DateTime))
INSERT [dbo].[Fields] ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES (N'Date', N'realCloseDate', N'<string default="es-ES"><value lang="es-ES">Fecha de cierre real</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @IT, NULL, 0, CAST(0x0000A148017C7030 AS DateTime), CAST(0x0000A21A01839324 AS DateTime))
END
GO

/*Fin Moódulo Archivo*/

/*---------------------------------*/

/*
================================
ESQUEMA - Abox v3.2 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MenuEntry' AND column_name = 'code')
BEGIN
	PRINT N'Altering [dbo].[MenuEntry] Adding [code]'
	ALTER TABLE [dbo].[MenuEntry] ADD [code] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/*creacion de metadato para el modo por defecto de los documentos dentro de una carpeta*/
IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='relatedDocumentMode' )
BEGIN

	DECLARE @I INT;
	SET @I = (SELECT Id FROM [dbo].[Schemas] WHERE Code = 'folderdata')	

	INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','relatedDocumentMode','<string default="es-ES"><value lang="es-ES">Modo de alta por defecto de los documentos</value></string>','<string default="es-ES"><value lang="es-ES">Es el modo (entrada/ salida/ normal) con el que se crean por defecto los documentos en la carpeta. Si no existe, se toma el modo normal por defecto.</value></string>','','','',0,0,0,5,@I,NULL,0,GETUTCDATE(),GETUTCDATE())
	
	DECLARE @id INT
	SET @id = 0
	SET @id = ( 
		  SELECT [fieldId]
		  FROM [dbo].[Fields]
		  WHERE [code]='relatedDocumentMode' )
		  
	INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@id,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')

	INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
     VALUES ('<string default="es-ES"><value lang="es-ES">NORMAL</value></string>',1,@id,'field'),
			('<string default="es-ES"><value lang="es-ES">IN</value></string>',2,@id,'field'),
			('<string default="es-ES"><value lang="es-ES">OUT</value></string>',3,@id,'field')
END
/*metadatos para los reportes de documentos*/
IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData' )
BEGIN
	/*DECLARE @I INT;*/		
	SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportBasicData';	
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportBasicData.RelatedDocs')
	BEGIN					
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.RelatedDocs', N'<string default="es-ES"><value lang="es-ES">Documentos relacionados</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 18, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
	END
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportBasicData.Comment')
	BEGIN			
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Comment', N'<string default="es-ES"><value lang="es-ES">Comentarios</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 19, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
	END
END
GO

/*metadatos para los reportes de expedientes*/
IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData' )
BEGIN
	DECLARE @I INT;		
	SELECT @I = id FROM [dbo].[Schemas] WHERE [code]='AboxReportCaseFolderBasicData';
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportCaseFolderBasicData.RelatedDocs')
	BEGIN						
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.RelatedDocs', N'<string default="es-ES"><value lang="es-ES">Expedientes relacionados</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra los expedientes relacionados</value></string>', N'', N'', N'', 0, 0, 0, 27, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))
	END
	IF NOT EXISTS (SELECT * FROM [dbo].Fields WHERE [Code]='AboxReportCaseFolderBasicData.Comment')
	BEGIN						
		INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Comment', N'<string default="es-ES"><value lang="es-ES">Comentarios</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra los comentarios del expediente</value></string>', N'', N'', N'', 0, 0, 0, 28, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))
	END
END
GO

/*Parámetros en configuración que indica el matadato donde se almacenar el numero de paginas de fichero adjunto*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='726C7C95-3375-412A-A9BF-E7FAD1E6529C' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('726C7C95-3375-412A-A9BF-E7FAD1E6529C','Document','MetadataForCountPage','', 'String',0, 1)
END
GO

/*
================================
ESQUEMA - Abox v3.3 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'RecordFile')
BEGIN
	PRINT N'Altering [dbo].[Folders] adding [RecordFile] column'

	ALTER TABLE [dbo].[Folders] ADD [RecordFile] [uniqueidentifier] NULL

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys [FK_Folders_Filecontent_Record] to [dbo].[Folders]'
	ALTER TABLE [dbo].[Folders] ADD
	CONSTRAINT [FK_Folders_Filecontent_Record] FOREIGN KEY ([RecordFile]) REFERENCES [dbo].[FileContents] ([contentId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'RecordAuthor')
BEGIN
	PRINT N'Altering [dbo].[Folders] adding [RecordAuthor] column'

	ALTER TABLE [dbo].[Folders] ADD [RecordAuthor] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'RecordDateCreated')
BEGIN
	PRINT N'Altering [dbo].[Folders] adding [RecordDateCreated] column'
	ALTER TABLE [dbo].[Folders] ADD [RecordDateCreated] [datetime] NULL
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'RecordDateHashChecked')
BEGIN
	PRINT N'Altering [dbo].[Folders] adding [RecordDateHashChecked] column'

	ALTER TABLE [dbo].[Folders] ADD [RecordDateHashChecked] [datetime] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Folders' AND column_name = 'IsRecord')
BEGIN
	PRINT N'Altering [dbo].[Folders] adding [IsRecord] column'

	ALTER TABLE [dbo].[Folders] ADD [IsRecord] [bit] NOT NULL CONSTRAINT [DF_Folders_IsRecord] DEFAULT ((0))

	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna "EulaConfirmedIdLog" en Users */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Users' AND column_name = 'EulaConfirmedIdLog')
BEGIN
	ALTER TABLE [dbo].[Users] ADD [EulaConfirmedIdLog] [int] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='6213496D-97A4-4B01-B085-8381E3587863' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('6213496D-97A4-4B01-B085-8381E3587863', N'Network', N'EulaWebPage', N'', N'String', 1, 0)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='50CBD153-CB95-44BC-93AE-B37BC67A4C98' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('50CBD153-CB95-44BC-93AE-B37BC67A4C98', N'Network', N'MaxPassiveUsers', N'', N'MaxPassiveUsers', 0, 1)
END

GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='1A5C8FAC-106D-4E97-AEF1-040A4E608B12' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('1A5C8FAC-106D-4E97-AEF1-040A4E608B12', N'Network', N'MaxActiveUsers', N'', N'MaxActiveUsers', 0, 1)
END

GO

/*
================================
DATOS - Abox v4.1 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='AboxReportContentBasicData')
BEGIN
INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportContentBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos contenidos</value></string>', N'all', N'', 0, 0, 3, CAST(0x0000A0E70120447C AS DateTime), CAST(0x0000A0E70120447C AS DateTime), 0)

DECLARE @I INT;

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.Name', N'<string default="es-ES"><value lang="es-ES">Titulo contenido</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7012054E4 AS DateTime), CAST(0x0000A0E7012054E4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E701205E44 AS DateTime), CAST(0x0000A0E701205E44 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Tipo</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7012067A4 AS DateTime), CAST(0x0000A0E7012067A4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor contenido</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E701207104 AS DateTime), CAST(0x0000A0E701207104 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E701207DE8 AS DateTime), CAST(0x0000A0E701207DE8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E70120861C AS DateTime), CAST(0x0000A0E70120861C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Entidad padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E701209D8C AS DateTime), CAST(0x0000A0E701209D8C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E70120A818 AS DateTime), CAST(0x0000A0E70120A818 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E70120AF20 AS DateTime), CAST(0x0000A0E70120AF20 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017F9C4C AS DateTime), CAST(0x0000A102017FCD84 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportContentBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED4BA8 AS DateTime), CAST(0x0000A10E00ED4BA8 AS DateTime))

END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'RequestFormField') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	
	PRINT N'Creating [dbo].[RequestFormField]'
	CREATE TABLE [dbo].[RequestFormField] (
       [Id] INT IDENTITY NOT NULL,
       [Name] NVARCHAR(255) null,
       [Type] NVARCHAR(255) null,
       [Position] INT null,
       [IsDeveloped] BIT default 0  not null,
       [IsRequired] BIT default 0  not null,
       [HtmlText] NVARCHAR(MAX) null,
       [HtmlCode] NVARCHAR(MAX) null,
       [RequestFormId] UNIQUEIDENTIFIER null
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_RequestFormField] on [dbo].[RequestFormField]'
	ALTER TABLE [dbo].[RequestFormField] ADD CONSTRAINT [PK_RequestFormField] PRIMARY KEY CLUSTERED ([Id])
	iF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'RequestFormEntTypeField') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	
	PRINT N'Creating [dbo].[RequestFormEntTypeField]'
	CREATE TABLE [dbo].[RequestFormEntTypeField] (
       [RequestFormFieldId] INT not null,
       [FieldId] INT not null,
       [EntityTypeId] UNIQUEIDENTIFIER not null,
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_RequestFormEntTypeField] on [dbo].[RequestFormEntTypeField]'
	ALTER TABLE [dbo].[RequestFormEntTypeField] ADD CONSTRAINT [PK_RequestFormEntTypeField] PRIMARY KEY CLUSTERED ([RequestFormFieldId], [EntityTypeId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	PRINT N'Adding foreign keys to [dbo].[RequestFormEntTypeField]'
	ALTER TABLE [dbo].[RequestFormEntTypeField] ADD
	CONSTRAINT [FK_RequestFormEntTypeField_Field] FOREIGN KEY ([FieldId]) REFERENCES [dbo].[Fields] ([FieldId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	PRINT N'Adding foreign keys to [dbo].[RequestFormEntTypeField]'
	ALTER TABLE [dbo].[RequestFormEntTypeField] ADD
	CONSTRAINT [FK_RequestFormEntTypeField_RequestFormField] FOREIGN KEY ([RequestFormFieldId]) REFERENCES [dbo].[RequestFormField] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	PRINT N'Adding foreign keys to [dbo].[RequestFormEntTypeField]'
	ALTER TABLE [dbo].[RequestFormEntTypeField] ADD
	CONSTRAINT [FK_RequestFormEntTypeField_EntityTypes] FOREIGN KEY ([EntityTypeId]) REFERENCES [dbo].[EntityTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'RequestForm') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[RequestForm]'
	CREATE TABLE [dbo].[RequestForm] (
       [Id] UNIQUEIDENTIFIER not null,
       [DateCreated] DATETIME not null,
       [DateModified] DATETIME not null,
       [Name] NVARCHAR(255) null,
       [Code] NVARCHAR(70) not null,
       [UserId] UNIQUEIDENTIFIER null,
       [TemplateId] UNIQUEIDENTIFIER null
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_RequestForm] on [dbo].[RequestForm]'
	ALTER TABLE [dbo].[RequestForm] ADD CONSTRAINT [PK_RequestForm] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END	

	PRINT N'Adding foreign keys to [dbo].[RequestFormField]'
	ALTER TABLE [dbo].[RequestFormField] ADD
	CONSTRAINT [FK_RequestFormFields_RequestFormField] FOREIGN KEY ([RequestFormId]) REFERENCES [dbo].[RequestForm] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

	PRINT N'Adding foreign keys to [dbo].[RequestForm]'
	ALTER TABLE [dbo].[RequestForm] ADD
	CONSTRAINT [FK_RequestForm_DefaultUser] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
		
	PRINT N'Adding foreign keys to [dbo].[RequestForm]'
	ALTER TABLE [dbo].[RequestForm] ADD
	CONSTRAINT [FK_RequestForm_Template] FOREIGN KEY ([TemplateId]) REFERENCES [dbo].[Templates] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'RequestFormEntityType') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN

	PRINT N'Creating [dbo].[RequestFormEntityType]'
	CREATE TABLE [dbo].[RequestFormEntityType] (
       [RequestFormId] UNIQUEIDENTIFIER not null,
       [EntityTypeBaseId] UNIQUEIDENTIFIER not null
    )
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_RequestFormEntityType] on [dbo].[RequestFormEntityType]'
	ALTER TABLE [dbo].[RequestFormEntityType] ADD CONSTRAINT [PK_RequestFormEntityType] PRIMARY KEY CLUSTERED ([RequestFormId],[EntityTypeBaseId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[RequestFormEntityType]'
	ALTER TABLE [dbo].[RequestFormEntityType] ADD
	CONSTRAINT [FK_RequestFormEntityType_EntityType] FOREIGN KEY ([EntityTypeBaseId]) REFERENCES [dbo].[EntityTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[RequestFormEntityType]'
	ALTER TABLE [dbo].[RequestFormEntityType] ADD
	CONSTRAINT [FK_RequestFormEntityType_RequestForm] FOREIGN KEY ([RequestFormId]) REFERENCES [dbo].[RequestForm] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

/*
================================
DATOS - Abox v4.2 (rev-)
================================
*/

/*Parámetros en configuración que indica el matadato donde se almacenar el numero de paginas de anexos secundarios (acumulador)*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='E96505C2-0F92-4632-B29A-002E0E2393EE' )
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('E96505C2-0F92-4632-B29A-002E0E2393EE','Document','MetadataForCountPageAnnexSecondary','', 'String',0, 1)
END
GO

/*Parámetros en configuración que indica si se va a proponer titulo en el alta de las entidades (Document/Expediente)*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='6E6655F9-5C15-4CAC-9218-38FEC1E035E8')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('6E6655F9-5C15-4CAC-9218-38FEC1E035E8','Document','SuggestTitleContent','', 'Boolean',0, 1)
END
GO

/* Añadiendo columna "ShowDocVersion" en AboxReports */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'AboxReports' AND column_name = 'ShowDocVersion')
BEGIN
	ALTER TABLE AboxReports ADD ShowDocVersion bit null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*
================================
DATOS - Abox v5.0 (rev-)
================================
*/

/* Añadiendo columna "Description" en MasterListElements */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'MasterListElements' AND column_name = 'description')
BEGIN
	ALTER TABLE MasterListElements ADD description [varchar](max) NOT NULL DEFAULT('<string default="es-ES"><value lang="es-ES"></value></string>')
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'CaseFolderElementHiddenRoles') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN

	PRINT N'Creating [dbo].[CaseFolderElementHiddenRoles]'
	CREATE TABLE [dbo].[CaseFolderElementHiddenRoles] (
       [CaseFolderElementId] int NOT NULL,
       [roleId] UNIQUEIDENTIFIER NOT NULL
    )
	
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Creating primary key [PK_CaseFolderElementHiddenRoles] on [dbo].[CaseFolderElementHiddenRoles]'
	ALTER TABLE [dbo].[CaseFolderElementHiddenRoles] ADD CONSTRAINT [PK_CaseFolderElementHiddenRoles] PRIMARY KEY CLUSTERED ([CaseFolderElementId],[roleId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[CaseFolderElementHiddenRoles]'
	ALTER TABLE [dbo].[CaseFolderElementHiddenRoles] ADD
	CONSTRAINT [FK_CaseFolderElementHiddenRoles_CaseFolderElementId] FOREIGN KEY ([CaseFolderElementId]) REFERENCES [dbo].[CaseFolderElements] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
	
	PRINT N'Adding foreign keys to [dbo].[CaseFolderElementHiddenRoles]'
	ALTER TABLE [dbo].[CaseFolderElementHiddenRoles] ADD
	CONSTRAINT [FK_CaseFolderElementHiddenRoles_RoleId] FOREIGN KEY ([roleId]) REFERENCES [dbo].[Roles] ([id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END

END
GO


/*Parámetro en configuración para personalizar color de fondo de los nombres de los documentos por estados */
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='10512B29-68E6-49B2-A776-ED29F5FC7F74')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('10512B29-68E6-49B2-A776-ED29F5FC7F74','Document','CustomizeBackgroundColorByStates','', 'String',0, 1)
END
GO

/*Se añade un nuevo parametro al objeto File que va a contener el nombre del autor del fichero */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AuthorName' AND TABLE_NAME='FileContents')
BEGIN
	PRINT N'Altering [dbo].[FileContents]'
	ALTER TABLE [dbo].[FileContents] ADD 
	[AuthorName] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Se añade un nuevo parametro a Schemas el cual será un string que contendrá estados que seran evaluados para bloquear la edicion de los metadatos hijos del esquema*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'statesWithoutEdition' AND TABLE_NAME='Schemas')
BEGIN
	PRINT N'Altering [dbo].[Schemas]'
	ALTER TABLE [dbo].[Schemas] ADD 
	[statesWithoutEdition] [nvarchar] (255) NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Parámetro en configuración para personalizar el tamaño de volumen de expediente */
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='6AAEE083-6ABC-4A3A-9E6B-D81F572E1D36')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('6AAEE083-6ABC-4A3A-9E6B-D81F572E1D36','Network','CaseFolderVolumeSize','1000', 'Int',0, 1)
END
GO


/*
================================
TABLAS DE COMPACTACIÓN - Abox v5.0 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DataSourceCompress') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DataSourceCompress]'
	create table dbo.DataSourceCompress (
		[Id] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar](70) NOT NULL,
		[Name] [nvarchar](255) NOT NULL,
		[Description] [nvarchar](max) NULL,
		[Icon] [nvarchar](max) NULL,
        [HtmlClass] [nvarchar](max) NULL	
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DataSourceCompress]') AND parent_object_id = OBJECT_ID('DataSourceCompress'))
BEGIN
	PRINT N'Creating primary key [PK_DataSourceCompress] on [dbo].[DataSourceCompress]'
	ALTER TABLE [dbo].[DataSourceCompress] ADD CONSTRAINT [PK_DataSourceCompress] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentTypesCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentTypesCompressed]'
	create table dbo.DocumentTypesCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [uniqueidentifier] NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](max) NULL,
		[Description] [nvarchar](max) NULL,
		[VersionId] [uniqueidentifier] NULL,
		[OldVersion] [nvarchar](max) NULL,
		[Inactive] [bit] NOT NULL DEFAULT 0,
		[ImportId] [nvarchar](255) NULL
		
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'ImportId' AND TABLE_NAME = 'DocumentTypesCompressed')
BEGIN
	ALTER TABLE [DocumentTypesCompressed] ADD ImportId [nvarchar](255) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ABOXID' AND object_id = OBJECT_ID('DocumentTypesCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ABOXID] ON [dbo].[DocumentTypesCompressed] ( [AboxId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('DocumentTypesCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentTypesCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentTypesCompressed]') AND parent_object_id = OBJECT_ID('DocumentTypesCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentTypesCompressed] on [dbo].[DocumentTypesCompressed]'
	ALTER TABLE [dbo].[DocumentTypesCompressed] ADD CONSTRAINT [PK_DocumentTypesCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FolderTypesCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FolderTypesCompressed]'
	create table dbo.FolderTypesCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [uniqueidentifier] NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](max) NULL,
		[Entity] [nvarchar](50) NOT NULL,
		[Description] [nvarchar](max) NULL		
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FolderTypesCompressed]') AND parent_object_id = OBJECT_ID('FolderTypesCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FolderTypesCompressed] on [dbo].[FolderTypesCompressed]'
	ALTER TABLE [dbo].[FolderTypesCompressed] ADD CONSTRAINT [PK_FolderTypesCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FoldersCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FoldersCompressed]'
	create table dbo.FoldersCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [uniqueidentifier] NULL,
		[Code] [nvarchar](70) NOT NULL,
		[Name] [nvarchar](255) NULL,
		[Author] [nvarchar](255) NOT NULL,
		[Description] [nvarchar](max) NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL,
		[DateCompressed] [datetime] NOT NULL,
		[ParentCompressedId] [uniqueidentifier] NULL,
		[FolderTypeCompressedId] [uniqueidentifier] NULL,	
		[ImportId] [nvarchar](70) NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'ImportId' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [FoldersCompressed] ADD ImportId [nvarchar](70) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[FoldersCompressed]( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FoldersCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FoldersCompressed] on [dbo].[FoldersCompressed]'
	ALTER TABLE [dbo].[FoldersCompressed] ADD CONSTRAINT [PK_FoldersCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressed_ParentCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderCompressed_ParentCompressed] to [dbo].[FoldersCompressed]'
	ALTER TABLE [dbo].[FoldersCompressed] ADD
	CONSTRAINT [FK_FolderCompressed_ParentCompressed] FOREIGN KEY ([ParentCompressedId]) REFERENCES [dbo].[FoldersCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderTypeCompressedFoldersCompressed_FolderCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderTypeCompressedFoldersCompressed_FolderCompressed] to [dbo].[FoldersCompressed]'
	ALTER TABLE [dbo].[FoldersCompressed] ADD
	CONSTRAINT [FK_FolderTypeCompressedFoldersCompressed_FolderCompressed] FOREIGN KEY ([FolderTypeCompressedId]) REFERENCES [dbo].[FolderTypesCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentsCompressed]'
	create table dbo.DocumentsCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [uniqueidentifier] NULL,
		[Code] [nvarchar](70) NOT NULL,
		[Name] [nvarchar](255) NULL,
		[Author] [nvarchar](255) NOT NULL,
		[DocumentMode] [nvarchar](30) NOT NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL,
		[DateCompressed] [datetime] NOT NULL,
		[Description] [nvarchar](max) NULL,
		[VersionLabel] [nvarchar](max) NULL,
		[WorkflowState] [nvarchar](255) NULL,
		[WorkflowStateDate] [datetime] NULL,
		[RecordDateCreated] [datetime] NULL,
		[RecordLastDateVerified] [datetime] NULL,
		[HolderCode] [nvarchar](max) NULL,
		[HolderName] [nvarchar](max) NULL,	
		[MimeType] [nvarchar](255) NULL,	
		[DocumentFilePath] [nvarchar](max) NULL,
		[MetadataFilePath] [nvarchar](max) NULL,
		[AnnexesZipFilePath] [nvarchar](max) NULL,
		[AnnexesFilePath] [nvarchar](max) NULL,
		[DocumentRelations] [nvarchar](max) NULL,
		[VersionsZipFilePath] [nvarchar](max) NULL,
		[FieldIndex1] [int] NULL,
		[FieldIndex2] [int] NULL,
		[FieldIndex3] [int] NULL,
		[FieldIndex4] [nvarchar](255) NULL,
		[FieldIndex5] [nvarchar](255) NULL,
		[FieldIndex6] [datetime] NULL,
		[DocumentTypeCompressedId] [uniqueidentifier] NULL,
		[FolderCompressedId] [uniqueidentifier] NULL,
		[DataSourceCompressId] [uniqueidentifier] NULL		
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DocumentRelations' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [DocumentsCompressed] ADD [DocumentRelations] [nvarchar](max) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_DATECREATED' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_DATECREATED] ON [dbo].[DocumentsCompressed] ( [DateCreated] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_FOLDERCOMPRESSEDID' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_FOLDERCOMPRESSEDID] ON [dbo].[DocumentsCompressed] ( [FolderCompressedId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_AUTHOR' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_AUTHOR] ON [dbo].[DocumentsCompressed] ( [Author] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='QU_DocumentCode' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD  CONSTRAINT [QU_DocumentCode] UNIQUE NONCLUSTERED ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentsCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentsCompressed] on [dbo].[DocumentsCompressed]'
	ALTER TABLE [dbo].[DocumentsCompressed] ADD CONSTRAINT [PK_DocumentsCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed] to [dbo].[DocumentsCompressed]'
	ALTER TABLE [dbo].[DocumentsCompressed] ADD
	CONSTRAINT [FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed] FOREIGN KEY ([DocumentTypeCompressedId]) REFERENCES [dbo].[DocumentTypesCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressedDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderCompressedDocumentsCompressed_DocumentCompressed] to [dbo].[DocumentsCompressed]'
	ALTER TABLE [dbo].[DocumentsCompressed] ADD
	CONSTRAINT [FK_FolderCompressedDocumentsCompressed_DocumentCompressed] FOREIGN KEY ([FolderCompressedId]) REFERENCES [dbo].[FoldersCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DataSourceCompressDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DataSourceCompressDocumentsCompressed_DocumentCompressed] to [dbo].[DocumentsCompressed]'
	ALTER TABLE [dbo].[DocumentsCompressed] ADD
	CONSTRAINT [FK_DataSourceCompressDocumentsCompressed_DocumentCompressed] FOREIGN KEY ([DataSourceCompressId]) REFERENCES [dbo].[DataSourceCompress] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentFieldsCompressed]'
	create table dbo.DocumentFieldsCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [int] NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](max) NULL,
		[Type] [nvarchar](255) NOT NULL,		
		[AboxSchemaId] [int] NULL,
		[SchemaName] [nvarchar](max) NULL,
		[Description] [nvarchar](max) NULL,
		[ImportId] [nvarchar](255) NULL
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'ImportId' AND TABLE_NAME = 'DocumentFieldsCompressed')
BEGIN
	ALTER TABLE [DocumentFieldsCompressed] ADD ImportId [nvarchar](255) NULL
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('DocumentFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentFieldsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ABOXID' AND object_id = OBJECT_ID('DocumentFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ABOXID] ON [dbo].[DocumentFieldsCompressed] ( [AboxId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentFieldsCompressed] on [dbo].[DocumentFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentFieldsCompressed] ADD CONSTRAINT [PK_DocumentFieldsCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentFieldValuesCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentFieldValuesCompressed]'
	create table dbo.DocumentFieldValuesCompressed (
		[DocumentCompressedId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[Value] [nvarchar](max) NULL,		
		[RawValue] [nvarchar](max) NULL	
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentFieldValuesCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldValuesCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentFieldValuesCompressed] on [dbo].[DocumentFieldValuesCompressed]'
	ALTER TABLE [dbo].[DocumentFieldValuesCompressed] ADD CONSTRAINT [PK_DocumentFieldValuesCompressed] PRIMARY KEY CLUSTERED ([DocumentCompressedId], [FieldCompressedId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldValuesCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed] to [dbo].[DocumentFieldValuesCompressed]'
	ALTER TABLE [dbo].[DocumentFieldValuesCompressed] ADD
	CONSTRAINT [FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed] FOREIGN KEY ([DocumentCompressedId]) REFERENCES [dbo].[DocumentsCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldValuesCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed] to [dbo].[DocumentFieldValuesCompressed]'
	ALTER TABLE [dbo].[DocumentFieldValuesCompressed] ADD
	CONSTRAINT [FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[DocumentFieldsCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'IndexesCompress') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[IndexesCompress]'
	create table dbo.IndexesCompress (	
	   [Id] [uniqueidentifier] NOT NULL,
       [TableName] [nvarchar](255) NOT NULL,
       [ColumnName] [nvarchar](50) NOT NULL,
       [ColumnType] [nvarchar](20) default 'string' NOT NULL,
       [MetadataCode] [nvarchar](255) NOT NULL,
       [MetadataName] [nvarchar](255) NOT NULL       		
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_IndexesCompress]') AND parent_object_id = OBJECT_ID('IndexesCompress'))
BEGIN
	PRINT N'Creating primary key [PK_IndexesCompress] on [dbo].[IndexesCompress]'
	ALTER TABLE [dbo].[IndexesCompress] ADD CONSTRAINT [PK_IndexesCompress] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentTypesFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentTypesFieldsCompressed]'
	create table dbo.DocumentTypesFieldsCompressed (
		[DocumentTypeCompressedId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[OrderToShow] [int] NULL			
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END  

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTypesFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentTypesFieldsCompressed] on [dbo].[DocumentTypesFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTypesFieldsCompressed] ADD CONSTRAINT [PK_DocumentTypesFieldsCompressed] PRIMARY KEY CLUSTERED ([DocumentTypeCompressedId], [FieldCompressedId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTypesFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed] to [dbo].[DocumentTypesFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTypesFieldsCompressed] ADD
	CONSTRAINT [FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed] FOREIGN KEY ([DocumentTypeCompressedId]) REFERENCES [dbo].[DocumentTypesCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTypesFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed] to [dbo].[DocumentTypesFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTypesFieldsCompressed] ADD
	CONSTRAINT [FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[DocumentFieldsCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SearchConfigCompress') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[SearchConfigCompress]'
	create table dbo.SearchConfigCompress (
		[Id] [uniqueidentifier] NOT NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](max) NULL,
        [Description] [nvarchar](max) NULL				
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_SearchConfigCompress]') AND parent_object_id = OBJECT_ID('SearchConfigCompress'))
BEGIN
	PRINT N'Creating primary key [PK_SearchConfigCompress] on [dbo].[SearchConfigCompress]'
	ALTER TABLE [dbo].[SearchConfigCompress] ADD CONSTRAINT [PK_SearchConfigCompress] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'SearchConfigIndexesCompress') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[SearchConfigIndexesCompress]'
	create table dbo.SearchConfigIndexesCompress (
		[SearchConfigId] [uniqueidentifier] NOT NULL,
		[IndexesId] [uniqueidentifier] NOT NULL,
		[OrderToShow] [int] NULL				
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END  

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_SearchConfigIndexesCompress]') AND parent_object_id = OBJECT_ID('SearchConfigIndexesCompress'))
BEGIN
	PRINT N'Creating primary key [PK_SearchConfigIndexesCompress] on [dbo].[SearchConfigIndexesCompress]'
	ALTER TABLE [dbo].[SearchConfigIndexesCompress] ADD CONSTRAINT [PK_SearchConfigIndexesCompress] PRIMARY KEY CLUSTERED ([SearchConfigId], [IndexesId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO 

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress]') AND parent_object_id = OBJECT_ID('SearchConfigIndexesCompress'))
BEGIN
	PRINT N'Adding foreign keys [FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress] to [dbo].[SearchConfigIndexesCompress]'
	ALTER TABLE [dbo].[SearchConfigIndexesCompress] ADD
	CONSTRAINT [FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress] FOREIGN KEY ([SearchConfigId]) REFERENCES [dbo].[SearchConfigCompress] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress]') AND parent_object_id = OBJECT_ID('SearchConfigIndexesCompress'))
BEGIN
	PRINT N'Adding foreign keys [FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress] to [dbo].[SearchConfigIndexesCompress]'
	ALTER TABLE [dbo].[SearchConfigIndexesCompress] ADD
	CONSTRAINT [FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress] FOREIGN KEY ([IndexesId]) REFERENCES [dbo].[IndexesCompress] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END
GO

/*
================================
ESQUEMA - Abox v5.0 (rev-)
================================
*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Fields' AND column_name = 'compressible')
BEGIN
	PRINT N'Altering [dbo].[Fields]'
	ALTER TABLE [dbo].[Fields] ADD [compressible] [bit] NOT NULL CONSTRAINT [DF_Fields_Compressible] DEFAULT ((0)) 
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Se añade un nuevo parametro al objeto EntityTypes que va a indicar si el tipo de entidad (CaseFolderType) es de almacenamiento */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'IsStorageType' AND TABLE_NAME='EntityTypes')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD 
	[IsStorageType] BIT default 0  not null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ListElements' AND column_name = 'Code')
BEGIN
	PRINT N'Altering [dbo].[ListElements]'
	ALTER TABLE [dbo].[ListElements] ADD
	[Code] [nvarchar] (255) COLLATE Modern_Spanish_CI_AS NOT NULL CONSTRAINT [DF_ListElements_Code] DEFAULT ('DEFAULT')
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO
/*Actualizar parámetro SendAlarmTaskNotification de formato Boolean a Memo para mostrarlo como Text-Area*/
IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='7B716E82-467C-4E04-9C9B-62355B0DB498' )
BEGIN
	UPDATE [dbo].[Configuration] SET [format]='Memo' WHERE [id]='7B716E82-467C-4E04-9C9B-62355B0DB498'
END

GO

/* Añadiendo columna "RelationType" en ContentRelations */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'ContentRelations' AND column_name = 'relationType')
BEGIN
	PRINT N'Altering [dbo].[ContentRelations]'
	ALTER TABLE ContentRelations ADD relationType UNIQUEIDENTIFIER NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Añade tabla ContentRelationsTypes que listará los diferentes tipos de relaciones entre documentos*/
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ContentRelationsTypes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ContentRelationsTypes]'
	create table dbo.ContentRelationsTypes (	
	   [Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
       [Code] [nvarchar](50) NOT NULL,
       [Name] [nvarchar](255) NOT NULL,
       [Icon] [nvarchar](max) NULL,
	   [ClassName] [nvarchar](max) NULL,   		
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Añade tabla ContentRelationsTypesGroup que listará los grupos de tipos de relaciones posibles*/
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ContentRelationsTypesGroup') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ContentRelationsTypesGroup]'
	create table dbo.ContentRelationsTypesGroup (	
	   [Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
       [Name] [nvarchar](255) NOT NULL,
       [RelationTypeIdForSourceContent] [uniqueidentifier] NULL,
	   [RelationTypeIdForTargetContent] [uniqueidentifier] NULL, 	
    )
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Se añade restriccion para la columna RelationType de la tabla ContentRelations*/
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelations_RelationType]') AND parent_object_id = OBJECT_ID('ContentRelations'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContentRelations_RelationType] to [dbo].[ContentRelations]'
	ALTER TABLE [dbo].[ContentRelations] ADD
	CONSTRAINT [FK_ContentRelations_RelationType] FOREIGN KEY ([relationType]) REFERENCES [dbo].[ContentRelationsTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END
GO

/*Se añade restriccion para la columna RelationTypeIdForSourceContent de la tabla ContentRelationsTypesGroup*/
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent]') AND parent_object_id = OBJECT_ID('ContentRelationsTypesGroup'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent] to [dbo].[ContentRelationsTypesGroup]'
	ALTER TABLE [dbo].[ContentRelationsTypesGroup] ADD
	CONSTRAINT [FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent] FOREIGN KEY ([RelationTypeIdForSourceContent]) REFERENCES [dbo].[ContentRelationsTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END
GO

/*Se añade restriccion para la columna RelationTypeIdForTargetContent de la tabla ContentRelationsTypesGroup*/
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent]') AND parent_object_id = OBJECT_ID('ContentRelationsTypesGroup'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent] to [dbo].[ContentRelationsTypesGroup]'
	ALTER TABLE [dbo].[ContentRelationsTypesGroup] ADD
	CONSTRAINT [FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent] FOREIGN KEY ([RelationTypeIdForTargetContent]) REFERENCES [dbo].[ContentRelationsTypes] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END
GO

/* Añadiendo columna "DeactivationDate" en Users */ 
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'Users' AND column_name = 'DeactivationDate')
BEGIN
	PRINT N'Altering [dbo].[Users]'
	ALTER TABLE Users ADD DeactivationDate [datetime] NULL
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/*Se añade un nuevo parametro al objeto EntityTypes que va a indicar si los holders va a estar antes de los documentos */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AreHoldersBeforeDocuments' AND TABLE_NAME='EntityTypes')
BEGIN
	PRINT N'Altering [dbo].[EntityTypes]'
	ALTER TABLE [dbo].[EntityTypes] ADD 
	[AreHoldersBeforeDocuments] BIT default 0  not null
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END
GO

/* Añadiendo columna de Activo/Inactivo en los elementos de Listas maestras */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'isInactive' AND TABLE_NAME = 'MasterListElements')
BEGIN
	ALTER TABLE [MasterListElements] ADD [isInactive] [bit] NOT NULL DEFAULT 0
END
GO

/* Añadiendo columna expirationIntervalNumber en la tabla user*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'expirationIntervalNumber' AND TABLE_NAME = 'Users')
BEGIN
	ALTER TABLE [Users] ADD [expirationIntervalNumber] [nvarchar](15) DEFAULT NULL
END
GO
/* Añadiendo columna expirationOption en la tabla user*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'expirationOption' AND TABLE_NAME = 'Users')
BEGIN
	ALTER TABLE [Users] ADD [expirationOption] [nvarchar](20) DEFAULT NULL
END
GO

/* Añadiendo columna MembershipProviders en la tabla user*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'membershipProviders' AND TABLE_NAME = 'Users')
BEGIN
	ALTER TABLE [Users] ADD [membershipProviders] [nvarchar](max) DEFAULT NULL
END
GO

/* Agrega campo de parametrizacion MembershipProvidersForChangeOrForgetPassword, que controla que Modos de inicio de sesión que pueden cambiar o usar la opción olvidar contraseña */
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='E00B044F-04E0-457B-8F2E-4B4BFA9E658C' )
BEGIN
	-- Add 1 row to [dbo].[Configuration]
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('E00B044F-04E0-457B-8F2E-4B4BFA9E658C', N'Network', N'MembershipProvidersForChangeOrForgetPassword', N'BasicProvider', N'String', 0, 1)
END


/*Tablas para los indicadores del dashboard*/
/*------------------------------------------------------------------------------------------------------------------------------------------------*/
GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'DocumentModuleStats' AND column_name = 'FolderId')
BEGIN

CREATE TABLE [dbo].[DocumentModuleStats](
	[FolderId] [uniqueidentifier] NOT NULL,
	[EventMonth] [datetime] NOT NULL,
	[ContentAuthor] [nvarchar](255) NOT NULL,
	[EntityTypeId] [uniqueidentifier] NOT NULL,
	[ParentEntityTypeId] [uniqueidentifier] NULL,
	[InsertedDocumentCount] [int] NOT NULL DEFAULT 0,
	[DeletedDocumentCount] [int] NOT NULL DEFAULT 0,
	[InsertedCaseFolderCount] [int] NOT NULL DEFAULT 0,
	[DeletedCaseFolderCount] [int] NOT NULL DEFAULT 0,
 CONSTRAINT [PK_DocumentModuleStats] PRIMARY KEY CLUSTERED 
(
	[FolderId] ASC,
	[EventMonth] ASC,
	[ContentAuthor] ASC,
	[EntityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

GO
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypesToStats' AND column_name = 'EntityTypeId')
BEGIN

CREATE TABLE [dbo].[EntityTypesToStats](
	[EntityTypeId] [uniqueidentifier] NOT NULL,
 CONSTRAINT [PK_EntityTypesToStats] PRIMARY KEY CLUSTERED 
(
	[EntityTypeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]

END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Entity' AND TABLE_NAME = 'StaticContents')
BEGIN
	ALTER TABLE [StaticContents] ADD [Entity] [varchar](255) DEFAULT NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'FolderAutomatismDocuments' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [EntityTypes] ADD [FolderAutomatismDocuments] [bit] NULL DEFAULT 0
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'FolderAutomatismCasefolders' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [EntityTypes] ADD [FolderAutomatismCasefolders] [bit] NULL DEFAULT 0
END

/* Inserta nuevo parámetro de configuración para mostrar un metadato en la selección de usuario */  
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='FieldPopupsUserSelection')
BEGIN
INSERT INTO [dbo].[Configuration]([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES(NEWID(),'Network','FieldPopupsUserSelection','','String',0,1)
END

/*Crear metadatos para el automatismo de subcarpetas*/
IF EXISTS (SELECT * FROM [dbo].[Schemas] WHERE [code]='folderData' )
BEGIN 
	DECLARE @idSchema INT
	SET @idSchema = 0
	SET @idSchema = ( 
		  SELECT [id]
		  FROM [dbo].[Schemas]
		  WHERE [code]='folderData' )

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='subFolderCreationType' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','subFolderCreationType','<string default="es-ES"><value lang="es-ES">Tipo de automatismo de subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,6,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField6 INT
		SET @idField6 = 0
		SET @idField6 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='subFolderCreationType' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField6,'1658FED5-EF2A-40CC-A322-29E170124793')

		INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
		VALUES ('<string default="es-ES"><value lang="es-ES">AAAA</value></string>',0,@idField6,'field'),
			   ('<string default="es-ES"><value lang="es-ES">AAAA-MM</value></string>',1,@idField6,'field'),
			   ('<string default="es-ES"><value lang="es-ES">AAAA-MM-1-NIVEL</value></string>',2,@idField6,'field'),
			   ('<string default="es-ES"><value lang="es-ES">AAAA-MM-DD</value></string>',3,@idField6,'field'),
			   ('<string default="es-ES"><value lang="es-ES">AAAA-DD</value></string>',4,@idField6,'field')		
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='subFolderCreationChildType' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','subFolderCreationChildType','<string default="es-ES"><value lang="es-ES">Tipo de subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,7,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField7 INT
		SET @idField7 = 0
		SET @idField7 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='subFolderCreationChildType' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField7,'1658FED5-EF2A-40CC-A322-29E170124793')

		INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
		VALUES ('<string default="es-ES"><value lang="es-ES">Carpetas</value></string>',0,@idField7,'field'),
			   ('<string default="es-ES"><value lang="es-ES">Expedientes</value></string>',1,@idField7,'field')	
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='subFolderCreationEntityType' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','subFolderCreationEntityType','<string default="es-ES"><value lang="es-ES">Código del tipo de entidad para las subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,8,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField8 INT
		SET @idField8 = 0
		SET @idField8 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='subFolderCreationEntityType' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField8,'1658FED5-EF2A-40CC-A322-29E170124793')
	END

	IF NOT EXISTS (SELECT * FROM [dbo].[Fields] WHERE [code]='subFolderCreationPrefix' )
	BEGIN 
		INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','subFolderCreationPrefix','<string default="es-ES"><value lang="es-ES">Prefijo para agregar al nombre de las subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,9,@idSchema,NULL,0,GETUTCDATE(),GETUTCDATE())

		DECLARE @idField9 INT
		SET @idField9 = 0
		SET @idField9 = ( 
			  SELECT [fieldId]
			  FROM [dbo].[Fields]
			  WHERE [code]='subFolderCreationPrefix' )
		
		INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(@idField9,'1658FED5-EF2A-40CC-A322-29E170124793')
	END	
END


IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Inactive' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [dbo].[EntityTypes] ADD [Inactive] [bit] NOT NULL DEFAULT 0
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'OldVersion' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [dbo].[EntityTypes] ADD [OldVersion] [nvarchar](max) NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'VersionId' AND TABLE_NAME = 'EntityTypes')
BEGIN
	ALTER TABLE [dbo].[EntityTypes] ADD [VersionId] [uniqueidentifier] NULL
END

IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='A03C3451-4C90-44C4-B715-714EF0BF37A9' ) 
BEGIN
	UPDATE [dbo].[Configuration] SET [section]='Network'  WHERE [Id]='A03C3451-4C90-44C4-B715-714EF0BF37A9'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'EntityTypeFilter' AND TABLE_NAME = 'Keywords')
BEGIN
	ALTER TABLE [dbo].[Keywords] ADD [EntityTypeFilter] [nvarchar](max) NULL
END


/*--------------------------------------------*/


/*------------------------------------------------------------------------------------------------------------------------------------------------*/

GO

/* Inserta nuevo parámetro para permitir la carga de plantillas modificadas por el usuario, al generar el anexo. */  
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5EC1C6C8-4BFB-43E1-BA1C-674CA9F94CFF' )
BEGIN
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('5EC1C6C8-4BFB-43E1-BA1C-674CA9F94CFF', N'Document', N'AllowDynamicTemplates', '', N'Boolean', 0, 1)
END

GO

/*Tiquet Lab #5145*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='NumbersColumns' )
BEGIN
	ALTER TABLE [dbo].[Schemas] ADD [NumbersColumns] int default 1;
END


GO


/* Nueva TrdVesion */

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'TrdVersions' AND column_name = 'Id')
BEGIN
	PRINT N'Creating [dbo].[TrdVersions]'
	CREATE TABLE [dbo].[TrdVersions] (
		[Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
		[Name] [nvarchar](max) NOT NULL,
		[Description] [nvarchar](max) NOT NULL,
		[Author] [nvarchar](255) NOT NULL,
		[VersionLabel] [nvarchar](255) NOT NULL,
		[LastVersion] [nvarchar](255) NULL,
		[IsActive] [bit] NOT NULL DEFAULT 0,
		[IsTVD] [bit] NOT NULL DEFAULT 0,
		[IsValid] [bit] NOT NULL DEFAULT 0,
		[ActivationDate] [datetime] NULL,
		[CreatedBy] [nvarchar](255) NULL,
		[ValidatedBy] [nvarchar](255) NULL,
		[ApprovedBy] [nvarchar] (255) NULL,
		[StartDateOfPeriod] [datetime] NULL,
		[EndDateOfPeriod] [datetime] NULL,
		[XmlTrd] [xml] NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL DEFAULT GETDATE()
	)
END
GO

/* VERSION DEFAULT 1.0 */
IF(NOT EXISTS(SELECT 1 FROM [dbo].[TrdVersions]))
BEGIN

    DECLARE @versionId uniqueidentifier;

    SET @versionId = NEWID();

    INSERT INTO [dbo].[TrdVersions] 
    (
    [Id],
    [Name],
    [VersionLabel],
    [Description],
    [Author],
    [CreatedBy], 
    [ValidatedBy],
    [DateCreated],
    [DateModified],
    [IsActive],
	[IsValid],
    [ActivationDate]
    ) 
    VALUES 
    (@versionId,
	'Versión original',
	'1.0',
	'Versión original default',
	'partner',
	'partner',
	'partner',
	DATEADD(DAY,-1,CURRENT_TIMESTAMP),
	DATEADD(DAY,-1,CURRENT_TIMESTAMP),
	1,
	1,
	DATEADD(DAY,-1,CURRENT_TIMESTAMP));

    /* Agregar id de la version por default a documentType, casefolderType de la tabla EntityTypes */
    UPDATE [dbo].[EntityTypes]
       SET [Inactive] = 0,
          [VersionId] = @versionId
     WHERE [type] = 'document' OR [type] = 'casefolder';
END

/*==========TRD==========*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'TRD' AND column_name = 'Id')
BEGIN
	PRINT N'Creating [dbo].[TRD]'
	CREATE TABLE [dbo].[TRD] (
		[Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
		[Name] [nvarchar](max) NOT NULL,
		[Description] [nvarchar](max) NULL,
		[Code] [nvarchar](max) NOT NULL,
		[EntityTypeRefId] [uniqueidentifier]  NOT NULL,
		[EntityRefId] [uniqueidentifier] NULL,
		[EntityCompressRefId] [uniqueidentifier] NULL,
		[FolderId] [uniqueidentifier] NULL,
		[ParentId] [uniqueidentifier] NULL,
		[ParentCode] [nvarchar](max) NULL,
		[TrdVersionId] [uniqueidentifier] NOT NULL,
		[DateCreated] [datetime] NOT NULL,
		[DateModified] [datetime] NOT NULL DEFAULT GETDATE(),
		FOREIGN KEY (EntityTypeRefId) REFERENCES [dbo].[EntityTypeRef](Id)
	)
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.columns WHERE table_name = 'EntityTypeRef' AND column_name = 'Id')
BEGIN
	PRINT N'Creating [dbo].[EntityTypeRef]'
	CREATE TABLE [dbo].[EntityTypeRef] (
		[Id] [uniqueidentifier] PRIMARY KEY NOT NULL,
		[Code] [nvarchar](max) NOT NULL,
		[Entity] [nvarchar](max) NOT NULL,
		[EntityCompressed] [nvarchar](max) NOT NULL
	)
	
END
GO

IF(NOT EXISTS(SELECT 1 FROM [dbo].[EntityTypeRef]))
BEGIN
	INSERT INTO [dbo].[EntityTypeRef] 
	([Id], [Code], [Entity], [EntityCompressed]) 
	VALUES 
	(NEWID(), 'sede', 'Organization', 'Organization'),
	(NEWID(), 'dependency','Organization', 'Organization'),
	(NEWID(), 'subdependency', 'Organization', 'Organization'),
	(NEWID(), 'serie', 'CasefolderType', 'CasefolderTypeCompressed'),
	(NEWID(), 'subserie', 'CasefolderType', 'CasefolderTypeCompressed'),
	(NEWID(), 'documenttype', 'DocumentType', 'DocumentTypeCompressed')

END

/* DocumentTypeCompressed */

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Inactive' AND TABLE_NAME = 'DocumentTypesCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentTypesCompressed] ADD [Inactive] [bit] NOT NULL DEFAULT 0
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'OldVersion' AND TABLE_NAME = 'DocumentTypesCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentTypesCompressed] ADD [OldVersion] [nvarchar](max) NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'VersionId' AND TABLE_NAME = 'DocumentTypesCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentTypesCompressed] ADD [VersionId] [uniqueidentifier] NULL
END

/* Campo de confiabilidad de los metadatos */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='LevelConfidentiality' )
BEGIN
	ALTER TABLE dbo.Fields ADD LevelConfidentiality int  default '0'
END


/* FolderFieldsCompressed */

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FolderFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FolderFieldsCompressed]'
	create table dbo.FolderFieldsCompressed (
		[Id] [uniqueidentifier] NOT NULL,
		[AboxId] [int] NULL,
		[Code] [nvarchar](255) NULL,
		[Name] [nvarchar](max) NULL,
		[Type] [nvarchar](255) NOT NULL,		
		[AboxSchemaId] [int] NULL,
		[SchemaName] [nvarchar](max) NULL,
		[Description] [nvarchar](max) NULL,
		[ImportId] [nvarchar](255) NULL
    )
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('FolderFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[FolderFieldsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ABOXID' AND object_id = OBJECT_ID('FolderFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ABOXID] ON [dbo].[FolderFieldsCompressed] ( [AboxId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FolderFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FolderFieldsCompressed] on [dbo].[FolderFieldsCompressed]'
	ALTER TABLE [dbo].[FolderFieldsCompressed] ADD CONSTRAINT [PK_FolderFieldsCompressed] PRIMARY KEY CLUSTERED ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

/*FolderFieldValuesCompressed*/
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FolderFieldValuesCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FolderFieldValuesCompressed]'
	create table dbo.FolderFieldValuesCompressed (
		[FolderCompressedId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[Value] [nvarchar](max) NULL,		
		[RawValue] [nvarchar](max) NULL	
    )
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FolderFieldValuesCompressed]') AND parent_object_id = OBJECT_ID('FolderFieldValuesCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FolderFieldValuesCompressed] on [dbo].[FolderFieldValuesCompressed]'
	ALTER TABLE [dbo].[FolderFieldValuesCompressed] ADD CONSTRAINT [PK_FolderFieldValuesCompressed] PRIMARY KEY CLUSTERED ([FolderCompressedId], [FieldCompressedId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed]') AND parent_object_id = OBJECT_ID('FolderFieldValuesCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed] to [dbo].[FolderFieldValuesCompressed]'
	ALTER TABLE [dbo].[FolderFieldValuesCompressed] ADD
	CONSTRAINT [FK_FolderCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed] FOREIGN KEY ([FolderCompressedId]) REFERENCES [dbo].[FoldersCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderFieldCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed]') AND parent_object_id = OBJECT_ID('FolderFieldValuesCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderFieldCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed] to [dbo].[FolderFieldValuesCompressed]'
	ALTER TABLE [dbo].[FolderFieldValuesCompressed] ADD
	CONSTRAINT [FK_FolderFieldCompressedFolderFieldValuesCompressed_FolderFieldValueCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[FolderFieldsCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

/*FolderTypesFieldsCompressed*/

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FolderTypesFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FolderTypesFieldsCompressed]'
	create table dbo.FolderTypesFieldsCompressed (
		[FolderTypeCompressedId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[OrderToShow] [int] NULL			
    )
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FolderTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTypesFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FolderTypesFieldsCompressed] on [dbo].[FolderTypesFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTypesFieldsCompressed] ADD CONSTRAINT [PK_FolderTypesFieldsCompressed] PRIMARY KEY CLUSTERED ([FolderTypeCompressedId], [FieldCompressedId])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
	IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderTypesCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTypesFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderTypesCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed] to [dbo].[FolderTypesFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTypesFieldsCompressed] ADD
	CONSTRAINT [FK_FolderTypesCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed] FOREIGN KEY ([FolderTypeCompressedId]) REFERENCES [dbo].[FolderTypesCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderFieldsCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTypesFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderFieldsCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed] to [dbo].[FolderTypesFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTypesFieldsCompressed] ADD
	CONSTRAINT [FK_FolderFieldsCompressedFolderTypesFieldsCompressed_FolderTypesFieldsCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[FolderFieldsCompressed] ([Id])
	IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
END

GO

/*VersionId FolderTypesCompressed*/

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'VersionId' AND TABLE_NAME = 'FolderTypesCompressed')
BEGIN
	ALTER TABLE [dbo].[FolderTypesCompressed] ADD [VersionId] [uniqueidentifier] NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DateCreated' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [DateCreated] [DateTime] NOT NULL DEFAULT (CONVERT([datetime],(CONVERT([varchar](4),datepart(year,getdate()),0)+'/01')+'/01',(111)))
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DateModified' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [DateModified] [DateTime] NOT NULL DEFAULT (CONVERT([datetime],(CONVERT([varchar](4),datepart(year,getdate()),0)+'/01')+'/01',(111)))
END
GO

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DateCompressed' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [DateCompressed] [DateTime] NOT NULL DEFAULT (CONVERT([datetime],(CONVERT([varchar](4),datepart(year,getdate()),0)+'/01')+'/01',(111)))
END

IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='RiskLevelInformation' )
BEGIN
	ALTER TABLE dbo.StaticContents ADD RiskLevelInformation NVARCHAR(255) NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='MotiveRiskInformation' )
BEGIN
	ALTER TABLE dbo.StaticContents ADD MotiveRiskInformation NVARCHAR(255)  NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ExpiryDateRiskInformation' )
BEGIN
	ALTER TABLE dbo.StaticContents ADD ExpiryDateRiskInformation NVARCHAR(255)  NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='IsAssingPermission' )
BEGIN
	ALTER TABLE dbo.StaticContents ADD IsAssingPermission bit  DEFAULT 0
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='IsExecutePermission' )
BEGIN
	ALTER TABLE dbo.StaticContents ADD IsExecutePermission bit  DEFAULT 0
END

/* Agrega campo de parametrizacion para Impedir borrado de metadato cuando tenga valores asignados*/
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='9F8826D2-2CE9-4FC4-8131-4D3D0FC00224' )
BEGIN	
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('9F8826D2-2CE9-4FC4-8131-4D3D0FC00224', N'Network', N'PreventDeleteMetadataWhenHasValues', N'0', N'Boolean', 0, 1)
END


/* Changes  DocumentsCompressed */
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DocumentMode' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	EXEC sp_rename 'DocumentsCompressed.DocumentMode', 'Mode', 'COLUMN'
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Class' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [Class] varchar(30) NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TrdId' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [TrdId] uniqueidentifier NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TrdVersionId' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [TrdVersionId] uniqueidentifier NUll
END

/* CREATE TABLE DocumentTrdFieldsCompressed */
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'DocumentTrdFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[DocumentTrdFieldsCompressed]'
	create table dbo.DocumentTrdFieldsCompressed (
		[TrdId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[OrderToShow] [int] NULL			
    )
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_DocumentTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTrdFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_DocumentTrdFieldsCompressed] on [dbo].[DocumentTrdFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTrdFieldsCompressed] ADD CONSTRAINT [PK_DocumentTrdFieldsCompressed] PRIMARY KEY CLUSTERED ([TrdId], [FieldCompressedId])
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_TrdDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTrdFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_TrdDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed] to [dbo].[DocumentTrdFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTrdFieldsCompressed] ADD
	CONSTRAINT [FK_TrdDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed] FOREIGN KEY ([TrdId]) REFERENCES [dbo].[Trd] ([Id])
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderFieldsCompressedDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTrdFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderFieldsCompressedDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed] to [dbo].[DocumentTrdFieldsCompressed]'
	ALTER TABLE [dbo].[DocumentTrdFieldsCompressed] ADD
	CONSTRAINT [FK_FolderFieldsCompressedDocumentTrdFieldsCompressed_DocumentTrdFieldsCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[FolderFieldsCompressed] ([Id])
END

GO


/* Changes FoldersCompressed */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TrdId' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [TrdId] uniqueidentifier NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TrdVersionId' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [TrdVersionId] uniqueidentifier NUll
END

/* CREATE TABLE FolderTrdFieldsCompressed */

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'FolderTrdFieldsCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[FolderTrdFieldsCompressed]'
	create table dbo.FolderTrdFieldsCompressed (
		[TrdId] [uniqueidentifier] NOT NULL,
		[FieldCompressedId] [uniqueidentifier] NOT NULL,
		[OrderToShow] [int] NULL			
    )
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[PK_FolderTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTrdFieldsCompressed'))
BEGIN
	PRINT N'Creating primary key [PK_FolderTrdFieldsCompressed] on [dbo].[FolderTrdFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTrdFieldsCompressed] ADD CONSTRAINT [PK_FolderTrdFieldsCompressed] PRIMARY KEY CLUSTERED ([TrdId], [FieldCompressedId])
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_TrdFolderTrdFieldsCompressed_FolderTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTrdFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_TrdFolderTrdFieldsCompressed_FolderTrdFieldsCompressed] to [dbo].[FolderTrdFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTrdFieldsCompressed] ADD
	CONSTRAINT [FK_TrdFolderTrdFieldsCompressed_FolderTrdFieldsCompressed] FOREIGN KEY ([TrdId]) REFERENCES [dbo].[Trd] ([Id])
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderFieldsCompressedFolderTrdFieldsCompressed_FolderTrdFieldsCompressed]') AND parent_object_id = OBJECT_ID('FolderTrdFieldsCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderFieldsCompressedFolderTrdFieldsCompressed_FolderTrdFieldsCompressed] to [dbo].[FolderTrdFieldsCompressed]'
	ALTER TABLE [dbo].[FolderTrdFieldsCompressed] ADD
	CONSTRAINT [FK_FolderFieldsCompressedFolderTrdFieldsCompressed_FolderTrdFieldsCompressed] FOREIGN KEY ([FieldCompressedId]) REFERENCES [dbo].[FolderFieldsCompressed] ([Id])
END

GO

IF EXISTS (SELECT * 
  FROM sys.key_constraints 
   WHERE object_id = OBJECT_ID(N'QU_DocumentCode')
   AND parent_object_id = OBJECT_ID(N'dbo.DocumentsCompressed')
)
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] DROP CONSTRAINT [QU_DocumentCode]
END

/* INDICES FOLDERCOMPRESSED */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_AUTHOR' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_AUTHOR] ON [dbo].[FoldersCompressed] ( [Author] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_DATECREATED' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_DATECREATED] ON [dbo].[FoldersCompressed] ( [DateCreated] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_FOLDERTYPECOMPRESSEDID' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_FOLDERTYPECOMPRESSEDID] ON [dbo].[FoldersCompressed] ( [FolderTypeCompressedId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ID' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ID] ON [dbo].[FoldersCompressed] ( [Id] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_PARENTCOMPRESSEDID' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_PARENTCOMPRESSEDID] ON [dbo].[FoldersCompressed] ( [ParentCompressedId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_TRDID' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_TRDID] ON [dbo].[FoldersCompressed] ( [TrdId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_TRDVERSIONID' AND object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_TRDVERSIONID] ON [dbo].[FoldersCompressed] ( [TrdVersionId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* INDICES FOLDERTYPESCOMPRESSED */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('FolderTypesCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[FolderTypesCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ABOXID' AND object_id = OBJECT_ID('FolderTypesCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ABOXID] ON [dbo].[FolderTypesCompressed] ( [AboxId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* INDICES FOLDERFIELDSCOMPRESS */

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_CODE' AND object_id = OBJECT_ID('FolderFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[FolderFieldsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ABOXID' AND object_id = OBJECT_ID('FolderFieldsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ABOXID] ON [dbo].[FolderFieldsCompressed] ( [AboxId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* INDICES DOCUMENTSCOMPRESSED */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_FOLDERTYPECOMPRESSEDID' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_FOLDERTYPECOMPRESSEDID] ON [dbo].[DocumentsCompressed] ( [DocumentTypeCompressedId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_TRDID' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_TRDID] ON [dbo].[DocumentsCompressed] ( [TrdId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_TRDVERSIONID' AND object_id = OBJECT_ID('DocumentsCompressed'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_TRDVERSIONID] ON [dbo].[DocumentsCompressed] ( [TrdVersionId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* INDICES TRD */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_DATECREATED' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_DATECREATED] ON [dbo].[TRD] ( [DateCreated] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ENTITYCOMPRESSREFID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ENTITYCOMPRESSREFID] ON [dbo].[TRD] ( [EntityCompressRefId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ENTITYREFID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ENTITYREFID] ON [dbo].[TRD] ( [EntityRefId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ENTITYTYPEREFID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ENTITYTYPEREFID] ON [dbo].[TRD] ( [EntityTypeRefId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_FOLDERID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_FOLDERID] ON [dbo].[TRD] ( [FolderId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ID] ON [dbo].[TRD] ( [Id] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_PARENTID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_PARENTID] ON [dbo].[TRD] ( [ParentId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_TRDVERSIONID' AND object_id = OBJECT_ID('TRD'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_TRDVERSIONID] ON [dbo].[TRD] ( [TrdVersionId] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* INDICES TRDVERSION */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name='IDX_ID' AND object_id = OBJECT_ID('TrdVersions'))
BEGIN
	CREATE NONCLUSTERED INDEX [IDX_ID] ON [dbo].[TrdVersions] ( [Id] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
END

/* Create new file fields by TRD */
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AG' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [AG] int NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AC' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [AC] int NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'F' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [F] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'EL' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [EL] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'CT' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [CT] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'E' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [E] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'S' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [S] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'MD' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [MD] bit NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'PROCED' AND TABLE_NAME = 'TRD')
BEGIN
	ALTER TABLE [dbo].[TRD] ADD [PROCED] varchar(max) NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'IsHidden' AND TABLE_NAME = 'TrdVersions')
BEGIN
	ALTER TABLE [dbo].[TrdVersions] ADD [IsHidden] bit NOT NUll DEFAULT 0
END

/*Agregar campo fecha oficial*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'OfficialDate' AND TABLE_NAME = 'StaticContents')
BEGIN
	ALTER TABLE [dbo].[StaticContents] ADD [OfficialDate] [DateTime] NULL
END

/*Agregar campo fecha oficial*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'OfficialDate' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [OfficialDate] [DateTime] NULL
END
/*Agregar Tabla de Clases*/
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'Classes') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[Classes]'
	CREATE TABLE [dbo].[Classes](
	[Id] [uniqueidentifier] NOT NULL,
	[Code] [nvarchar](255) NOT NULL,
	[Name] [nvarchar](max) NOT NULL,
	[Mode] [nvarchar](max) NOT NULL,
	[Icon] [nvarchar](max) NULL
	)
END
/*Agregar Campo ModeClassId*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ModeClassId' )
BEGIN
	ALTER TABLE dbo.Documents ADD ModeClassId uniqueidentifier  NULL
END
/*Agregar Campo ClasseId*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ClasseId' )
BEGIN
	ALTER TABLE dbo.EntityTypes ADD ClasseId uniqueidentifier  NULL
END

/* Containers Casefolder */

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ContainersCaseFolders') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ContainersCaseFolders]'
    create table dbo.ContainersCaseFolders (
        [ContainerId] [uniqueidentifier] NOT NULL,
		[CasefolderId] [uniqueidentifier] NOT NULL
    )
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContainerId_Casefolder]') AND parent_object_id = OBJECT_ID('ContainersCaseFolders'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContainerId] to [dbo].[ContainersCaseFolders]'
	ALTER TABLE [dbo].[ContainersCaseFolders] ADD
	CONSTRAINT [FK_ContainerId_Casefolder] FOREIGN KEY ([ContainerId]) REFERENCES [dbo].[Containers] ([ContainerId])
END	

GO
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_CasefolderId]') AND parent_object_id = OBJECT_ID('ContainersCaseFolders'))
BEGIN
	PRINT N'Adding foreign keys [FK_CasefolderId] to [dbo].[ContainersCaseFolders]'
	ALTER TABLE [dbo].[ContainersCaseFolders] ADD
	CONSTRAINT [FK_CasefolderId] FOREIGN KEY ([CasefolderId]) REFERENCES [dbo].[CaseFolders] ([CasefolderId])
END	

/* Containers FolderCompressed */

IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'ContainersFoldersCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[ContainersFoldersCompressed]'
    create table dbo.ContainersFoldersCompressed (
        [ContainerId] [uniqueidentifier] NOT NULL,
		[FolderCompressedId] [uniqueidentifier] NOT NULL
    )
END

GO

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContainerIdFoldersCompressed]') AND parent_object_id = OBJECT_ID('ContainersFoldersCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_ContainerId] to [dbo].[ContainersFoldersCompressed]'
	ALTER TABLE [dbo].[ContainersFoldersCompressed] ADD
	CONSTRAINT [FK_ContainerIdFoldersCompressed] FOREIGN KEY ([ContainerId]) REFERENCES [dbo].[Containers] ([ContainerId])
END	

GO
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressedId]') AND parent_object_id = OBJECT_ID('ContainersFoldersCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_FolderCompressedId] to [dbo].[ContainersFoldersCompressed]'
	ALTER TABLE [dbo].[ContainersFoldersCompressed] ADD
	CONSTRAINT [FK_FolderCompressedId] FOREIGN KEY ([FolderCompressedId]) REFERENCES [dbo].[FoldersCompressed] ([Id])
END

--folderId

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'folderId' AND TABLE_NAME = 'ServiceContainerState')
BEGIN
	ALTER TABLE [dbo].[ServiceContainerState] ADD [folderId] uniqueidentifier NUll
END

-- delete index serviceContainer
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name='UI_MAN_ServiceContainerState_ServiceContainer' AND object_id = OBJECT_ID('ServiceContainerState'))
BEGIN
	DROP INDEX [UI_MAN_ServiceContainerState_ServiceContainer] ON [dbo].[ServiceContainerState]
END

-- Tabla de anexos inactivos
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'AnnexesCompressed') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[AnnexesCompressed]'
	create table dbo.AnnexesCompressed (
		 [id] INT IDENTITY(1,1) NOT NULL
		,[CodeDoc] NVARCHAR(100) NOT NULL
		,[Name] NVARCHAR(255) NULL
		,[Code] NVARCHAR(100) NOT NULL
		,[Description] NVARCHAR(MAX) NULL
		,[Author] NVARCHAR(255) NULL
		,[DateCreated] DATETIME NOT NULL
		,[Size] BIGINT NULL
		,[Extension] NVARCHAR(100) NULL
		,[Path] NVARCHAR(255) NULL
    )
END

-- Tabla de relaciones para documentCompressed
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'CompressedDocumentRelations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[CompressedDocumentRelations]'
	create table dbo.CompressedDocumentRelations (
		 [id] INT IDENTITY(1,1) NOT NULL
		,[source] uniqueidentifier NOT NULL
		,[target] uniqueidentifier NULL
		,[Name] NVARCHAR(255) NULL
		,[Code] NVARCHAR(100) NOT NULL
		,[relationType] uniqueidentifier NULL
		,[Description] NVARCHAR(MAX) NULL
    )
END

-- Tabla de relaciones para FoldersCompressed
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'CompressedFolderRelations') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[CompressedFolderRelations]'
	create table dbo.CompressedFolderRelations (
		 [id] INT IDENTITY(1,1) NOT NULL
		,[source] uniqueidentifier NOT NULL
		,[target] uniqueidentifier NULL
		,[Name] NVARCHAR(255) NULL
		,[Code] NVARCHAR(100) NOT NULL
		,[relationType] uniqueidentifier NULL
		,[Description] NVARCHAR(MAX) NULL
    )
END

-- campos nuevos para la tabla FoldersCompressed
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'DataSourceCompressId' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [DataSourceCompressId] uniqueidentifier NULL	
END

IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DataSourceCompressFoldersCompressed_FolderCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
BEGIN
	PRINT N'Adding foreign keys [FK_DataSourceCompressFoldersCompressed_FolderCompressed] to [dbo].[FoldersCompressed]'
	ALTER TABLE [dbo].[FoldersCompressed] ADD
	CONSTRAINT [FK_DataSourceCompressFoldersCompressed_FolderCompressed] FOREIGN KEY ([DataSourceCompressId]) REFERENCES [dbo].[DataSourceCompress] ([Id])
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AG' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [AG] int NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'AC' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [AC] int NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'CT' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [CT] bit NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'E' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [E] bit NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'S' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [S] bit NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'MD' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [MD] bit NULL	
END

/*Agregar campo fecha oficial*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'OfficialDate' AND TABLE_NAME = 'FoldersCompressed')
BEGIN
	ALTER TABLE [dbo].[FoldersCompressed] ADD [OfficialDate] [DateTime] NULL
END


--campos nuevos para DocumentsCompressed
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'F' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [F] bit NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'EL' AND TABLE_NAME = 'DocumentsCompressed')
BEGIN
	ALTER TABLE [dbo].[DocumentsCompressed] ADD [EL] bit NULL	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'IdContent' AND TABLE_NAME = 'MessageLog')
BEGIN
	ALTER TABLE [dbo].[MessageLog] ADD [IdContent] uniqueidentifier	
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Totp' AND TABLE_NAME = 'Users')
BEGIN
	ALTER TABLE [dbo].[Users] ADD [Totp] NVARCHAR(20) NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'TotpTimeStamp' AND TABLE_NAME = 'Users')
BEGIN
	ALTER TABLE [dbo].[Users] ADD [TotpTimeStamp] Datetime NUll
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'GlobalDate' AND TABLE_NAME = 'StaticContents')
BEGIN
	ALTER TABLE [dbo].[StaticContents] ADD [GlobalDate] nvarchar(255)	
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'LocalDate' AND TABLE_NAME = 'StaticContents')
BEGIN
	ALTER TABLE [dbo].[StaticContents] ADD [LocalDate] nvarchar(255)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'NumberOfPages' AND TABLE_NAME = 'FileContents')
BEGIN
	ALTER TABLE [dbo].[FileContents] ADD [NumberOfPages] int NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'dateClassification' AND TABLE_NAME = 'CaseFolderHolders')
BEGIN
	ALTER TABLE [dbo].[CaseFolderHolders] ADD [dateClassification] datetime NULL DEFAULT CURRENT_TIMESTAMP
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='2eee6486-ce46-421a-801f-04025c133077' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2eee6486-ce46-421a-801f-04025c133077','Document','ShowDocumentFormatInCasefolderContentsView','false','Boolean',0,1)
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'Supervisor' AND TABLE_NAME = 'Tasks')
BEGIN
	ALTER TABLE [dbo].[Tasks] ADD [Supervisor] nvarchar(255) NULL
END

-- Crear tabla para historial de contraseñas del usuario
IF NOT EXISTS (SELECT * FROM dbo.sysobjects WHERE id = object_id(N'UserPasswordHistory') AND OBJECTPROPERTY(id, N'IsUserTable') = 1)
BEGIN
	PRINT N'Creating [dbo].[UserPasswordHistory]'
    CREATE TABLE [dbo].[UserPasswordHistory](
		[Id] [int] IDENTITY(1,1) NOT NULL,
		[Password] [nvarchar](28) NOT NULL,
		[Salt] [nvarchar](12) NOT NULL,
		[UserId] [uniqueidentifier] NOT NULL		
    )
END

GO

/* UserPasswordHistory primary key */ 
IF NOT EXISTS (select 1 from sys.objects where type = 'PK' AND parent_object_id = OBJECT_ID('UserPasswordHistory'))
BEGIN
	PRINT N'Creating primary key [PK_UserPasswordHistory] on [dbo].[UserPasswordHistory]'
	ALTER TABLE [dbo].[UserPasswordHistory] ADD CONSTRAINT [PK_UserPasswordHistory] PRIMARY KEY CLUSTERED ([Id])
END

GO

/* FK_UserPasswordHistory_Users */
IF NOT EXISTS (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserPasswordHistory_Users]') AND parent_object_id = OBJECT_ID('UserPasswordHistory'))
BEGIN
	PRINT N'Adding foreign keys to [dbo].[UserPasswordHistory]'
	ALTER TABLE [dbo].[UserPasswordHistory] ADD
	CONSTRAINT [FK_UserPasswordHistory_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([id])	
END

/* Parámetro de configuración para el número máximo de contraseñas del usuario a almacenar */
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='48CBAF50-6304-4CE9-96CB-0330EF5CCEFF' )
BEGIN	
	INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('48CBAF50-6304-4CE9-96CB-0330EF5CCEFF', N'Network', N'MaxNumberPasswordHistory', N'0', N'Int', 1, 0)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='LinearMeters' )
BEGIN
	ALTER TABLE [dbo].[EntityTypes] ADD [LinearMeters] bit  DEFAULT 0
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='SelectBox' )
BEGIN
	  ALTER TABLE [dbo].[Containers] ADD [SelectBox] nvarchar(255) NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='RegistrationDate' )
BEGIN
	  ALTER TABLE [dbo].[Containers] ADD [RegistrationDate] nvarchar(255) NULL
END

/*CAMPO EN WORKFLOW PARA REPORT EXTERNO*/
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'ExternalReport' AND TABLE_NAME = 'Workflows')
BEGIN
	ALTER TABLE [dbo].[Workflows] ADD ExternalReport nvarchar(max) NULL
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='OcupationElem' )
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [OcupationElem] int default 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='CapacityElem' )
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [CapacityElem] int default 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='AvailableElem' ) 
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [AvailableElem] int default 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='OcupationML' )
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [OcupationML] real default 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='CapacityML' )
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [CapacityML] real default 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='AvailableML' )
BEGIN 
ALTER TABLE [dbo].[Containers] ADD  [AvailableML] real default 0;
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='2cc4c8a5-8683-4128-8bd9-aab02d7ed13f' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2cc4c8a5-8683-4128-8bd9-aab02d7ed13f','Document','ShowOfficialDate','false','Boolean',0,1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='F6DFDC8A-2C81-4759-919C-9FDA349912B5' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('F6DFDC8A-2C81-4759-919C-9FDA349912B5','Document','OrderOfficialDate','false','Boolean',0,1)
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='BA4EA01A-16EE-44E7-A9CA-8E44D13292FF')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('BA4EA01A-16EE-44E7-A9CA-8E44D13292FF','Network','TaskMassAction','', 'String',0, 1)
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='5426FB50-4EC3-4A91-B7E1-539A97A20F75')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('5426FB50-4EC3-4A91-B7E1-539A97A20F75','Network','ListMetadataForTask','', 'String',0, 1)
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='FieldFormat' )
BEGIN
	  ALTER TABLE [dbo].[DocumentsCompressed] ADD [FieldFormat] nvarchar(255) NULL
END
if not exists(select 1 from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='O' and TABLE_NAME ='documentscompressed')
begin 
	alter table documentscompressed add  O bit default null;
end
if not exists(select 1 from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='LevelRisk' and TABLE_NAME ='documentscompressed')
begin 
	alter table documentscompressed add  LevelRisk varchar(50) default null;
end
IF NOT EXISTS(SELECT *  FROM INFORMATION_SCHEMA .COLUMNS WHERE COLUMN_NAME='LevelRisk' and TABLE_NAME ='FoldersCompressed')
begin
	alter table [FoldersCompressed] add LevelRisk varchar(50) default null;
end
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='BlockedRoles' )
BEGIN
	  ALTER TABLE dbo.Classes
	  ADD BlockedRoles VARCHAR(MAX) NULL;
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='601cce19-177d-44b6-917b-305a0e98ce25' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('601cce19-177d-44b6-917b-305a0e98ce25','Document','CodeHolderForReferenceMultiple','','String',0,1)
END
IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='2cc4c8a5-8683-4128-8bd9-aab02d7ed13f' ) 
BEGIN
	UPDATE [dbo].[Configuration] SET [section]='Network' WHERE [Id]='2cc4c8a5-8683-4128-8bd9-aab02d7ed13f'
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='c8d34c38-b40e-4ffc-8225-8a1fa5309161' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('c8d34c38-b40e-4ffc-8225-8a1fa5309161','Document','ShowFinderTab','false','Boolean',0,1)
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='IdAnnex' )
BEGIN
	  ALTER TABLE [dbo].[Comments] ADD [IdAnnex] uniqueidentifier NULL
END
if not exists( select *from INFORMATION_SCHEMA.TABLES where TABLE_NAME ='RiskLevelCheckCompressed')
begin
	create table RiskLevelCheckCompressed(
		id [uniqueidentifier] NOT NULL,
		type  varchar(10), 
		 levelriskcode varchar(10),
		role varchar(50),
		organization varchar (50) ,
		UserCode varchar  (50) ,
		rolelinkmetadata varchar (50))
end

if not exists( select *from INFORMATION_SCHEMA.TABLES where TABLE_NAME ='KeywordsTask')
begin
	create table KeywordsTask (
       TaskId UNIQUEIDENTIFIER not null,
       KeywordNetworkId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_KeywordsTask] primary key (TaskId,KeywordNetworkId)
    )
end

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='582d70d0-1b21-4bcf-9520-d2729fe148a0' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('582d70d0-1b21-4bcf-9520-d2729fe148a0','Network','CodeGenerateKeywordsNetwork','BasicCodeGenerator', 'String',0, 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='7626ed9e-9faa-4eb8-abf1-1a1320743d15' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('7626ed9e-9faa-4eb8-abf1-1a1320743d15','Network','ShowGenerateStikertCaseFolders','false','Boolean',0,1)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='IsAnnexRemoved' )
BEGIN
	  ALTER TABLE [dbo].[FileContents] ADD [IsAnnexRemoved] BIT NOT NULL  DEFAULT '0';
END

if not exists( select *from INFORMATION_SCHEMA.TABLES where TABLE_NAME ='ImporterLog')
begin
	CREATE TABLE [dbo].[ImporterLog](
	[Id] UNIQUEIDENTIFIER  not null ,
	[ImportId] NVARCHAR(255)  not null,
    [CodeUser] NVARCHAR(255) not null,
    [DateModified] DateTime null,
    [NumeroMin] INT null,
    [NumeroMax] INT null,
	[Dependency] NVARCHAR(25) null,
	[Class] NVARCHAR(2) null,
	[Solicited] INT null,
    [StateImport] INT null,
	)
end
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='Consecutive' )
BEGIN
	  ALTER TABLE [dbo].[ImporterLog] ADD [Consecutive] NVARCHAR(255) NULL;
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='896047a4-4ccd-4e0a-8ce7-4586e179442a' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('896047a4-4ccd-4e0a-8ce7-4586e179442a','Network','ExplorerMaxLevelEntityType','2','String',0,1)
END
IF NOT EXISTS (select * from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='isRemove'and TABLE_NAME ='DocumentsCompressed')
BEGIN
	  ALTER TABLE [dbo].documentscompressed ADD [isRemove] BIT NOT NULL  DEFAULT '0';
END
IF EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='046691F1-EBE9-4CC9-8E05-95D7FE80BAA9' )
BEGIN
	UPDATE [dbo].[Configuration] SET [admin]='0', [partner]='1' WHERE [id]='046691F1-EBE9-4CC9-8E05-95D7FE80BAA9'
END
 if not exists( select *from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='relationinactive' and TABLE_NAME='ContentRelations')
 begin
	ALTER TABLE [dbo].contentrelations ADD [relationinactive] BIT NOT NULL  DEFAULT '0';
 end
  if not exists( select *from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='Code' and TABLE_NAME='ContentRelations')
 begin
	ALTER TABLE [dbo].contentrelations ADD [Code] nvarchar(70);
 end

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='72787dcc-99a2-4daa-a9d3-8604c82da91d' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('72787dcc-99a2-4daa-a9d3-8604c82da91d','Network','DoNotRecalculatePermissions','0','Boolean',0,1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='62081751-c1e0-4aeb-ac64-9e6e6074abb5' )
BEGIN
INSERT INTO dbo.Configuration values ('62081751-c1e0-4aeb-ac64-9e6e6074abb5','Network','RoleForComment','','RoleLink',0,1)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='OldDeactivationDate' )
BEGIN
	  ALTER TABLE [dbo].[Users] ADD [OldDeactivationDate] DATETIME NULL;
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='Position'  AND TABLE_NAME = 'FileContents' )
BEGIN
	  ALTER TABLE [dbo].[FileContents] ADD [Position] INT NULL DEFAULT 0;
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='364219DA-8401-479F-988A-50DE99A1F3B4' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('364219DA-8401-479F-988A-50DE99A1F3B4','Document','DownloadWithAnnexes','false','Boolean',0,1)
END

BEGIN
		ALTER TABLE [dbo].[ImporterLog] ADD [Year] int NULL DEFAULT(0);
		ALTER TABLE [dbo].[ImporterLog] ADD [DateCreated] DATETIME NULL DEFAULT '1753-01-01 12:00:00.000';
		UPDATE [ImporterLog] SET [DateCreated] = '1753-01-01 12:00:00.000' WHERE [DateCreated] is null;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME  ='RegisterTransitionMassive')
BEGIN
UPDATE [dbo].[ImporterLog] SET DateCreated = DateModified
	PRINT N'Creating [dbo].[RegisterTransitionMassive]'
	create table dbo.RegisterTransitionMassive (
		 [Id] UNIQUEIDENTIFIER  NOT NULL
		,[StateWorkflow] NVARCHAR(100) NULL
		,[Code] NVARCHAR(100) NOT NULL
		,[Author] NVARCHAR(100) NULL
		,[DateCreated] DATETIME NULL
		,[DateExecution] DATETIME NULL
		,[State] NVARCHAR (100) NULL
		,[ImportId] NVARCHAR(255) NULL
		,[Transition] NVARCHAR(255) NULL
		,[MessageError] NVARCHAR(255) NULL
    )
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='ReportViewerForTask' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('01c93884-48d7-45b3-9330-fed1d6736248','Network','ReportViewerForTask','false','Boolean',0,1)
END


IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='ListPropertiesHiddenForDocument' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'Document','ListPropertiesHiddenForDocument','','String',0,1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='ListPropertiesHiddenForCaseFolder' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'Document','ListPropertiesHiddenForCaseFolder','','String',0,1)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='SourceDateCreate'  AND TABLE_NAME = 'Tasks' )
BEGIN
	  ALTER TABLE [dbo].[Tasks] ADD [SourceDateCreate] [datetime] NULL DEFAULT NULL ;
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ContactLink1'  AND TABLE_NAME = 'Tasks' )
BEGIN
	  ALTER TABLE [dbo].[Tasks] ADD [ContactLink1] [nvarchar](255) NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ContactLinkTypes1'  AND TABLE_NAME = 'Tasks' )
BEGIN
	  ALTER TABLE [dbo].[Tasks] ADD [ContactLinkTypes1] [nvarchar](255) NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ContactLink2'  AND TABLE_NAME = 'Tasks' )
BEGIN
	  ALTER TABLE [dbo].[Tasks] ADD [ContactLink2] [nvarchar](255) NULL
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME ='ContactLinkTypes2'  AND TABLE_NAME = 'Tasks' )
BEGIN
	  ALTER TABLE [dbo].[Tasks] ADD [ContactLinkTypes2] [nvarchar](255) NULL
END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [Id]='0D386DC3-C51B-4A6E-867E-09CF90ECF423' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('0D386DC3-C51B-4A6E-867E-09CF90ECF423','Network','ListMetadataHiddenForTask','','String',0,1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='DocumentTypeForComment')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES(NEWID(),'Network','DocumentTypeForComment','', 'String',0, 1)
END

IF NOT EXISTS (select * from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='IdReferenced'and TABLE_NAME ='Comments')
BEGIN
	  ALTER TABLE [dbo].Comments ADD [IdReferenced] UNIQUEIDENTIFIER NULL 
END


IF NOT EXISTS (select * from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='IsReference'and TABLE_NAME ='Comments')
BEGIN
	  ALTER TABLE [dbo].Comments ADD [IsReference] BIT NOT NULL  DEFAULT '0';
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='SearchInactive')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES(NEWID(),'Network','SearchInactive','', 'Boolean',0, 1)
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='RecalculatePermissionsMultipleMoveTo' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('c6582aa1-5283-4282-864a-27f198e0dfdc','Document','RecalculatePermissionsMultipleMoveTo','false','Boolean',0,1)
END

IF NOT EXISTS (select * from INFORMATION_SCHEMA .COLUMNS where COLUMN_NAME ='isRemove'and TABLE_NAME ='CaseFolderHolders')
BEGIN
	  ALTER TABLE [dbo].CaseFolderHolders ADD [isRemove] BIT NOT NULL  DEFAULT '0';
END

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='MetadataForOrganization')
BEGIN
	INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES(NEWID(),'Network','MetadataForOrganization','', 'String',0, 1)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='Tasks' AND COLUMN_NAME ='CastGroup')
BEGIN
	ALTER TABLE [dbo].Tasks ADD CastGroup [uniqueidentifier] NULL;
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'Network' AND keyword = 'IsAddSignatureDocumentGallery')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'Network','IsAddSignatureDocumentGallery','0','Boolean',0,1)
END

/* SERVICIO DE CORREO PARA SALIDAS */

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'Server')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','Server','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'IsAuthenticated')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','IsAuthenticated','','Boolean',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'IsEnableSsl')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','IsEnableSsl','','Boolean',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'UserName')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','UserName','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'Password')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','Password','','Password',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'Port')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','Port','25','Int',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailWebMaster')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailWebMaster','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailSupport')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailSupport','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailContact')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailContact','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailNewsletter')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailNewsletter','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailMailing')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailMailing','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM Configuration WHERE section = 'MailOutService' AND keyword = 'MailPartner')
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'MailOutService','MailPartner','','String',1,0)
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='AclCacheEntries' AND COLUMN_NAME ='IsRemoved')
BEGIN
	ALTER TABLE [dbo].AclCacheEntries ADD IsRemoved BIT NOT NULL DEFAULT 0;
END

IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = 'TrdVersionLogs')
BEGIN
	CREATE TABLE [dbo].[TrdVersionLogs](
	[id] [int] IDENTITY(1,1) NOT NULL,
	[userId] [uniqueidentifier] NULL,
	[EntityId] [uniqueidentifier] NULL,
	[Module] [nvarchar](255) NOT NULL,
	[Date] [datetime] NOT NULL,
	[Ip] [nvarchar](255) NULL,
	 CONSTRAINT [PK_TrdVersionLogs] PRIMARY KEY CLUSTERED 
	(
		[id] ASC
	)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	) ON [PRIMARY]
	ALTER TABLE [dbo].[TrdVersionLogs]  WITH CHECK ADD  CONSTRAINT [FK_TrdVersionLogs_User] FOREIGN KEY([userId])
	REFERENCES [dbo].[Users] ([id])
	ALTER TABLE [dbo].[TrdVersionLogs] CHECK CONSTRAINT [FK_TrdVersionLogs_User]

END
IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='SelectInactiveUser' )
BEGIN
	INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])
	VALUES(newid(),'Network','SelectInactiveUser','false','Boolean',0,1)
END
IF EXISTS (SELECT * FROM [dbo].[Configuration] where keyword='CaseFolderVolumeSize')
BEGIN
	update [Configuration] set admin=0 where keyword='CaseFolderVolumeSize'
END
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA .COLUMNS where TABLE_NAME ='Tasks' AND COLUMN_NAME ='Auditask')
BEGIN
	ALTER TABLE [dbo].[Tasks] ADD Auditask [nvarchar] (max) 
END
IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE COLUMN_NAME = 'recipient' AND TABLE_NAME = 'MessageLog')
BEGIN
 ALTER TABLE [MessageLog]ALTER COLUMN [recipient] NVARCHAR(MAX);
END

/* Construccion de Index para las tablas de AccesLog, EventLog y Task */

USE [Colocar BD Produccion]
GO

SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX IX_MAN_AccessLog_Action_Date ON [dbo].[AccessLog]
(
	[Action] ASC,
	[Date] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

SET ANSI_PADDING ON
GO

CREATE NONCLUSTERED INDEX IX_MAN_AccessLog_UserId_Action ON [dbo].[AccessLog]
(
	[userId] ASC,
	[Action] ASC
)
INCLUDE([Date],[IP],[IsSuccess],[Reason]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

DROP INDEX [IX_MAN_AccessLog_UserId] ON [dbo].[AccessLog]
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

CREATE NONCLUSTERED INDEX [IX_Task_IsArchived_IsCompleted_UserCreator_DateCreated] ON [dbo].[Tasks]
(
    [IsArchived] ASC,
    [IsCompleted] ASC,
    [UserCreator] ASC,
    [DateCreated] DESC
)INCLUDE (Name,Priority,SourceId,SourceName,SourceState,CategoryId) WITH  (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO

CREATE NONCLUSTERED INDEX [IX_MAN_sentdate] ON [dbo].[MessageLog]
(
	sentdate DESC
)INCLUDE([sender],[recipient],[transport],[status],[subject],[IdContent])
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO

/*Script para homologar Eventlog a entero funciona con version de abox TRD 1816 (Modificar el script a su base de datos)*/ 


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

/*Ejecutar cuando el proceso haya finalizado correctamente*/
	IF( (SELECT COUNT(*) FROM [prod].[dbo].[EventLog] GROUP BY Id  HAVING MAX(Id)
	IN (SELECT COUNT(*) FROM [dbo].[EventLogOLD])) = 1 )
		DROP TABLE [dbo].[EventLogOLD]
	ELSE
		PRINT 'No se puede eliminar la tabla EventLogOLD porque no se pasaron todos los registros a EventLog.'
		
		
USE [abox]
GO
/*** Object:  Index [IX_MAN_AclCacheHierarchies_ChildId]    Script Date: 03/03/2025 16:03:20 ***/
CREATE NONCLUSTERED INDEX [IX_MAN_AclCacheHierarchies_ParentId_ChildId] ON [dbo].[AclCacheHierarchies]
(
    [ChildId] ASC,
    [ParentId] ASC
)INCLUDE(Id)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO


USE [NOMBRE_BD]
GO

DROP INDEX [IX_MAN_FieldValues_Fieldid] ON [dbo].[FieldValues]
GO

CREATE NONCLUSTERED INDEX [Index_FieldId_value_contentid] ON [dbo].[FieldValues]
(
    [fieldId] ASC
)
INCLUDE([value],[contentId]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO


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


--Index de sistemas #28028 se debe evaluar por clientes Abox.
--
-- AclCacheEntries
--CREATE INDEX IX_AclCacheEntries_RoleId ON AclCacheEntries ([RoleId]) INCLUDE ([IsRemoved])
--GO
--CREATE INDEX IX_AclCacheEntries_ViewPermission_RoleId ON AclCacheEntries ([ViewPermission], [RoleId]) INCLUDE ([contentId])
--GO
--
-- AclCacheHierarchies
--DROP INDEX IX_MAN_AclCacheHierarchies_ParentId ON [dbo].[AclCacheHierarchies] -- Índice obsoleto y se remplaza por el siguiente optimizado
--GO
--CREATE INDEX IX_MAN_AclCacheHierarchies_ParentId ON AclCacheHierarchies ([ParentId]) INCLUDE ([ChildId]);
--GO
--
--CREATE INDEX IX_CaseFolders_WorkflowStateDate ON CaseFolders ([WorkflowStateDate])
--GO
--
-- Documents
--CREATE INDEX IX_Documents_IsActiveVersion ON Documents ([IsActiveVersion])
--GO
--CREATE INDEX IX_Documents_workflowStateDate ON Documents ([workflowStateDate])
--GO
--DROP INDEX [abox_SQLOPS_Documents_153685_153684] ON [dbo].[Documents] -- Índice obsoleto y se remplaza por el IX_Documents_IsActiveVersion
--GO
--
-- EntityTypes
--CREATE INDEX IX_EntityTypes_type_DefaultFolderId_Inactive ON EntityTypes ([type], [DefaultFolderId], [Inactive])
--GO
--DROP INDEX [missing_index_573] ON [dbo].[EntityTypes] -- Índice obsoleto y se remplaza por el IX_EntityTypes_type_DefaultFolderId_Inactive
--GO
--CREATE INDEX IX_EntityTypes_WorkflowId ON EntityTypes ([WorkflowId]) 
--INCLUDE ([type], [Name], [code], [Description], [dateCreated], [dateModified], [parentId], [image], [IsLocked], 
--[IsProtected], [Passive], [Record], [versionable], [DefaultFolderId], [TemplateId], [NoInheritWorkflow], 
--[NoInheritTemplate], [CapacityContainer], [CapacityDocument], [AllowsDocument], [MailingSummaryTemplateId], 
--[ListSummaryTemplateId], [NoInheritMailingSummaryTemplate], [NoInheritListSummaryTemplate], [OnlyForms], 
--[OrderChildrenByDate], [IsStorageType], [AreHoldersBeforeDocuments], [FolderAutomatismDocuments], [FolderAutomatismCasefolders], 
--[Inactive], [VersionId], [ClasseId], [LinearMeters], [TrdVersionId], [AllowEditTrd])
--GO
--
-- Fields
--CREATE INDEX IX_Fields_schemaId ON Fields ([schemaId]) 
--INCLUDE ([type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], 
--[position], [masterListId], [showChildLists], [dateCreated], [dateModified], [compressible], [LevelConfidentiality])
--GO
--
-- FieldValues
--CREATE INDEX IX_FieldValues_contentId ON FieldValues ([contentId]) INCLUDE ([value], [fieldId])
--GO
--DROP INDEX [IX_MAN_FieldValues_ContentId] ON [dbo].[FieldValues] -- Índice obsoleto y se remplaza por el IX_FieldValues_contentId optimizado
--GO
--
-- RolesOrganizations
--CREATE INDEX IX_RolesOrganizations_organizationId ON RolesOrganizations ([organizationId])
--GO
--
-- StaticContents
--CREATE INDEX IX_StaticContents_parentId_Removed ON StaticContents ([parentId], [Removed]) INCLUDE (
--[Name], [Code], [DateCreated], [DateModified], [NoInheritPermissions], [language], [HasCachedAcl], [MetaTitle], 
--[MetaDescription], [Entity], [RiskLevelInformation], [MotiveRiskInformation], [ExpiryDateRiskInformation], 
--[IsAssingPermission], [IsExecutePermission], [GlobalDate], [LocalDate], [OfficialDate], [TrdVersionId])
--GO
--
-- Tasks
--CREATE INDEX IX_Tasks_IsCompleted_UserCreator_DateCreated ON Tasks ([IsCompleted], [UserCreator], [DateCreated])
--GO
--DROP INDEX [IX_MAN_TASKS_ISCOM] ON [dbo].[Tasks] -- Índice obsoleto y se remplaza por el IX_Tasks_IsCompleted_UserCreator_DateCreated
--GO
--
-- UsersOrganizations
--CREATE INDEX IX_UsersOrganizations_organizationId ON UsersOrganizations ([organizationId])
--GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='CodeTransitionDocument' )
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'Document','CodeTransitionDocument','','String',0,1)
END
--GO

IF NOT EXISTS (SELECT * FROM [dbo].[Configuration] WHERE [keyword]='ConfirmDeleteDocument' )
BEGIN
    INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES(NEWID(),'Document','ConfirmDeleteDocument','false','Boolean',0,1)
END