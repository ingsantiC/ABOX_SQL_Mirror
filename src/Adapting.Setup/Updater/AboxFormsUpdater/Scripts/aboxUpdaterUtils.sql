/*
*********-----------------------------------------------*********
|																|
|		    © 2000-2011 Adapting S.L. All rights reserved. 		|
|																|
*********-----------------------------------------------*********
* Contiene funciones auxiliares necesarias para ejecutar el actualizador de abox
* Esta en un fichero independiente pues este script lo tiene que ejecutar un usuario con más privilegios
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
==============================
Funciones auxiliares
==============================
*/
IF OBJECT_ID (N'[dbo].[Split]') IS NOT NULL
    DROP FUNCTION [dbo].[Split];
GO
	CREATE FUNCTION [Split]
	(    
		@RowData NVARCHAR(MAX),
		@Delimeter NVARCHAR(MAX)
	)
	RETURNS @RtnValue TABLE 
	(
		ID INT IDENTITY(1,1),
		Data NVARCHAR(MAX)
	) 
	AS
	BEGIN 
		DECLARE @Iterator INT
		SET @Iterator = 1

		DECLARE @FoundIndex INT
		SET @FoundIndex = CHARINDEX(@Delimeter,@RowData)

		WHILE (@FoundIndex>0)
		BEGIN
			INSERT INTO @RtnValue (data)
			SELECT 
				Data = LTRIM(RTRIM(SUBSTRING(@RowData, 1, @FoundIndex - 1)))

			SET @RowData = SUBSTRING(@RowData,
					@FoundIndex + DATALENGTH(@Delimeter) / 2,
					LEN(@RowData))

			SET @Iterator = @Iterator + 1
			SET @FoundIndex = CHARINDEX(@Delimeter, @RowData)
		END
	    
		INSERT INTO @RtnValue (Data)
		SELECT Data = LTRIM(RTRIM(@RowData))

		RETURN
	END

GO
IF @@TRANCOUNT=0 BEGIN INSERT INTO #tmpErrors (Error) SELECT 1 BEGIN TRANSACTION END
GO
IF EXISTS (SELECT * FROM #tmpErrors) ROLLBACK TRANSACTION
GO

/*Version 5.1*/
/*Triggers para los indicadores del dashboard*/

/* Si alguna sentencia lanza error, por favor intentar nuevamente  solo con CREATE o solo con ALTER.
	Puede que la version del sqlserver no sea compatible con la sentencia*/
/*Si al ejecutar el script entero tenera error intenta ejecuar el script por partes*/
/*------------------------------------------------------------------------------------------------------------------------------------------------*/
/*----------------------------TRIGGER CASEFOLDER-------------------------------*/
CREATE OR ALTER TRIGGER casefolderstat_insert ON CaseFolders
   AFTER INSERT
AS 
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
BEGIN

	DECLARE @parentNew UNIQUEIDENTIFIER, @parentType UNIQUEIDENTIFIER, @newId UNIQUEIDENTIFIER, @newEntityTypeId UNIQUEIDENTIFIER, @author nvarchar(255);

	select @newId = new.caseFolderId, @author = new.author, @newEntityTypeId = new.EntityTypeId from inserted as new;

	if(exists(select 1 from StaticContents where Id = @newId))
	BEGIN

		select @parentNew = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@newId, 0);

		IF (@parentNew is not null)
		BEGIN
			Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '-' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '-01');
			IF (exists(select 1 from DocumentModuleStats where FolderId = @parentNew and EntityTypeId = @newEntityTypeId and EventMonth = @month and ContentAuthor = @author))
			BEGIN
				UPDATE DocumentModuleStats set InsertedCaseFolderCount = InsertedCaseFolderCount+1 where FolderId = @parentNew and EntityTypeId = @newEntityTypeId and EventMonth = @month and ContentAuthor = @author;
			END
			ELSE BEGIN
				insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, InsertedCaseFolderCount) values (@parentNew, @month, @author, @newEntityTypeId, @parentType, 1);
			END
		END

	END
END
GO

CREATE OR ALTER TRIGGER casefolderstat_delete ON CaseFolders
   FOR DELETE
AS 
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
BEGIN

	DECLARE @parentOld UNIQUEIDENTIFIER, @parentType UNIQUEIDENTIFIER, @oldId UNIQUEIDENTIFIER, @oldEntityTypeId UNIQUEIDENTIFIER, @author nvarchar(255);

	
	select @author = del.author, @oldId = del.caseFolderId, @oldEntityTypeId = del.EntityTypeId from deleted as del;
	select @parentOld = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@oldId, 0);

	IF (@parentOld is not null)
	BEGIN
		Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '-' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '-01');
		IF (exists(select 1 from DocumentModuleStats where FolderId = @parentOld and EntityTypeId = @oldEntityTypeId and EventMonth = @month and ContentAuthor = @author))
		BEGIN
			UPDATE DocumentModuleStats set DeletedCaseFolderCount = DeletedCaseFolderCount + 1 where FolderId = @parentOld and EntityTypeId = @oldEntityTypeId and EventMonth = @month and ContentAuthor = @author;
		END
		ELSE BEGIN
			insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, DeletedCaseFolderCount) values (@parentOld, @month, @author, @oldEntityTypeId, @parentType, 1);
		END
	END
END
GO
/*--------------------------------------------------------------------------------------------------------------------------------------------------------------*/

/*----------------------------TRIGGER DOCUMENT-------------------------------*/
CREATE OR ALTER TRIGGER documentstat_insert ON Documents
   AFTER INSERT
AS 
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
BEGIN

	DECLARE @parentNew UNIQUEIDENTIFIER, @parentType UNIQUEIDENTIFIER, @newId UNIQUEIDENTIFIER, @newEntityTypeId UNIQUEIDENTIFIER, @author nvarchar(255);

	select @newId = new.documentId, @author = new.author, @newEntityTypeId = new.documentTypeId from inserted as new;

	if(exists(select 1 from StaticContents where Id = @newId))
	BEGIN
		
		select @parentNew = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@newId, 0);

		IF (@parentNew is not null)
		BEGIN
			Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '-' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '-01');
			IF (exists(select 1 from DocumentModuleStats where FolderId = @parentNew and EntityTypeId = @newEntityTypeId and EventMonth = @month and ContentAuthor = @author))
			BEGIN
				UPDATE DocumentModuleStats set InsertedDocumentCount = InsertedDocumentCount+1 where FolderId = @parentNew and EntityTypeId = @newEntityTypeId and EventMonth = @month and ContentAuthor = @author;
			END
			ELSE BEGIN
				insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, InsertedDocumentCount) values (@parentNew, @month, @author, @newEntityTypeId, @parentType, 1);
			END
		END

	END 
END
GO

CREATE OR ALTER TRIGGER documentstat_delete ON Documents
   FOR DELETE
AS 
	-- SET NOCOUNT ON added to prevent extra result sets from
	-- interfering with SELECT statements.
	SET NOCOUNT ON;
BEGIN

	DECLARE @parentOld UNIQUEIDENTIFIER, @parentType UNIQUEIDENTIFIER, @oldId UNIQUEIDENTIFIER, @oldEntityTypeId UNIQUEIDENTIFIER, @author nvarchar(255);

	
	select @author = del.author, @oldId = del.documentId, @oldEntityTypeId = del.documentTypeId from deleted as del;
	select @parentOld = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@oldId, 0);

	IF (@parentOld is not null)
	BEGIN
		Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '-' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '-01');
		IF (exists(select 1 from DocumentModuleStats where FolderId = @parentOld and EntityTypeId = @oldEntityTypeId and EventMonth = @month and ContentAuthor = @author))
		BEGIN
			UPDATE DocumentModuleStats set DeletedDocumentCount = DeletedDocumentCount + 1 where FolderId = @parentOld and EntityTypeId = @oldEntityTypeId and EventMonth = @month and ContentAuthor = @author;
		END
		ELSE BEGIN
			insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, DeletedDocumentCount) values (@parentOld, @month, @author, @oldEntityTypeId, @parentType, 1);
		END
	END
END
GO
/*--------------------------------------------------------------------------------------------------------------------------------------------------------*/

/*-----------------------------CREATE FUNCTION--------------------------------------*/

CREATE OR ALTER FUNCTION GetFolderToStats(@StaticContentId uniqueidentifier, @isParent int)
RETURNS @t TABLE (FolderId uniqueidentifier, EntityTypeId uniqueidentifier)
WITH EXECUTE AS CALLER  
AS  
BEGIN  
    DECLARE @Found integer = 0, @Search integer = 1, @Parent UNIQUEIDENTIFIER, @ParentType UNIQUEIDENTIFIER, @MaxAttempts integer = 50, @CurrentsAttempts integer = 0;
	IF @StaticContentId is null RETURN;
	SET @Parent = @StaticContentId;

	WHILE (@Found = 0 and @Search = 1 and @CurrentsAttempts < @MaxAttempts)
	BEGIN
		SET @CurrentsAttempts = @CurrentsAttempts + 1;

		IF(@isParent = 0) BEGIN
			select @Parent = sc.parentId from StaticContents as sc where Id = @Parent;
		END ELSE BEGIN
			SET @isParent = 0;
		END;
		
		IF(@Parent is null) SET @Search = 0;
		ELSE
		BEGIN
			SET @ParentType = NULL;
			select @ParentType = f.EntityTypeId from Folders as f where folderId = @Parent;
			IF(@ParentType is not null)
			BEGIN
				IF(exists(select 1 from EntityTypesToStats where EntityTypeId = @ParentType))
				BEGIN
					INSERT INTO @t VALUES (@Parent, @ParentType);
					SET @Found = 1;
				END;
			END;
		END;
	END;

	RETURN;
	
END;
GO
/*------------------------------------------------------------------------------------------------------------------------------------------------*/


IF @@TRANCOUNT>0 BEGIN
PRINT 'The database update succeeded'
COMMIT TRANSACTION
END
ELSE PRINT 'The database update failed'
GO
DROP TABLE #tmpErrors