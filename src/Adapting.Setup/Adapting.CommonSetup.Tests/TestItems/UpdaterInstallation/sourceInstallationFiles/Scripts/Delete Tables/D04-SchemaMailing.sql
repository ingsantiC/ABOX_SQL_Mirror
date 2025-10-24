    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK123CD8D8FBB31C08]') AND parent_object_id = OBJECT_ID('Mailings'))
alter table Mailings  drop constraint FK123CD8D8FBB31C08


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK123CD8D8D7CBB87]') AND parent_object_id = OBJECT_ID('Mailings'))
alter table Mailings  drop constraint FK123CD8D8D7CBB87


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK123CD8D88A26E23]') AND parent_object_id = OBJECT_ID('Mailings'))
alter table Mailings  drop constraint FK123CD8D88A26E23 

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKF4B029FD2D2F2698]') AND parent_object_id = OBJECT_ID('MailLists'))
alter table MailLists  drop constraint FKF4B029FD2D2F2698


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK503F9A2B63594144]') AND parent_object_id = OBJECT_ID('MailListUsers'))
alter table MailListUsers  drop constraint FK503F9A2B63594144


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK503F9A2B8A26E23]') AND parent_object_id = OBJECT_ID('MailListUsers'))
alter table MailListUsers  drop constraint FK503F9A2B8A26E23


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK747A7858FB7F702B]') AND parent_object_id = OBJECT_ID('MailListUserTypes'))
alter table MailListUserTypes  drop constraint FK747A7858FB7F702B


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK747A78588A26E23]') AND parent_object_id = OBJECT_ID('MailListUserTypes'))
alter table MailListUserTypes  drop constraint FK747A78588A26E23


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK6DDE6A0F826A1BBB]') AND parent_object_id = OBJECT_ID('MailListRoles'))
alter table MailListRoles  drop constraint FK6DDE6A0F826A1BBB


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK6DDE6A0F8A26E23]') AND parent_object_id = OBJECT_ID('MailListRoles'))
alter table MailListRoles  drop constraint FK6DDE6A0F8A26E23


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK64A38377229C6349]') AND parent_object_id = OBJECT_ID('MailListOrganizations'))
alter table MailListOrganizations  drop constraint FK64A38377229C6349


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK64A383778A26E23]') AND parent_object_id = OBJECT_ID('MailListOrganizations'))
alter table MailListOrganizations  drop constraint FK64A383778A26E23

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FKFCD1F30D8A26E23]') AND parent_object_id = OBJECT_ID('NotRegisteredMails'))
alter table NotRegisteredMails  drop constraint FKFCD1F30D8A26E23

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Mailing_Template]') AND parent_object_id = OBJECT_ID('Mailings'))
alter table Mailings  drop constraint FK_Mailing_Template

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ContentRelation_Target]') AND parent_object_id = OBJECT_ID('ContentRelations'))
alter table ContentRelations  drop constraint FK_ContentRelation_Target


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MailingContentRelation_Mailingrelation]') AND parent_object_id = OBJECT_ID('MailingContents'))
alter table MailingContents  drop constraint FK_MailingContentRelation_Mailingrelation


    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MailingContentRelations_MailingContentRelation]') AND parent_object_id = OBJECT_ID('MailingContents'))
alter table MailingContents  drop constraint FK_MailingContentRelations_MailingContentRelation

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK7590F282EBCBCDC5]') AND parent_object_id = OBJECT_ID('MailListContacts')) alter table MailListContacts  drop constraint FK7590F282EBCBCDC5
	
    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_MailList_Contact]') AND parent_object_id = OBJECT_ID('MailListContacts')) alter table MailListContacts  drop constraint FK_MailList_Contact



    if exists (select * from dbo.sysobjects where id = object_id(N'Mailings') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Mailings

    if exists (select * from dbo.sysobjects where id = object_id(N'MailLists') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailLists

    if exists (select * from dbo.sysobjects where id = object_id(N'MailListUsers') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailListUsers

    if exists (select * from dbo.sysobjects where id = object_id(N'MailListUserTypes') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailListUserTypes

    if exists (select * from dbo.sysobjects where id = object_id(N'MailListRoles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailListRoles

    if exists (select * from dbo.sysobjects where id = object_id(N'MailListOrganizations') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailListOrganizations

    if exists (select * from dbo.sysobjects where id = object_id(N'NotRegisteredMails') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table NotRegisteredMails
	    
    if exists (select * from dbo.sysobjects where id = object_id(N'MailingContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailingContents

	if exists (select * from dbo.sysobjects where id = object_id(N'MailListContacts') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table MailListContacts