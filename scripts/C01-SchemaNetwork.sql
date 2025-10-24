  	create table MasterListElements (
        id INT IDENTITY NOT NULL,
       reference NVARCHAR(255) not null,
       value NVARCHAR(MAX) null,
       childMasterId UNIQUEIDENTIFIER null,
       masterId UNIQUEIDENTIFIER null,
       position int not null,       
	   CONSTRAINT [PK_MasterListElements] primary key (id)
    )

    create table ContentPermissions (
       id INT IDENTITY NOT NULL,
       staticContentId UNIQUEIDENTIFIER null,
       roleId UNIQUEIDENTIFIER null,
       ViewPermission BIT null,
       EditPermission BIT null,
       DeletePermission BIT null,
       CONSTRAINT [PK_ContentPermissions] primary key (id)
    )


    create table Schemas (
       id INT IDENTITY NOT NULL,
       code NVARCHAR(255) null,
	   name NVARCHAR(MAX) not null,
       entity NVARCHAR(255) not null,
       description NVARCHAR(MAX) null,
       hidden BIT null,
	   showInForm BIT null,
       isProtected bit not null CONSTRAINT [DF_Schemas_IsProtected] DEFAULT((0)),
       position INT null,       
       dateCreated DATETIME null,
       dateModified DATETIME null,
       CONSTRAINT [PK_Schemas] primary key (id)
    )

    create table Menu (
        id INT IDENTITY NOT NULL,
       code NVARCHAR(255) not null,
       position INT not null,
       name NVARCHAR(MAX) not null,      
       defaultRoute NVARCHAR(255) null,
	   defaultRouteTarget NVARCHAR(255) null,
       root UNIQUEIDENTIFIER null,
       SiteViewId INT null,
       ModuleName NVARCHAR(255) not null,
	   StaticContentId UNIQUEIDENTIFIER null,
	   ShowInSiteMap BIT  CONSTRAINT [DF_Menu_ShowInSiteMap] DEFAULT((1)),
       CONSTRAINT [PK_Menu] primary key (id)
    )

	create table MenuViewRoles (
       menuId int not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_MenuViewRoles] primary key (menuId,roleId)
    )

    create table ContentRelations (
        id INT IDENTITY NOT NULL,
       source UNIQUEIDENTIFIER null,
       target UNIQUEIDENTIFIER null,
       position INT null,
	   relationType UNIQUEIDENTIFIER NULL,
       CONSTRAINT [PK_ContentRelations] primary key (id)
    )

	create table ContentRelationsTypes (	
	   Id uniqueidentifier PRIMARY KEY NOT NULL,
       Code nvarchar(50) NOT NULL,
       Name nvarchar(255) NOT NULL,
       Icon nvarchar(max) NULL,
	   ClassName nvarchar(max) NULL,   		
    )

	create table ContentRelationsTypesGroup (	
	   Id uniqueidentifier PRIMARY KEY NOT NULL,
       Name nvarchar(255) NOT NULL,
       RelationTypeIdForSourceContent uniqueidentifier NULL,
	   RelationTypeIdForTargetContent uniqueidentifier NULL, 	
    )

    create table StaticContentLog (
       id INT IDENTITY NOT NULL,
       userId UNIQUEIDENTIFIER null,
       staticContentId UNIQUEIDENTIFIER null,
	   Target NVARCHAR(255) not null CONSTRAINT [DF_StaticContentLog_Target] DEFAULT(('Adapting.Document.Domain.Document, Adapting.Document')),
       Module NVARCHAR(255) not null CONSTRAINT [DF_StaticContentLog_Module] DEFAULT(('document')),
       Date DATETIME not null,
       Ip NVARCHAR(255) null,
       CONSTRAINT [PK_StaticContentLog] primary key (id)
    )

    create table Users (
       id UNIQUEIDENTIFIER NOT NULL,
       firstName NVARCHAR(255) not null,
       lastName NVARCHAR(255) null,
       username NVARCHAR(50) not null,
       password VARCHAR(28) not null,
       salt VARCHAR(12) not null,
       email NVARCHAR(255) not null,
       photo UNIQUEIDENTIFIER null,
       defaultLanguage VARCHAR(5) null,
       hidden BIT not null,
       enabled BIT not null,
       dateCreated DATETIME not null,
       dateModified DATETIME not null,
       lastLogOnDate DATETIME null,
       logOnExpirationDate DATETIME null,
       userTypeId UNIQUEIDENTIFIER null,
       contentId UNIQUEIDENTIFIER null,
       fullName NVARCHAR(255) null,
       allowMailing bit not null CONSTRAINT [DF_Users_AllowMailing] DEFAULT((0)),
	   isProtected bit not null CONSTRAINT [DF_Users_IsProtected] DEFAULT((0)),
	   failedLoginAttempt INT,
	   lastLoginAttempt DATETIME,
	   isEulaConfirmed bit not null CONSTRAINT [DF_Users_IsEulaConfirmed] DEFAULT((0)),
       CONSTRAINT [PK_Users] primary key (id),
	   CONSTRAINT [UQ_Users_UserName] unique (username)
    )

    create table RolesUsers (
        userId UNIQUEIDENTIFIER not null,
       roleId UNIQUEIDENTIFIER not null
	   CONSTRAINT [PK_RolesUsers] primary key (userId,roleId)
    )

    create table UsersOrganizations (
        userId UNIQUEIDENTIFIER not null,
       organizationId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_UsersOrganizations] primary key (userId,organizationId)
    )

    create table UsersUserGroups (
        userId UNIQUEIDENTIFIER not null,
       groupId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_UsersUserGroups] primary key (userId,groupId)
    )

    create table Configuration (
		Id UNIQUEIDENTIFIER not null,
        section NVARCHAR(450) not null,
       keyword NVARCHAR(450) not null,       
       value NVARCHAR(255) null,
       format NVARCHAR(255) not null,
       admin bit not null,
       partner bit not null,
       CONSTRAINT [PK_Configuration] primary key (id)
    )
   

    create table AclCacheEntries (
       Id UNIQUEIDENTIFIER not null,
	   ViewPermission BIT null,
       EditPermission BIT null,
       DeletePermission BIT null,
       RoleId UNIQUEIDENTIFIER null,
       contentId UNIQUEIDENTIFIER null,
	   CONSTRAINT [PK_AclCacheEntries] primary key (id)
    )

	CREATE NONCLUSTERED INDEX [IX_AclCacheEntries_RoleId] ON [AclCacheEntries] ([RoleId] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]
	CREATE NONCLUSTERED INDEX [IX_AclCacheEntries_ContentId] ON [AclCacheEntries] ([contentId] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]

     create table Comments (
        Id UNIQUEIDENTIFIER not null,
       Date DATETIME not null,
       Text NVARCHAR(MAX) null,
       Language NVARCHAR(MAX) null,
       UserName VARCHAR(60) not null,
	   Subject NVARCHAR(MAX) null,
       ContentId UNIQUEIDENTIFIER null,
       staticContentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Comments] primary key (Id)
    )
	   
    create table [AclCacheHierarchies] (
        Id UNIQUEIDENTIFIER not null,
		[ParentId] UNIQUEIDENTIFIER not null,
		[ChildId] UNIQUEIDENTIFIER not null,       
       CONSTRAINT [PK_AclCache_AclCacheHierarchies] primary key (Id)
    )

    create table Tasks (
        Id UNIQUEIDENTIFIER not null,
       [Name] NVARCHAR(MAX) not null,
       DateCreated DATETIME not null,
       DateModified DATETIME not null,
       ExpirationDate DATETIME null,
       AlarmDate DATETIME null,
       Priority NVARCHAR(255) not null,
       SourceController NVARCHAR(255) not null,
	   SourceId UNIQUEIDENTIFIER not null,
	   SourceCode NVARCHAR(255) null,	   
       SourceName NVARCHAR(255) null,
	   SourceArea NVARCHAR(255) null,
	   SourceState NVARCHAR(255) null,
	   IsArchived bit not null CONSTRAINT [DF_Tasks_IsArchived] DEFAULT((0)),	   
	   ArchivedTime DATETIME null,
	   IsCompleted bit not null CONSTRAINT [DF_Tasks_IsCompleted] DEFAULT((0)),
	   CompletedTime DATETIME null,
	   Description NVARCHAR(MAX) null,
	   UserCreator NVARCHAR(255) null,
       UserArchive NVARCHAR(255) null,
	   UserComplete NVARCHAR(255) null,
	   WorkflowId UNIQUEIDENTIFIER null,
	   TransitionName NVARCHAR(255) null,
	   Progress NVARCHAR(20) null CONSTRAINT [DF_Tasks_Progress] DEFAULT(('0 %')),
	   CategoryId UNIQUEIDENTIFIER null,	   
	   Link NVARCHAR(255) null,
	   VersionLabel NVARCHAR(255) null,
	   SelfArchivedState NVARCHAR(255) null CONSTRAINT [DF_Tasks_SelfArchivedState] DEFAULT(('[OnChangeState]'))	   
       CONSTRAINT [PK_Tasks] primary key (Id)
    )
    
    create table TasksRoles (
        TaskId UNIQUEIDENTIFIER not null,
        RoleId UNIQUEIDENTIFIER not null
		CONSTRAINT [PK_TasksRoles] PRIMARY KEY (TaskId,RoleId)
    )

	
	create table TaskCategories (
		Id	UNIQUEIDENTIFIER not null,
		name NVARCHAR(255) not null,
		code  NVARCHAR(50) not null,
		description NVARCHAR(max) null,
		CONSTRAINT [PK_TaskCategories] primary key (id),
		CONSTRAINT [UQ_TaskCategories_Code] unique (code)
	)
    
    create table SiteView (
       id INT IDENTITY NOT NULL,
       name NVARCHAR(255) not null,
       theme NVARCHAR(255) not null,
       domain NVARCHAR(255) not null,
       defaultRoute NVARCHAR(255) null,
       defaultLanguage NVARCHAR(255) null,
       languages NVARCHAR(255) null,
	   DateCreated DATETIME not null,
       DateModified DATETIME not null,
       isDefault BIT not null,
	   isProtected BIT not null CONSTRAINT [DF_SiteView_IsProtected] DEFAULT((0)),
	   LogoId UNIQUEIDENTIFIER null,
	   NotFoundImageId UNIQUEIDENTIFIER null,
	   Title NVARCHAR(MAX) null CONSTRAINT [DF_SiteView_Title] DEFAULT(('<string default="es-ES"><value lang="es-ES"></value></string>')),
       Description NVARCHAR(MAX) null CONSTRAINT [DF_SiteView_Description] DEFAULT(('<string default="es-ES"><value lang="es-ES"></value></string>')),
       CONSTRAINT [PK_SiteView] primary key (id)
    )

    create table RolesSiteViews (
        siteViewId INT not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_RolesSiteViews] primary key (siteViewId,roleId)
	)

    create table MenuEntry (
        id UNIQUEIDENTIFIER not null,
       entryType NVARCHAR(255) not null,
       name NVARCHAR(MAX) not null,
       active BIT not null,
       position INT not null,
       parameters NVARCHAR(max) null,
       target NVARCHAR(255) null,
	   staticContentId UNIQUEIDENTIFIER null,
       parentId UNIQUEIDENTIFIER null,
       controllerName NVARCHAR(255) null,
       actionName NVARCHAR(255) null,
       module NVARCHAR(255) null,
       url NVARCHAR(255) null,
	   LinkType NVARCHAR(50) null,
	   HasFriendlyUrl BIT CONSTRAINT [DF_MenuEntry_HasFriendlyUrl] DEFAULT((0)),	   
	   ShowInSiteMap BIT  CONSTRAINT [DF_MenuEntry_ShowInSiteMap] DEFAULT((1)),
       CONSTRAINT [PK_MenuEntry] primary key (id)
    )
   
    create table EntityTypes (
        id UNIQUEIDENTIFIER not null,
       type VARCHAR(50) not null,
       Name NVARCHAR(MAX) null,
       code NVARCHAR(255) null,
       Description nvarchar(max) null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       parentId UNIQUEIDENTIFIER null,       
       [image] UNIQUEIDENTIFIER null,
       WorkflowId UNIQUEIDENTIFIER null,  
	   TemplateId UNIQUEIDENTIFIER null,  
       MailingSummaryTemplateId UNIQUEIDENTIFIER null,
       ListSummaryTemplateId UNIQUEIDENTIFIER null,
       IsLocked  BIT not null,
	   IsProtected BIT not null CONSTRAINT [DF_EntityTypes_IsProtected] DEFAULT((0)),
	   NoInheritWorkflow BIT not null CONSTRAINT [DF_EntityTypes_NoInheritWorkflow] DEFAULT((0)),
	   NoInheritTemplate BIT not null CONSTRAINT [DF_EntityTypes_NoInheritTemplate] DEFAULT((0)),
	   NoInheritMailingSummaryTemplate BIT not null CONSTRAINT [DF_EntityTypes_NoInheritMailingSummaryTemplate] DEFAULT((0)),
       NoInheritListSummaryTemplate BIT not null CONSTRAINT [DF_EntityTypes_NoInheritListSummaryTemplate] DEFAULT((0)),
       Passive BIT,
       Record BIT,
	   OrderChildrenByDate BIT null CONSTRAINT [DF_EntityTypes_OrderChildrenByDate] DEFAULT((0)),
       CONSTRAINT [PK_EntityTypes] primary key (id),
	   [Active] [bit] NOT NULL DEFAULT 1,
	   [OldVersion] [nvarchar](max) NULL,
	   [VersionId] [uniqueidentifier] NULL
    )

	create table EntityTypesSchemas (
        EntityTypeBaseId UNIQUEIDENTIFIER not null,
       SchemaId INT not null,
	   CONSTRAINT [PK_EntityTypesSchemas] primary key (EntityTypeBaseId,SchemaId)
    )

    create table RolesUserTypes (
        UserTypeId UNIQUEIDENTIFIER not null,
       RoleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_RolesUserTypes] primary key (UserTypeId,RoleId)
    ) 
    
    create table [WorkflowLog] (
        Id UNIQUEIDENTIFIER not null,
       TargetId UNIQUEIDENTIFIER not null,
       PreviousState NVARCHAR(255) null,
       CurrentState NVARCHAR(255) null,
       DateState DATETIME not null,
       TransitionName NVARCHAR(255) null,
       UserName NVARCHAR(255) not null,
       Comments NVARCHAR(MAX) null,
       CONSTRAINT [PK_WorkflowLog] primary key (id)
    )
    
    create table Roles (
        id UNIQUEIDENTIFIER NOT NULL,
       name NVARCHAR(255) not null,
       description NVARCHAR(MAX) null,
       code NVARCHAR(70) not null,
       hidden BIT null,
       protected BIT null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       CONSTRAINT [PK_Roles] primary key (id),
	   CONSTRAINT [UQ_Roles_Code] unique (code)
    )

    create table RolesOrganizations (
        roleId UNIQUEIDENTIFIER not null,
       organizationId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_RolesOrganizations] primary key (roleId,organizationId)
	)
    

    create table RolesUserGroups (
        roleId UNIQUEIDENTIFIER not null,
       userGroupId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_RolesUserGroups] primary key (roleId,userGroupId)
    ) 

    create table RolesOrganizationGroups (
        roleId UNIQUEIDENTIFIER not null,
       organizationGroupId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_RolesOrganizationGroups] primary key (roleId,organizationGroupId)
    )

    create table OrganizationGroups (
        id UNIQUEIDENTIFIER NOT NULL,
       name NVARCHAR(255) not null,
	   code NVARCHAR(40) null,
       description NVARCHAR(MAX) null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       CONSTRAINT [PK_OrganizationGroups] primary key (id)
    )

    create table OrganizationsOrganizationGroups (
       organizationGroupId UNIQUEIDENTIFIER not null,
       organizationId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_OrganizationsOrganizationGroups] primary key (organizationGroupId,organizationId)
    ) 

    create table EventLog (
       id UNIQUEIDENTIFIER not null,
       userName NVARCHAR(255) not null,
       action NVARCHAR(255) not null,
       date DATETIME not null,
       IP NVARCHAR(255) null,
       target NVARCHAR(255) not null,
       targetName NVARCHAR(255) not null,
       TargetId UNIQUEIDENTIFIER not null,
       module NVARCHAR(255) not null,
       description NVARCHAR(MAX) null,
       parameters NVARCHAR(MAX) null,
       CONSTRAINT [PK_EventLog] primary key (id)
    )

    create table Fields (
       fieldId INT IDENTITY NOT NULL,        
       type NVARCHAR(255) not null,
       code NVARCHAR(255) null,
       name NVARCHAR(MAX) null,
	   Description NVARCHAR(MAX) null CONSTRAINT [DF_Fields_Description] DEFAULT(('<string default="es-ES"><value lang="es-ES"></value></string>')),
       defaultValue NVARCHAR(MAX) null,
       minValue NVARCHAR(255) null,
       maxValue NVARCHAR(255) null,       
       compulsory BIT null,
       searchable BIT null,
	   featured BIT not null CONSTRAINT [DF_Fields_Featured] DEFAULT((0)),
	   compressible BIT not null CONSTRAINT [DF_Fields_Compressible] DEFAULT((0)),
       [position] INT not null,
       schemaId INT null,
       masterListId UNIQUEIDENTIFIER null,
       showChildLists BIT NULL,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       CONSTRAINT [PK_Fields] primary key (fieldId)     
    )

    create table FieldViewRoles (
        fieldId INT not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_FieldViewRoles] primary key (fieldId,roleId)
    ) 

    create table FieldEditRoles (
        fieldId INT not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_FieldEditRoles] primary key (fieldId,roleId)
    ) 

    create table [Permissions] (
        id INT IDENTITY NOT NULL,
       role UNIQUEIDENTIFIER null,
       allow BIT not null,
       module NVARCHAR(255) null,
       action NVARCHAR(255) null,
       entity NVARCHAR(255) null,
       CONSTRAINT [PK_Permissions] primary key (id)
    )

    create table ListElements (
       id INT IDENTITY NOT NULL,
       value NVARCHAR(MAX) null,
       position INT null,
       fieldId INT null,
       Type NVARCHAR(255) not null CONSTRAINT [DF_ListElements_Type] DEFAULT(('field')),
       SiteId INT null,
	   ContentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_ListElements] primary key (id)
    )

    create table FieldValues (
        id INT IDENTITY NOT NULL,
       value NVARCHAR(MAX) not null,
       fieldId INT null,
       contentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_FieldValues] primary key (id)
    )

    create table UserGroups (
        id UNIQUEIDENTIFIER NOT NULL,
       name NVARCHAR(255) not null,
       code NVARCHAR(20) not null,
       description NVARCHAR(MAX) null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       CONSTRAINT [PK_UserGroups] primary key (id),
	   CONSTRAINT [UQ_UserGroups_Code] unique (code)
    )

    create table AccessLog (
        id INT IDENTITY NOT NULL,
       userId UNIQUEIDENTIFIER null,
       Action NVARCHAR(255) not null,
       Date DATETIME not null,
       IP NVARCHAR(255) null,
       IsSuccess BIT not null,
       Reason NVARCHAR(255) null,
       CONSTRAINT [PK_AccessLog] primary key (id)
    )

    create table Organizations (
       id UNIQUEIDENTIFIER NOT NULL,
       name NVARCHAR(255) null,
       description NVARCHAR(MAX) null,
       Code NVARCHAR(255) null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
	   Enabled BIT not null CONSTRAINT [DF_Organizations_Enabled] DEFAULT((1)),
       idOrganizationType UNIQUEIDENTIFIER null,
       contentId UNIQUEIDENTIFIER null,
       parentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Organizations] primary key (id),
	   CONSTRAINT [UQ_Organizations_ContentId] unique (contentId),
	   CONSTRAINT [UQ_Organizations_Code] unique (code)
    )

    create table MasterLists (
        id UNIQUEIDENTIFIER NOT NULL,        
       dateCreated DATETIME null,
       dateModified DATETIME null,
       [name] NVARCHAR(255) not null,
       code NVARCHAR(255) not null,
       isProtected bit not null CONSTRAINT [DF_MasterLists_IsProtected] DEFAULT((0)),
       CONSTRAINT [PK_MasterLists] primary key (id)
    )

    create table Workflows (
        Id UNIQUEIDENTIFIER not null,
       [Name] NVARCHAR(MAX) not null,
	   Code NVARCHAR(MAX) not null,
       IsAvailable BIT not null,
       IsFrozen BIT not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       WorkflowFile UNIQUEIDENTIFIER null,
	   EntityName NVARCHAR(80) not null CONSTRAINT [DF_Workflows_EntityName] DEFAULT(('Document')),
	   isProtected bit not null CONSTRAINT [DF_Workflows_IsProtected] DEFAULT((0)),
       CONSTRAINT [PK_Workflows] primary key (Id)
    )
    
    create table FriendlyRoutes (
        Id UNIQUEIDENTIFIER not null,
       Culture VARCHAR(8) null,
       Area VARCHAR(50) null,
       Controller VARCHAR(50) null,
       Action VARCHAR(100) null,
       Url NVARCHAR(MAX) null,
	   UrlParams NVARCHAR(MAX) null,
       contentId UNIQUEIDENTIFIER null,
	   menuId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_FriendlyRoutes] primary key (Id)
    )

    create table StaticContents (
       Id UNIQUEIDENTIFIER not null,
       Name NVARCHAR(255) null,
       Code NVARCHAR(70) not null,
       DateCreated DATETIME not null,
       DateModified DATETIME not null,
	   NoInheritPermissions BIT not null CONSTRAINT [DF_StaticContents_NoInheritPermissions] DEFAULT((0)),
	   Removed BIT not null DEFAULT((0)),
       [language] NVARCHAR(255) null,
	   HasCachedAcl BIT not null CONSTRAINT [DF_StaticContents_HasCachedAcl] DEFAULT((1)),
       parentId UNIQUEIDENTIFIER null,
       MetaTitle NVARCHAR(MAX) not null CONSTRAINT [DF_StaticContents_MetaTitle] DEFAULT(('<string default="es-ES"><value lang="es-ES"></value></string>')),
       MetaDescription NVARCHAR(MAX) not null CONSTRAINT [DF_StaticContents_MetaDescription] DEFAULT(('<string default="es-ES"><value lang="es-ES"></value></string>')),
       CONSTRAINT [PK_StaticContents] primary key (Id)
    )

	CREATE NONCLUSTERED INDEX [IX_StaticContents_ParentId] ON [StaticContents] ([parentId] ASC) WITH (PAD_INDEX  = OFF, STATISTICS_NORECOMPUTE  = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS  = ON, ALLOW_PAGE_LOCKS  = ON) ON [PRIMARY]

    create table OrganizationContents (
        organizationContentId UNIQUEIDENTIFIER not null,
       CONSTRAINT [PK_OrganizationContents] primary key (organizationContentId)
    )

    create table FileContents (
       contentId UNIQUEIDENTIFIER not null,
       Name NVARCHAR(MAX) not null,
       Code NVARCHAR(255) not null,
       Description NVARCHAR(MAX) null,
       MimeType NVARCHAR(255) not null,
       Hash NVARCHAR(255) null,
       RepositoryName NVARCHAR(255) not null,
       Size BIGINT null,
       Path NVARCHAR(255) null,
       CONSTRAINT [PK_FileContents] primary key (contentId)
    )
    
	create table FileUsersDownloaded (
        userId UNIQUEIDENTIFIER not null,
       contentId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_FileUsersDownloaded] primary key (userId,contentId)
    )

	 create table Annexes (
        annexId UNIQUEIDENTIFIER not null,
       CONSTRAINT [PK_Annexes] primary key (annexId)
    )

	create table Downloads (
        downloadId UNIQUEIDENTIFIER not null,
       Alt NVARCHAR(MAX) null,
       Title NVARCHAR(MAX) null,
	   Filetype NVARCHAR(255) null,
	   CONSTRAINT [PK_Downloads] primary key (downloadId)
    )
    create table UserContents (
        userContentId UNIQUEIDENTIFIER not null,
       CONSTRAINT [PK_UserContents] primary key (userContentId)
    )
    
    create table MessageLog (
        id UNIQUEIDENTIFIER not null,
        sender NVARCHAR(255) not null,
        recipient NVARCHAR(255) not null,
        sentdate DATETIME not null,
        transport NVARCHAR(255) not null,
        status NVARCHAR(255) not null,
        error NVARCHAR(255) null,
        subject NVARCHAR(255) null,
        body NVARCHAR(MAX) null
        CONSTRAINT [PK_MessageLog] primary key (id)
    )
    
     create table MenuEntryViewRoles (
        MenuEntryId UNIQUEIDENTIFIER not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_MenuEntryViewRoles] primary key (MenuEntryId,roleId)
    )
    
    create table SavedSearches (
        Id UNIQUEIDENTIFIER not null,
       Name NVARCHAR(255) not null,
	   Code NVARCHAR(255) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       ModuleName NVARCHAR(255) null,
       EntityName NVARCHAR(255) null,
       Operator NVARCHAR(255) null,
       SearchUrl NVARCHAR(MAX) not null,
       UserId UNIQUEIDENTIFIER not null,
	   SavedSearchCategoryId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_SavedSearches] primary key (id)
    )

	create table SavedSearchCategories (
        Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(50) not null,
       Name NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
       CONSTRAINT [PK_SavedSearchCategories] primary key (Id)
    )

	create table SavedSearchesViewRoles (
       SavedSearchId UNIQUEIDENTIFIER not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_SavedSearchesViewRoles] primary key (SavedSearchId,roleId)
    ) 

    create table SavedSearchesEditRoles (
       SavedSearchId UNIQUEIDENTIFIER not null,
       roleId UNIQUEIDENTIFIER not null,
	   CONSTRAINT [PK_SavedSearchesEditRoles] primary key (SavedSearchId,roleId)
    )		

    create table Templates (
       Id UNIQUEIDENTIFIER not null,
	   Code NVARCHAR(70) not null,
       Name NVARCHAR(255) not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       IsDefault BIT not null CONSTRAINT [DF_Templates_IsDefault] DEFAULT((0)),
       TemplateType NVARCHAR(50) not null,
       Entity NVARCHAR(50) not null,
       CONSTRAINT [PK_Templates] primary key (Id)
    )

	create table FilesTemplates (
       TemplateId UNIQUEIDENTIFIER not null,
       FileId UNIQUEIDENTIFIER not null
	   CONSTRAINT [PK_FilesTemplates] primary key (TemplateId,FileId)
    )

    create table Contacts (
        contactId UNIQUEIDENTIFIER not null,
       Email NVARCHAR(MAX) not null,
       FirstName NVARCHAR(MAX) not null,
       LastName NVARCHAR(MAX) not null,
       Organization NVARCHAR(MAX) null,
       Address NVARCHAR(MAX) null,
       Location NVARCHAR(MAX) null,
       Province NVARCHAR(MAX) null,
       Country NVARCHAR(MAX) null,
       BirthdayDate DATETIME null,
       LOPD BIT null,
       Origen NVARCHAR(MAX) null,
       CONSTRAINT [PK_Contacts] primary key (contactId)
    )

	create table StaticContentCategories (
       categoryId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
       IsProtected BIT not null CONSTRAINT [DF_StaticContentCategories_IsProtected] DEFAULT((0)),
       Entity NVARCHAR(50) not null,
       CONSTRAINT [PK_StaticContentCategories] primary key (categoryId)
    )

	create table Banners (
       Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(70) not null,
       Title NVARCHAR(MAX) null,
	   [Name] NVARCHAR(255) not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       CONSTRAINT [PK_Banners] primary key (Id)
    )

    create table BannerFiles (
        Id UNIQUEIDENTIFIER not null,
       Name NVARCHAR(MAX) not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       Title NVARCHAR(MAX) null,
       Description NVARCHAR(MAX) null,
       Link NVARCHAR(MAX) null,
       fileId UNIQUEIDENTIFIER null,
       BannerId UNIQUEIDENTIFIER null,
	   NewWindow BIT null,
        CONSTRAINT [PK_BannersFiles] primary key (Id)
    )

	 create table Forms (
        Id UNIQUEIDENTIFIER not null,
	   name NVARCHAR(MAX) not null,
       Code NVARCHAR(255) not null,
       Description NVARCHAR(MAX) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
	   isProtected bit not null CONSTRAINT [DF_Forms_IsProtected] DEFAULT((0)),
	   FormActionFile UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Forms] primary key (id)
    )
	
	create table FormFields (
        Id UNIQUEIDENTIFIER not null,
	   name NVARCHAR(MAX) not null,
       Code NVARCHAR(255) not null,
       Description NVARCHAR(MAX) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       Type NVARCHAR(255) null,
       Value NVARCHAR(MAX) null,
       Position INT null,
       Compulsory BIT null,
       MaxValue NVARCHAR(255) null,
       MinValue NVARCHAR(255) null,
       formId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_FormFields] primary key (id)
    )

	create table TempData (
        Id UNIQUEIDENTIFIER not null,
       Code NVARCHAR(100) not null unique,
       Value NVARCHAR(MAX) null,
       Username NVARCHAR(100) not null,
       [Description] NVARCHAR(MAX) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       DateToExpire DATETIME not null,
       primary key (Id)
    )

	create index IX_TempData_Code on TempData (Code)
    create index IX_TempData_Username on TempData (Username)

    alter table MasterListElements 
        add constraint FK_MasterListElement_ChildList 
        foreign key (childMasterId) 
        references MasterLists

    alter table MasterListElements 
        add constraint FK_MasterListListElements_MasterListElement
        foreign key (masterId) 
        references MasterLists

    alter table ListElements 
        add constraint FK_StaticContentMetaKeyWords_MetaTagListElement 
        foreign key (ContentId) 
        references StaticContents

    alter table ContentPermissions 
        add constraint FK_ContentPermission_StaticContent 
        foreign key (staticContentId) 
        references StaticContents
        on delete cascade

    alter table ContentPermissions 
        add constraint FK_ContentPermission_Role 
        foreign key (roleId) 
        references Roles

    alter table Menu 
        add constraint FK_Menu_RootEntry 
        foreign key (root) 
        references MenuEntry

    alter table Menu 
        add constraint FK_SiteViewMenus_Menu 
        foreign key (SiteViewId) 
        references SiteView

    alter table ContentRelations 
        add constraint FK_ContentRelation_Source 
        foreign key (source) 
        references StaticContents

    alter table ContentRelations 
        add constraint FK_ContentRelation_Target 
        foreign key (target) 
        references StaticContents

	alter table ContentRelations 
        add constraint FK_ContentRelation_RelationType 
        foreign key (relationType) 
        references ContentRelationsTypes

	alter table ContentRelationsTypesGroup 
        add constraint FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent 
        foreign key (RelationTypeIdForSourceContent) 
        references ContentRelationsTypes

	alter table ContentRelationsTypesGroup 
        add constraint FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent 
        foreign key (RelationTypeIdForTargetContent) 
        references ContentRelationsTypes

    alter table StaticContentLog 
        add constraint FK_StaticContentLog_User 
        foreign key (userId) 
        references Users

    alter table StaticContentLog 
        add constraint FK_StaticContentLog_StaticContent 
        foreign key (staticContentId) 
        references StaticContents

    alter table Users 
        add constraint FK_UserTypeUsers_User 
        foreign key (userTypeId) 
        references EntityTypes

    alter table Users 
        add constraint FK_User_Content 
        foreign key (contentId) 
        references StaticContents
        
    alter table RolesUsers 
        add constraint FK_Role_User 
        foreign key (roleId) 
        references Roles

    alter table RolesUsers 
        add constraint FK_User_Role 
        foreign key (userId) 
        references Users

    alter table UsersOrganizations 
        add constraint FK_User_Organization
        foreign key (organizationId) 
        references Organizations

    alter table UsersOrganizations 
        add constraint FK_Organization_User 
        foreign key (userId) 
        references Users

    alter table UsersUserGroups 
        add constraint FK_UserGroup_User 
        foreign key (groupId) 
        references UserGroups

    alter table UsersUserGroups 
        add constraint FK_User_UserGroup 
        foreign key (userId) 
        references Users

    alter table RolesSiteViews 
        add constraint FK_Roles_SiteView 
        foreign key (roleId) 
        references Roles

    alter table RolesSiteViews 
        add constraint FK_SiteView_Role 
        foreign key (siteViewId) 
        references SiteView

    alter table [MenuEntry] 
        add constraint FK_MenuEntry_StaticContent 
        foreign key (StaticContentId) 
        references StaticContents

    alter table MenuEntry 
        add constraint FK_MenuEntryChildEntries_ActionMenuEntry 
        foreign key (parentId) 
        references MenuEntry
    
	alter table MenuViewRoles 
        add constraint FK_Role_MenuViewRoles 
        foreign key (RoleId) 
        references Roles

    alter table MenuViewRoles 
        add constraint FK_Menu_MenuViewRoles 
        foreign key (MenuId) 
        references [Menu]

    alter table EntityTypes 
        add constraint FK_WorkflowEntityTypes_EntityTypeBase 
        foreign key (WorkflowId) 
        references Workflows

	alter table EntityTypes 
        add constraint FK_EntityTypeBase_Template 
        foreign key (TemplateId) 
        references Templates

     alter table EntityTypes 
        add constraint FK_EntityTypeBase_MailingSummaryTemplate 
        foreign key (MailingSummaryTemplateId) 
        references Templates

    alter table EntityTypes 
        add constraint FK_EntityTypeBase_ListSummaryTemplate 
        foreign key (ListSummaryTemplateId) 
        references Templates
        
    alter table EntityTypes 
        add constraint FK_EntityTypeChildren_EntityType 
        foreign key (parentId) 
        references EntityTypes
        
    alter table EntityTypesSchemas 
        add constraint FK_Schema_EntityTypeBase 
        foreign key (SchemaId) 
        references Schemas

    alter table EntityTypesSchemas 
        add constraint FK_EntityTypeBase_Schema 
        foreign key (EntityTypeBaseId) 
        references EntityTypes
        
    alter table RolesUserTypes 
        add constraint FK_UserTypes_RoleId 
        foreign key (RoleId) 
        references Roles

    alter table RolesUserTypes 
        add constraint userTypeId 
        foreign key (UserTypeId) 
        references EntityTypes
        
    alter table RolesOrganizations 
        add constraint FK_Organizations_OrganizationId 
        foreign key (organizationId) 
        references Organizations

    alter table RolesOrganizations 
        add constraint FK_Organizations_RoleId 
        foreign key (roleId) 
        references Roles

    alter table RolesUserGroups 
        add constraint FK_UserGroup_Role 
        foreign key (userGroupId) 
        references UserGroups

    alter table RolesUserGroups 
        add constraint FK_UserGroups_RoleId 
        foreign key (roleId) 
        references Roles

    alter table RolesOrganizationGroups 
        add constraint FK_Roles_OrganizationGroupId 
        foreign key (organizationGroupId) 
        references OrganizationGroups

    alter table RolesOrganizationGroups 
        add constraint FK_OrganizationGroups_RoleId 
        foreign key (roleId) 
        references Roles

    alter table OrganizationsOrganizationGroups 
        add constraint FK_Organization_OrganizationGroup 
        foreign key (organizationId) 
        references Organizations

    alter table OrganizationsOrganizationGroups 
        add constraint FK_OrganizationGroup_Organization 
        foreign key (organizationGroupId) 
        references OrganizationGroups

    alter table Fields 
        add constraint FK_SchemaFields_Field 
        foreign key (schemaId) 
        references Schemas

    alter table Fields 
        add constraint FK_Field_MasterList 
        foreign key (masterListId) 
        references MasterLists

    alter table FieldViewRoles 
        add constraint FK_FieldViewRoles_RoleId 
        foreign key (roleId) 
        references Roles

    alter table FieldViewRoles 
        add constraint FK_FieldViewRoles_FieldId 
        foreign key (fieldId) 
        references Fields

    alter table FieldEditRoles 
        add constraint FK_FieldEditRoles_RoleId 
        foreign key (roleId) 
        references Roles

    alter table FieldEditRoles 
        add constraint FK_FieldEditRoles_FieldId 
        foreign key (fieldId) 
        references Fields

    alter table Permissions 
        add constraint FK_Permission_Role 
        foreign key (Role) 
        references Roles
       
	alter table AclCacheHierarchies 
        add constraint FK_AclCacheHierarchy_Parent 
        foreign key (ParentId) 
        references StaticContents

    alter table AclCacheHierarchies 
        add constraint FK_AclCacheHierarchy_Child 
        foreign key (ChildId) 
        references StaticContents

       
    alter table AclCacheEntries 
        add constraint FK_AclEntry_Role 
        foreign key (RoleId) 
        references Roles


    alter table AclCacheEntries 
        add constraint FK_StaticContentAclEntries_AclEntry 
        foreign key (contentId) 
        references StaticContents

    alter table TasksRoles
        add constraint FK_Task_Role 
        foreign key (TaskId) 
        references Tasks

    alter table TasksRoles
        add constraint FK_Role_Task 
        foreign key (RoleId) 
        references Roles             

    alter table Workflows 
        add constraint FK_Workflow_WorkflowFile 
        foreign key (WorkflowFile) 
        references FileContents

    alter table FriendlyRoutes 
        add constraint FK_FriendlyRoute_Content 
        foreign key (contentId) 
        references StaticContents        

    alter table FriendlyRoutes 
        add constraint FK_FriendlyRoute_MenuEntry 
        foreign key (menuId) 
        references [MenuEntry]

    alter table ListElements 
        add constraint FK_FieldListElements_ListElement 
        foreign key (fieldId) 
        references Fields

    alter table ListElements 
        add constraint FK_SiteViewKeyWords_MetaTagListElement 
        foreign key (SiteId) 
        references [SiteView]

    alter table FieldValues 
        add constraint FK_FieldFieldValues_FieldValue 
        foreign key (fieldId) 
        references Fields

    alter table FieldValues 
        add constraint FK_StaticContentFieldValues_FieldValue 
        foreign key (contentId) 
        references StaticContents

    alter table AccessLog 
        add constraint FK_AccessLog_User 
        foreign key (userId) 
        references Users

    alter table Organizations 
        add constraint FK_OrganizationTypeOrganizations_Organization 
        foreign key (idOrganizationType) 
        references EntityTypes

    alter table Organizations 
        add constraint FK_Organization_Content 
        foreign key (contentId) 
        references OrganizationContents

    alter table Organizations 
        add constraint FK_OrganizationChildren_Organization 
        foreign key (parentId) 
        references Organizations

    alter table StaticContents 
        add constraint FK_StaticContentContents_StaticContent 
        foreign key (parentId) 
        references StaticContents

    alter table OrganizationContents 
        add constraint FK_OrganizationContent_Organizationcontent 
        foreign key (organizationContentId) 
        references StaticContents

    alter table FileContents 
        add constraint FK_File_Content 
        foreign key (contentId) 
        references StaticContents     

	alter table FileUsersDownloaded 
        add constraint FK_User_Filecontent
        foreign key (contentId) 
        references FileContents

    alter table FileUsersDownloaded 
        add constraint FK_Filecontent_User
        foreign key (userId) 
        references Users

	alter table Annexes 
        add constraint FK_Annex_Annex 
        foreign key (annexId) 
        references FileContents

    alter table Downloads 
        add constraint FK_DownloadFile_File 
        foreign key (downloadId) 
        references FileContents
		        
    alter table UserContents 
        add constraint FK_UserContent_Usercontent 
        foreign key (userContentId) 
        references StaticContents 
        
    alter table MenuEntryViewRoles 
        add constraint roleMenuEntryId 
        foreign key (RoleId) 
        references Roles

    alter table MenuEntryViewRoles 
        add constraint menuEntryId 
        foreign key (MenuEntryId) 
        references [MenuEntry]  

    alter table SavedSearches 
        add constraint FK_SavedSearch_User 
        foreign key (UserId) 
        references Users        
        
    alter table SavedSearchesViewRoles 
        add constraint FK_SavedSearchesViewRoles_RoleId 
        foreign key (roleId) 
        references Roles

    alter table SavedSearchesViewRoles 
        add constraint FK_SavedSearchesViewRoles_SearchId 
        foreign key (SavedSearchId) 
        references SavedSearches

    alter table SavedSearchesEditRoles 
        add constraint FK_SavedSearchesEditRoles_RoleId 
        foreign key (roleId) 
        references Roles

    alter table SavedSearchesEditRoles 
        add constraint FK_SavedSearchesEditRoles_SearchId 
        foreign key (SavedSearchId) 
        references SavedSearches

    alter table SavedSearches 
        add constraint FK_SavedSearchCategorySavedSearchs_SavedSearch 
        foreign key (SavedSearchCategoryId) 
        references SavedSearchCategories

	alter table Tasks 
        add constraint FK_TaskCategoryTasks_Task 
        foreign key (CategoryId) 
        references TaskCategories

    alter table SiteView
        add constraint FK_SiteView_Logo 
        foreign key (LogoId) 
        references FileContents

    alter table [SiteView] 
        add constraint FK_SiteView_NotFoundImage 
        foreign key (NotFoundImageId) 
        references FileContents


	alter table Contacts 
        add constraint FK_Contact_Contact 
        foreign key (contactId) 
        references StaticContents


   alter table Comments 
        add constraint ContentId 
        foreign key (ContentId) 
        references StaticContents

    alter table Comments 
        add constraint FK_StaticContentComments_Comment 
        foreign key (staticContentId) 
        references StaticContents


 alter table StaticContentCategories 
        add constraint FK_StaticContentCategory_Category 
        foreign key (categoryId) 
        references StaticContents

   alter table FilesTemplates 
        add constraint FK_FilesTemplates_FileId
        foreign key (FileId) 
        references FileContents

   alter table FilesTemplates 
        add constraint FK_FilesTemplates_TemplateId
        foreign key (TemplateId) 
        references Templates

    alter table BannerFiles 
        add constraint FK_BannerFile_DownloadFile 
        foreign key (fileId) 
        references Downloads

    alter table BannerFiles 
        add constraint FK_BannerFiles_BannerFile 
        foreign key (BannerId) 
        references Banners

	alter table FormFields 
        add constraint FKD62C7740CBCD22E7 
        foreign key (formId) 
        references Forms ON DELETE CASCADE

	  alter table Forms 
        add constraint FK_Form_FormActionFile 
        foreign key (FormActionFile) 
        references FileContents


