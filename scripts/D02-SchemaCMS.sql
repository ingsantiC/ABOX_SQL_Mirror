    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Article_Article]') AND parent_object_id = OBJECT_ID('Articles')) alter table Articles  drop constraint FK_Article_Article

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Article_Image]') AND parent_object_id = OBJECT_ID('Articles')) alter table Articles  drop constraint FK_Article_Image

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ArticleTypeArticles_Article]') AND parent_object_id = OBJECT_ID('Articles')) alter table Articles  drop constraint FK_ArticleTypeArticles_Article
	
	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_Event_Event]') AND parent_object_id = OBJECT_ID('Events')) alter table Events  drop constraint FK_Event_Event

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_ArticleEvents_Event]') AND parent_object_id = OBJECT_ID('Events')) alter table Events  drop constraint FK_ArticleEvents_Event

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPage_Webpage]') AND parent_object_id = OBJECT_ID('WebPages')) alter table WebPages  drop constraint FK_WebPage_Webpage

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPage_EntityType]') AND parent_object_id = OBJECT_ID('WebPages')) alter table WebPages  drop constraint FK_WebPage_EntityType

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageTypeChildren_WebPageType]') AND parent_object_id = OBJECT_ID('EntityTypes')) alter table EntityTypes  drop constraint FK_WebPageTypeChildren_WebPageType

    if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageContentRelation_Webpagerelation]') AND parent_object_id = OBJECT_ID('WebPageContents')) alter table WebPageContents  drop constraint FK_WebPageContentRelation_Webpagerelation

	if exists (select 1 from sys.objects where object_id = OBJECT_ID(N'[FK_WebPageContentRelations_WebPageContentRelation]') AND parent_object_id = OBJECT_ID('WebPageContents')) alter table WebPageContents  drop constraint FK_WebPageContentRelations_WebPageContentRelation
				
	if exists (select * from dbo.sysobjects where id = object_id(N'Articles') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Articles

    if exists (select * from dbo.sysobjects where id = object_id(N'Events') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table Events

	if exists (select * from dbo.sysobjects where id = object_id(N'WebPages') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table WebPages

	if exists (select * from dbo.sysobjects where id = object_id(N'WebPageContents') and OBJECTPROPERTY(id, N'IsUserTable') = 1) drop table WebPageContents	