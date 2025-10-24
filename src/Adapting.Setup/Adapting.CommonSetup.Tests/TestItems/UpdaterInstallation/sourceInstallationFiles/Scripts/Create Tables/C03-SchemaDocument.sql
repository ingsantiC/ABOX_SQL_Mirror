    create table Folders (
       folderId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Author NVARCHAR(255) not null,       
       Description NVARCHAR(255) null,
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
       documentTypeId UNIQUEIDENTIFIER null,
       caseFolderTypeId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_CaseFolderElements] primary key (id),
	   CONSTRAINT [UQ_CaseFolderElements_Code] unique (Code)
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
        
    alter table EntityTypes add versionable BIT null
    alter table EntityTypes add DefaultFolderId UNIQUEIDENTIFIER null       
    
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
        add constraint FKAC03BDD2B077066E 
        foreign key (documentTypeId) 
        references EntityTypes

    alter table CaseFolderElements 
        add constraint FKAC03BDD2734A788D 
        foreign key (caseFolderTypeId) 
        references EntityTypes
        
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