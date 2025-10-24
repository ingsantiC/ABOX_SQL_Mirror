    create table Folders (
       folderId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Author NVARCHAR(255) not null,       
       Description NVARCHAR(MAX) null,
       IsProtected BIT not null,
       IsClosed BIT not null,
       IsArchived BIT not null,
	   EntityTypeId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Folders] primary key (folderId)
    )

    create table CaseFolderHolders (
        id UNIQUEIDENTIFIER not null,		
       caseFolderElementId INT null,
       documentId UNIQUEIDENTIFIER null,
       caseFolderId UNIQUEIDENTIFIER null,
	   isReference BIT not null CONSTRAINT [DF_CaseFolderHolders_IsReference] DEFAULT ((0))
       CONSTRAINT [PK_CaseFolderHolders] primary key (id)
    )

    create table CaseFolders (
       caseFolderId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Author NVARCHAR(255) not null,
       WorkflowState NVARCHAR(255) null,
       WorkflowStateDate DATETIME null,
       HasRelations BIT not null CONSTRAINT [DF_CaseFolders_HasRelations] DEFAULT ((0)),
	   IsLabeled BIT not null CONSTRAINT [DF_CaseFolders_IsLabeled] DEFAULT((0)),
	   IsCompleted BIT not null CONSTRAINT [DF_CaseFolders_IsCompleted] DEFAULT((0)),
	   LabeledDate DATETIME null,
       EntityTypeId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_CaseFolders] primary key (caseFolderId)
    )


    create table Documents (
       documentId UNIQUEIDENTIFIER not null,
       title NVARCHAR(MAX) not null,
       author NVARCHAR(255) not null,
       description NVARCHAR(MAX) null,       
       workflowState NVARCHAR(255) null,
       workflowStateDate DATETIME not null,
       versionSerieId UNIQUEIDENTIFIER not null,
       versionLabel NVARCHAR(255) not null,
       versionDetail NVARCHAR(255) null,
       Mode VARCHAR(30) not null CONSTRAINT [DF_Documents_Mode] DEFAULT ('Normal'),
       IsActiveVersion BIT not null,
       hasRelations BIT not null,
       IsArchived BIT not null,	   
       IsLocked BIT not null,
	   IsLabeled BIT not null CONSTRAINT [DF_Documents_IsLabeled] DEFAULT((0)),
	   LabeledDate DATETIME null,
       IsRecord BIT not null,
	   RecordAuthor NVARCHAR(255) null,
	   RecordDateCreated DATETIME null,
	   RecordDateHashChecked DATETIME null,
       LockedBy NVARCHAR(255) null,
       documentTypeId UNIQUEIDENTIFIER null,
       mainFile UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Documents] primary key (documentId)
    )

    create table CaseFolderElements (
       Id INT IDENTITY NOT NULL,
       Code NVARCHAR(255) not null,
       Name NVARCHAR(255) not null,
       description NVARCHAR(255) null,
       mandatory BIT null,
       position INT null,
       cardinality INT null,
	   PrerequisiteId INT null,
       documentTypeId UNIQUEIDENTIFIER null,
       caseFolderTypeId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_CaseFolderElements] primary key (id),
	   CONSTRAINT [UQ_CaseFolderElements_Code] unique (Code)
    )
       
    create table CaseFolderElementHiddenRoles(
	   CaseFolderElementId INT NOT NULL,
	   roleId UNIQUEIDENTIFIER NOT NULL,
	   CONSTRAINT [PK_CaseFolderElementHiddenRoles] primary key (CaseFolderElementId,roleId)
	)
       
     create table Keywords (
       Id UNIQUEIDENTIFIER not null,
	   Code NVARCHAR(255) not null,
       [Name] NVARCHAR(255) not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       Definition NVARCHAR(MAX) null,
       Word NVARCHAR(MAX) null,
       CONSTRAINT [PK_Keywords] primary key (id)
    )
    
     create table KeywordsDocuments (
       DocumentId UNIQUEIDENTIFIER not null,
       KeywordId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_KeywordsDocuments] primary key (DocumentId,KeywordId)
    )
    
    create table KeywordsFolders (
        FolderId UNIQUEIDENTIFIER not null,
       KeywordId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_KeywordsFolders] primary key (FolderId,KeywordId)
    )

	create table DocumentTypeFormTemplates (
        DocumentTypeId UNIQUEIDENTIFIER not null,
       TemplateId UNIQUEIDENTIFIER not null
    )

	create table AboxReportCategories (
       Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(50) not null,
       Name NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
       primary key (Id)
    )
	
	create table AboxReports (
       AboxReportId UNIQUEIDENTIFIER not null,
       Code NVARCHAR(MAX) not null,
       Name NVARCHAR(MAX) null,
	   CheckPermissions BIT not null DEFAULT ((0)),
	   AllowSelection BIT not null DEFAULT ((0)),	   	   
       Description NVARCHAR(MAX) null,	   
       AutomaticGenerate BIT default 0  not null,
       DayWeek NVARCHAR(MAX) null,
       DayMonth NVARCHAR(MAX) null,
       TypeAnnex NVARCHAR(MAX) null,
	   ShowDocVersion BIT null,
       SavedSearchId UNIQUEIDENTIFIER not null,
       AboxReportTypeId UNIQUEIDENTIFIER not null,
	   DocumentTypeId UNIQUEIDENTIFIER null,
	   AboxReportCategoryId UNIQUEIDENTIFIER null,
	   EditSearch BIT not null DEFAULT ((0)),
       CONSTRAINT [PK_AboxReports] primary key (AboxReportId)
    )
	
	create table AboxReportTypeFields (
       Id INT IDENTITY NOT NULL,
       Position INT null,
       Hidden BIT not null,
       AboxReportTypeId UNIQUEIDENTIFIER null,
       FieldId INT null,
       CONSTRAINT [PK_AboxReportTypeFields] primary key (id)
    )

    create table AboxReportTypes (
       AboxReportTypeId UNIQUEIDENTIFIER not null,
       Code NVARCHAR(MAX) not null,
       Name NVARCHAR(MAX) null,
       Entity NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
       CONSTRAINT [PK_AboxReportTypes] primary key (AboxReportTypeId)
    )

    create table RowOrders (
       Id INT IDENTITY NOT NULL,
       OrderName NVARCHAR(MAX) null,
       SortType NVARCHAR(MAX) null,
       AboxReportId UNIQUEIDENTIFIER null,
       AboxReportTypeFieldId INT null,
       CONSTRAINT [PK_RowOrders] primary key (id)
    )

	create table DataSourceCompress (
       Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(70) not null,
       Name NVARCHAR(255) not null,
       Description NVARCHAR(MAX) null,
	   Icon NVARCHAR(MAX) null,
       HtmlClass NVARCHAR(MAX) null,
	   CONSTRAINT [PK_DataSourceCompress] primary key (Id)       
    )

    create table DocumentsCompressed (
       Id UNIQUEIDENTIFIER not null,
       AboxId UNIQUEIDENTIFIER null,
       Code NVARCHAR(70) not null,
       Name NVARCHAR(255) null,
       Author NVARCHAR(255) not null,
       DocumentMode NVARCHAR(30) not null,
       DateCreated DATETIME not null,
       DateModified DATETIME not null,
       DateCompressed DATETIME not null,
       Description NVARCHAR(MAX) null,
       VersionLabel NVARCHAR(MAX) null,
       WorkflowState NVARCHAR(255) null,
       WorkflowStateDate DATETIME null,
       RecordDateCreated DATETIME null,
       RecordLastDateVerified DATETIME null,
       HolderCode NVARCHAR(MAX) null,
       HolderName NVARCHAR(MAX) null,
	   MimeType NVARCHAR(255) null,
       DocumentFilePath NVARCHAR(MAX) null,
       MetadataFilePath NVARCHAR(MAX) null,
       AnnexesZipFilePath NVARCHAR(MAX) null,
	   AnnexesFilePath NVARCHAR(MAX) null,
	   DocumentRelations NVARCHAR(MAX) NULL,
       VersionsZipFilePath NVARCHAR(MAX) null,
       FieldIndex1 INT null,
       FieldIndex2 INT null,
       FieldIndex3 INT null,
       FieldIndex4 NVARCHAR(255) null,
       FieldIndex5 NVARCHAR(255) null,
       FieldIndex6 DATETIME null,
       DocumentTypeCompressedId UNIQUEIDENTIFIER null,
       FolderCompressedId UNIQUEIDENTIFIER null,
       DataSourceCompressId UNIQUEIDENTIFIER null,
	   CONSTRAINT [PK_DocumentsCompressed] primary key (Id) 
    )

	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	CREATE NONCLUSTERED INDEX [IDX_DATECREATED] ON [dbo].[DocumentsCompressed] ( [DateCreated] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	ALTER TABLE [dbo].[DocumentsCompressed] ADD  CONSTRAINT [QU_DocumentCode] UNIQUE NONCLUSTERED ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

    create table DocumentFieldsCompressed (
       Id UNIQUEIDENTIFIER not null,
       AboxId INT null,
       Code NVARCHAR(255) null,
       Name NVARCHAR(MAX) null,
       Type NVARCHAR(255) not null,       
       AboxSchemaId INT null,
       SchemaName NVARCHAR(MAX) null,
       Description NVARCHAR(MAX) null,
	   ImportId [NVARCHAR](255) NULL,
	   CONSTRAINT [PK_DocumentFieldsCompressed] primary key (Id)
    )

	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentFieldsCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
	
    create table DocumentFieldValuesCompressed (
       DocumentCompressedId UNIQUEIDENTIFIER not null,
       FieldCompressedId UNIQUEIDENTIFIER not null,
       Value NVARCHAR(MAX) null,
       RawValue NVARCHAR(MAX) null,
	   CONSTRAINT [PK_DocumentFieldValuesCompressed] primary key (DocumentCompressedId, FieldCompressedId)	   
    )

    create table DocumentTypesCompressed (
       Id UNIQUEIDENTIFIER not null,
       AboxId UNIQUEIDENTIFIER null,
       Code NVARCHAR(255) null,
       Name NVARCHAR(MAX) null,
       Description NVARCHAR(MAX) null,
	   ImportId [NVARCHAR](255) NULL,
	   CONSTRAINT [PK_DocumentTypesCompressed] primary key (Id)       
    )

	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[DocumentTypesCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

	create table DocumentTypesFieldsCompressed (
       DocumentTypeCompressedId UNIQUEIDENTIFIER not null,
       FieldCompressedId UNIQUEIDENTIFIER not null,
       OrderToShow INT null,
       CONSTRAINT [PK_DocumentTypesFieldsCompressed] primary key (DocumentTypeCompressedId, FieldCompressedId)
    )

    create table FoldersCompressed (
       Id UNIQUEIDENTIFIER not null,
       AboxId UNIQUEIDENTIFIER null,
       Code NVARCHAR(70) not null,
       Name NVARCHAR(255) null,
       Author NVARCHAR(255) not null,
       Description NVARCHAR(MAX) null,
       ParentCompressedId UNIQUEIDENTIFIER null,
       FolderTypeCompressedId UNIQUEIDENTIFIER null,
	   ImportId [NVARCHAR](70) NULL,
	   CONSTRAINT [PK_FoldersCompressed] primary key (Id)
    )
	
	CREATE NONCLUSTERED INDEX [IDX_CODE] ON [dbo].[FoldersCompressed] ( [Code] ASC ) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]

    create table FolderTypesCompressed (
       Id UNIQUEIDENTIFIER not null,
       AboxId UNIQUEIDENTIFIER null,
       Code NVARCHAR(255) null,
       Name NVARCHAR(MAX) null,
       Entity NVARCHAR(50) not null,
       Description NVARCHAR(MAX) null,
	   CONSTRAINT [PK_FolderTypesCompressed] primary key (Id) 
    )

	create table IndexesCompress (
       Id UNIQUEIDENTIFIER not null,
       TableName NVARCHAR(255) not null,
       ColumnName NVARCHAR(50) not null,
       ColumnType NVARCHAR(20) default 'string' not null,
       MetadataCode NVARCHAR(255) not null,
       MetadataName NVARCHAR(255) not null,       
	   CONSTRAINT [PK_IndexesCompress] primary key (Id) 
    )

	 create table SearchConfigCompress (
       Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(255) null,
       Name NVARCHAR(MAX) null,
       Description NVARCHAR(MAX) null,
       CONSTRAINT [PK_SearchConfigCompress] primary key (Id)
    )

    create table SearchConfigIndexesCompress (
       SearchConfigId UNIQUEIDENTIFIER not null,
       IndexesId UNIQUEIDENTIFIER not null,
       OrderToShow INT null,
       CONSTRAINT [PK_SearchConfigIndexesCompress] primary key (SearchConfigId, IndexesId)
    )
        
    alter table EntityTypes add versionable BIT null
    alter table EntityTypes add DefaultFolderId UNIQUEIDENTIFIER null       
	alter table EntityTypes add OnlyForms BIT NOT NULL DEFAULT ((0))
    
    alter table EntityTypes
        add constraint FK_DocumentType_DefaultFolder
        foreign key (DefaultFolderId)
        references Folders
        
    alter table KeywordsDocuments 
        add constraint keywordId 
        foreign key (KeywordId) 
        references Keywords

    alter table KeywordsDocuments 
        add constraint documentId 
        foreign key (DocumentId) 
        references Documents
		                    
    alter table Folders 
        add constraint FKB45CE2ECC9BEAFFB 
        foreign key (folderId) 
        references StaticContents

    alter table CaseFolderHolders 
        add constraint FK8437BB27D4387448 
        foreign key (caseFolderElementId) 
        references CaseFolderElements

    alter table CaseFolderHolders 
        add constraint FK8437BB27C34A9A71 
        foreign key (documentId) 
        references Documents ON DELETE CASCADE

    alter table CaseFolderHolders 
        add constraint FK8437BB27235B5392 
        foreign key (caseFolderId) 
        references CaseFolders

    alter table CaseFolders 
        add constraint FKF8992C4C31A95ACE 
        foreign key (caseFolderId) 
        references Folders

    alter table CaseFolders 
        add constraint FKF8992C4C734A788D 
        foreign key (entityTypeId) 
        references EntityTypes

    alter table Documents 
        add constraint FKC6ACDFB6A7B5A26D 
        foreign key (documentId) 
        references StaticContents

    alter table Documents 
        add constraint FKC6ACDFB6B077066E 
        foreign key (documentTypeId) 
        references EntityTypes

    alter table Documents 
        add constraint FKC6ACDFB6A9AA0437 
        foreign key (mainFile) 
        references FileContents

	alter table CaseFolderElements 
        add constraint FK_CaseFolderElement_Prerequisite 
        foreign key (PrerequisiteId) 
        references CaseFolderElements

    alter table CaseFolderElements 
        add constraint FKAC03BDD2B077066E 
        foreign key (documentTypeId) 
        references EntityTypes

    alter table CaseFolderElements 
        add constraint FKAC03BDD2734A788D 
        foreign key (caseFolderTypeId) 
        references EntityTypes
      
	alter table CaseFolderElementHiddenRoles  
		add constraint FK_CaseFolderElementHiddenRoles_CaseFolderElementId
		foreign key (CaseFolderElementId)
		references CaseFolderElements

	alter table CaseFolderElementHiddenRoles  
		add constraint FK_CaseFolderElementHiddenRoles_RoleId
		foreign key (roleId)
		references Roles

     alter table KeywordsFolders 
        add constraint keywordIdFolders 
        foreign key (KeywordId) 
        references Keywords

    alter table KeywordsFolders 
        add constraint folderId 
        foreign key (FolderId) 
        references Folders

    alter table Folders 
        add constraint FK_Folder_EntityType 
        foreign key (EntityTypeId) 
        references EntityTypes

	alter table DocumentTypeFormTemplates 
        add constraint id 
        foreign key (TemplateId) 
        references Templates

    alter table DocumentTypeFormTemplates 
        add constraint templateId 
        foreign key (DocumentTypeId) 
        references EntityTypes
		
    alter table AboxReports 
        add constraint FK_AboxReport_SavedSearch 
        foreign key (SavedSearchId) 
        references SavedSearches

    alter table AboxReports 
        add constraint FK_AboxReport_AboxReportType 
        foreign key (AboxReportTypeId) 
        references AboxReportTypes

	alter table AboxReports 
        add constraint FK_AboxReport_DocumentType 
        foreign key (DocumentTypeId) 
        references EntityTypes

    alter table AboxReports 
        add constraint FK_AboxReportCategoryAboxReports_AboxReport 
        foreign key (AboxReportCategoryId) 
        references AboxReportCategories
		
    alter table AboxReportTypeFields 
        add constraint FK_AboxReportTypeField_AboxReportType 
        foreign key (AboxReportTypeId) 
        references AboxReportTypes

    alter table AboxReportTypeFields 
        add constraint FK_AboxReportTypeField_Field 
        foreign key (FieldId) 
        references Fields

    alter table RowOrders 
        add constraint FK_RowOrder_AboxReport 
        foreign key (AboxReportId) 
        references AboxReports

    alter table RowOrders 
        add constraint FK_RowOrder_AboxReportTypeField 
        foreign key (AboxReportTypeFieldId) 
        references AboxReportTypeFields

	alter table DocumentsCompressed 
        add constraint FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed 
        foreign key (DocumentTypeCompressedId) 
        references DocumentTypesCompressed

    alter table DocumentsCompressed 
        add constraint FK_FolderCompressedDocumentsCompressed_DocumentCompressed 
        foreign key (FolderCompressedId) 
        references FoldersCompressed

    alter table DocumentsCompressed 
        add constraint FK_DataSourceCompressDocumentsCompressed_DocumentCompressed 
        foreign key (DataSourceCompressId) 
        references DataSourceCompress    

    alter table DocumentFieldValuesCompressed 
        add constraint FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed 
        foreign key (DocumentCompressedId) 
        references DocumentsCompressed

    alter table DocumentFieldValuesCompressed 
        add constraint FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed 
        foreign key (FieldCompressedId) 
        references DocumentFieldsCompressed

	alter table DocumentTypesFieldsCompressed 
        add constraint FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed
        foreign key (DocumentTypeCompressedId) 
        references DocumentTypesCompressed

    alter table DocumentTypesFieldsCompressed 
        add constraint FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed 
        foreign key (FieldCompressedId) 
        references DocumentFieldsCompressed

    alter table FoldersCompressed 
        add constraint FK_FolderCompressed_ParentCompressed 
        foreign key (ParentCompressedId) 
        references FoldersCompressed

    alter table FoldersCompressed 
        add constraint FK_FolderTypeCompressedFoldersCompressed_FolderCompressed 
        foreign key (FolderTypeCompressedId) 
        references FolderTypesCompressed

   alter table SearchConfigIndexesCompress 
        add constraint FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress 
        foreign key (SearchConfigId) 
        references SearchConfigCompress

   alter table SearchConfigIndexesCompress 
        add constraint FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress 
        foreign key (IndexesId) 
        references IndexesCompress