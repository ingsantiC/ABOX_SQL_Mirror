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
       allow BIT not null,
       permission NVARCHAR(255) null,
       CONSTRAINT [PK_ContentPermissions] primary key (id)
    )


    create table Schemas (
       id INT IDENTITY NOT NULL,
       code NVARCHAR(255) null,
	   name NVARCHAR(MAX) not null,
       entity NVARCHAR(255) not null,
       description NVARCHAR(MAX) null,
       hidden BIT null,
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
       hidden BIT not null,
       customizable BIT not null,
       defaultRoute NVARCHAR(255) null,
	   defaultRouteTarget NVARCHAR(255) null,
       root UNIQUEIDENTIFIER null,
       SiteViewId INT null,
       ModuleName NVARCHAR(255) not null,
	   StaticContentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Menu] primary key (id)
    )

    create table ContentRelations (
        id INT IDENTITY NOT NULL,
       source UNIQUEIDENTIFIER null,
       target UNIQUEIDENTIFIER null,
       position INT null,
       CONSTRAINT [PK_ContentRelations] primary key (id)
    )

    create table StaticContentLog (
       id INT IDENTITY NOT NULL,
       userId UNIQUEIDENTIFIER null,
       staticContentId UNIQUEIDENTIFIER null,
	   Target NVARCHAR(255) default 'Adapting.Document.Domain.Document, Adapting.Document'  not null,
       Module NVARCHAR(255) default 'document'  not null,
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
       Allow BIT null,
       PermissionName NVARCHAR(MAX) null,
       RoleId UNIQUEIDENTIFIER null,
       contentId UNIQUEIDENTIFIER null,
	    CONSTRAINT [PK_AclCacheEntries] primary key (id)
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
	   SourceState NVARCHAR(255) null,
	   IsArchived bit not null CONSTRAINT [DF_Tasks_IsArchived] DEFAULT((0)),	   
	   ArchivedTime DATETIME null,
	   IsCompleted bit not null CONSTRAINT [DF_Tasks_IsCompleted] DEFAULT((0)),
	   CompletedTime DATETIME null,
	   Description NVARCHAR(MAX) null,
	   UserCreator NVARCHAR(255) null,
	   WorkflowId UNIQUEIDENTIFIER null,
	   TransitionName NVARCHAR(255) null,
	   Progress NVARCHAR(20) null default '0 %',
	   CategoryId UNIQUEIDENTIFIER null,
	   Link NVARCHAR(255) null,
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
       isDefault BIT not null,
	   isProtected BIT not null CONSTRAINT [DF_SiteView_IsProtected] DEFAULT((0)),
	   LogoId UNIQUEIDENTIFIER null,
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
       parameters NVARCHAR(255) null,
       target NVARCHAR(255) null,
	   staticContentId UNIQUEIDENTIFIER null,
       parentId UNIQUEIDENTIFIER null,
       controllerName NVARCHAR(255) null,
       actionName NVARCHAR(255) null,
       module NVARCHAR(255) null,
       url NVARCHAR(255) null,
	   LinkType NVARCHAR(50) null,
       CONSTRAINT [PK_MenuEntry] primary key (id)
    )
   
    create table EntityTypes (
        id UNIQUEIDENTIFIER not null,
       type NVARCHAR(255) not null,
       Name NVARCHAR(MAX) null,
       code NVARCHAR(255) null,
       Description nvarchar(max) null,
       dateCreated DATETIME null,
       dateModified DATETIME null,
       parentId UNIQUEIDENTIFIER null,       
       [image] UNIQUEIDENTIFIER null,
       WorkflowId UNIQUEIDENTIFIER null,  
	   TemplateId UNIQUEIDENTIFIER null,  
       IsLocked  BIT not null,
	   IsProtected BIT not null CONSTRAINT [DF_EntityTypes_IsProtected] DEFAULT((0)),
	   NoInheritWorkflow BIT not null CONSTRAINT [DF_EntityTypes_NoInheritWorkflow] DEFAULT((0)),
	   NoInheritTemplate BIT not null CONSTRAINT [DF_EntityTypes_NoInheritTemplate] DEFAULT((0)),
       Passive BIT,
       Record BIT,
       CONSTRAINT [PK_EntityTypes] primary key (id)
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
	   Description NVARCHAR(MAX) default '<string default="es-ES"><value lang="es-ES"></value></string>'  null,
       defaultValue NVARCHAR(MAX) null,
       minValue NVARCHAR(255) null,
       maxValue NVARCHAR(255) null,       
       compulsory BIT null,
       searchable BIT null,
	   featured BIT null DEFAULT('false'),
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
	    Enabled BIT default 1 not null,
       idOrganizationType UNIQUEIDENTIFIER null,
       contentId UNIQUEIDENTIFIER null,
       parentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Organizations] primary key (id),
	   CONSTRAINT [UQ_Organizations_ContentId] unique (contentId)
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
	   EntityName NVARCHAR(80) default 'Document'  not null,
	   isProtected bit not null CONSTRAINT [DF_Workflows_IsProtected] DEFAULT((0)),
       CONSTRAINT [PK_Workflows] primary key (Id)
    )
    
    create table StaticContents (
       Id UNIQUEIDENTIFIER not null,
       Name NVARCHAR(255) null,
       Code NVARCHAR(70) not null,
       DateCreated DATETIME not null,
       DateModified DATETIME not null,
	   NoInheritPermissions BIT DEFAULT((0)) not null,
       [language] NVARCHAR(255) null,
	   HasCachedAcl BIT default 1  not null,
       parentId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_StaticContents] primary key (Id)
    )

    create table FileCategories (
       categoryId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
	   isProtected bit not null CONSTRAINT [DF_FileCategories_IsProtected] DEFAULT((0)),
	   CONSTRAINT [PK_FileCategories] primary key (categoryId)
    )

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
       DateCreated DATETIME null,
       DateModified DATETIME null,
       ModuleName NVARCHAR(255) null,
       EntityName NVARCHAR(255) null,
       Operator NVARCHAR(255) null,
       SearchUrl NVARCHAR(MAX) not null,
       UserId UNIQUEIDENTIFIER not null,
       CONSTRAINT [PK_SavedSearches] primary key (id)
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
       Name NVARCHAR(255) not null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       IsDefault BIT not null DEFAULT ('false'),
       TemplateType NVARCHAR(255) null,
       TemplateFile UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Templates] primary key (Id)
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
        
    alter table MasterListElements 
        add constraint FK_MasterListElement_ChildList 
        foreign key (childMasterId) 
        references MasterLists

    alter table MasterListElements 
        add constraint FK_MasterListListElements_MasterListElement
        foreign key (masterId) 
        references MasterLists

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
    
    alter table EntityTypes 
        add constraint FK_WorkflowEntityTypes_EntityTypeBase 
        foreign key (WorkflowId) 
        references Workflows

	alter table EntityTypes 
        add constraint FK_EntityTypeBase_Template 
        foreign key (TemplateId) 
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
        
    alter table ListElements 
        add constraint FK_FieldListElements_ListElement 
        foreign key (fieldId) 
        references Fields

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

    alter table FileCategories 
        add constraint FK_FileCategory_Category 
        foreign key (categoryId) 
        references StaticContents

    alter table OrganizationContents 
        add constraint FK_OrganizationContent_Organizationcontent 
        foreign key (organizationContentId) 
        references StaticContents

    alter table FileContents 
        add constraint FK_File_Content 
        foreign key (contentId) 
        references StaticContents     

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

	alter table Tasks 
        add constraint FK_TaskCategoryTasks_Task 
        foreign key (CategoryId) 
        references TaskCategories

    alter table Templates 
        add constraint FK_Template_TemplateFile 
        foreign key (TemplateFile) 
        references FileContents

    alter table SiteView
        add constraint FK_SiteView_Logo 
        foreign key (LogoId) 
        references FileContents

	alter table Contacts 
        add constraint FK_Contact_Contact 
        foreign key (contactId) 
        references StaticContents
