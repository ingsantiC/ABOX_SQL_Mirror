    create table Mailings (
        mailingId UNIQUEIDENTIFIER not null,
       Body NVARCHAR(MAX) not null,
       Subject NVARCHAR(255) not null,
       SendDate DATETIME null,
       IsSended BIT null,
	   Errors BIT null,
       SendAddresses nvarchar(MAX) null,
	   NotSentAddresses NVARCHAR(MAX) null,
       BodyBackup nvarchar(MAX) null,
       attachFile UNIQUEIDENTIFIER null,
       MailListId UNIQUEIDENTIFIER null,
       templateId UNIQUEIDENTIFIER null,
	   SenderEmail NVARCHAR(MAX) null,
       SenderName NVARCHAR(MAX) null,
	   SentHtml NVARCHAR(MAX) null,
       CONSTRAINT [PK_Mailings] primary key (mailingId)
    )

    create table MailLists (
        Id UNIQUEIDENTIFIER not null,
       MailingId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_MailLists] primary key (Id)
    )
	
	create table MailingContents (
        mailingRelationId INT not null,
       MailingArea NVARCHAR(255) null,
       MailingId UNIQUEIDENTIFIER null,
	   CONSTRAINT [PK_MailingContents] primary key (mailingRelationId)
    )
    create table MailListUsers (
        MailListId UNIQUEIDENTIFIER not null,
       UserId UNIQUEIDENTIFIER not null,
    )

    create table MailListUserTypes (
        MailListId UNIQUEIDENTIFIER not null,
       UserTypeId UNIQUEIDENTIFIER not null,
    )

    create table MailListRoles (
        MailListId UNIQUEIDENTIFIER not null,
       RoleId UNIQUEIDENTIFIER not null,
    )

    create table MailListOrganizations (
        MailListId UNIQUEIDENTIFIER not null,
       OrganizationId UNIQUEIDENTIFIER not null,
    )

	create table MailListContacts (
       MailListId UNIQUEIDENTIFIER not null,
       ContactId UNIQUEIDENTIFIER not null
    )

	create table NotRegisteredMails (
        mailListId UNIQUEIDENTIFIER not null,
       mail NVARCHAR(255) null,
    )        

    alter table Mailings 
        add constraint FK123CD8D8FBB31C08 
        foreign key (mailingId) 
        references StaticContents

    alter table Mailings 
        add constraint FK123CD8D8D7CBB87 
        foreign key (attachFile) 
        references FileContents

    alter table Mailings 
        add constraint FK123CD8D88A26E23 
        foreign key (MailListId) 
        references MailLists    
        
	alter table MailLists 
		add constraint FKF4B029FD2D2F2698 
		foreign key (MailingId) 
		references Mailings

	alter table MailListUsers 
        add constraint FK503F9A2B63594144 
        foreign key (UserId) 
        references Users

    alter table MailListUsers 
        add constraint FK503F9A2B8A26E23 
        foreign key (MailListId) 
        references MailLists

    alter table MailListUserTypes 
        add constraint FK747A7858FB7F702B 
        foreign key (UserTypeId) 
        references EntityTypes

    alter table MailListUserTypes 
        add constraint FK747A78588A26E23 
        foreign key (MailListId) 
        references MailLists

    alter table MailListRoles 
        add constraint FK6DDE6A0F826A1BBB 
        foreign key (RoleId) 
        references Roles

    alter table MailListRoles 
        add constraint FK6DDE6A0F8A26E23 
        foreign key (MailListId) 
        references MailLists

    alter table MailListOrganizations 
        add constraint FK64A38377229C6349 
        foreign key (OrganizationId) 
        references Organizations

    alter table MailListOrganizations 
        add constraint FK64A383778A26E23 
        foreign key (MailListId) 
        references MailLists

    alter table NotRegisteredMails 
        add constraint FKFCD1F30D8A26E23 
        foreign key (mailListId) 
        references MailLists 
        
    alter table Mailings 
        add constraint FK_Mailing_Template 
        foreign key (templateId) 
        references Templates       

    alter table MailingContents 
        add constraint FK_MailingContentRelation_Mailingrelation 
        foreign key (mailingRelationId) 
        references ContentRelations

    alter table MailingContents 
        add constraint FK_MailingContentRelations_MailingContentRelation 
        foreign key (MailingId) 
        references Mailings

	alter table MailListContacts 
        add constraint FK7590F282EBCBCDC5 
        foreign key (ContactId) 
        references Contacts

    alter table MailListContacts 
        add constraint FK_MailList_Contact 
        foreign key (MailListId) 
        references MailLists