if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MasterListElement_ChildList]') AND parent_object_id = OBJECT_ID('MasterListElements'))
alter table MasterListElements  drop constraint FK_MasterListElement_ChildList


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MasterListListElements_MasterListElement]') AND parent_object_id = OBJECT_ID('MasterListElements'))
alter table MasterListElements  drop constraint FK_MasterListListElements_MasterListElement


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentPermission_StaticContent]') AND parent_object_id = OBJECT_ID('ContentPermissions'))
alter table ContentPermissions  drop constraint FK_ContentPermission_StaticContent


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentPermission_Role]') AND parent_object_id = OBJECT_ID('ContentPermissions'))
alter table ContentPermissions  drop constraint FK_ContentPermission_Role


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_Schema]') AND parent_object_id = OBJECT_ID('EntityTypesSchemas'))
alter table EntityTypesSchemas  drop constraint FK_EntityTypeBase_Schema


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Menu_RootEntry]') AND parent_object_id = OBJECT_ID('Menu'))
alter table Menu  drop constraint FK_Menu_RootEntry


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteViewMenus_Menu]') AND parent_object_id = OBJECT_ID('Menu'))
alter table Menu  drop constraint FK_SiteViewMenus_Menu

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Role_MenuViewRoles]') AND parent_object_id = OBJECT_ID('MenuViewRoles'))
alter table MenuViewRoles  drop constraint FK_Role_MenuViewRoles

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Menu_MenuViewRoles]') AND parent_object_id = OBJECT_ID('MenuViewRoles'))
alter table MenuViewRoles  drop constraint FK_Menu_MenuViewRoles

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelation_Source]') AND parent_object_id = OBJECT_ID('ContentRelations'))
alter table ContentRelations  drop constraint FK_ContentRelation_Source

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelation_Target]') AND parent_object_id = OBJECT_ID('ContentRelations'))
alter table ContentRelations  drop constraint FK_ContentRelation_Target

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelation_RelationType]') AND parent_object_id = OBJECT_ID('ContentRelations'))
alter table ContentRelations  drop constraint FK_ContentRelation_RelationType

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent ]') AND parent_object_id = OBJECT_ID('ContentRelationsTypesGroup'))
alter table ContentRelationsTypesGroup  drop constraint FK_ContentRelationsTypesGroup_RelationTypeIdForSourceContent

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent ]') AND parent_object_id = OBJECT_ID('ContentRelationsTypesGroup'))
alter table ContentRelationsTypesGroup  drop constraint FK_ContentRelationsTypesGroup_RelationTypeIdForTargetContent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentLog_User]') AND parent_object_id = OBJECT_ID('StaticContentLog'))
alter table StaticContentLog  drop constraint FK_StaticContentLog_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentLog_StaticContent]') AND parent_object_id = OBJECT_ID('StaticContentLog'))
alter table StaticContentLog  drop constraint FK_StaticContentLog_StaticContent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclEntry_Role]') AND parent_object_id = OBJECT_ID('AclCacheEntries'))
alter table AclCacheEntries  drop constraint FK_AclEntry_Role

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentAclEntries_AclEntry]') AND parent_object_id = OBJECT_ID('AclCacheEntries'))
alter table AclCacheEntries  drop constraint FK_StaticContentAclEntries_AclEntry

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FileCategory_Category]') AND parent_object_id = OBJECT_ID('FileCategories'))
alter table FileCategories  drop constraint FK_FileCategory_Category

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserTypeUsers_User]') AND parent_object_id = OBJECT_ID('Users'))
alter table Users  drop constraint FK_UserTypeUsers_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_User_Content]') AND parent_object_id = OBJECT_ID('Users'))
alter table Users  drop constraint FK_User_Content


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Role_User]') AND parent_object_id = OBJECT_ID('RolesUsers'))
alter table RolesUsers  drop constraint FK_Role_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_User_Role]') AND parent_object_id = OBJECT_ID('RolesUsers'))
alter table RolesUsers  drop constraint FK_User_Role


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_User_Organization]') AND parent_object_id = OBJECT_ID('UsersOrganizations'))
alter table UsersOrganizations  drop constraint FK_User_Organization


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Organization_User]') AND parent_object_id = OBJECT_ID('UsersOrganizations'))
alter table UsersOrganizations  drop constraint FK_Organization_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserGroup_User]') AND parent_object_id = OBJECT_ID('UsersUserGroups'))
alter table UsersUserGroups  drop constraint FK_UserGroup_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_User_UserGroup]') AND parent_object_id = OBJECT_ID('UsersUserGroups'))
alter table UsersUserGroups  drop constraint FK_User_UserGroup

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteView_Logo]') AND parent_object_id = OBJECT_ID('SiteView'))
alter table SiteView  drop constraint FK_SiteView_Logo

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteView_NotFoundImage]') AND parent_object_id = OBJECT_ID('[SiteView]'))
alter table [SiteView]  drop constraint FK_SiteView_NotFoundImage


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Roles_SiteView]') AND parent_object_id = OBJECT_ID('RolesSiteViews'))
alter table RolesSiteViews  drop constraint FK_Roles_SiteView


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteView_Role]') AND parent_object_id = OBJECT_ID('RolesSiteViews'))
alter table RolesSiteViews  drop constraint FK_SiteView_Role


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MenuEntryChildEntries_ActionMenuEntry]') AND parent_object_id = OBJECT_ID('MenuEntry'))
alter table MenuEntry  drop constraint FK_MenuEntryChildEntries_ActionMenuEntry


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WorkflowEntityTypes_EntityTypeBase]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_WorkflowEntityTypes_EntityTypeBase

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeChildren_EntityType]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_EntityTypeChildren_EntityType


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Schema_EntityTypeBase]') AND parent_object_id = OBJECT_ID('EntityTypesSchemas'))
alter table EntityTypesSchemas  drop constraint FK_Schema_EntityTypeBase


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Schema_EntityTypeBase]') AND parent_object_id = OBJECT_ID('EntityTypesSchemas'))
alter table EntityTypesSchemas  drop constraint FK_Schema_EntityTypeBase


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserTypes_RoleId]') AND parent_object_id = OBJECT_ID('RolesUserTypes'))
alter table RolesUserTypes  drop constraint FK_UserTypes_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[userTypeId]') AND parent_object_id = OBJECT_ID('RolesUserTypes'))
alter table RolesUserTypes  drop constraint userTypeId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Organizations_OrganizationId]') AND parent_object_id = OBJECT_ID('RolesOrganizations'))
alter table RolesOrganizations  drop constraint FK_Organizations_OrganizationId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Organizations_RoleId]') AND parent_object_id = OBJECT_ID('RolesOrganizations'))
alter table RolesOrganizations  drop constraint FK_Organizations_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserGroup_Role]') AND parent_object_id = OBJECT_ID('RolesUserGroups'))
alter table RolesUserGroups  drop constraint FK_UserGroup_Role


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserGroups_RoleId]') AND parent_object_id = OBJECT_ID('RolesUserGroups'))
alter table RolesUserGroups  drop constraint FK_UserGroups_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Roles_OrganizationGroupId]') AND parent_object_id = OBJECT_ID('RolesOrganizationGroups'))
alter table RolesOrganizationGroups  drop constraint FK_Roles_OrganizationGroupId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_OrganizationGroups_RoleId]') AND parent_object_id = OBJECT_ID('RolesOrganizationGroups'))
alter table RolesOrganizationGroups  drop constraint FK_OrganizationGroups_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Organization_OrganizationGroup]') AND parent_object_id = OBJECT_ID('OrganizationsOrganizationGroups'))
alter table OrganizationsOrganizationGroups  drop constraint FK_Organization_OrganizationGroup


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_OrganizationGroup_Organization]') AND parent_object_id = OBJECT_ID('OrganizationsOrganizationGroups'))
alter table OrganizationsOrganizationGroups  drop constraint FK_OrganizationGroup_Organization


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK137BABFF741BB401]') AND parent_object_id = OBJECT_ID('EventLog'))
alter table EventLog  drop constraint FK137BABFF741BB401


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SchemaFields_Field]') AND parent_object_id = OBJECT_ID('Fields'))
alter table Fields  drop constraint FK_SchemaFields_Field


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Field_MasterList]') AND parent_object_id = OBJECT_ID('Fields'))
alter table Fields  drop constraint FK_Field_MasterList


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldViewRoles_RoleId]') AND parent_object_id = OBJECT_ID('FieldViewRoles'))
alter table FieldViewRoles  drop constraint FK_FieldViewRoles_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldViewRoles_FieldId]') AND parent_object_id = OBJECT_ID('FieldViewRoles'))
alter table FieldViewRoles  drop constraint FK_FieldViewRoles_FieldId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldEditRoles_RoleId]') AND parent_object_id = OBJECT_ID('FieldEditRoles'))
alter table FieldEditRoles  drop constraint FK_FieldEditRoles_RoleId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldEditRoles_FieldId]') AND parent_object_id = OBJECT_ID('FieldEditRoles'))
alter table FieldEditRoles  drop constraint FK_FieldEditRoles_FieldId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Permission_Role]') AND parent_object_id = OBJECT_ID('Permissions'))
alter table Permissions  drop constraint FK_Permission_Role

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclCacheHierarchy_Parent]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
alter table AclCacheHierarchies  drop constraint FK_AclCacheHierarchy_Parent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AclCacheHierarchy_Child]') AND parent_object_id = OBJECT_ID('AclCacheHierarchies'))
alter table AclCacheHierarchies  drop constraint FK_AclCacheHierarchy_Child

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Task_Role]') AND parent_object_id = OBJECT_ID('TasksRoles'))
alter table TasksRoles  drop constraint FK_Task_Role

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Role_Task]') AND parent_object_id = OBJECT_ID('TasksRoles'))
alter table TasksRoles  drop constraint FK_Role_Task

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Workflow_WorkflowFile]') AND parent_object_id = OBJECT_ID('Workflows'))
alter table Workflows  drop constraint FK_Workflow_WorkflowFile

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FriendlyRoute_Content]') AND parent_object_id = OBJECT_ID('FriendlyRoutes'))
alter table FriendlyRoutes  drop constraint FK_FriendlyRoute_Content

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FriendlyRoute_MenuEntry]') AND parent_object_id = OBJECT_ID('FriendlyRoutes'))
alter table FriendlyRoutes  drop constraint FK_FriendlyRoute_MenuEntry

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldListElements_ListElement]') AND parent_object_id = OBJECT_ID('ListElements'))
alter table ListElements  drop constraint FK_FieldListElements_ListElement

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SiteViewKeyWords_MetaTagListElement]') AND parent_object_id = OBJECT_ID('ListElements'))
alter table ListElements  drop constraint FK_SiteViewKeyWords_MetaTagListElement

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentMetaKeyWords_MetaTagListElement]') AND parent_object_id = OBJECT_ID('ListElements'))
alter table ListElements  drop constraint FK_StaticContentMetaKeyWords_MetaTagListElement

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FieldFieldValues_FieldValue]') AND parent_object_id = OBJECT_ID('FieldValues'))
alter table FieldValues  drop constraint FK_FieldFieldValues_FieldValue


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentFieldValues_FieldValue]') AND parent_object_id = OBJECT_ID('FieldValues'))
alter table FieldValues  drop constraint FK_StaticContentFieldValues_FieldValue


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AccessLog_User]') AND parent_object_id = OBJECT_ID('AccessLog'))
alter table AccessLog  drop constraint FK_AccessLog_User


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_OrganizationTypeOrganizations_Organization]') AND parent_object_id = OBJECT_ID('Organizations'))
alter table Organizations  drop constraint FK_OrganizationTypeOrganizations_Organization


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Organization_Content]') AND parent_object_id = OBJECT_ID('Organizations'))
alter table Organizations  drop constraint FK_Organization_Content


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_OrganizationChildren_Organization]') AND parent_object_id = OBJECT_ID('Organizations'))
alter table Organizations  drop constraint FK_OrganizationChildren_Organization

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentContents_StaticContent]') AND parent_object_id = OBJECT_ID('StaticContents'))
alter table StaticContents  drop constraint FK_StaticContentContents_StaticContent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_OrganizationContent_Organizationcontent]') AND parent_object_id = OBJECT_ID('OrganizationContents'))
alter table OrganizationContents  drop constraint FK_OrganizationContent_Organizationcontent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_File_Content]') AND parent_object_id = OBJECT_ID('FileContents'))
alter table FileContents  drop constraint FK_File_Content

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_User_Filecontent]') AND parent_object_id = OBJECT_ID('FileUsersDownloaded'))
alter table FileUsersDownloaded  drop constraint FK_User_Filecontent

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Filecontent_User]') AND parent_object_id = OBJECT_ID('FileUsersDownloaded'))
alter table FileUsersDownloaded  drop constraint FK_Filecontent_User

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Annex_Annex]') AND parent_object_id = OBJECT_ID('Annexes'))
alter table Annexes  drop constraint FK_Annex_Annex

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DownloadFile_File]') AND parent_object_id = OBJECT_ID('Downloads'))
alter table Downloads  drop constraint FK_DownloadFile_File

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_UserContent_Usercontent]') AND parent_object_id = OBJECT_ID('UserContents'))
alter table UserContents  drop constraint FK_UserContent_Usercontent

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[roleMenuEntryId]') AND parent_object_id = OBJECT_ID('MenuEntryViewRoles'))
alter table MenuEntryViewRoles  drop constraint roleMenuEntryId

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[menuEntryId]') AND parent_object_id = OBJECT_ID('MenuEntryViewRoles'))
alter table MenuEntryViewRoles  drop constraint menuEntryId

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SavedSearch_User]') AND parent_object_id = OBJECT_ID('SavedSearches'))
alter table SavedSearches  drop constraint FK_SavedSearch_User

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[roleId]') AND parent_object_id = OBJECT_ID('SavedSearchesViewRoles'))
alter table SavedSearchesViewRoles  drop constraint roleId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[searchId]') AND parent_object_id = OBJECT_ID('SavedSearchesViewRoles'))
alter table SavedSearchesViewRoles  drop constraint searchId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[roleId]') AND parent_object_id = OBJECT_ID('SavedSearchesEditRoles'))
alter table SavedSearchesEditRoles  drop constraint roleId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[searchId]') AND parent_object_id = OBJECT_ID('SavedSearchesEditRoles'))
alter table SavedSearchesEditRoles  drop constraint searchId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_TaskCategoryTasks_Task]') AND parent_object_id = OBJECT_ID('Tasks'))
alter table Tasks  drop constraint FK_TaskCategoryTasks_Task

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Contact_Contact]') AND parent_object_id = OBJECT_ID('Contacts'))
alter table Contacts  drop constraint FK_Contact_Contact

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MenuEntry_StaticContent]') AND parent_object_id = OBJECT_ID('[MenuEntry]'))
alter table [MenuEntry]  drop constraint FK_MenuEntry_StaticContent

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Contact_Contact]') AND parent_object_id = OBJECT_ID('Contacts')) alter table Contacts  drop constraint FK_Contact_Contact

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_Template]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_EntityTypeBase_Template

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_MailingSummaryTemplate]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_EntityTypeBase_MailingSummaryTemplate

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_EntityTypeBase_ListSummaryTemplate]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_EntityTypeBase_ListSummaryTemplate

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[ContentId]') AND parent_object_id = OBJECT_ID('dbo.Comments'))
alter table Comments  drop constraint ContentId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentComments_Comment]') AND parent_object_id = OBJECT_ID('Comments'))
alter table Comments  drop constraint FK_StaticContentComments_Comment

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_StaticContentCategory_Category]') AND parent_object_id = OBJECT_ID('StaticContentCategories'))
alter table StaticContentCategories  drop constraint FK_StaticContentCategory_Category

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FilesTemplates_TemplateId]') AND parent_object_id = OBJECT_ID('FilesTemplates'))
alter table FilesTemplates  drop constraint FK_FilesTemplates_TemplateId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FilesTemplates_FileId]') AND parent_object_id = OBJECT_ID('FilesTemplates'))
alter table FilesTemplates  drop constraint FK_FilesTemplates_FileId

	    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_BannerFile_DownloadFile]') AND parent_object_id = OBJECT_ID('BannerFiles'))
alter table BannerFiles  drop constraint FK_BannerFile_DownloadFile


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_BannerFiles_BannerFile]') AND parent_object_id = OBJECT_ID('BannerFiles'))
alter table BannerFiles  drop constraint FK_BannerFiles_BannerFile

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Form_FormActionFile]') AND parent_object_id = OBJECT_ID('Forms'))
alter table Forms  drop constraint FK_Form_FormActionFile

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'aboxlaboriginal.dbo.[FK_SavedSearchCategorySavedSearchs_SavedSearch]') AND parent_object_id = OBJECT_ID('aboxlaboriginal.dbo.SavedSearches'))
alter table aboxlaboriginal.dbo.SavedSearches  drop constraint FK_SavedSearchCategorySavedSearchs_SavedSearch

	if exists (select * from dbo.sysobjects where id = object_id(N'MasterListElements') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MasterListElements

    if exists (select * from dbo.sysobjects where id = object_id(N'ContentPermissions') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table ContentPermissions

    if exists (select * from dbo.sysobjects where id = object_id(N'Schemas') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Schemas

    if exists (select * from dbo.sysobjects where id = object_id(N'Menu') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Menu

	if exists (select * from dbo.sysobjects where id = object_id(N'MenuViewRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MenuViewRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'ContentRelations') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table ContentRelations

	if exists (select * from dbo.sysobjects where id = object_id(N'ContentRelationsTypes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table ContentRelationsTypes

	if exists (select * from dbo.sysobjects where id = object_id(N'ContentRelationsTypesGroup ') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table ContentRelationsTypesGroup

    if exists (select * from dbo.sysobjects where id = object_id(N'StaticContentLog') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table StaticContentLog

    if exists (select * from dbo.sysobjects where id = object_id(N'Users') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Users

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesUsers') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesUsers

    if exists (select * from dbo.sysobjects where id = object_id(N'UsersOrganizations') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table UsersOrganizations

    if exists (select * from dbo.sysobjects where id = object_id(N'UsersUserGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table UsersUserGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'Configuration') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Configuration
   
    if exists (select * from dbo.sysobjects where id = object_id(N'[AclCacheEntries]') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table [AclCacheEntries]

	if exists (select * from dbo.sysobjects where id = object_id(N'[AclCacheHierarchies]') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table [AclCacheHierarchies]
    
    if exists (select * from dbo.sysobjects where id = object_id(N'Tasks') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Tasks
    
    if exists (select * from dbo.sysobjects where id = object_id(N'TasksRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table TasksRoles	
    
    if exists (select * from dbo.sysobjects where id = object_id(N'Workflows') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Workflows
    
    if exists (select * from dbo.sysobjects where id = object_id(N'FriendlyRoutes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FriendlyRoutes

    if exists (select * from dbo.sysobjects where id = object_id(N'WorkflowLog') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table WorkflowLog

    if exists (select * from dbo.sysobjects where id = object_id(N'SiteView') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SiteView

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesSiteViews') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesSiteViews

    if exists (select * from dbo.sysobjects where id = object_id(N'MenuEntry') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MenuEntry

    if exists (select * from dbo.sysobjects where id = object_id(N'EntityTypes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table EntityTypes
    
    if exists (select * from dbo.sysobjects where id = object_id(N'EntityTypesSchemas') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table EntityTypesSchemas
    
	if exists (select * from dbo.sysobjects where id = object_id(N'SavedSearchesViewRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SavedSearchesViewRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'SavedSearchesEditRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SavedSearchesEditRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesUserTypes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesUserTypes

    if exists (select * from dbo.sysobjects where id = object_id(N'Roles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Roles

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesOrganizations') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesOrganizations

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesUserGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesUserGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'RolesOrganizationGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RolesOrganizationGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'OrganizationGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table OrganizationGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'OrganizationsOrganizationGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table OrganizationsOrganizationGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'EventLog') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table EventLog

    if exists (select * from dbo.sysobjects where id = object_id(N'Fields') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Fields

    if exists (select * from dbo.sysobjects where id = object_id(N'FieldViewRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FieldViewRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'FieldEditRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FieldEditRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'Permissions') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Permissions

    if exists (select * from dbo.sysobjects where id = object_id(N'ListElements') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table ListElements

    if exists (select * from dbo.sysobjects where id = object_id(N'FieldValues') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FieldValues

    if exists (select * from dbo.sysobjects where id = object_id(N'UserGroups') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table UserGroups

    if exists (select * from dbo.sysobjects where id = object_id(N'AccessLog') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table AccessLog

    if exists (select * from dbo.sysobjects where id = object_id(N'Organizations') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Organizations

    if exists (select * from dbo.sysobjects where id = object_id(N'MasterLists') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MasterLists

    if exists (select * from dbo.sysobjects where id = object_id(N'StaticContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table StaticContents

    if exists (select * from dbo.sysobjects where id = object_id(N'FileCategories') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FileCategories

    if exists (select * from dbo.sysobjects where id = object_id(N'OrganizationContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table OrganizationContents

    if exists (select * from dbo.sysobjects where id = object_id(N'FileContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FileContents

	if exists (select * from dbo.sysobjects where id = object_id(N'FileUsersDownloaded') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FileUsersDownloaded

	if exists (select * from dbo.sysobjects where id = object_id(N'Annexes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Annexes

    if exists (select * from dbo.sysobjects where id = object_id(N'Downloads') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Downloads

    if exists (select * from dbo.sysobjects where id = object_id(N'UserContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table UserContents
    
    if exists (select * from dbo.sysobjects where id = object_id(N'MessageLog') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MessageLog

    if exists (select * from dbo.sysobjects where id = object_id(N'MenuEntryViewRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MenuEntryViewRoles
    
    if exists (select * from dbo.sysobjects where id = object_id(N'SavedSearches') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SavedSearches	

	if exists (select * from dbo.sysobjects where id = object_id(N'TaskCategories') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table TaskCategories

    if exists (select * from dbo.sysobjects where id = object_id(N'Templates') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Templates

	if exists (select * from dbo.sysobjects where id = object_id(N'Contacts') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Contacts

	if exists (select * from dbo.sysobjects where id = object_id(N'Comments') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Comments

	if exists (select * from dbo.sysobjects where id = object_id(N'StaticContentCategories') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table StaticContentCategories

	if exists (select * from dbo.sysobjects where id = object_id(N'FilesTemplates') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FilesTemplates

	if exists (select * from dbo.sysobjects where id = object_id(N'Banners') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Banners

   if exists (select * from dbo.sysobjects where id = object_id(N'BannerFiles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table BannerFiles

   if exists (select * from dbo.sysobjects where id = object_id(N'SavedSearchCategories') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SavedSearchCategories

   if exists (select * from dbo.sysobjects where id = object_id(N'TempData') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table TempData