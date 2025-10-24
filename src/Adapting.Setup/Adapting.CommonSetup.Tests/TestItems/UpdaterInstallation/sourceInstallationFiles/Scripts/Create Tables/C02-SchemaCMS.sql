create table ArticleCategories (
	categoryId UNIQUEIDENTIFIER not null,
	Title NVARCHAR(MAX) not null,
	Description NVARCHAR(MAX) null,
	Position INT null,
	CONSTRAINT [PK_ArticleCategories] primary key (categoryId)
)

create table Articles (
	  articleId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Summary NVARCHAR(MAX) null,
       body nvarchar(max) null,
       DateCreated DATETIME null,
       DateModified DATETIME null,
       PublishDate DATETIME null,
       ExpirationDate DATETIME null,
       IsArchived BIT default 0  not null,
       WorkflowStateDate DATETIME null,
       WorkflowState NVARCHAR(255) null,
       articleTypeId UNIQUEIDENTIFIER not null,
       image UNIQUEIDENTIFIER null,
       idArticleType UNIQUEIDENTIFIER null,
   CONSTRAINT [PK_Articles] primary key (articleId)
)

create table Events (
       eventId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Description NVARCHAR(MAX) null,
       StartDate DATETIME null,
       EndDate DATETIME null,
       Location nvarchar(255) null,
       Contact NVARCHAR(255) null,
       Email NVARCHAR(255) null,
       Schedule NVARCHAR(255) null,
       Position INT null,
       articleId UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_Events] primary key (eventId)
    )

create table Comments (
   Id UNIQUEIDENTIFIER not null,
   date DATETIME not null,
   text NVARCHAR(255) null,
   language NVARCHAR(255) null,
   userName NVARCHAR(255) not null,
   articleId UNIQUEIDENTIFIER null,
   CONSTRAINT [PK_Comments] primary key (Id)
)

create table WebPages (
       webPageId UNIQUEIDENTIFIER not null,
       Title NVARCHAR(MAX) not null,
       Body NVARCHAR(MAX) not null,
       BodyBackup NVARCHAR(MAX) null,
	   WorkflowStateDate DATETIME null,
       WorkflowState NVARCHAR(255) null,
	   IsArchived BIT default 0  not null,
       templateId UNIQUEIDENTIFIER null,
       webPageTypeId UNIQUEIDENTIFIER not null,
	   banner UNIQUEIDENTIFIER null,
       CONSTRAINT [PK_WebPages] primary key (webPageId)
    )


create table WebPageContents (
    webPageRelationId INT not null,
    WebPageArea NVARCHAR(255) null,
    webPageId UNIQUEIDENTIFIER null,
	CONSTRAINT [PK_WebPageContents] primary key (webPageRelationId)
)

 alter table Articles 
        add constraint FK_Article_Article 
        foreign key (articleId) 
        references StaticContents

    alter table Articles 
        add constraint FK_ArticleTypeArticles_Article 
        foreign key (articleTypeId) 
        references EntityTypes

    alter table ArticleCategories 
        add constraint FK_Category_Category 
        foreign key (categoryId) 
        references StaticContents

    alter table Comments 
        add constraint FK_ArticleComments_Comment 
        foreign key (ArticleId) 
        references Articles

    alter table Events 
        add constraint FK_Event_Event 
        foreign key (eventId) 
        references StaticContents

    alter table Events 
        add constraint FK_ArticleEvents_Event 
        foreign key (articleId) 
        references Articles

	alter table Articles 
        add constraint FK_Article_Image 
        foreign key (image) 
        references FileContents

	alter table WebPages 
        add constraint FK_WebPage_Webpage 
        foreign key (webPageId) 
        references StaticContents

    alter table WebPages 
        add constraint FK_WebPage_Template 
        foreign key (templateId) 
        references Templates

    alter table WebPages 
        add constraint FK_WebPage_EntityType 
        foreign key (webPageTypeId) 
        references EntityTypes

    alter table EntityTypes 
        add constraint FK_WebPageTypeChildren_WebPageType 
        foreign key (ParentId) 
        references EntityTypes

    alter table WebPageContents 
        add constraint FK_WebPageContentRelation_Webpagerelation 
        foreign key (webPageRelationId) 
        references ContentRelations

    alter table WebPageContents 
        add constraint FK_WebPageContentRelations_WebPageContentRelation 
        foreign key (webPageId) 
        references WebPages
