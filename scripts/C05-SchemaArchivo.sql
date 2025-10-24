
OK_	create table dbo.Containers (
		[containerId] [uniqueidentifier] NOT NULL,
		[SignaturaTopografica] [nvarchar](max) NULL,
		[Title] [nvarchar](max) NOT NULL,
		[IsArchived] [bit] NULL,
		[IsClosed] [bit] NULL,
		[Description] [nvarchar](max) NULL,
		[parentContainer] [uniqueidentifier] NULL,
		[EntityTypeId] [uniqueidentifier] NULL,
		[OrganizationId] [uniqueidentifier] NULL,
		[IsLabeled] [bit] NULL,
		[PorcetajeUso] [float] NULL,
		[NDocs] [int] NULL,
		[NFolders] [int] NULL,
		[NCajas] [int] NULL,
		[NFolios] [int] NULL,
       primary key (containerId)
    )

OK_ create table dbo.ContainersDocuments (
        [ContainerId] [uniqueidentifier] NOT NULL,
		[DocumentId] [uniqueidentifier] NOT NULL
    )


OK_ create table dbo.ServiceDocumentState (
       [serviceDocumentStateId] [uniqueidentifier] NOT NULL,
		[state] [nvarchar](max) NULL,
		[IsClosed] [bit] NULL,
		[IsArchived] [bit] NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[Name] [nvarchar](max) NULL,
		[serviceId] [uniqueidentifier] NULL,
		[documentId] [uniqueidentifier] NULL,
       primary key (serviceDocumentStateId)
    )
	
OK_	create table dbo.ServiceContainerState (
        [serviceContianerStateId] [uniqueidentifier] NOT NULL,
		[state] [nvarchar](max) NULL,
		[IsClosed] [bit] NULL,
		[IsArchived] [bit] NULL,
		[DateCreated] [datetime] NULL,
		[DateModified] [datetime] NULL,
		[Name] [nvarchar](max) NULL,
		[serviceId] [uniqueidentifier] NULL,
		[contianerId] [uniqueidentifier] NULL,
        primary key (serviceContianerStateId)
    )
	
OK_ create table dbo.Services (
        [serviceId] [uniqueidentifier] NOT NULL,
		[FechaInicio] [datetime] NULL,
		[FechaFin] [datetime] NULL,
		[Autor] [nvarchar](max) NULL,
		[WorkFlowState] [nvarchar](max) NULL,
		[WorkFlowStateDate] [datetime] NULL,
		[Motivo] [nvarchar](255) NULL,
		[IsClosed] [bit] NULL,
		[IsArchived] [bit] NULL,
		[EntityTypeId] [uniqueidentifier] NULL,
       primary key (serviceId)
    )

OK_	create table dbo.EntityTypes (
     [id] [uniqueidentifier] NOT NULL,
		[type] [varchar](50) NOT NULL,
		[Name] [nvarchar](max) NULL,
		[code] [nvarchar](255) NULL,
		[Description] [nvarchar](max) NULL,
		[dateCreated] [datetime] NULL,
		[dateModified] [datetime] NULL,
		[parentId] [uniqueidentifier] NULL,
		[image] [uniqueidentifier] NULL,
		[WorkflowId] [uniqueidentifier] NULL,
		[IsLocked] [bit] NOT NULL,
		[IsProtected] [bit] NOT NULL,
		[Passive] [bit] NULL,
		[Record] [bit] NULL,
		[versionable] [bit] NULL,
		[DefaultFolderId] [uniqueidentifier] NULL,
		[TemplateId] [uniqueidentifier] NULL,
		[NoInheritWorkflow] [bit] NOT NULL,
		[NoInheritTemplate] [bit] NOT NULL,
		[CapacityContainer] [int] NULL,
		[CapacityDocument] [int] NULL,
		[AllowsDocument] [bit] NULL,
		[MailingSummaryTemplateId] [uniqueidentifier] NULL,
		[ListSummaryTemplateId] [uniqueidentifier] NULL,
		[NoInheritMailingSummaryTemplate] [bit] NOT NULL,
		[NoInheritListSummaryTemplate] [bit] NOT NULL,
		[OnlyForms] [bit] NOT NULL,
       Record BIT null,
       primary key (Id)
    )

OK_ alter table dbo.Containers 
        add constraint FK_Container_Container 
        foreign key (containerId) 
        references dbo.StaticContents

OK_ alter table dbo.Containers 
        add constraint FK_Container_ParentContainer 
        foreign key (parentContainer) 
        references dbo.Containers

OK_ alter table dbo.Containers 
        add constraint FK_Container_EntityType 
        foreign key (EntityTypeId) 
        references dbo.EntityTypes

OK_ alter table dbo.Containers 
        add constraint FK_Container_Organization 
        foreign key (OrganizationId) 
        references dbo.Organizations

OK_    alter table dbo.ContainersDocuments 
        add constraint documentId 
        foreign key (DocumentId) 
        references dbo.Documents

OK_    alter table dbo.ContainersDocuments 
        add constraint containerId 
        foreign key (ContainerId) 
        references dbo.Containers

    
OK_    alter table dbo.ServiceDocumentState 
        add constraint FK_ServiceDocumentState_Service 
        foreign key (serviceId) 
        references dbo.Services

OK_   alter table dbo.ServiceDocumentState 
        add constraint FK_ServiceDocumentState_Document 
        foreign key (documentId) 
        references dbo.Documents
		
OK_	alter table dbo.ServiceContainerState 
        add constraint FK_ServiceContainerState_Service 
        foreign key (serviceId) 
        references dbo.Services

OK_    alter table dbo.ServiceContainerState 
        add constraint FK_ServiceContainerState_Container 
        foreign key (contianerId) 
        references dbo.Containers

OK_ alter table dbo.Services 
        add constraint FK_Service_Service 
        foreign key (serviceId) 
        references dbo.StaticContents

OK_ alter table dbo.Services 
        add constraint FK_Service_EntityType 
        foreign key (EntityTypeId) 
        references dbo.EntityTypes
