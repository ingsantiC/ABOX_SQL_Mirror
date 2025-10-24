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

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKAC03BDD2B077066E]') AND parent_object_id = OBJECT_ID('CaseFolderElements'))
alter table CaseFolderElements  drop constraint FKAC03BDD2B077066E


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKAC03BDD2734A788D]') AND parent_object_id = OBJECT_ID('CaseFolderElements'))
alter table CaseFolderElements  drop constraint FKAC03BDD2734A788D


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[templateId]') AND parent_object_id = OBJECT_ID('TemplatesForms'))
alter table TemplatesForms  drop constraint templateId


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[formId]') AND parent_object_id = OBJECT_ID('TemplatesForms'))
alter table TemplatesForms  drop constraint formId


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


	if exists (select * from dbo.sysobjects where id = object_id(N'Folders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Folders

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolderHolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolderHolders

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolders

    if exists (select * from dbo.sysobjects where id = object_id(N'Documents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Documents

    if exists (select * from dbo.sysobjects where id = object_id(N'KeywordsDocuments') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table KeywordsDocuments

    if exists (select * from dbo.sysobjects where id = object_id(N'KeywordsFolders') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table KeywordsFolders

    if exists (select * from dbo.sysobjects where id = object_id(N'CaseFolderElements') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table CaseFolderElements
    
	if exists (select * from dbo.sysobjects where id = object_id(N'TemplatesForms') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table TemplatesForms

    if exists (select * from dbo.sysobjects where id = object_id(N'Forms') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Forms

    if exists (select * from dbo.sysobjects where id = object_id(N'Keywords') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Keywords

    if exists (select * from dbo.sysobjects where id = object_id(N'FormEntries') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FormEntries

    if exists (select * from dbo.sysobjects where id = object_id(N'FormFields') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table FormFields


