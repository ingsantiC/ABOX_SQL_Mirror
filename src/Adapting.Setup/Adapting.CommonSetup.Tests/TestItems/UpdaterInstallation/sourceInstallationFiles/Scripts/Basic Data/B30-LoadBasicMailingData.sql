/*Menus*/

INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('4FBECA26-AC87-4F51-A969-9E7600DBCFB3','Action','<string default="es-ES"><value lang="es-ES">Mailings</value><value lang="en-GB">Mailings</value><value lang="fr-FR">Mailings</value><value lang="de-DE">Mailings</value></string>',0,4,'','','7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','Mailings','List','Mailing','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('AE2D9DCC-2E7F-48E3-915D-9E7600DBECCA','Action','<string default="es-ES"><value lang="es-ES">Nuevo</value><value lang="en-GB">New</value><value lang="fr-FR">New</value><value lang="de-DE">New</value></string>',0,1,'','','4FBECA26-AC87-4F51-A969-9E7600DBCFB3','Mailings','New','Mailing','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('F1F8E0DD-5976-4E95-83F2-9E7600DC35C1','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value><value lang="fr-FR">List</value><value lang="de-DE">List</value></string>',0,2,'','','4FBECA26-AC87-4F51-A969-9E7600DBCFB3','Mailings','List','Mailing','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('FE3F978B-699B-4BCC-AFFB-9E79009D88F6','Action','<string default="es-ES"><value lang="es-ES">Plantillas</value><value lang="en-GB">Templates</value><value lang="fr-FR">Templates</value><value lang="de-DE">Templates</value></string>',0,3,'type=Mailing','','4FBECA26-AC87-4F51-A969-9E7600DBCFB3','Templates','List','Network','','Internal')

INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[RoleId])VALUES('4FBECA26-AC87-4F51-A969-9E7600DBCFB3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[RoleId])VALUES('AE2D9DCC-2E7F-48E3-915D-9E7600DBECCA','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[RoleId])VALUES('F1F8E0DD-5976-4E95-83F2-9E7600DC35C1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('FE3F978B-699B-4BCC-AFFB-9E79009D88F6','1658FED5-EF2A-40CC-A322-29E170124793')

/*Mailings*/
INSERT INTO [StaticContents] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('1A2A4978-072B-4280-BBB8-9D92011F991F','rootMailing','rootMailing',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [Mailings] ([mailingId],[Body],[Subject],[SendDate],[IsSended],[attachFile],[MailListId])VALUES('1A2A4978-072B-4280-BBB8-9D92011F991F','rootMailing','rootMailing',NULL,0,NULL,NULL)


INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('1A2A4978-072B-4280-BBB8-9D92011F991F','1658FED5-EF2A-40CC-A322-29E170124793',1,'View')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('1A2A4978-072B-4280-BBB8-9D92011F991F','1658FED5-EF2A-40CC-A322-29E170124793',1,'Edit')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('1A2A4978-072B-4280-BBB8-9D92011F991F','1658FED5-EF2A-40CC-A322-29E170124793',1,'Delete')

INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('206BD9DD-E02C-46F0-8EFD-9F260095A9AE',1,'Edit','1658FED5-EF2A-40CC-A322-29E170124793','1A2A4978-072B-4280-BBB8-9D92011F991F')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('50FD71F3-2CC4-491A-A1FB-9F260095A9AE',1,'View','1658FED5-EF2A-40CC-A322-29E170124793','1A2A4978-072B-4280-BBB8-9D92011F991F')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('C5E7E418-30F9-477C-BC63-9F260095A9AE',1,'Delete','1658FED5-EF2A-40CC-A322-29E170124793','1A2A4978-072B-4280-BBB8-9D92011F991F')

/*Permissions*/	
Insert INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','True','Mailing','Delete','Mailings')
Insert INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','True','Mailing','New','Mailings')
Insert INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','True','Mailing','View','Mailings')
Insert INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','True','Mailing','Edit','Mailings')
Insert INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','True','Mailing','Send','Mailings')

/*Templates*/

INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('89490963-6428-4F76-9222-9E7900AAFAA3','MailingTemplate.html','form_634318069509158853',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('89490963-6428-4F76-9222-9E7900AAFAA3','MailingTemplate.html','form_634318069509158853',NULL,'text/html','B76D451E5C32A28D434BC89E2E4A637D161D11CC','Templates',6187,'3e877df7-d994-4922-bebe-29595dac45cf_MailingTemplate.html')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('89490963-6428-4F76-9222-9E7900AAFAA3','1658FED5-EF2A-40CC-A322-29E170124793',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('6B94B01B-BF4A-4041-B093-9F260095A9BE',1,'View','1658FED5-EF2A-40CC-A322-29E170124793','89490963-6428-4F76-9222-9E7900AAFAA3')

INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('A60C9D93-AB95-4E81-9DD4-9E7900AAFAD0','Básica',GETUTCDATE(),GETUTCDATE(),0,'Mailing','89490963-6428-4F76-9222-9E7900AAFAA3')

/*Plantilla dos columnas*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('0A9F952E-6535-4B19-8599-9E9900DA5D07','MailingTemplate2 Limpio.html','form_634345821021654111',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('0A9F952E-6535-4B19-8599-9E9900DA5D07','MailingTemplate2 Limpio.html','form_634345821021654111',NULL,'text/html','027B16D906F60CC91CC8539DF95003B881367CBA','Templates',15403,'9d01f2fb-4a41-4f6f-b051-7d51656895be_MailingTemplateTwoColumn.html')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('0A9F952E-6535-4B19-8599-9E9900DA5D07','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('6E377E69-462A-444F-BE00-9F260095A9CF',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','0A9F952E-6535-4B19-8599-9E9900DA5D07')

INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('520404CD-88BE-437E-A646-9E980125C34E','Dos Columnas',GETUTCDATE(),GETUTCDATE(),0,'Mailing','0A9F952E-6535-4B19-8599-9E9900DA5D07')


/*Plantilla de presentación de documentos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('4DA57DAC-EE78-40FF-96B1-9E99009C28DB','DocumentPresentationTemplate.html','form_634345685135330910',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('4DA57DAC-EE78-40FF-96B1-9E99009C28DB','DocumentPresentationTemplate.html','form_634345685135330910',NULL,'text/html','805D713FA2B643D0A22F68931834F07AB6413510','Templates',1610,'b3f12073-105b-42a2-ad0d-40177715b9a2_DocumentPresentationTemplate.html')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('4DA57DAC-EE78-40FF-96B1-9E99009C28DB','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('38636203-1ED1-4D0C-A345-9F260095A9C6',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','4DA57DAC-EE78-40FF-96B1-9E99009C28DB')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('8F0DD012-7562-4865-B1AB-9E980123D851','Presentación de los documentos en el mailing',GETUTCDATE(),GETUTCDATE(),0,'DocumentPresentation','4DA57DAC-EE78-40FF-96B1-9E99009C28DB')

/*Plantilla de una columna*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('28A63CF5-5FEE-4C5E-8BD1-9E9F009AA826','MailingTemplate1.html','form_634350865850615256',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('28A63CF5-5FEE-4C5E-8BD1-9E9F009AA826','MailingTemplate1.html','form_634350865850615256',NULL,'text/html','1D72334C5B4F03DBD5BDC9D1B5504D045F3286EB','Templates',21060,'0a6ff824-eb1d-4484-834b-e65dd4268828_MailingTemplateOneColumn.html')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('28A63CF5-5FEE-4C5E-8BD1-9E9F009AA826','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('747B2EE9-D161-4834-8DC1-9F260095A9E7',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','28A63CF5-5FEE-4C5E-8BD1-9E9F009AA826')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('3D6FC0D0-0AE8-49B3-B619-9E9F009AA86C','Una columna',GETUTCDATE(),GETUTCDATE(),0,'Mailing','28A63CF5-5FEE-4C5E-8BD1-9E9F009AA826')

/*Plantilla de presentación de expedientes*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('F5463BA2-A0E9-4BC3-B107-9E9F00B40AB4','CaseFolderPresentation.html','form_634350921306143962',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('F5463BA2-A0E9-4BC3-B107-9E9F00B40AB4','CaseFolderPresentation.html','form_634350921306143962',NULL,'text/html','1595F7D9F3B0FF9A1D3F4B25524904A608DD0A11','Templates',1669,'af475da2-4868-40f6-9618-d90050f1f6fb_CaseFolderPresentation.html')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('F5463BA2-A0E9-4BC3-B107-9E9F00B40AB4','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('8C7E8478-D850-49EE-BE11-9F260095A9F0',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','F5463BA2-A0E9-4BC3-B107-9E9F00B40AB4')

INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('86BF40D5-985F-4507-AC98-9E9F00B40ADD','Presentación de Expedientes',GETUTCDATE(),GETUTCDATE(),0,'CaseFolderPresentation','F5463BA2-A0E9-4BC3-B107-9E9F00B40AB4')

/*Plantilla de presentación de noticias*/

INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('457A5834-F04E-4E31-B28B-9EA7012F25DD','newsPresentationTemplate.html','form_634358102235650030',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('457A5834-F04E-4E31-B28B-9EA7012F25DD','newsPresentationTemplate.html','form_634358102235650030',NULL,'text/html','CC17999EABA49EADDFEE967E2E5DA79052583DD3','Templates',850,'d28dfae8-c649-435f-bcdd-e8647f94b523_newsPresentationTemplate.html')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('457A5834-F04E-4E31-B28B-9EA7012F25DD','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('E8EFA04D-D379-42F4-A235-9F260095A9F8',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','457A5834-F04E-4E31-B28B-9EA7012F25DD')

INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('C374BAD1-4213-45C9-BFAA-9EA7012F2627','Presentación del mailing de noticias',GETUTCDATE(),GETUTCDATE(),0,'ArticlePresentation','457A5834-F04E-4E31-B28B-9EA7012F25DD')