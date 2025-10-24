*********-----------------------------------------------*********
|																|
|   © 2000-2020 Adapting América S.A.S All rights reserved. 	|
|																|
*********-----------------------------------------------*********

=================================================================
|		    5.1 ------> 5.2		                        		|
=================================================================

DATOS

 * Script para insertar versión trd por default y asignar el id de la versión a los tipos(document,casefolder) existentes (ejecutar una sola vez DESPUÉS DE ACTUALIZAR SQL DE VERSIÓN), tiquet #4873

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
		[Creator], 
		[Validator],
		[DateCreated],
		[DateModified],
		[Active],
		[ActivationDate]
		) 
		VALUES 
		(@versionId,'Versión original', '1.0','Versión original default', 'partner', 'partner','partner',DATEADD(DAY,-1,CURRENT_TIMESTAMP),DATEADD(DAY,-1,CURRENT_TIMESTAMP), 1, DATEADD(DAY,-1,CURRENT_TIMESTAMP));

		/* Agregar id de la version por default a documentType, casefolderType de la tabla EntityTypes */
		UPDATE [dbo].[EntityTypes]
		   SET [Active] = 1,
			  [VersionId] = @versionId
		 WHERE [type] = 'document' OR [type] = 'casefolder';
	END

* Script para insertar la creacion de documentos y expedientes en el dashboard antes de colocar la mejora (ejecutar una sola vez), tiquet #5075

	DECLARE @folderId uniqueidentifier, @parentEntityTypeId uniqueidentifier, @lastMonth DATETIME;
	SET @folderId = (SELECT Id FROM [dbo].[StaticContents] WHERE Code = 'RootFolder');
	SET @parentEntityTypeId = (SELECT EntityTypeId FROM [dbo].[Folders] WHERE folderId = @folderId);
	SET @lastMonth = (SELECT top 1 DATEADD(DAY,-1,EventMonth) FROM dbo.DocumentModuleStats ORDER BY EventMonth ASC)

	INSERT INTO [dbo].[DocumentModuleStats]
	SELECT
		 @folderId FolderId
		,CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111) EventMonth
		,[dc].[author] ContentAuthor
		,[dc].[documentTypeId] EntityTypeId
		,@parentEntityTypeId ParentEntityTypeId
		,count(dc.documentTypeId) [InsertedDocumentCount]
		,0 [DeletedDocumentCount]
		,0 [InsertedCaseFolderCount]
		,0 [DeletedCaseFolderCount]
	FROM [dbo].[StaticContents] st
	INNER JOIN [dbo].[Documents] dc ON [st].[Id] = [dc].[documentId]
	WHERE [st].[DateCreated] BETWEEN CONVERT(datetime,'1900/01/01', 111) AND @lastMonth
	GROUP BY CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111), dc.author, dc.documentTypeId
	ORDER BY CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111) ASC

	INSERT INTO [dbo].[DocumentModuleStats]
	SELECT
		 @folderId FolderId
		,CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111) EventMonth
		,[cf].[author] ContentAuthor
		,[cf].[EntityTypeId] EntityTypeId
		,@parentEntityTypeId ParentEntityTypeId
		,0 [InsertedDocumentCount]
		,0 [DeletedDocumentCount]
		,count(cf.EntityTypeId) [InsertedCaseFolderCount]
		,0 [DeletedCaseFolderCount]
	FROM [dbo].[StaticContents] st
	INNER JOIN [dbo].[CaseFolders] cf ON [st].[Id] = [cf].[caseFolderId]
	WHERE [st].[DateCreated] BETWEEN CONVERT(datetime,'1900/01/01', 111) AND @lastMonth
	GROUP BY CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111), cf.author, cf.EntityTypeId
	ORDER BY CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR([st].[DateCreated])) + '/' + CONVERT(VARCHAR(2), MONTH([st].[DateCreated])) + '/01', 111) DESC



DISEÑO

* Cambio para el tema admin, adminUser y Minimal en el archivo main.css, para que que las tablas de verticales de diferentes tamaños que contiene el popup "PopupFolderVerifyRecord" queden pegadas a la parte superior:

	#PopupFolderVerifyRecord > table > tbody > tr > td  {
		vertical-align: top;
	}

* Cambio para el tema admin en el archivo main.css, para que los Popups no se queden fijos en la pantalla y se puedan ver completamente cuando se haga scroll:

	.ui-dialog {
		position: absolute !important;
		top: 5% !important;
		left: 50% !important;
		width: 60% !important;
		margin: 0 0 0 -30% !important;    
	}

* Cambios para el tema admin en el archivo main.css para ubicar las ventanas emergentes en una posición fija en la parte superior y centradas, también se estableció un porcentaje para el ancho:

	.ui-dialog {
		position: fixed !important;
		top: 5% !important;
		left: 50% !important;
		width: 60% !important;
		margin: 0 0 0 -30% !important;
	}


=================================================================
|		    5.0 ------> 5.1		                        		|
=================================================================


DATOS

- Cambios para el Dashboard(#5037):

* Script para actualizar nuevo campo "Entity" en la tabla de "StaticContents" relacionado con los triggers para los indicadores del dashboard

	update StaticContents set [Entity] = 'document' where Id in (select documentId from Documents)
	update StaticContents set [Entity] = 'caseFolder' where Id in (select caseFolderId from CaseFolders)

	Nota: Si se va a ejecutar por primera vez colocar solo CREATE, si solo es edicion dejar solo ALTER
	- Trigger a la escucha de creacion de documentos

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
			update StaticContents set [Entity] = 'document' where Id = @newId;

			select @parentNew = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@newId, 0);

			IF (@parentNew is not null)
			BEGIN
				Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '/' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '/01', 111);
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

* Trigger a la escucha de eliminacion de documentos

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
			Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '/' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '/01', 111);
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

* Trigger a la escucha de creacion de expedientes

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
			update StaticContents set [Entity] = 'caseFolder' where Id = @newId;

			select @parentNew = folderId, @parentType = EntityTypeId from dbo.GetFolderToStats(@newId, 0);

			IF (@parentNew is not null)
			BEGIN
				Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '/' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '/01', 111);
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

* Trigger a la escucha de eliminacion de expedientes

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
			Declare @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '/' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '/01', 111);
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

* Trigger a la escucha de movimientos de documentos y expedientes

	CREATE OR ALTER TRIGGER staticcontentstat_update ON StaticContents
		AFTER UPDATE
	AS
	SET NOCOUNT ON;
	IF UPDATE (parentId) 
	BEGIN
		DECLARE @contentId UNIQUEIDENTIFIER, @contentEntityTypeId UNIQUEIDENTIFIER, @scType nvarchar(100) = 'empty', @parentNew UNIQUEIDENTIFIER, @parentOld UNIQUEIDENTIFIER, @author nvarchar(255);
		select @contentId = new.Id, @scType = new.[Entity], @parentNew = new.parentId from inserted as new;
		select @parentOld = old.parentId from deleted as old;

		IF(@parentOld is not null and @parentNew is not null and (@scType = 'document' or @scType = 'caseFolder') and @parentNew != @parentOld)
		BEGIN
			DECLARE @parentNewToSave UNIQUEIDENTIFIER, @parentOldToSave UNIQUEIDENTIFIER, @parentTypeNewToSave UNIQUEIDENTIFIER, @parentTypeOldToSave UNIQUEIDENTIFIER, @EmptyGuid UNIQUEIDENTIFIER;
			DECLARE @month DateTime = CONVERT(DATETIME, CONVERT(VARCHAR(4), YEAR(GetDate())) + '/' + CONVERT(VARCHAR(2), MONTH(GetDate())) + '/01', 111);

			SET @author = 'contentsMoved';
			SET @EmptyGuid = (SELECT CAST(CAST(0 AS BINARY) AS UNIQUEIDENTIFIER));

			IF(@scType = 'document')
			BEGIN

				select @parentNewToSave = folderId, @parentTypeNewToSave = EntityTypeId from dbo.GetFolderToStats(@parentNew, 1);
				IF(@parentNewToSave is not null)
				BEGIN
					IF (exists(select 1 from DocumentModuleStats where FolderId = @parentNewToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author))
					BEGIN
						update DocumentModuleStats set InsertedDocumentCount = InsertedDocumentCount+1 where folderId = @parentNewToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author;
					END
					ELSE BEGIN
						insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, InsertedDocumentCount) values (@parentNewToSave, @month, @author, @EmptyGuid, @parentTypeNewToSave, 1);
					END;
				END;

				select @parentOldToSave = folderId, @parentTypeOldToSave = EntityTypeId from dbo.GetFolderToStats(@parentOld, 1);
				IF(@parentOldToSave is not null)
				BEGIN
					IF (exists(select 1 from DocumentModuleStats where FolderId = @parentOldToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author))
					BEGIN
						update DocumentModuleStats set DeletedDocumentCount = DeletedDocumentCount+1 where folderId = @parentOldToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author;
					END
					ELSE BEGIN
						insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, DeletedDocumentCount) values (@parentOldToSave, @month, @author, @EmptyGuid, @parentTypeOldToSave, 1);
					END;
				END;

			END ELSE IF (@scType = 'caseFolder')
			BEGIN

				DECLARE @docCount integer = 0, @cfCount integer = 0;

				select @docCount = count(*) from StaticContents where parentId = @contentId and [Entity] = 'document';
				select @cfCount = (count(*) + 1) from StaticContents where parentId = @contentId and [Entity] = 'caseFolder';

				select @parentNewToSave = folderId, @parentTypeNewToSave = EntityTypeId from dbo.GetFolderToStats(@parentNew, 1);
				IF(@parentNewToSave is not null)
				BEGIN
					IF (exists(select 1 from DocumentModuleStats where FolderId = @parentNewToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author))
					BEGIN
						update DocumentModuleStats set InsertedCaseFolderCount = InsertedCaseFolderCount + @cfCount, InsertedDocumentCount = InsertedDocumentCount + @docCount where folderId = @parentNewToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author;
					END
					ELSE BEGIN
						insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, InsertedCaseFolderCount, InsertedDocumentCount) values (@parentNewToSave, @month, @author, @EmptyGuid, @parentTypeNewToSave, @cfCount, @docCount);
					END;
				END;

				select @parentOldToSave = folderId, @parentTypeOldToSave = EntityTypeId from dbo.GetFolderToStats(@parentOld, 1);
				IF(@parentOldToSave is not null)
				BEGIN
					IF (exists(select 1 from DocumentModuleStats where FolderId = @parentOldToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author))
					BEGIN
						update DocumentModuleStats set DeletedCaseFolderCount = DeletedCaseFolderCount + @cfCount, DeletedDocumentCount = DeletedDocumentCount + @docCount where folderId = @parentOldToSave and EntityTypeId = @EmptyGuid and EventMonth = @month and ContentAuthor = @author;
					END
					ELSE BEGIN
						insert into DocumentModuleStats (folderId, EventMonth, ContentAuthor, EntityTypeId, ParentEntityTypeId, DeletedCaseFolderCount, DeletedDocumentCount) values (@parentOldToSave, @month, @author, @EmptyGuid, @parentTypeOldToSave, @cfCount, @docCount);
					END;
				END;
			END;
		END;
	END;
	GO

* Funcion para detectar la bandeja donde se creo el documento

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

- Valor por defecto en tipos de relaciones entre cotenidos(#4944):

* Se añaden dos tablas nuevas que están ligadas con la nueva forma de relacionar contenidos por tipos. En el siguiente script se llenarán estas con valores predeterminados :

	/*
	SOLUCIÓN DE TIQUET #4944 - Ampliación de la funcionalidad de RELACIONAR contenidos con tipo de relación, incluyendo cambio en tablas de BD y vistas de la pestaña Relaciones
	*/
	/*Llena la tabla de tipos de relaciones de contenido*/
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypes] WHERE [Id]='d6a8c2dd-5904-4f18-8550-45926dc295ee' )
	BEGIN
		INSERT INTO [ContentRelationsTypes] (Id, Code, Name, Icon, ClassName)
		VALUES ('d6a8c2dd-5904-4f18-8550-45926dc295ee', 'uniDirRel', 'Unidirectional', 'unidirectionallink.png', 'uniDir');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypes] WHERE [Id]='f260d2ca-cc08-4b3f-90e5-97790f9f5c97' )
	BEGIN
		INSERT INTO [ContentRelationsTypes] (Id, Code, Name, Icon, ClassName)
		VALUES ('f260d2ca-cc08-4b3f-90e5-97790f9f5c97', 'biDirRel', 'Bidirectional', 'bidirectionallink.png', 'biDir');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypes] WHERE [Id]='ec4d6fbd-3f10-4d69-ac46-bf68f80dffe1' )
	BEGIN
		INSERT INTO [ContentRelationsTypes] (Id, Code, Name, Icon, ClassName)
		VALUES ('ec4d6fbd-3f10-4d69-ac46-bf68f80dffe1', 'respOfRel', 'ResponseOf', 'ResponseOf.png', 'respOf');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypes] WHERE [Id]='0c9a12fd-1950-4a85-8a4f-e29a8ebbc2bb' )
	BEGIN
		INSERT INTO [ContentRelationsTypes] (Id, Code, Name, Icon, ClassName)
		VALUES ('0c9a12fd-1950-4a85-8a4f-e29a8ebbc2bb', 'origOfRel', 'OriginOf', 'OriginOf.png', 'origOf');
	END

	/*Llena la tabla de grupo tipos de relaciones de contenido*/
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypesGroup] WHERE [Id]='ed62675d-bcba-44eb-a23e-144aeb69de5f' )
	BEGIN
		INSERT INTO [ContentRelationsTypesGroup] (Id, Name, RelationTypeIdForSourceContent, RelationTypeIdForTargetContent)
		VALUES ('ed62675d-bcba-44eb-a23e-144aeb69de5f', 'IsResponseOfRelation', 'ec4d6fbd-3f10-4d69-ac46-bf68f80dffe1', '0c9a12fd-1950-4a85-8a4f-e29a8ebbc2bb');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypesGroup] WHERE [Id]='E424DA7F-1C74-4AB9-AD9B-507A43B9B935' )
	BEGIN
		INSERT INTO [ContentRelationsTypesGroup] (Id, Name, RelationTypeIdForSourceContent, RelationTypeIdForTargetContent)
		VALUES ('E424DA7F-1C74-4AB9-AD9B-507A43B9B935', 'IsOriginOfRelation', '0c9a12fd-1950-4a85-8a4f-e29a8ebbc2bb', 'ec4d6fbd-3f10-4d69-ac46-bf68f80dffe1');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypesGroup] WHERE [Id]='45ca5bf5-0dcb-48a9-a9f3-c7cce12a329e' )
	BEGIN
		INSERT INTO [ContentRelationsTypesGroup] (Id, Name, RelationTypeIdForSourceContent, RelationTypeIdForTargetContent)
		VALUES ('45ca5bf5-0dcb-48a9-a9f3-c7cce12a329e', 'BidirectionalRelation', 'f260d2ca-cc08-4b3f-90e5-97790f9f5c97', 'f260d2ca-cc08-4b3f-90e5-97790f9f5c97');
	END
	IF NOT EXISTS (SELECT * FROM [dbo].[ContentRelationsTypesGroup] WHERE [Id]='4822efd3-5f29-42a9-81d6-f74937381ee3' )
	BEGIN
		INSERT INTO [ContentRelationsTypesGroup] (Id, Name, RelationTypeIdForSourceContent, RelationTypeIdForTargetContent)
		VALUES ('4822efd3-5f29-42a9-81d6-f74937381ee3', 'UnidiretionalRelation', 'd6a8c2dd-5904-4f18-8550-45926dc295ee', null);
	END


=================================================================
|		    4.2 ------> 5.0		                        		|
=================================================================


DATOS

* Ahora los metadatos tipo listas contienen códigos, por lo tanto se necesita inicializar en la base de datos el código de los elementos de la lista existentes con el id correspondiente:

	UPDATE ListElements SET Code = id


CONFIGURACION

* Se debe incluir la siguiente linea en el archivo de configuración "\Content\TinyMce\tiny_Config.js":
	
	onchange_callback : "[replace-function-onchange]",
	
	- Un ejemplo de como quedaría el archivo es:
	
		tinyMCE.init({
			mode: "exact",
			theme: "advanced",
			skin: "o2k7",
			language: "[replace-language]",
			plugins: "table,fullscreen,paste,preview,template,inlinepopups",
			document_base_url: AppConfig.baseUrl,
			//cleanup_callback: 'myCustomCleanup',
			relative_urls: true,
			convert_urls: false,
			theme_advanced_statusbar_location: 'bottom',
			entity_encoding: 'raw',
			elements: '[replace-element-name]',
			onchange_callback : "[replace-function-onchange]",
			theme_advanced_toolbar_align: 'left',
			theme_advanced_toolbar_location: 'top',
			theme_advanced_resizing: true,
			theme_advanced_buttons1: "bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull,|,formatselect,fontselect,fontsizeselect,|,tablecontrols",
			theme_advanced_buttons2: "cut,copy,paste,pastetext,pasteword,|,bullist,numlist,|,outdent,indent,|,undo,redo,|,link,unlink,anchor,image,cleanup,code,|,forecolor,backcolor,|,hr,removeformat,visualaid,|,sub,sup,|,charmap,|,template,|,openhelp",
			setup: function (a) { a.addButton('openhelp', { title: 'Ayuda', image: AppConfig.baseUrl + 'Content/images/help.png', onclick: function () { window.open(AppConfig.baseUrl + "Content/TinyMce/plugins/openhelp/help.htm"); } }); },
			template_templates: [
				{ title: "Texto normal",
					src: "/Content/TinyMce/plugins/template/templates/template1.htm",
					description: "Define una página de texto descriptivo sin imágenes" 
				},
				{ title: "Pregunta y respuesta",
					src: "/Content/TinyMce/plugins/template/templates/template4.htm",
					description: "Define una página de preguntas y respuestas" 
				},
				{ title: "Doble fila texto y foto",
					src: "/Content/TinyMce/plugins/template/templates/template3.htm",
					description: "Define una página de contenido de texto un 50% e imagen un 50% intercalado" 
				},
				{ title: "Doble columna texto y foto",
					src: "/Content/TinyMce/plugins/template/templates/template2.htm",
					description: "Define una página de contenido de texto un 50% e imagen un 50%" 
				}]
		}); function myCustomCleanup(a, b) { switch (a) { case 'get_from_editor': b = b.replace(/&/gi, "&amp;").replace(/\""/gi, "&quot;").replace(/</gi, "&lt;").replace(/\>/gi, "&gt;"); break; } return b; }



DISEÑO


* Se ajustan los listados del lado derecho de la vista de contenidos, se elimina la imagen de fondo utilizando un color plano y se realizan ajustes de tamaño

	TEMAS ADMIN:
	
		Cambios para el archivo color-template.css:
		
			.Cacciones ul li {    
				background-color: white;
				border: solid {gradient5} 1px;
			}

			.Cacciones ul li a, .Cacciones ul li a:visited {    
				/*background: {gradient8} url(images/Cacciones_li_fondo.png) left top repeat-y;*/    
				color: {gradient1}!important;

			}
		
		Cambios para el archivo main.css:
			
			.Cacciones ul {																																																																								
				width: 145px;
			}

			.Cacciones ul li {        
				list-style-type: none;    
				text-transform: none;
				*margin-bottom: -1px;
				_margin-bottom: -1px;
				background-color: white;    
			}

			.Cacciones ul li a#CurrentDocument {
				font-style: italic;
				/*background: transparent url(images/Cacciones_li_fondo.png) no-repeat scroll left center;*/    
			}

			.Cacciones ul li#relatedAction-Publish a, .Cacciones ul li a:visited {
				color: #fff;

				min-height: 20px;
				_height: 20px;
				padding: 9px 0 0 12px;
				display: block;
				text-decoration: none;
				text-align:left;
				width: 131px;
				font-size:75%;
				font-weight: bold;
				float: none;
				border-top-color:#fff;
				border-top-width: 1px;
				border-bottom-width: 0px;
				border-top-style: solid;
				border-right-style: solid;
				border-bottom-style: solid;
				border-left-style: solid;
				border-right-width: 0px;
				border-left-width: 0px;
			}

			.Cacciones ul li a, .Cacciones ul li a:visited {    

				min-height: 20px;        
				_height: 20px;    
				padding: 9px 0 0 6px;
				border-bottom: 0px;
				display: block;        
				text-decoration: none;
				text-align:left;
				width: 133px;
				font-size:75%;
				font-weight: normal;
				float: none;

			}
			
			

	TEMAS MINIMAL:

		Cambios para el archivo color-template.css:
		
			.Cacciones ul li {    
				background-color: white;
				border: solid {gradient5} 1px;
			}

			.Cacciones ul li a, .Cacciones ul li a:visited {    
				/*background: {gradient8} url(images/Cacciones_li_fondo.png) left top repeat-y;    */
				color: {gradient1}!important;

			}

		
		Cambios para el archivo main.css:
			
			.Cacciones ul {
				width: 145px;
			}

			.Cacciones ul li {        
				list-style-type: none;    
				text-transform: none;
				*margin-bottom: -1px;
				_margin-bottom: -1px;
				background-color: white;
			}

			.Cacciones ul li#relatedAction-Publish a, .Cacciones ul li a:visited {
				color: #fff;
				min-height: 20px;
				padding: 8px 0 0 10px;
				display: block;
				text-decoration: none;
				text-align:left;
				width: 131px;
				font-size:75%;
				font-weight: bold;
				float: none;
				border-top-color:#fff;
				border-top-width: 1px;
				border-bottom-width: 0px;
				border-top-style: solid;
				border-right-style: solid;
				border-bottom-style: solid;
				border-left-style: solid;
				border-right-width: 0px;
				border-left-width: 0px;
			}

			.Cacciones ul li a, .Cacciones ul li a:visited {
				min-height: 20px;        
				padding: 9px 1px 0 6px;
				border-bottom: 0px;
				display: block;        
				text-decoration: none;
				text-align:left;
				width: 133px;
				font-size:75%;
				font-weight: normal;
				float: none;
			}

* Se ajusta el fondo de los autocomplete para que no sean transparentes:

	Cambios para el archivo main.css:
	
		body .ui-autocomplete{
			background-color: white !important;
			max-height: 200px;
			overflow-y: auto;
			/* prevent horizontal scrollbar */
			overflow-x: hidden;
			/* add padding to account for vertical scrollbar */
			padding-right: 20px;
		}



=================================================================
|		    4.1 ------> 4.2		                        		|
=================================================================

DISEÑO

* Se agregaron tag's para resaltar el documento que se esta mirando en el visor de documentos

	Cambios para el archivo main.css:

	.Cacciones ul li a#CurrentDocument {
		font-style: italic;
		background: transparent url(images/Cacciones_li_fondo.png) no-repeat scroll left center;    
	}

* Se modificó el css para corregir defecto con el pie de página al editar un tipo documental

	Cambios para el archivo main.css:
	#pie {
		background: url("images/footerbg.gif") repeat-x scroll 0 0 ;
		box-shadow: 0 0 10px rgba(0, 0, 0, 0.4);
		clear: both;
		color:#fff;
		font-size: 85%;
		height: auto;
		margin-top: 30px;
		padding-top: 30px;
		padding-bottom: 40px;    
		width: 100%;
		text-align: center;
		float: left;
	}    


Se modificó el css para ajustar el texto de los Tooltips en la vista de crear nuevo documento

	Cambios para el archivo main.css:
	#tooltip {
		white-space: pre-wrap;
	...
	}


=================================================================
|		    4.0 ------> 4.1		                        		|
=================================================================

DISEÑO


* Se agregaron a las css nuevos tag's para cambiar el diseño del expediente:

	Cambios en el archivo main.css:
	Se ajustan los tamaños de los elementos:

		/* Datos casefolder */    

		#Datoscasefolder {    
			border-bottom:0 solid  ;     
			font-size:75%;
			line-height:1.8;
			margin-bottom:-35px;
			margin-left:1%;
			margin-top:0px;
			overflow:hidden;
			padding:3px 0 22px 0;    
			width:99%;
		}

		#Datoscasefolder #cellimagecasefolder {    
			width: 96px;
		}

		#imagencasefolder {
			float:left;
			margin:0;
			padding:0;
			text-align:center;
			width: 46px;
			padding-top: 0px;
			height: 84px;
			display:block;
			margin-top:-8px;
			margin-left:13px;    
			}

		#imagencasefolder img {
			width: 70px;
			margin-top: 8px;
			margin-left: 2px;    
		}

		#imagencasefolder .whitradius {
			width: 70px;
			height: 70px;
			margin-top: 8px;
			margin-left: 2px;
			border-radius: 33px;
			}

		#datocasefolder1 {    
			margin-top:-10px;
			font-size:150%;
			font-weight:bold;
			line-height:1.2;
			margin:0;
			padding:0 0 0 0;
			text-align:left;
			text-decoration:none;
			}

		#datocasefolder2 {
			font-weight: bold;

			padding: 0em 0 0 0;
			}    

		#datocasefolder2 span {
			font-weight: normal;
			padding-left: 2em;
		}    

		#datocasefolder2 span img {
			vertical-align: text-bottom;
			padding: 0 3px;
		}

		#datocasefolder3 {
			padding: 0.2em 0 0 0;
		}

		#datocasefolder3 ul {
			margin-left:0;
		}

		#datocasefolder3 ul li {

			display:block;
			float:left;    
			font-size:105%;
			font-weight:normal;
			list-style-type:none;
			text-align:left;
			text-decoration:none;    
			padding-right: 2em;
			padding-left: 0px;
			padding-left /*\**/: 0px\9;
			*padding-left:0px;    
		}
	

	Cambios en el archivo color-template.css:
	Se cambia la imagen de fondo y se ajustan las medidas, se dejan los tag's de los demás contenidos para futuros cambios:

	
		/* Datos casefolder */    

		#Datoscasefolder {

			border-bottom:0 solid {gradient1};
			background-image: -moz-linear-gradient(top, #Fff, {gradient8});
			background-image: -ms-linear-gradient(top, #Fff, {gradient8});
			background-image: -o-linear-gradient(top, #Fff, {gradient8});
			background-image: -webkit-linear-gradient(top, #Fff, {gradient8});
			background-image: linear-gradient(top, #Fff, {gradient8});
			background:{gradient8} url(../../Content/Css/images/casefolder_background.png) no-repeat scroll right -24px / 70% auto;
			background-blend-mode: color-burn;

		}

		#imagencasefolder {

			}

		#imagencasefolder img {

			}

		#datocasefolder1 {    
			color:{gradient1};

			}

		#datocasefolder2 {

			color: {gradient1};

			}    

		#datocasefolder2 span {

		}    

		#datocasefolder2 span img {

		}

		#datocasefolder3 {

		}

		#datocasefolder ul {

		}

		#datocasefolder ul li {

		}

	Se modifica el main.css
	se baja un poco los contenidos para mejor la visualizacion del banner

		#Ctextocontenido {    
			margin-top:4px;
			font-size:75%;
			margin:auto;
			margin-left: 1%;
			overflow:hidden;
			padding:0px 0px 0px;    
			width:99%;
			*width:99%;        
		}


=================================================================
|		    3.3 ------> 4.0		                        		|
=================================================================

DISEÑO

* Se agregaron nuevos elementos para poder modificar el diseño en el espacio de "Campos firmas" y el titulo de "Destacados"

	/*Modificar sección de firmas destacadas*/
	div.FeaturedSign {
	}
	/*Modifica sección de caption dentro de las firmas destacadas*/
	div.FeaturedSign caption{
	}

	span.featuredField{
		font-size:small
	}

	span.signField{
		font-size:small
	}

* Se modifican los estilos de algunas reglas para habilitar el campo de búsquedas en la cabecera de la pagina, los estilos de las reglas modificados son:

	/* si hay zona busqueda en banner superior, con su input texto y link, poner display=inherit */
	#Ebusqueda {
		font-size: 75%;
		text-align: left;
		clear:right;
		color:#FFFFFF;
		float:right;
		margin:-4px 6px 0px 0px;    
		padding:0 0 0 0px;
		text-align:left;
		width: 270px;
		height: 27px;
		display: inherit;
		border-radius: 50px 50px 50px 50px;
		-moz-border-radius: 50px 50px 50px 50px;
		-webkit-border-radius: 50px 50px 50px 50px;
		border: 1px solid #000000;
		background-color: #ffff;
	}

	#Ebusqueda select {
		vertical-align:middle;
		height: 17px;
		margin-top: -3px;
		width: 37%;
	}

	#Ebusqueda input[type="submit"], #Ebusqueda input[type="button"], #Ebusqueda button[type="button"], #Ebusqueda button[type="submit"] {
		margin-top:-2px;
		vertical-align:middle;
		margin-right: 4px;
		margin-top: 1px;
		cursor: pointer;
		width: 20px;
		height: 20px;
		background: transparent  url(images/Ebusqueda_button_fondo.png) center center no-repeat;
		border: 1px;
	}

	#Ebusqueda input[type="text"] {
		margin-right: 0px;
		border: 0px;
		width: 46%;
		color: #000;
	}

	#Ebusqueda img {
		margin-left: 4px;
		margin-top: 4px;
	}

* Se ha actualizado el tema de Minimal, se reemplaza el nuevo que se encuentra en la carpeta Themes.


OTROS

* Se deben incluir las nuevas dlls que se encuentran en la carpeta Dlls-extras

=================================================================
|		    3.2 ------> 3.3		                        		|
=================================================================

* Se ha incluido un nuevo menú en Abox por lo tanto se deben añadir las siguientes reglas de diseño en los archivos color-template.css y main.css:

	Añadir al archivo color-template.css:

		/*MENU PRINCIPAL FLOTANTE*/
		#EselectorSfusion .e-menu,.e-menu.e-horizontal > ul {
			background: {gradient1};
		}

		#EselectorSfusion .e-menu.e-horizontal > .e-list > a, #EselectorSfusion .e-menu > .e-list > a .e-icon, #EselectorSfusion .e-menu > .e-list > span > .e-icon {
			color: white;
		}

		/*#EselectorSfusion .e-menu.e-horizontal .e-mhover > a, */
		#EselectorSfusion .e-menu.e-horizontal > .liactivo > a, #EselectorSfusion .e-menu.e-horizontal > .e-active > a, #EselectorSfusion .e-menu.e-horizontal > .e-mhover > a,
		#EselectorSfusion .e-menu > .liactivo > a .e-icon, #EselectorSfusion .e-menu > .e-active > a .e-icon, #EselectorSfusion .e-menu > .e-mhover > a .e-icon, 
		#EselectorSfusion .e-menu > .liactivo > span > .e-icon, #EselectorSfusion .e-menu > .e-mhover > span > .e-icon {    
			color: {gradient1};
			background: #eef2f5 none repeat scroll 0 0;
		}


		/*MENUS FLOTANTES*/
		#EselectorSfusion .e-list > ul {
			
		}

		 #EselectorSfusion .e-list > a, .e-list > a .e-icon, .e-list > span > .e-icon {
			color: {gradient1};
		}

		#EselectorSfusion .e-list .liactivo > a, #EselectorSfusion .e-list .e-active > a, #EselectorSfusion .e-list .e-mhover > a,
		#EselectorSfusion .e-list .liactivo > a .e-icon, #EselectorSfusion .e-list .e-active > a .e-icon, #EselectorSfusion .e-list .e-mhover > a .e-icon,
		#EselectorSfusion .e-list .liactivo > span > .e-icon, #EselectorSfusion .e-list .e-active > span > .e-icon, #EselectorSfusion .e-list .e-mhover > span > .e-icon {    
			background: {gradient1} none repeat scroll 0 0;
			color: white;
		}

		/*Fin Menú Flotante css*/





	Añadir al archivo main.css:
	
		/*Menú Flotante css*/

		#EselectorSfusion {
			clear: both;
		}

		#EselectorSfusion ul li a span.Eselectorico {
			background-position:left;
			background-repeat:no-repeat;
			font-size:75%;
			font-weight: bold;
			padding-left: 0px;
			/*padding-right: 5px;*/
			margin-bottom: 5px;		
			display: block;
			text-align: left;
			float: right; 
			width: 20px;
			height: 20px;
			margin-left: 5px;
			*margin-left: 2px;
			*padding-right: 0px;
			top: 2px;
		}

		#EselectorSfusion ul li a span.Eselectorico, #EselectorSfusion ul li a:visited span.Eselectorico {
			background: transparent;
			background-repeat: no-repeat;
			opacity:0.7;	
		}

		#EselectorSfusion ul li a:hover span.Eselectorico {
			background: transparent;
			background-repeat: no-repeat;
			opacity:1;	
		}

		#EselectorSfusion ul li.liactivo a span.Eselectorico, #EselectorSfusion ul li.liactivo a:visited span.Eselectorico {
			background: transparent;
			background-repeat: no-repeat;
			opacity:1;
		}

		#EselectorSfusion ul li.liactivo a:hover span.Eselectorico {
			background: transparent;
			background-repeat: no-repeat;
			opacity:1;
		}

		#EselectorSfusion > div > ul {
			 margin: 0 4px;
		 }

		 #EselectorSfusion > div > ul ul{
			 margin: 0 0 0 -2px;
		 }

		 /*MENU PRINCIPAL Syncfusion*/

		#EselectorSfusion .e-menu,.e-menu.e-horizontal > ul {
			border-radius: 5px;
			margin-top: -2px;
		}

		#EselectorSfusion .e-menu.e-horizontal > .e-list > a, #EselectorSfusion .e-menu > .e-list > a .e-icon, #EselectorSfusion .e-menu > .e-list > span > .e-icon {
			font-weight: bold;
		}

		/*#EselectorSfusion .e-menu.e-horizontal .e-mhover > a, */
		#EselectorSfusion .e-menu.e-horizontal > .liactivo > a, #EselectorSfusion .e-menu.e-horizontal > .e-active > a, #EselectorSfusion .e-menu.e-horizontal > .e-mhover > a,
		#EselectorSfusion .e-menu > .liactivo > a .e-icon, #EselectorSfusion .e-menu > .e-active > a .e-icon, #EselectorSfusion .e-menu > .e-mhover > a .e-icon, 
		#EselectorSfusion .e-menu > .liactivo > span > .e-icon, #EselectorSfusion .e-menu > .e-mhover > span > .e-icon {    
			
		}


		/*MENUS FLOTANTES*/
		#EselectorSfusion .e-list > ul {
			
		}

		 #EselectorSfusion .e-list > a, .e-list > a .e-icon, .e-list > span > .e-icon {
			font-weight: bold;
		}

		#EselectorSfusion .e-list .liactivo > a, #EselectorSfusion .e-list .e-active > a, #EselectorSfusion .e-list .e-mhover > a,
		#EselectorSfusion .e-list .liactivo > a .e-icon, #EselectorSfusion .e-list .e-active > a .e-icon, #EselectorSfusion .e-list .e-mhover > a .e-icon,
		#EselectorSfusion .e-list .liactivo > span > .e-icon, #EselectorSfusion .e-list .e-active > span > .e-icon, #EselectorSfusion .e-list .e-mhover > span > .e-icon {    
			
		}

		/*Fin Menú Syncfusion css*/


		
				
* Modificar el archivo main.css:

	Se debe buscar la reglar ".miespacio" e inhabilitar el tamaño fijo, la regla debe quedar asi:
	.miespacio {
		/*height: 318px;*/
	}

	
	
OTROS

* Los hotfolders antiguos (v.1 y v.2) pueden llegar a presentar algunos problemas (por ejemplo reindexación del fichero). Se recomienda actualizar a la versión 3.x de HotFolder.


=================================================================
|		    3.1 ------> 3.2		                        		|
=================================================================

* Se ha incluido un nuevo diseño para el menú “mi espacio”, para incluir este menú se debe copiar las siguientes reglas en el archivo “main.css” del tema que se desee incluir:

#Cpersonal ul li.liactivo a, #Cpersonal ul li.liactivo a:visited {	
	color: #FFFFFF;

	min-height: 20px;		
	_height: 20px;	
	margin: 0;		
	padding: 9px 0 0 12px;	
	display: block;		
	text-decoration: none;
	
}

#Cpersonal ul li a, #Cpersonal ul li a:visited {	
	 
	min-height: 20px;		
	_height: 20px;	
	margin: 0;		
	padding: 9px 0 0 12px;	
	display: block;		
	text-decoration: none;
	text-align:left;	
	font-size:75%;
	font-weight: bold;
	float: left;
	width: 140px;
}

Modificación del archivo "color-template.css":

/* Menu para la papelera */
#Cpersonal ul li a, #Cpersonal ul li a:visited {	
	color: {gradient1};
	background: {gradient1} url(images/Eselector_ulli_fondo.png) left top repeat-x;
}


=================================================================
|		    3.0 ------> 3.1		                        		|
=================================================================

- En los temas se deben colocar los siguientes archivos que vienen adjuntos en un zip llamado archive_css.zip:

		Images\docPrestado.png
		Images\Services_logo.png
		Images\Containers_logo.png
		Images\Servicetypes_logo.png
		Images\ContainerTypes_logo.png
		containers.css
		DocumentInArchive.css

=================================================================
|		    2.8 ------> 3.0		                        		|
=================================================================

- Se cambio la ubicacion del archivo de configuracion para la impresion de etiquetas ("printSettins.properties"), cuya ruta debe estar alojada en el archivo de configuracion "appSettings.config" de la siguiente forma (<add key="printConfig" value="~\Config\"/>) en caso tal de no estar o no existir el archivo printSettins.properties generara error.

=================================================================
|		    2.7.12 ------> 2.8                          		|
=================================================================

Esta versión de Abox utiliza el Mvc 4.0.0.1 que se actualiza automaticamente con el window, la actualización es la siguente:
http://support.microsoft.com/es-es/kb/2993928
En caso que el window no este actualizado se debe copiar en bin la dll que viene adjunta en la carpeta "Mvc 4.0.0.1".

Tras la actualización se debe:

* Realizar las siguientes modificaciones en Web.config:

	* En la etiqueta "runtime" deben quedar las siguientes versiones en las etiquetas:
		<dependentAssembly>
			<assemblyIdentity name="System.Web.Mvc" publicKeyToken="31bf3856ad364e35" culture="neutral" />
			<bindingRedirect oldVersion="0.0.0.0-4.0.0.1" newVersion="4.0.0.1" />
		</dependentAssembly>

	* En la etiqueta "compilation" cambian de versión las siguientes etiquetas:
		<add assembly="System.Web.Mvc, Version=4.0.0.1

=================================================================
|		    2.7.11 ------> 2.7.12                        		|
=================================================================
Tras la actualización se debe:

* Las busquedas guardadas ya no filtran por workflow - estado sino solo por workflow, si se tiene una busqueda guardada actualizar teniendo en cuenta este cambio ( puede ser incluyendo el tipo documental a la busqueda ).

Cambios para tener en cuenta:

* Anteriormente se mostraban todos los documentos esperados de expedientes, ahora solo se mostrarán los obligatorios con toda su cardinalidad y los no obligatorios uno por vez hasta completar su cardinalidad, es decir al momento de llenar un documento esperado aparecerá el siguiente. El contador de documentos dentro de expedientes ha quedado de la siguiente manera:
	P/M + Q donde,
	P = (Documentos en holders obligatorios) + (1 por cada documento en holders no obligatorios)
	M = (Suma de cardinalidad de holders obligatorios) + (1 por cada holder no obligatorio)
	Q = (Documentos libres) + (documentos en holders no obligatorios - 1)

* Se puede crear una carpeta llamada FileTypes en Content/Images para definir las imagenes de los documentos según su extensión.

* Consulte el archivo de ReleaseNotes para ver todos los cambios de esta versión.

--------------------------------------------------------------------------------------------------------------------
										MODIFICACIONES DE DESARROLLOS A MEDIDA
--------------------------------------------------------------------------------------------------------------------

- Si se está actualizando un proyecto para extender abox se debe añadir el siguiente archivo (y subversionarlos dependiendo el caso):
	- Content\Images\downloaded.gif

=================================================================
|		    2.7.9 ------> 2.7.11                        		|
=================================================================

Tras la actualización se debe:

* Si se esta actualizando desde una versión 2.7.5 o menor, recuerde que se deben incluir nuevas dlls (leer la parte de abajo 2.7.5 -> 2.7.6)

Opcional:

* Reindexar expedientes.
* Consulte el archivo de ReleaseNotes para ver los cambios de esta versión.

--------------------------------------------------------------------------------------------------------------------
										MODIFICACIONES DE DESARROLLOS A MEDIDA
--------------------------------------------------------------------------------------------------------------------

- Si se está actualizando un proyecto para extender abox se debe:
	- Referenciar las siguientes dlls (se encuentran en una carpeta llamada "Otras dlls") al proyecto Adapting.Web:
		- Owin.dll
		- Newtonsoft.Json.dll
		- Microsoft.Owin.Host.SystemWeb.dll
		- Microsoft.AspNet.SignalR.SystemWeb.dll
		- Microsoft.AspNet.SignalR.Owin.dll
		- Microsoft.AspNet.SignalR.Core.dll
		- AntiXSSLibrary.dll

	- Se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):
		- Areas\AboxReport\Views\AboxReports\ListFilter.cshtml

		- Areas\AboxReport\Views\AboxReportCategories\View.cshtml
		- Areas\AboxReport\Views\AboxReportCategories\List.cshtml
		- Areas\AboxReport\Views\AboxReportCategories\ListFilter.cshtml
		- Areas\AboxReport\Views\AboxReportCategories\Edit.cshtml

		- Areas\Network\Views\SavedSearchCategories\View.cshtml
		- Areas\Network\Views\SavedSearchCategories\List.cshtml
		- Areas\Network\Views\SavedSearchCategories\ListFilter.cshtml
		- Areas\Network\Views\SavedSearchCategories\Edit.cshtml

		- Areas\Network\Views\Organizations\OrganizationDataBaseLink.cshtml
		- Areas\Network\Views\Fields\OrganizationDataBaseLinkField.ascx
		- Areas\Document\Views\DocumentAnnexes\DocumentAnnexesGridInNew.ascx

		- Areas\Document\Views\Documents\ViewAndEditPdf.aspx
		- Areas\Document\Views\Documents\ChangeDocumentProperties.aspx
		- Areas\Document\Views\Documents\ViewPdf.aspx

		- Content\Javascript\adapting.extensions.fields.organizationDataBaseLink.js
		- Content\Javascript\adapting.extensions.fields.organizationDataBaseLinkForSearch.js
		- Content\Javascript\jquery.signalR-1.1.3.min.js

- Si se esta haciendo un importador a medida, se deben agregar dos parámetros al método Deserialize, estos dos parámetros son:
		int init = indica desde que elemento empieza la importación.
		int batchSize = indica el tamaño de cada lote.

	Nota: Para que la interfaz pida estos nuevos parámetros, el objeto que se importará deberá tener definido el atributo, IsAjaxImportable = true

	El método debe quedar así:
	public ImportResult Deserialize(Stream stream, bool overwrite, string importCode, int init, int batchSize)

=================================================================
|		    2.7.8 ------> 2.7.9                        		    |
=================================================================

Tras la actualización se debe:

* Modificación en las búsquedas avanzadas guardadas: Desde esta versión al buscar por metadatos buscables se filtra primero por esquema y no por tipo documental como se hacia anteriormente. ( Esto debe ser cambiado).

Opcional:

* Reindexar documentos.

* Consulte el archivo de ReleaseNotes para ver los cambios de esta versión.

--------------------------------------------------------------------------------------------------------------------
										MODIFICACIONES DE DESARROLLOS A MEDIDA
--------------------------------------------------------------------------------------------------------------------

- En el caso que se este sobreescribiendo los método que renderiza el árbol llamado RenderLocations o Render, se debe colocar un nuevo campo Booleano llamado "showOnlyEnabled". Este nuevo campo cuando este en "true" deshabilita los objetos del árbol que contengan un atributo booleano que se llame "Enabled" y que su valor sea false.
Por defecto debe enviarse en false.

Los métodos debe quedar así:

	public override MvcHtmlString Render(string browserName, string liClass, string ulClass, string controller, string action, HtmlHelper htmlHelper, bool showOnlyEnabled)

	protected override void RenderLocations(string browserName, string liClass, string ulClass, string controller, string action, IEnumerable<T> locations, bool root, HtmlHelper htmlHelper, int level, bool print, bool showOnlyEnabled)


--------------------------------------------------------------------------------------------------------------------
												MODIFICACIONES DE DISEÑO       
--------------------------------------------------------------------------------------------------------------------

Las siguientes reglas deben modificarse (si existen) o añadirse en el archivo “main.css” del tema que se este usando.

- Se ha agregado un buscador para la home del usuario:

#Ctextocontenido.Ctextocontenidohome #Busqueda {
    right: 2.6%;    
    top: 50px;    
    width: 46%;
    *width: 45.7%;
    text-align: right;
    *text-align: left;
}

#Ctextocontenido.Ctextocontenidohome #Busqueda input[type="text"], #Ctextocontenidohome #Busqueda input[type="password"] {
    width: 50%;
    *width: 50%;
    font-size:120%;
}

#Ctextocontenido.Ctextocontenidohome #vermasbusqueda{
    opacity:1;
    filter:alpha(opacity=100);        
    width: 25%;
    display: block;
    margin-top: 0px;
    *margin-top: -22px;
    float: right;
}

- Se ha reducido el tamaño de las cajas de los mensajes en la parte superior de la pantalla

div.info
{
    background:#D4F1FF url('../images/info.png') no-repeat scroll 18px center;
    border:1px solid #6FB3DD;
    *width: 80%;
}

div.success
{
    background:#D7F3BD url('../images/ok.png') no-repeat scroll 18px center;
    border:1px solid #9ABF85;
    *width: 80%;
}

div.warning
{
    background:#fdeea6 url('../images/alert.png') no-repeat scroll 18px center;
    border:1px solid #e0c687;
    *width: 80%;
}

div.error
{
    background:#FDC0C1 url('../images/error.png') no-repeat scroll 18px center;
    border:1px solid #E59D9E;
    *width: 80%;
}


=================================================================
|		    2.7.7 ------> 2.7.8                        		    |
=================================================================

Tras la actualización se debe:

* Si se esta actualizando desde una versión 2.7.5 o menor, recuerde que se deben incluir nuevas dlls (leer la parte de abajo 2.7.5 -> 2.7.6)

Opcional:

* Reindexar documentos.

* Consulte el archivo de ReleaseNotes para ver los cambios de esta versión.

--------------------------------------------------------------------------------------------------------------------
										MODIFICACIONES DE DESARROLLOS A MEDIDA
--------------------------------------------------------------------------------------------------------------------

Si se ha creado un exportador a medida:

- Se ha añadido un nuevo metodo a la interfaz IExportSerializer para realizar filtros adicionales.

        IEnumerable<object> Filter(IEnumerable<object> items);


Si el método no se usa se debe implementar de la siguiente forma:

        public IEnumerable<object> Filter(IEnumerable<object> items)
        {
            return items;
        }

=================================================================
|		    2.7.6 ------> 2.7.7                        		    |
=================================================================

Tras la actualización se debe:

* En esta versión se ha integrado el roleLink, por tal motivo se debe eliminar este metadato del directorio:
\htdocs\bin                          -   Adapting.RoleLinkMetadata.dll

* Si se esta actualizando desde una versión 2.7.5 o menor, recuerde que se deben incluir nuevas dlls (leer la parte de abajo 2.7.5 -> 2.7.6)

Opcional:

* Reindexar documentos.

* Consulte el archivo de ReleaseNotes para ver los cambios de esta versión.

--------------------------------------------------------------------------------------------------------------------
												MODIFICACIONES DE DISEÑO       
--------------------------------------------------------------------------------------------------------------------

* Se ha incluido un nuevo diseño para el menú “mi espacio”, para incluir este menú se debe copiar las siguientes reglas en el archivo “main.css” del tema que se desee incluir:

/* Menu mi espacio */
#label {
	float: left;
	padding: 10px;
	color: gray;
	font: bold 12px "Helvetica Neue", Arial, Helvetica, Geneva, sans-serif;
}

#wrap_menu {
	/*Menu mi espacio = display: inline-block;*/ display: none;
	background-color: #efefef;
	border: 1px solid silver;
	padding: 5px;
	-webkit-border-radius: 3px;
	-moz-border-radius: 3px;
	border-radius: 3px;
	float: right;
	position: absolute;
	right: 150px;
	top: 20px;
}

#custom{
	display: inline-block;
	float: left;
}
		#custom ul li{
			display: inline-block;
		}
			#custom ul li a{
				padding: 17px;
				display: block;
			}
				#custom ul li a.document{
					background: url(images/icn_misdocumentos.png) no-repeat center center;
				}
				
				#custom ul li a.document:hover{
					background: url(images/icn_misdocumentos.png) no-repeat center center;
				}
				
				
				#custom ul li a.casefolder{
					background: url(images/icn_misexpedientes.png) no-repeat center center;
				}
				
				#custom ul li a.casefolder:hover{
					background: url(images/icn_misexpedientes.png) no-repeat center center;
				}
				
				#custom ul li a.search{
					background: url(images/icn_misbusquedas.png) no-repeat center center;
				}
				
				#custom ul li a.search:hover{
					background: url(images/icn_misbusquedas.png) no-repeat center center;
				}
				
				#custom ul li a.task{
					background: url(images/icn_mistareas.png) no-repeat center center;
				}
				
				#custom ul li a.task:hover{
					background: url(images/icn_mistareas.png) no-repeat center center;
				}
				
				#custom ul li a.complete_task{
					background: url(images/icn_mistareasresueltas.png) no-repeat center center;
				}
				
				#custom ul li a.complete_task:hover{
					background: url(images/icn_mistareasresueltas.png) no-repeat center center;
				}
				
				#custom ul li a.all_task{
					background: url(images/icn_todaslastareas.png) no-repeat center center;
				}
				
				#custom ul li a.all_task:hover{
					background: url(images/icn_todaslastareas.png) no-repeat center center;
				}
				
				
						

#header{}

#footer{}


/* Tooltip_miespacio */

#tooltip_miespacio_msg {
	position:absolute;
	z-index:9999;
	letter-spacing: 0.6px;
	font: 11px "Helvetica Neue", Arial, Helvetica, Geneva, sans-serif;
	text-decoration: none;
}

#tooltip_miespacio_msg .tipHeader {
	height:8px;
}


#tooltip_miespacio_msg .tipBody {
	background-color: gray;
	color: white;
	padding: 10px;
	-webkit-border-radius: 3px;
	-moz-border-radius: 3px;
	border-radius: 3px;
}

#tooltip_miespacio_msg .tipFooter {
	height:8px;
}


Adicionalmente para activar o desactivar el menú, se debe hacer cambiando la siguiente propiedad de la regla #wrap_menu que se copio en la anterior instrucción:

/*Menu mi espacio = display: inline-block;*/ display: none;

Para activar debe quedar así:

display: inline-block;

Para ocultar debe quedar así:

display: none;



OPCIONALES:

* Adicionalmente en versiones anteriores se ha realizado una mejora para poder colocar iconos predeterminados a las carpetas dependiendo el tipo, abox poseé un tamaño por defecto para mostrar estas imagenes.
Si se desea en el explorador utilizar el mismo tamaño del icono original, se debe comentar la siguiente regla (puede quedar asi):

#Subcarpetas .imagensubcarpeta img{
	/*width: 35px;
	height: 35px;*/
}

=================================================================
|		    2.7.5 ------> 2.7.6                        		    |
=================================================================

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES       
--------------------------------------------------------------------------------------------------------------------

Tras la actualización a MVC4 se debe:
* Instalar MVC4 en el equipo (http://www.asp.net/mvc/mvc4) o si bien lo desea solo copiar las librerias (MVC4_libs.zip) adjuntas en la carpeta bin.

* Dentro de la carpeta Config modificar en el archivo AppSettings.xml, añadiendo la etiqueta:
  <add key="PreserveLoginUrl" value="true" />

* Modificar el archivo packages.config, añadiendo las siguientes etiquetas:
  <package id="AspNetMvc" version="4.0.20710.0" />
  <package id="elmah" version="1.2.0.1" />
  <package id="elmah.corelibrary" version="1.2" />
  <package id="Microsoft.AspNet.Mvc" version="4.0.20710.0" />
  <package id="Microsoft.AspNet.Razor" version="2.0.20710.0" />
  <package id="Microsoft.AspNet.WebPages" version="2.0.20710.0" />
  <package id="Microsoft.Web.Infrastructure" version="1.0.0.0" />
  <package id="MiniProfiler" version="1.3" />
  <package id="WebActivator" version="1.4.4" />


* Realizar las siguientes modificaciones en Web.config:

	* En la etiqueta "runtime" deben quedar las siguientes versiones en las etiquetas:
		<assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
		  <dependentAssembly>
			<assemblyIdentity name="NHibernate" publicKeyToken="aa95f207798dfdb4" />
			<bindingRedirect oldVersion="3.1.0.4000" newVersion="3.3.0.4000" />
		  </dependentAssembly>
		  <dependentAssembly>
			<assemblyIdentity name="System.Web.Mvc" publicKeyToken="31bf3856ad364e35" culture="neutral" />
			<bindingRedirect oldVersion="0.0.0.0-4.0.0.0" newVersion="4.0.0.0" />
		  </dependentAssembly>
		  <dependentAssembly>
			<assemblyIdentity name="System.Web.WebPages" publicKeyToken="31bf3856ad364e35" culture="neutral" />
			<bindingRedirect oldVersion="0.0.0.0-2.0.0.0" newVersion="2.0.0.0" />
		  </dependentAssembly>
		  <dependentAssembly>
			<assemblyIdentity name="Castle.Windsor" publicKeyToken="407dd0808d44fbdc" culture="neutral" />
			<bindingRedirect oldVersion="0.0.0.0-3.0.0.0" newVersion="3.0.0.0" />
		  </dependentAssembly>
		</assemblyBinding>

	* En la etiqueta "compilation" cambian de versión las siguientes etiquetas:
		<add assembly="System.Web.Mvc       por  Version=4.0.0.0
		<add assembly="System.Web.WebPages  por  Version=2.0.0.0
		<add assembly="System.Web.Helpers   por  Version=2.0.0.0



* Realizar las siguientes modificaciones en los archivos web.config dentro de la carpeta Areas y Views:
	* En la etiqueta "configSections" cambiar la version de las siguientes etiquetas
	<sectionGroup name="system.web.webPages.razor"   por Version=2.0.0.0
		  <section name="host"                       por Version=2.0.0.0
		  <section name="pages"                      por Version=2.0.0.0

	* En la etiqueta "system.web.webPages.razor" cambiar la version de la siguiente etiqueta
	<host factoryType="System.Web.Mvc.MvcWebRazorHostFactory, System.Web.Mvc      por   Version=4.0.0.0

	* En la etiqueta "pages" cambiar los siguientes atributos, en la version:
	pageParserFilterType="System.Web.Mvc.ViewTypeParserFilter, System.Web.Mvc   por     Version=4.0.0.0
	pageBaseType="System.Web.Mvc.ViewPage, System.Web.Mvc                       por     Version=4.0.0.0
	userControlBaseType="System.Web.Mvc.ViewUserControl, System.Web.Mvc         por     Version=4.0.0.0

	* En la etiqueta "controls" dentro de la etiqueta "pages" se debe reemplazar las versión de:
			<add assembly="System.Web.Mvc             por Version=4.0.0.0


* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

	 - Areas\Document\Views\CaseFolders\PopupCaseFolderHolders.aspx
	 - Areas\Document\Views\CaseFolders\PopupCaseFolderHolders.aspx.cs
	 - Areas\Document\Views\Documents\ViewAndEditPlainText.cshtml
	 - Areas\Document\Views\Documents\ViewPlainText.cshtml

	 - Views\Shared\_ViewAndEdit.cshtml
	 - Views\Shared\_ViewContent.cshtml

     - Content\Images\export_to_list.png
	 - Content\Javascript\adapting.common.search.listutils.js
	 - Content\Javascript\adapting.template.myspace.js
	 - Content\Javascript\adapting.extensions.popups.simplepopup.js

* Se ha modificado el Tema de Admin, reemplazar.
			
=================================================================
|		    2.7.4 ------> 2.7.5                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS      
--------------------------------------------------------------------------------------------------------------------

* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

     - Areas\Network\Views\Fields\ChangeFieldSchema.cshtml
     - Areas\Document\Views\Folders\ChangeFolderType.cshtml
     - Areas\Document\Views\Documents\PopupRebuildDocument.aspx

     - Content\Javascript\adapting.extensions.numberbox.js
     - Content\Javascript\jquery.qtip-1.0.0-rc3.min.js
     - Content\Javascript\adapting.extensions.additionalIdentificationInformationExpander.js
     - Content\Javascript\PopupRebuildDocumentLib.js
     - Content\Javascript\adapting.common.listutils.js

* Se ha modificado el Tema de Admin, reemplazar.

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES       
--------------------------------------------------------------------------------------------------------------------

* Se deben reindexar los documentos y las carpetas.

=================================================================
|		    2.7.3 ------> 2.7.4                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS      
--------------------------------------------------------------------------------------------------------------------

* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

	- Areas\Network\Views\Organizations\ChangeCurrentOrganizationType.aspx
	- Content\Css\adapting.ui.timepicker.css

* Se ha modificado el Tema de Admin, reemplazar.

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES       
--------------------------------------------------------------------------------------------------------------------

* Se deben reindexar los documentos y las carpetas.

=================================================================
|		    2.7.2 ------> 2.7.3                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS      
--------------------------------------------------------------------------------------------------------------------

* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

	- Content\Images\label_delete.png
	- Content\Images\label_old.png

	- Content\Javascript\adapting.network.popups.permissions.js
	- Content\Javascript\adapting.common.js
	- Content\Javascript\adapting.extensions.popups.folder-selection-with-filter.js

* Se ha modificado TinyMce, se puede eliminar la carpeta que se encuentra en Content\Javascript y colocar la nueva que viene en los ficheros.

=================================================================
|		    2.7.1 ------> 2.7.2                        		    |
=================================================================

--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS      
--------------------------------------------------------------------------------------------------------------------

* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

	- Areas\Network\Views\Forms\InvalidModel.cshtml

* Borrar el siguiente archivo:

	- Areas\Network\Views\Forms\Error.cshtml

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES       
--------------------------------------------------------------------------------------------------------------------

* Se tienen que copiar los archivos que estan en la carpeta libreria que viene con el actualizador y pegarla en htdocs\bin

* Se tiene que reindexar los documentos en las aplicaciones que tengan pocos documentos.

* Se tienen que modificar web.config y añadir los siguiente:

  <runtime>
    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
      <dependentAssembly>
        <assemblyIdentity name="System.Web.Mvc" publicKeyToken="31bf3856ad364e35"/>
        <bindingRedirect oldVersion="1.0.0.0-2.0.0.0" newVersion="3.0.0.0"/>
      </dependentAssembly>
      <dependentAssembly>
        <assemblyIdentity name="NHibernate" publicKeyToken="aa95f207798dfdb4"/>
        <bindingRedirect oldVersion="3.1.0.4000" newVersion="3.3.0.4000"/>
      </dependentAssembly>
      <dependentAssembly>
        <assemblyIdentity name="Castle.Windsor" publicKeyToken="407dd0808d44fbdc" culture="neutral"/>
        <bindingRedirect oldVersion="0.0.0.0-2.5.1.0" newVersion="3.0.0.0"/>
      </dependentAssembly>
      <dependentAssembly>
        <assemblyIdentity name="Castle.Windsor" publicKeyToken="407dd0808d44fbdc" culture="neutral"/>
        <bindingRedirect oldVersion="2.5.1.0" newVersion="3.0.0.0"/>
      </dependentAssembly>
    </assemblyBinding>
  </runtime>

* Se debe modificar el archivo Hibernate.config.xml y eliminar la siguiente linea:
<property name="use_outer_join">true</property>

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES (ADICIONAL EXTENDIENDO ABOX)
--------------------------------------------------------------------------------------------------------------------

* Si hay proyectos de test en app.config tambien se tiene q añadir o remplazar con esto:

  <runtime>
    <assemblyBinding xmlns="urn:schemas-microsoft-com:asm.v1">
      <dependentAssembly>
        <assemblyIdentity name="NHibernate" publicKeyToken="aa95f207798dfdb4"/>
        <bindingRedirect oldVersion="3.1.0.4000" newVersion="3.3.0.4000"/>
      </dependentAssembly>
    </assemblyBinding>
  </runtime>

En los proyectos de extensión en los que existan nuevas entidades y esas entidades tengan una relación many-to-many se tiene que revisar el mapeo y ponerle el nombre de la tabla que define la relación p ej. en UserMap.cs la relación con las organizaciones quedo asi:

HasManyToMany(x => x.Organizations).Table("UsersOrganizations").ParentKeyColumn("userId").ChildKeyColumn("organizationId").Not.Inverse();
También es obligatorio que todas las propiedades de las entidades sean públicas y virtuales. Si existe algún Set o Get privado en alguna propiedad de una entidad y esa propiedad está mapeada se tiene eliminar el private

IMPLEMENTACIONES
- Si tiene modulos con nuevos contenidos se tienen que crear un nuevo repositorio por cada contenido en el cual se defina las propiedades que se van a usar para mostrar y ordenar los listados. Por ejemplo en las paginas web se ha creado el siguiente repositorio.

    public class NHWebPagesRepository : NHContentRepository<WebPage>
    {
        public NHWebPagesRepository(IRepository<Role> roleRepository, IRepository<AclCacheEntry> aclCacheEntryRepository) : base(roleRepository, aclCacheEntryRepository)
        {
            projectionProperties = Projections.ProjectionList();

            projectionProperties.Add(Projections.Property<WebPage>(x => x.Id).As("Id"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.EntityType).As("EntityType"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.IsArchived).As("IsArchived"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Name).As("Name"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Parent).As("Parent"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Title).As("Title"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.Code).As("Code"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.DateCreated).As("DateCreated"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.DateModified).As("DateModified"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.WorkflowState).As("WorkflowState"));
            projectionProperties.Add(Projections.Property<WebPage>(x => x.IsArchived).As("IsArchived"));
        }
    }
Donde projectionProperties contiene todas las propiedades q se pueden usar para mostar u ordenar un listado de paginas web.

Tambien se tienen que registrar los repositorios de los contenidos de la siguiente forma:

    [Registrar]
    public class RepositoriesRegistar : IRegistrar
    {
        [Import]
        public IWindsorContainer Container { get; set; }

        /// <summary>
        /// Registra esta instancia. Los elementos importados deberían estar disponibles en este punto.
        /// </summary>
        public void Register()
        {
            Container.Register(Component.For(typeof(IContentRepository<Article>)).ImplementedBy(typeof(NHArticleRepository)));
            Container.Register(Component.For(typeof(IContentRepository<WebPage>)).ImplementedBy(typeof(NHWebPagesRepository)));

        }
    }

=================================================================
|		    2.7.0 ------> 2.7.1                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS      
--------------------------------------------------------------------------------------------------------------------

* Si se esta desarrollando se deben añadir los siguientes archivos nuevos (y subversionarlos dependiendo el caso):

	- Areas\Document\Views\Documents\ViewImg.aspx

	- Content\Javascript\GlobalHtmlFunctions.js

	- Areas\Document\Views\DocumentTools\RebuildIndexes.cshtml
	- Areas\Document\Views\DocumentTools

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES       
--------------------------------------------------------------------------------------------------------------------

* Se tiene que volver a indexar todos los documentos que tengan un guion en el código del tipo documental, para reindexar los documentos se debe ejecutar la siguiente ruta:
[url_abox]/Document/DocumentTools/RebuildIndexesForSpecialEntityTypes
* Se le tiene que dar permiso de escritura a la carpeta Themes a los usuarios IUSR y IIS_IUSRS.


=================================================================
|		    2.6.6 ------> 2.7.0                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS   
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)     
--------------------------------------------------------------------------------------------------------------------
* Tras pasar el actualizador automático, hay que añadir al subversión y al proyecto los siguientes ficheros:
   
   - Areas/Document/Views/Documents/FormMetadata.cshtml
   - Areas/Document/Views/Documents/Render.cshtml
   - Areas/Document/Views/Documents/RenderList.cshtml
   - Areas/Document/Views/Documents/ViewAndEditImage.aspx

   - Areas/Document/Views/DocumentTypes/ListTemplates.cshtml

   - Areas/Document/Views/Shared/SubCaseFolderList.ascx

   - Areas/Network/Views/DataImporter/MasterListList.ascx

   - Areas/Network/Views/Downloads/AddImage.cshtml
   - Areas/Network/Views/Downloads/RenderList.cshtml

   - Areas/Network/Views/Fields/AdvancedDateField.ascx

   - Todo el contenido de: Areas/Network/Views/FormFields
   - Todo el contenido de: Areas/Network/Views/Forms

   - Areas/Network/Views/Workflow/ResetWorkflow.cshtml

   - Areas/News/Views/WebPageCategoryPermissions/View.cshtml

   - Areas/Web.config

   -Todo el contenido de: Content/Components

   - Content/Images
			* bullet_arrow_bottom_white.png
			* bullet_arrow_down_white.png
			* bullot_arrow_top_white.png
			* bullot_arrw_up_white.png
			* Error500.gif
			* ico_cunyo_in.png
			* ico_cunyo_out.png
			* label.png
			* organizations_16x16.png
			* roles_16x16.png
			* user.png
			* mycasefolders_logo.png
			* mydrafts_logo.png
			* myfolders_logo.png
			* mylastnewsfolder_logo.png
			* mysearch_logo.png

  - Content/Javascript
			* DownloadsFunctions.js
			*  GalleryFunctions.js
			* jquery-ui-1.8.20.custom.min.js
			* RenderFunctions.js

 - Content/ TinyMce
			* Todo el contenido de plugins
			* Todo el contenido de Themes

 - Content/Xsd/formAction.xsd
 - Content/Xsd/workflow.xsd
 

--------------------------------------------------------------------------------------------------------------------
										              DISEÑO
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)     
--------------------------------------------------------------------------------------------------------------------
* Copiar a todos los temas personalizados la css update-2-7.css que se proporciona en la carpeta Themes del actualizador

* Copiar la carpeta Admin de la carpeta Themes que proporciona el actualizador, a la carpeta Themes del proyecto que se está actualizando.	

--------------------------------------------------------------------------------------------------------------------
												MENUS    
--------------------------------------------------------------------------------------------------------------------
* Si todavía se conservan, se deben borrar los menús de los Formularios. (Document/Formularios e hijas)

* Si se usaban los formularios,  se debe crear una nueva entrada de menú que se debe enlazar a: Core/Forms/List

--------------------------------------------------------------------------------------------------------------------
										   OTRAS MODIFICACIONES
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)       
--------------------------------------------------------------------------------------------------------------------

* IMPORTANTE antes de realizar la actualización. Si el proyecto a actualizar está usando formularios para crear documentos, se debe realizar estas indicaciones antes de proceder con la actualización:
	1. Ver qué plantilla estaba usando el formulario (apuntar código)
	2. Ver el tipo documental que estaba usando el formulario (apuntar código)
	3. Ver la carpeta por defecto que estaba usando el formulario (apuntar código)
	4. Crear un archivo de configuración, según indicaciones del manual (F. Gestión de formularios/Acciones de producto/ CreateDocument), indicando los parámetros anteriormente indicados 
	5. Actualizar
	6. Asignarle el xml de configuración correspondiente a cada formulario
	7. Renderizar el formulario, siguiendo instrucciones del manual (F. Gestión de formularios/Renderizado de formularios)

* Añadir a la carpeta Data/Templates, el archivo 1c490e47-efdd-4da9-9327-125047988225_Basic_List_Downloads.html proporcionado en la carpeta Templates de actualizador
* Añadir a la carpeta Data/Templates, el archivo a817a3fa-94b7-4b8e-90ac-50d347044e40_Basic_Details_Downloads.html proporcionado en la carpeta Templates de actualizador
* Añadir a la carpeta Data/Templates, el archivo 957b6c2b-f64a-4af3-a08c-a9cd7cff5112_Basic_List_Documents.html proporcionado en la carpeta Templates de actualizador
* Añadir a la carpeta Data/Templates, el archivo e6f6f5ce-ab8f-4f8b-8d34-49068ff1d5b3_Basic_DetailList_Documents.html proporcionado en la carpeta Templates de actualizador
* Añadir a la carpeta Data/Templates, el archivo a15d9c83-c1c8-468d-8e86-fff9dee79025_Basic_Document_Template.html proporcionado en la carpeta Templates de actualizador

* Sustituir, en la carpeta Data/Templates, el archivo b3f12073-105b-42a2-ad0d-40177715b9a2_DocumentPresentationTemplate.html proporcionado en la carpeta Templates de actualizador

* Las etiquetas de las propiedades básicas de los documentos, pasan a ser en minúsculas, para mantener la compatibilidad con el manual, que indica que siempre tienen que están en minúsculas. Revisar todas las plantillas de documentos (la básica del mailing, ya ha sido cambiada en el punto anterior)

* Los métodos FilterButtons y FilterLinks de la clase ArticlePresentationKeyword, pasan a ser de la clase ListPresentationKeyword.

* Los métodos GetDocumentCommonOperations (DocumentsController), GetWebPageCommonOperations (WebPagesController), GetArticlesCommonOperations (ArticlesController), añaden el parámetro userToLogIn, que es el userName del usuario registrado. Si se utilizan esos métodos, hay que añadirlo.

* IAuthenticationService cambia su namespace de Adapting.Network.Services a Adapting.Core.Application

* El evento BeforeSavingForm pasa a ser de DocumentService a FormService

* El evento AfterSavingForm pasa de ser de DocumentService a FormService

* Se han quitado del constructor del DocumentService los repositorios formRepository, formFieldRepository, formEntryRepository. 

* Se elimina la vista parcial ListFilter de Articles. Si se utiliza, sustituir por el siguiente helper --> Html.RenderArticleFilter((ArticleFilter)Model.Filter, Model.BaseUrl)

* Se elimina la vista parcial ListFilter de documents, Si se utiliza, sustituir por el siguiente helper --> Html.RenderArticleFilter((ArticleFilter)Model.Filter, Model.BaseUrl)

* Se elimina la vista parcial ListFilter de Downloads, Si se utiliza, sustituir por el siguiente helper --> Html.RenderDownloadFilesFilter((DownloadsFilter)Model.Filter, Model.BaseUrl)

* En las áreas a medida se debe eliminar el fichero Web.Config contenido dentro de la carpeta Views (fichero de configuración del motor de vistas razor), pues a partir de esta versión todas las areas utilizan el mismo fichero que está en la raíz de la carpeta Areas.

* Se ha añadido un tercer parámetro más a OnMultipleDelete, ref string messageType. Todo controlador que lo sobreescriba, debe añadirlo. No se ha podido mantener la compatibilidad hacia atrás, por problemas técnicos.

* Se han añadido en la interfaz IContentPresentation dos nuevos métodos, FilterPresentation el cual renderiza el filtro en un listado, y ListPresentation que renderiza el grid en un listado

* Añadido al archivo appSettings.config, el siguiente parámetro:
	<add key="aspnet:MaxHttpCollectionKeys" value="2001" />

* Desaparecen las clases DocumentWorkflowContext y CaseFolderWorkflowContext, tal y como se fue avisando en versiones anteriores. 
  Se sustituye por WorkflowContextBase, y hay que hacer un cast del contenido:

		var casefolder = context.Content as CaseFolder;

  En los tests se puede reemplazar por:
   
   var context = new WorkflowContextBase("Pending", string.Empty, string.Empty, null)
                {
                    Comments = new CultureString("es-ES", string.Empty),
                    Content = caseFolder
                };

* Si se crean carpetas a medida, hay que tener en cuenta que el campo descripción ha pasado a ser un CultureString. 
Hay que adecuar la programación a este hecho (Description = new CultureString("es-ES", "Carpeta de..")).

* Si se desea, las vistas personalizadas (archivos .custom) se pueden poner a partir de esta versión en el tema para evitar volver a reemplazarlas en futuras actualizaciones,
 ya que el actualizador no los modifica.

 * Desaparece el campo Refecence de ListElements. Sustituirlo por Code

 *Si se estaba utilizando la propiedad Menu.Hidden desde algún plugin sustituirlo por !menu.ViewRoles.Any()

=================================================================
|		    2.6.4 ------> 2.6.5                        		    |
=================================================================
--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)      
--------------------------------------------------------------------------------------------------------------------

- Si se tienen implementados metadatos a medida, se debe verificar si el valor que se va a mostrar es diferente de Null en la función ViewData

- Se han añadido los siguientes eventos en abox:
	ContentService.BeforeShowFormRelatedActions
    ContentService.BeforeShowListDropDownActions
	
	Utilizados para añadir/eliminar acciones relacionadas y acciones del combo, en las siguientes entidades:
	
	Browser
	Documentos
	Carpetas
	Expedientes
	Noticias
	Páginas web
	Categorías de noticias
	Tareas
	Usuarios
	Organizaciones
	Roles

	Más info, en la página del manual de develpment Tutorial Modificar las acciones, que se encuentar en pluggins




=================================================================
|		    2.6.3 ------> 2.6.4                        		    |
=================================================================

--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN FICHEROS MODIFICADOS (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------
1. Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
		- src\Adapting.Web\Areas\Document\Views\Shared\SubCaseFolderList.ascx


--------------------------------------------------------------------------------------------------------------------
											DISEÑO
	(OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                  DEL MANUAL DE ACTUALIZACIÓN)   
--------------------------------------------------------------------------------------------------------------------

- Añadido en adminBlue, para que si en la pagina del explorador no se muestra el explorador de la izquierda, no se vea un espacio en blanco

#Ctextocontenido.explorador-expanded {	
	font-size:75%;	
	margin: 5px auto auto -5px;		
	padding:5px 5px 10px 5px;
	overflow: hidden;	
	float: left;	
	background: #C6E0F0 url(images/Ctextocontenido-explorador_fondo.gif) repeat-x scroll 0 -7px;	
}


--------------------------------------------------------------------------------------------------------------------
										        OTRAS MODIFICACIONES
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)   
--------------------------------------------------------------------------------------------------------------------

- En la siguiente línea del web.config dejar el número de versión a 1.1.0.0, este número se mantendrá para todas las actualizaciones.

<add name="xmlRpcExtension" type="Adapting.Common.XmlRpc.XmlRpcEndpointBehaviorSection, Adapting.Common.XmlRpc, Version=1.1.0.0, Culture=neutral, PublicKeyToken=null"/>

- Se ha eliminado el parámetro IList<ContentPermission> basePermissions de la función RebuildPermissionCache. 
No se marca como obsoleto adrede, puesto que no sirve para nada, y sería mantener ruido.

- Si se guarda algún File con padre en alguna programación a medida, ya no es necesario reconstruirle la cache. 
Por lo que si está, eliminar REbuilPermissionCache después de guardar files con padre

- Se ha eliminado la propiedad Allow y PermissionName de la clase ContentPermission. Pero se ha añadido las propiedades
ViewPermission, EditPermission y DeletePermission. La equivalencia es la siguiente:

	PermissionName="View" , Allow= true ---> ViewPermision=true
	PermissionName="View" , Allow= false ---> ViewPermision=false
	
	PermissionName="Edit" , Allow= true ---> EditPermision=true
	PermissionName="Edit" , Allow= false ---> EditPermision=false
	
	PermissionName="Delete" , Allow= true ---> DeletePermision=true
	PermissionName="Delete" , Allow= false ---> DeletePermision=false

	Como se observa, de tres entradas en la tabla ContentPermission, con este cambio de estructura, cada duplo de contenido y rol pasa a tener una.

	Si se tiene una asignación de permisos del estilo:

	 staticPermission = new ContentPermission
					{
						Allow = allowed,
						PermissionName = actionName,
						Role = role,
						StaticContent = content
					};

	Habría que hacer:

	 var permissionName =
                    (ContentPermissionType) Enum.Parse(typeof (ContentPermissionType), actionName, true);

                switch (permissionName)
                {
                    case ContentPermissionType.Delete:
                        newstaticPermission = new ContentPermission
                                                  {
                                                      DeletePermission = allowed,
                                                      Role = role,
                                                      StaticContent = content
                                                  };
                        break;
                    case ContentPermissionType.Edit:
                        newstaticPermission = new ContentPermission
                                                  {
                                                      EditPermission = allowed,
                                                      Role = role,
                                                      StaticContent = content
                                                  };
                        break;
                    default:
                        newstaticPermission = new ContentPermission
                                                  {
                                                      ViewPermission = allowed,
                                                      Role = role,
                                                      StaticContent = content
                                                  };
                        break;

                }



- authorizationService.GetStaticPermission ha sufrido varios cambios, 
		1. Ya no devuelve INodePermission, sino StaticPermissionCollection
		2. Se ha eliminado el parámetro actionName, porque ya no hace falta. Consultando ViewPermission, EditPermission y DeletePermission, se sabe si dispone o no del permiso para esa acción.

- authorizationService.SetStaticPermission(bool view, bool edit, bool delete, StaticContent content, Role role)
	Elimina sus parámetros actionName y allow, y los cambia por view, edit y delete

=================================================================
|		    2.6.2 ------> 2.6.3                        		    |
=================================================================

--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN FICHEROS MODIFICADOS (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------
1. Borrar los siguientes archivos:
	-\Content\Javascript\ui.datepicker-en-US.js
	-\Content\Javascript\ui.datepicker-en-GB.js
	
	Si se está actualizando un proyecto para extender abox:
		-Para borrarlos, hay que borralos físicamente, excluirlos del proyecto, y finalmente eliminarlos del proyecto
	Si se está actualizando una instalación pura de abox:
		- Borrarlos físicamente de las carpetas

2. Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
		- Content\Javascript\ui.timepicker-es.js
		- Content\Javascript\ui.timepicker-en.js
		- Content\Javascript\ui.timepicker-de.js
		- Content\Javascript\ui.datepicker-en.js



--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES
        (OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES (SI LOS HUBIERA) 
                                            DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------

- Eliminada la clase OrganizationListTreeView. En el caso de usarla, sustituirla por Organization donde aparezca

- Eliminada la propiedad ParentsOrganizations de la entidad Organizations, puesto que no se utiliza para nada.

- A la función RebuildPermissionCache, se le ha quitado los parámetros bool recursive, bool rebuildToNotCachedContents, bool firstlevel, 
que ya no sirven de nada. Se deben quitar todos los parámetros boleanos que haya en la llamada de la función.
No se ha hecho compatible ADREDE, para no liar las llamadas en un futuro. Es mejor borrar los parámetros, que tener parámetros que no 
se usan para nada.

=================================================================
|		    2.6.1 ------> 2.6.2                           		|
=================================================================

--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES
(OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------

- Se ha añadido la entidad Template, que controla los permisos de las plantillas. (Anteriormente las plantillas hacían caso a la entidad formulario).
Por defecto, el actualizador le pone permisos de Ver, Editar, Crear y Borrar al rol admin. Ojo si se tiene algún rol que 
pudiera hacer esas acciones, se deberán poner permisos.


=================================================================
|		    2.6.0 ------> 2.6.1                           		|
=================================================================

--------------------------------------------------------------------------------------------------------------------
												FICHEROS MODIFICADOS
(OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN FICHEROS MODIFICADOS DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------
- Sustituir la carpeta scripts del proyecto, por la carpeta scripts que viene en el actualizador. OJO si hay scripts a medida, no borrarlos.


--------------------------------------------------------------------------------------------------------------------
												OTRAS MODIFICACIONES
(OJO, SE DEBEN REALIZAR PRIMERO LOS PASOS INDICADOS EN LA SECCIÓN OTRAS MODIFICACIONES DEL MANUAL DE ACTUALIZACIÓN)
--------------------------------------------------------------------------------------------------------------------
- Se ha marcado DocumentService.SaveDocument(Document document) como método obsoleto. Este método funciona, pero se debe utilizar 
el nuevo método DocumentService.SaveDocument(Document document, bool rebuildHierarchie). El segundo parámetro indica si se debe reconstruir la 
jerarquía y los permisos del documento. Esto sólo debe hacerse, si el padre del documento ha cambiado.
Es decir:
DocumentService.SaveDocument(Document document) = DocumentService.SaveDocument(document, false) --> Guarda el documento, pero no reconstruye los permisos y la jerarquía si el padre ha cambiado.
Sirve sólo para dar de alta nuevos documentos o hacer updates de documentos cuyo padre NO ha cambiado.

Todos los procesos que guarde un documento y después de haberlo movido, tendrán que utilizar la función
DocumentService.SaveDocument(document, true), y borrar la función que reconstruye los permisos (RebuildPermissionCache), 
puesto que ésto se hace ya automáticamente.

- Lo anteriormente descrito, se ha realizado también en los siguientes métodos:
		. NewsService.SaveArticle
		. WebManagerService.SaveWebPage
		. FileService.SaveFileCategory 
		. FileService.SavedownloadFile
		. DocumentService.SaveCaseFolder (por un error, el método en este caso, sólo existe con 2 parámetros, si hay alguno en el proyecto, decidir si es necesario o no reconstruir la cache y la jerarquía)
		. DocumentService.SaveFolder
 Por lo que se debe aplicar la misma lógica con estos métodos.

 - Se ha eliminado ThemeRepository del constructor de DocumentService.

 - Cambiado el constructor de Mailing Service, se ha sustituido:
		. IRepository<Mailing> por IContentRepository<Mailing>

 - Cambiado el constructor de FileService, se ha sustituido: 
		. IRepository<DownloadFile> por IContentRepository<DownloadFile>
		. IR<StaticContentCategory> por IContentRepository<StaticContentCategory>

 - Cambiado constructor UserService, se ha sustituido: 
		. IRepository<Contact> por IContentRepository<Contact>
		. IRepository<UserContent> por IContentRepository<UserContent>;

 - Cambiado constructor NewsService, se ha sustituido:
		. IRepository<StaticContentCategory> por IContentRepository<StaticContentCategory>

 - Cambiado constructor WebManagerService, se ha sustituido:
		. IRepository<StaticContentCategory> por IContentRepository<StaticContentCategory>
		. IRepository<WebPage> por IContentRepository<WebPage>

 - Cambiado constructor ContentService, se ha sustituido:
		. IRepository<File> por IContentRepository<File>

 - Si en algún desarrollo a medida, se está usando authorizationService.DeletePermissionCache(sc) al borrar cualquier StaticContent,
 en esta versión, abox ya lo hace automáticamente, por lo que se debería borrar.


=================================================================
|		    2.5.5 ------> 2.6.0                           		|
=================================================================

FICHEROS MODIFICADOS

1. En este cambio de versión, no se va a proporcionar el fichero FicherosModificados_versionAntigua_versionNueva.txt. Se pasan todas las vistas de abox.

2. Copiar el contenido de todas las carpetas finales de FicherosModificados/.../ del zip, en la carpeta corresponiente del proyecto (No borrar los .CUSTOM, que se tendrán en cuenta en el apartado siguiente del manual)
	Borrar los siguientes archivos:
		- Areas/News/Views/Articles/PostComment
		
	Si se está actualizando un proyecto para extender abox:
		-Para borrarlos, hay que borralos físicamente, excluirlos del proyecto, y finalmente eliminarlos del proyecto
	Si se está actualizando una instalación pura de abox:
		- Borrarlos físicamente de las carpetas
	
	
	Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
			-Areas/Documents/Views/Browser/CaseFolderHolderSelector
			-Areas/Documents/Views/CaseFolderTypes/PopupCaseFolderTypeSelectionMultipleTransition
			-Areas/Documents/Views/Documents/ViewFlash
			-Areas/Documents/View/DocumentTypes/PopupDocumentTypeSelectionMultipleTransition
			-Areas/Documents/View/Forms/ListTemplates.cshtml

			-Areas/Network/Views/Account/CancelMailingSuscription.cshtml
			-Areas/Network/Views/Banners/Edit
			-Areas/Network/Views/Banners/List
			-Areas/Network/Views/Banners/ListFilter
			-Areas/Network/Views/Banners/ShowFiles
			-Areas/Network/Views/Banners/View
			-Areas/Network/Views/BannerFiles/Edit
			-Areas/Network/Views/BannerFiles/List
			-Areas/Network/Views/BannerFiles/View
			-Areas/Network/Views/Downloads/MultipleFilePopup
			-Areas/Network/Views/Downloads/MultipleImagePopup

			-Areas/Network/Views/Fields/CasefolderField
			-Areas/Network/Views/Fields/DocumentField
			-Areas/Network/Views/Fields/FolderField
			-Areas/Network/Views/Fields/UserField
			-Areas/Network/Views/Schemas/PopupSingleSchema.aspx

			-Areas/Network/Views/Shared

			-Areas/Network/Views/Templates/PopupTemplate.aspx

			-Areas/Network/Views/Workflow/ArticleFilter
			-Areas/Network/Views/Workflow/CaseFolderFilter
			-Areas/Network/Views/Workflow/DocumentFilter
			-Areas/Network/Views/Workflow/MultipleTransitionSummary
			-Areas/Network/Views/Workflow/WebPageFilter

			-Areas/News/Views/ArticleHistory
			-Areas/News/Views/Articles/RenderList.cshtml

			-Areas/News/Views/WebPageCategories
			-Areas/News/Views/WebPageHistory

			-Content/FancyBox

			-Content/Javascript/fancyboxLib.js
			-Content/Javascript/PopupFiles.js
			-Content/Javascript/PopupTemplates.js
			-Content/Javascript/swfobject.js

			-Content/Css/Images

			-Content/Css/black.css
			-Content/Css/blue.css
			-Content/Css/green.css
			-Content/Css/grey.css
			-Content/Css/jquery-ui-1.8.custom.css
			-Content/Css/main.css
			-Content/Css/orange.css
			-Content/Css/template.css

			-Views/Shared/InternalServerError
			-Views/Shared/NotFound
			-Views/Shared/PostComment
			-Views/Shared/ViewFlash

DISEÑO	
1. Se ha añadido en la carpeta Image de cada tema, 3 imágenes nuevas:
	tab-content_caption_fondo_error.gif
	tab-content_caption_despliega_fondo_error.gif
	tab-content_caption_despliega_hover_fondo_error.gif


2. Se han cambiado los siguientes estilos:
	/* POPUP VISTA PREVIA PAGINA WEB */
	#Cvistapagina{
		float: right;
		width:62%; 
		font-size: 140%; 
		border: 1px solid #7FBADE; 
		padding-bottom: 10px;
	}

	#Cvistalistado{
		float: left; 
		width:33%; 
		margin-right:4%
	}

POR:
	/* POPUP VISTA PREVIA PAGINA WEB */
	#Cvistapagina{
		float: right;
		width:50%; 
		font-size: 140%; 
		border: 1px solid #7FBADE; 
		padding-bottom: 10px;
	}

	#Cvistalistado{
		float: left; 
		width:45%; 
		margin-right:4%;
	}


3. Se han añadido los siguientes estilos. La base es de AdminBlue, si se necesitan ajustes, los debe hacer diseño: 
 A: Para que el caption del nombre del esquema salga en rojo, si tiene algún metadato que no pasa la validación:
	.tab-content .grid .CompulsoryCaption {
		background: url("images/tab-content_caption_fondo_error.gif") repeat-x scroll left top transparent;
		border: 1px solid #FF0000;
		color: #FF0000;
	}

	.tab-content .grid .CompulsoryCaption  a.despliega,.tab-content .grid .CompulsoryCaption  a.despliega:hover, .tab-content .grid  .CompulsoryCaption a.despliega:visited
	{
		background: transparent url(images/tab-content_caption_despliega_fondo_error.gif) 1px top no-repeat;
	}

	.tab-content .grid .CompulsoryCaption a.desplegado,.tab-content .grid .CompulsoryCaption a.desplegado:visited, .tab-content .grid .CompulsoryCaption a.desplegado:hover {
		background: transparent url(images/tab-content_caption_despliega_hover_fondo_error.gif) 1px top no-repeat;
	}	
	
	
 B: Para los comentarios del facebook:
	/* comentarios facebook */

	#post_comment{
	background-color:#edeff4;
	padding:10px;

	}

	.presentationComments{
	margin-left:32px;
	margin-right:5px;
	margin-bottom:5px;

	}
	ul.presentationComments  {
	margin-left:32px;
	margin-right:5px;
	margin-bottom:5px;

	}
	ul li.presentationComment {

		list-style-type: none;
	}
	ul li.presentationComment img {

		width:32px; 
		margin-right:15px;
	}
	.userName{
		color: #333;
		margin-right:15px;
		font-weight:bold;
	}
	.Comment{
		
		margin-right:15px;
		font-weight:normal;
		font-style: italic;
	}
	.Date{
		color: #333;
		margin-right:15px;
	  font-size:85%;
		
	}
	#form_comment{
	margin-left:47px;
	margin-right:5px;
	margin-bottom:5px;

	}
	
 C: Para el formulario de contacto:
	input.contactName {
		BORDER-RIGHT: #d6d3d3 1px solid;
		BORDER-TOP: #d6d3d3 1px solid;
		PADDING-LEFT: 30px;
		FONT-SIZE: 14px;
		MARGIN-BOTTOM: 3px;
		BORDER-LEFT: #d6d3d3 1px solid;
		WIDTH: 220px;
		PADDING-TOP: 6px;
		BORDER-BOTTOM: #d6d3d3 1px solid;
		HEIGHT: 20px;
		background-color: #f8f7f6;
		background-image: url(Images/comment-author.gif);
		background-repeat: no-repeat;
		background-position: 7px 7px;	
	}
	input.contactEmail {
		BORDER-RIGHT: #d6d3d3 1px solid;
		BORDER-TOP: #d6d3d3 1px solid;
		PADDING-LEFT: 30px;
		FONT-SIZE: 14px;
		MARGIN-BOTTOM: 3px;
		BORDER-LEFT: #d6d3d3 1px solid;
		WIDTH: 220px;
		PADDING-TOP: 6px;
		BORDER-BOTTOM: #d6d3d3 1px solid;
		HEIGHT: 20px;
		background-color: #f8f7f6;
		background-image: url(Images/comment-email.gif);
		background-repeat: no-repeat;
		background-position: 7px 7px;	
	}
	input.contactSubject {
		BORDER-RIGHT: #d6d3d3 1px solid;
		BORDER-TOP: #d6d3d3 1px solid;
		PADDING-LEFT: 30px;
		FONT-SIZE: 14px;
		MARGIN-BOTTOM: 3px;
		BORDER-LEFT: #d6d3d3 1px solid;
		WIDTH: 220px;
		PADDING-TOP: 6px;
		BORDER-BOTTOM: #d6d3d3 1px solid;
		HEIGHT: 20px;
		background-color: #f8f7f6;
		background-image: url(Images/comment-website.gif);
		background-repeat: no-repeat;
		background-position: 7px 7px;	
	}
	textarea#body {
		BORDER-RIGHT: #d6d3d3 1px solid;
		BORDER-TOP: #d6d3d3 1px solid;
		PADDING-LEFT: 30px;
		FONT-SIZE: 14px;
		MARGIN-BOTTOM: 3px;
		BORDER-LEFT: #d6d3d3 1px solid;
		WIDTH: 420px;
		PADDING-TOP: 6px;
		BORDER-BOTTOM: #d6d3d3 1px solid;
		background-color: #f8f7f6;
		background-image: url(Images/comment-website.gif);
		background-repeat: no-repeat;
		background-position: 7px 7px;	
	}
	
 D: Para el cajetín del login:
	/* Login */
	#LoginBox {
		font-size:60%;
		border: 1px solid #999;
		width:145px;
		margin:17px 0 0 5px;
	}
	#LoginBox input {
		width:80px;
	}
	#LoginBox input#rememberMe {
		width:10px;
		border:none;
	}
	#LoginBox table tbody tr td {
		height:20px;
	}


OTRAS MODIFICACIONES
1. En la versión 2.6.0, a las plantillas, se le han asignado una entidad que les representa. El actualizador no tiene manera de saber a que entidad representan. 
Por eso, se han puesto por defecto que todas pertenezcan a noticias, pero esto no es correcto. Se debe ir al listado de plantillas, y poner a cada una
la entidad a la que representa. OJO, es importante, sino se hace, dejará de funcionar el mailing, y las notificaciones (si estuvieran personalizadas). Si hay dudas, porfavor, consultar en el redmine de soporte o en el foro.

2. Copiar en la carpeta Data/Templates, las plantillas que el actualizador proporciona en la carpeta Templates

3. Copiar en la carpeta Data/Network/SiteViewLogos la imágen proporcionada en el actualizador en la carpeta Error404

4. Si se tienen metadatos a medida en el proyecto a actualizar, se deberá implementar el método clone(), puesto que se ha hecho un método abstracto.
El método clone es utilizado para copiar un metadato, por lo que se deberá implementar el código necesario para que el metadato pueda ser copiado correctamente.
Si no hay nada en particular que copiar en el metadato, se deberá copiar el siguiente código:
         public override object Clone()
        {
            var copy = new OwnField();

            return this.CloneValues(copy);
        }
		
5. Por un error de concepto, el método GetDefaultTemplateByType del service templateService, deja de existir. En su lugar, se debe utilizar GetDefaultTemplateByEntity.
Este método pedirá como parámetro de entrada un parámetro de tipo TemplateEntity. TemplateEntity es un enum, que contiene todas las entidades que necesitan plantillas.

6. Debido al requisito de las plantillas con idiomas, el método GetMailBody de MailNotificationFactory, necesita un idioma. Por defecto, se puede poner
el idioma por defecto de la aplicación, que es el primero que sale en la variable de GlobalSettings AvailableCultures (var language = GlobalSettings.Current.AvailableCultures[0];)



MENUS
 Se han creado estos nuevos menús en producto. Si en algún proyecto fuera conveniente utilizarlos, se deberían dar de alta:
 1. Añadida "Categoría de páginas web" (Recomendado, en WebManager, como entrada de segundo nivel de la entrada Páginas Web)
 2. Añadida la funcionalidad de gestión de banners (Recomendado, en el Core, como entrada de primer nivel. Como sugerencia, poner como segundo nivel el listado y una entrada a nuevo banner)
 
 Esto son recomendaciones, cada implantador, sabrá si le hace falta añadir estas entradas de menú o no.

=================================================================
|		    2.5.4 ------> 2.5.5                           		|
=================================================================
FICHEROS MODIFICADOS
1. Se ha modificado el fichero Global.asx.cs. Se debe comparar con el Global.asax.cs del proyecto que se está actualizando, e introducir los cambios.
Global.asax.cs, se encuentra en la carpata Otras Modificaciones del actualizador. (Ojo, no sustituir directamente este archivo, puede haber cosas específicas del proyecto)

2. Si se está actualizando una instalación pura de abox, hay que cambiar la dll Adapting.Web.dll. 
En el actualizador la nueva dll, está en la carpeta Otras dll.
Hay que copiar Adapting.Web.dll a la carpeta bin de la instalación

DISEÑO
1. Se ha cambiado la siguiente propiedad en la css. Ajustarla si hay algún tema a medida:
	Cambiado width en #Cvistapagina del 50% al 62%
	Cambiado width de #Cvistalistado del 45% al 33%


OTRAS MODIFICACIONES
1. Si se tiene configurado el log de abox, se debe cambiar la configuración del log4net. Para ello, ir al archivo ubicado en: Config/log4net.Config
y sustituir: (OJO!!! Se debe que conservar la ruta y el nombre del log)
	
 <appender name="FileAppender" type="log4net.Appender.FileAppender">
    <file value="${TMP}\log-file.txt"/>
    <appendToFile value="true"/>
    <layout type="log4net.Layout.PatternLayout">
      <conversionPattern value="%date [%thread] %-5level %logger [%property{NDC}] - %message%newline"/>
    </layout>
  </appender>
  
 por:
 
 <appender name="RollingFileAppender" type="log4net.Appender.RollingFileAppender">
    <file value="${TMP}\log4net-abox.txt" />
    <appendToFile value="true" />
    <rollingStyle value="Size" />
    <maxSizeRollBackups value="10" />
    <maximumFileSize value="100KB" />
    <staticLogFileName value="true" />
    <layout type="log4net.Layout.PatternLayout">
      <conversionPattern value="%date [%thread] %-5level %logger [%property{NDC}] - %message%newline" />
    </layout>
 </appender>
 
 Al cambiar el appender, hay que cambiar también su referencia en la configuración del nivel del log4net. 
 
 Es decir, hay que sustituir:
	<appender-ref ref="FileAppender"/>
	por 
	<appender-ref ref="RollingFileAppender"/>
	
2. Hay que reconstruir la cache de las carpetas de "Mis Documentos" que hayan en el sistema. Para ello, en la base de datos, ejecutar la siguiente consulta:

	SELECT id FROM StaticContents WHERE id IN (SELECT folderId FROM Folders) AND code LIKE '%_mydocs-%'

	Hay que loguarse en abox con un usuario con rol admin, y ejecutar pr cada id que haya salido de la consulta se debe ejecutar la siguiente acción:

	~/Core/Tools/RebuildContentPermission/ID



=================================================================
|		    2.5.3 ------> 2.5.4                           		|
=================================================================
OTRAS MODIFICACIONES
1. Añadir Castle.Windsor.Lifestyles.dll proporcionada en la carpeta lib/Castle del actualizador, en
	A. Proyecto para extender abox: En la carpeta lib/Castle del proyecto
	B. Instalación pura de abox: En la carpeta bin de la instalación
	
2. Si se está actualizando un proyecto para extender abox, referenciar Castle.Windsor.Lifestyles.dll en el proyecto Adapting.Web.
	
3. Si se tiene un módulo con registro de Settings, se debe cambiar la forma de registrar los Settings. Se debe hacer referencia en el módulo a la nueva dll Castle.Windsor.LifeStyle.dll y sustituir:

	Container.Register(Component.For<IXXXSettings>().ImplementedBy(typeof(XXXSettings)).LifeStyle.PerWebRequest);

	por

	Container.Register(Component.For<IXXXSettings>().ImplementedBy(typeof(XXXSettings)).LifeStyle.HybridPerWebRequestTransient());

4. Añadir en el Web.config:
	<validation validateIntegratedModeConfiguration="false" />
	Justo después de abrir la etiqueta <system.webServer>

=================================================================
|		    2.5.2 ------> 2.5.3                          		|
=================================================================
FICHEROS MODIFICADOS
1. Borrar los siguientes archivos:
		- Areas\News\Views\Gallery
		- Areas\News\Views\WebPages\Gallery.ascx
	
	Si se está actualizando un proyecto para extender abox:
		-Para borrarlos, hay que borralos físicamente, excluirlos del proyecto, y finalmente eliminarlos del proyecto
	Si se está actualizando una instalación pura de abox:
		- Borrarlos físicamente de las carpetas

2. Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
		- Content\Images\ico_categoria.png
		- Content\Images\tasks_off.png
		
		- network-api.svc


OTRAS MODIFICACIONES

1. Sustituir la etiqueta <services> de web.config por:
	<services>
      <service behaviorConfiguration="defaultBehavior" name="Adapting.Document.WebServices.Impl.LegacyDocumentApi">
        <endpoint address="soap" binding="basicHttpBinding" bindingConfiguration="LargeBasic" name="SOAP" contract="Adapting.Document.WebServices.ILegacyDocumentApi" />        
        <endpoint address="xmlrpc" behaviorConfiguration="xmlRpcBehavior" binding="webHttpBinding" bindingConfiguration="LargeWeb" name="XMLRPC" contract="Adapting.Document.WebServices.ILegacyDocumentApi" />        
        <endpoint address="mex" binding="mexHttpBinding" bindingConfiguration="" name="SOAPmex" contract="IMetadataExchange" />
      </service>
      <service behaviorConfiguration="defaultBehavior" name="Adapting.Network.WebServices.Impl.LegacyNetworkApi">
        <endpoint address="soap" binding="basicHttpBinding" bindingConfiguration="LargeBasic" name="SOAP" contract="Adapting.Network.WebServices.ILegacyNetworkApi" />
        <endpoint address="xmlrpc" behaviorConfiguration="xmlRpcBehavior" binding="webHttpBinding" bindingConfiguration="LargeWeb" name="XMLRPC" contract="Adapting.Network.WebServices.ILegacyNetworkApi" />
        <endpoint address="mex" binding="mexHttpBinding" bindingConfiguration="" name="SOAPmex" contract="IMetadataExchange" />
      </service>
    </services>
	
2. Eliminar del Web.Config el siguiente código:
	<location path="Imagenes">
		<system.web>
			<authorization>
				<allow users="*" />
			</authorization>
		</system.web>
	</location>
	
3. Tras localizar un error en el copiado de documentos, si se desea suscribirse a un evento de copiado, se debe suscribirse al evento OnAfterCopingDocument, no al evento AfterSavingDocument.
Si se necesita aclaración de este punto, crear un ticket de soporte.

4. Agregar la referencia Adapting.Network.WebServices.dll al proyecto Adapting.Web

=================================================================
|		    2.5.1 ------> 2.5.2                           		|
=================================================================
FICHEROS MODIFICADOS

1. 	Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
		- Areas\Network\Views\Downloads\SimpleFilePopup.aspx
		- Areas\Network\Views\Downloads\SimpleImagePopup.aspx
		
		
2. Borrar los siguientes archivos:
		- Areas\Network\Views\Downloads\SimplePopup.aspx	
	
	Si se está actualizando un proyecto para extender abox:
		-Para borrarlos, hay que borralos físicamente, excluirlos del proyecto, y finalmente eliminarlos del proyecto
	Si se está actualizando una instalación pura de abox:
		- Borrarlos físicamente de las carpetas

=================================================================
|		    2.5.0 ------> 2.5.1                           		|
=================================================================
		
FICHEROS MODIFICADOS

1. 	Si se está actualizando un proyecto para extender abox:
		Incluir en el proyecto los siguientes archivos:
		- src/Adapting.Web/Content/TinyMce/jquery.tinymce.js
		- src/Adapting.Web/Content/TinyMce/plugins/advlist
		- src/Adapting.Web/Content/TinyMce/plugins/autolink
		- src/Adapting.Web/Content/TinyMce/plugins/autoresize
		- src/Adapting.Web/Content/TinyMce/plugins/example_dependency
		- src/Adapting.Web/Content/TinyMce/plugins/legacyoutput
		- src/Adapting.Web/Content/TinyMce/plugins/lists
		- src/Adapting.Web/Content/TinyMce/plugins/tabfocus
		- src/Adapting.Web/Content/TinyMce/plugins/wordcount
		
		- src/Adapting.Web/Content/TinyMce/plugins/media/moxieplayer.swf
		- src/Adapting.Web/Content/TinyMce/plugins/langs
		
2. Borrar los siguientes archivos:
	- Areas/News/Gallery/View/Edit.cshtml
	- Areas/News/Gallery/View/List.cshtml
	- Areas/News/Gallery/View/ListFilter.cshtml
	- Areas/News/Gallery/View/SimplePopup.aspx
	- Areas/News/Gallery/View/View.cshtml	
	
	- Areas/News/WebPages/Gallery.ascx

	
	Si se está actualizando un proyecto para extender abox:
		-Para borrarlos, hay que borralos físicamente, excluirlos del proyecto, y finalmente eliminarlos del proyecto
	Si se está actualizando una instalación pura de abox:
		- Borrarlos físicamente de las carpetas
		


DISEÑO	
	
1. Remplazar los Themes provinientes de producto, por los proporcionados en la carpeta Themes. 
   Si hay algún Theme a medida, se debe poner en contacto con el departamento de diseño, que añada los estilos que falten.
   Cambios en la css de la 2.5.0 a la 2.5.1 en AdminBlue (estilos que se deben de revisar para que concuerde con los estilos a medida.)
			/* si tiene idiomas */
			#Ecultures {		 
				
				text-align: right;
				padding-right: 5px;
				position: absolute;
				right: 0;
				top: 53px;	
				*width: 50%;
			}

			#Ecultures select {	

				font-size:80%;
				padding:3px;
			}
					
			
OTROS CAMBIOS

1. Copiar las imagenes de la carpeta Data/News, y pegarlas en la carpeta Data/Network/Downloads

2. Si no compila la función TooltipLink, añadir un nuevo parámetro con valor null en el parámetro Code.