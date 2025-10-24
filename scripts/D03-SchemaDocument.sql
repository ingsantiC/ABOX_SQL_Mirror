	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentType_DefaultFolder]') AND parent_object_id = OBJECT_ID('EntityTypes'))
alter table EntityTypes  drop constraint FK_DocumentType_DefaultFolder

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKB45CE2ECC9BEAFFB]') AND parent_object_id = OBJECT_ID('Folders'))
alter table Folders  drop constraint FKB45CE2ECC9BEAFFB


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK8437BB27D4387448]') AND parent_object_id = OBJECT_ID('CaseFolderHolders'))
alter table CaseFolderHolders  drop constraint FK8437BB27D4387448


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK8437BB27C34A9A71]') AND parent_object_id = OBJECT_ID('CaseFolderHolders'))
alter table CaseFolderHolders  drop constraint FK8437BB27C34A9A71


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK8437BB27235B5392]') AND parent_object_id = OBJECT_ID('CaseFolderHolders'))
alter table CaseFolderHolders  drop constraint FK8437BB27235B5392


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKF8992C4C31A95ACE]') AND parent_object_id = OBJECT_ID('CaseFolders'))
alter table CaseFolders  drop constraint FKF8992C4C31A95ACE


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKF8992C4C734A788D]') AND parent_object_id = OBJECT_ID('CaseFolders'))
alter table CaseFolders  drop constraint FKF8992C4C734A788D


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKC6ACDFB6A7B5A26D]') AND parent_object_id = OBJECT_ID('Documents'))
alter table Documents  drop constraint FKC6ACDFB6A7B5A26D


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKC6ACDFB6B077066E]') AND parent_object_id = OBJECT_ID('Documents'))
alter table Documents  drop constraint FKC6ACDFB6B077066E


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKC6ACDFB6A9AA0437]') AND parent_object_id = OBJECT_ID('Documents'))
alter table Documents  drop constraint FKC6ACDFB6A9AA0437

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[keywordId]') AND parent_object_id = OBJECT_ID('KeywordsDocuments'))
alter table KeywordsDocuments  drop constraint keywordId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[documentId]') AND parent_object_id = OBJECT_ID('KeywordsDocuments'))
alter table KeywordsDocuments  drop constraint documentId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_CaseFolderElement_Prerequisite]') AND parent_object_id = OBJECT_ID('CaseFolderElements'))
alter table CaseFolderElements  drop constraint FK_CaseFolderElement_Prerequisite

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKAC03BDD2B077066E]') AND parent_object_id = OBJECT_ID('CaseFolderElements'))
alter table CaseFolderElements  drop constraint FKAC03BDD2B077066E

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKAC03BDD2734A788D]') AND parent_object_id = OBJECT_ID('CaseFolderElements'))
alter table CaseFolderElements  drop constraint FKAC03BDD2734A788D

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_CaseFolderElementHiddenRoles_CaseFolderElementId]') AND parent_object_id = OBJECT_ID('CaseFolderElementHiddenRoles'))
alter table CaseFolderElementHiddenRoles  drop constraint FK_CaseFolderElementHiddenRoles_CaseFolderElementId

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_CaseFolderElementHiddenRoles_RoleId]') AND parent_object_id = OBJECT_ID('CaseFolderElementHiddenRoles'))
alter table CaseFolderElementHiddenRoles  drop constraint FK_CaseFolderElementHiddenRoles_RoleId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK1ACBD58DB077066E]') AND parent_object_id = OBJECT_ID('Forms'))
alter table Forms  drop constraint FK1ACBD58DB077066E


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK1ACBD58D9578EF9A]') AND parent_object_id = OBJECT_ID('Forms'))
alter table Forms  drop constraint FK1ACBD58D9578EF9A


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKE6F692B1CBCD22E7]') AND parent_object_id = OBJECT_ID('FormEntries'))
alter table FormEntries  drop constraint FKE6F692B1CBCD22E7


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKE6F692B1847F670A]') AND parent_object_id = OBJECT_ID('FormEntries'))
alter table FormEntries  drop constraint FKE6F692B1847F670A


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKD62C7740CBCD22E7]') AND parent_object_id = OBJECT_ID('FormFields'))
alter table FormFields  drop constraint FKD62C7740CBCD22E7

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[keywordId]') AND parent_object_id = OBJECT_ID('KeywordsFolders'))
alter table KeywordsFolders  drop constraint keywordIdFolders

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[folderId]') AND parent_object_id = OBJECT_ID('KeywordsFolders'))
alter table KeywordsFolders  drop constraint folderId

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Folder_EntityType]') AND parent_object_id = OBJECT_ID('Folders'))
alter table Folders  drop constraint FK_Folder_EntityType

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[id]') AND parent_object_id = OBJECT_ID('DocumentTypeFormTemplates'))
alter table DocumentTypeFormTemplates  drop constraint id

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[templateId]') AND parent_object_id = OBJECT_ID('DocumentTypeFormTemplates'))
alter table DocumentTypeFormTemplates  drop constraint templateId

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_SavedSearch]') AND parent_object_id = OBJECT_ID('AboxReports'))
alter table AboxReports  drop constraint FK_AboxReport_SavedSearch

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_AboxReportType]') AND parent_object_id = OBJECT_ID('AboxReports'))
alter table AboxReports  drop constraint FK_AboxReport_AboxReportType

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReport_DocumentType]') AND parent_object_id = OBJECT_ID('AboxReports'))
alter table AboxReports  drop constraint FK_AboxReport_DocumentType

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportCategoryAboxReports_AboxReport]') AND parent_object_id = OBJECT_ID('AboxReports'))
alter table AboxReports  drop constraint FK_AboxReportCategoryAboxReports_AboxReport

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportTypeField_AboxReportType]') AND parent_object_id = OBJECT_ID('AboxReportTypeFields'))
alter table AboxReportTypeFields  drop constraint FK_AboxReportTypeField_AboxReportType

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_AboxReportTypeField_Field]') AND parent_object_id = OBJECT_ID('AboxReportTypeFields'))
alter table AboxReportTypeFields  drop constraint FK_AboxReportTypeField_Field

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_RowOrder_AboxReport]') AND parent_object_id = OBJECT_ID('RowOrders'))
alter table RowOrders  drop constraint FK_RowOrder_AboxReport

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_RowOrder_AboxReportTypeField]') AND parent_object_id = OBJECT_ID('RowOrders'))
alter table RowOrders  drop constraint FK_RowOrder_AboxReportTypeField

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
alter table DocumentsCompressed  drop constraint FK_DocumentTypeCompressedDocumentsCompressed_DocumentCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressedDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
alter table DocumentsCompressed  drop constraint FK_FolderCompressedDocumentsCompressed_DocumentCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DataSourceCompressDocumentsCompressed_DocumentCompressed]') AND parent_object_id = OBJECT_ID('DocumentsCompressed'))
alter table DocumentsCompressed  drop constraint FK_DataSourceCompressDocumentsCompressed_DocumentCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldValuesCompressed'))
alter table DocumentFieldValuesCompressed  drop constraint FK_DocumentCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed]') AND parent_object_id = OBJECT_ID('DocumentFieldValuesCompressed'))
alter table DocumentFieldValuesCompressed  drop constraint FK_DocumentFieldCompressedDocumentFieldValuesCompressed_DocumentFieldValueCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderCompressed_ParentCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
alter table FoldersCompressed  drop constraint FK_FolderCompressed_ParentCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_FolderTypeCompressedFoldersCompressed_FolderCompressed]') AND parent_object_id = OBJECT_ID('FoldersCompressed'))
alter table FoldersCompressed  drop constraint FK_FolderTypeCompressedFoldersCompressed_FolderCompressed
    
	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed]') AND parent_object_id = OBJECT_ID('DocumentTypesFieldsCompressed'))
alter table DocumentTypesFieldsCompressed  drop constraint FK_DocumentTypesCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed ]') AND parent_object_id = OBJECT_ID('DocumentTypesFieldsCompressed'))
alter table DocumentTypesFieldsCompressed  drop constraint FK_DocumentFieldsCompressedDocumentTypesFieldsCompressed_DocumentTypesFieldsCompressed 

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress]') AND parent_object_id = OBJECT_ID('SearchConfigIndexesCompress'))
alter table SearchConfigIndexesCompress  drop constraint FK_SearchConfigCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress]') AND parent_object_id = OBJECT_ID('SearchConfigIndexesCompress'))
alter table SearchConfigIndexesCompress  drop constraint FK_IndexesCompressSearchConfigIndexesCompress_SearchConfigIndexesCompress

	if exists (select * from dbo.sysobjects where id = object_id(N'Folders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Folders

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolderHolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolderHolders

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolders

    if exists (select * from dbo.sysobjects where id = object_id(N'Documents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Documents

    if exists (select * from dbo.sysobjects where id = object_id(N'KeywordsDocuments') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table KeywordsDocuments

    if exists (select * from dbo.sysobjects where id = object_id(N'KeywordsFolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table KeywordsFolders

	if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolderElementHiddenRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolderElementHiddenRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolderElements') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolderElements
    
	if exists (select * from dbo.sysobjects where id = object_id(N'TemplatesForms') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table TemplatesForms

    if exists (select * from dbo.sysobjects where id = object_id(N'Forms') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Forms

    if exists (select * from dbo.sysobjects where id = object_id(N'Keywords') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Keywords

    if exists (select * from dbo.sysobjects where id = object_id(N'FormEntries') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FormEntries

    if exists (select * from dbo.sysobjects where id = object_id(N'FormFields') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FormFields

	if exists (select * from dbo.sysobjects where id = object_id(N'DocumentTypeFormTemplates') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentTypeFormTemplates
	
	if exists (select * from dbo.sysobjects where id = object_id(N'AboxReports') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table AboxReports

    if exists (select * from dbo.sysobjects where id = object_id(N'AboxReportTypeFields') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table AboxReportTypeFields

    if exists (select * from dbo.sysobjects where id = object_id(N'AboxReportTypes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table AboxReportTypes

	if exists (select * from dbo.sysobjects where id = object_id(N'AboxReportCategories') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table AboxReportCategories

    if exists (select * from dbo.sysobjects where id = object_id(N'RowOrders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table RowOrders

	if exists (select * from dbo.sysobjects where id = object_id(N'DataSourceCompress') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DataSourceCompress

    if exists (select * from dbo.sysobjects where id = object_id(N'DocumentsCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentsCompressed

    if exists (select * from dbo.sysobjects where id = object_id(N'DocumentFieldsCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentFieldsCompressed

    if exists (select * from dbo.sysobjects where id = object_id(N'DocumentFieldValuesCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentFieldValuesCompressed

    if exists (select * from dbo.sysobjects where id = object_id(N'DocumentTypesCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentTypesCompressed

	if exists (select * from dbo.sysobjects where id = object_id(N'DocumentTypesFieldsCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table DocumentTypesFieldsCompressed

    if exists (select * from dbo.sysobjects where id = object_id(N'FoldersCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FoldersCompressed

    if exists (select * from dbo.sysobjects where id = object_id(N'FolderTypesCompressed') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FolderTypesCompressed

	if exists (select * from dbo.sysobjects where id = object_id(N'IndexesCompress') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table IndexesCompress

	if exists (select * from dbo.sysobjects where id = object_id(N'SearchConfigCompress') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SearchConfigCompress

    if exists (select * from dbo.sysobjects where id = object_id(N'SearchConfigIndexesCompress') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table SearchConfigIndexesCompress
	

