/* MENUENTRIES */

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','Root','<string default="es-ES"><value lang="es-ES">Root CMS</value><value lang="en-GB">Root CMS</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,'Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('CD057A74-EF5F-4B18-94B4-2986414AA1A1','Action','<string default="es-ES"><value lang="es-ES">Noticias</value><value lang="en-GB">News</value></string>',1,1,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'Articles','List','News','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('503CB9A5-D474-48F8-8360-F3D93A71B7B0','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,1,NULL,'CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Articles','List','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('65C56BED-778B-4604-A0AC-9E109B4B9680','Action','<string default="es-ES"><value lang="es-ES">Nueva noticia</value><value lang="en-GB">New article</value></string>',1,2,NULL,'CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Articles','New','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('25F23BCF-1502-4CCA-8E51-9D61CCB538C9','Action','<string default="es-ES"><value lang="es-ES">Tipos</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,3,'','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'ArticleTypes','List','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('09BCD3FF-769F-4261-B5BC-00DC90F123B3','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',1,4,'','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Categories','List','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('FEDB5EC5-16D7-4052-8282-02F9EF961110','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,5,'entity=Article','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Schemas','List','Network','Internal')


INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('930F48E0-5FC5-46B0-8601-37576847A319','Action','<string default="es-ES"><value lang="es-ES">WebManager</value><value lang="en-GB">WebManager</value></string>',1,2,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'WebPages','List','News','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('908F6FE1-948B-4CD0-AFDA-1AB77EE23023','Action','<string default="es-ES"><value lang="es-ES">Listado páginas web</value><value lang="en-GB">WebPage List</value></string>',1,1,NULL,'930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPages','List','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('FA4D0D02-15A3-4C4A-945E-62AD2DBE1EB8','Action','<string default="es-ES"><value lang="es-ES">Nueva página web</value><value lang="en-GB">New WebPage</value></string>',1,2,NULL,'930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPages','New','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6D505C6E-CE7D-4D09-9D0B-6FB94D32A4B4','Action','<string default="es-ES"><value lang="es-ES">Tipos de páginas web</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,3,'','930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPageTypes','List','News','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F6088E7A-80D7-4655-AEB8-E34177191A99','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,4,'entity=WebPage','930F48E0-5FC5-46B0-8601-37576847A319',NULL,'Schemas','List','Network','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('EC040BB6-BB6A-4017-9F8D-446F89894360','Action','<string default="es-ES"><value lang="es-ES">Nueva imagen</value></string>',1,5,'FileType=Image','',NULL,'930F48E0-5FC5-46B0-8601-37576847A319','Downloads','New','Network','','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('E70A4B7D-A75A-42BC-9ADB-41BF070DD1A2','Action','<string default="es-ES"><value lang="es-ES">Sitios web y menús</value><value lang="en-GB">Websites and menus</value></string>',1,2,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'SiteViews','List','Network','Internal')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('CD057A74-EF5F-4B18-94B4-2986414AA1A1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('503CB9A5-D474-48F8-8360-F3D93A71B7B0','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('65C56BED-778B-4604-A0AC-9E109B4B9680','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('25F23BCF-1502-4CCA-8E51-9D61CCB538C9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('09BCD3FF-769F-4261-B5BC-00DC90F123B3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FEDB5EC5-16D7-4052-8282-02F9EF961110','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('930F48E0-5FC5-46B0-8601-37576847A319','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('908F6FE1-948B-4CD0-AFDA-1AB77EE23023','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FA4D0D02-15A3-4C4A-945E-62AD2DBE1EB8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6D505C6E-CE7D-4D09-9D0B-6FB94D32A4B4','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F6088E7A-80D7-4655-AEB8-E34177191A99','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E70A4B7D-A75A-42BC-9ADB-41BF070DD1A2','1658FED5-EF2A-40CC-A322-29E170124793')

/* MENU */

INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[hidden],[customizable],[root],[siteViewId],[ModuleName])VALUES('Webmanager',5,'<string default="es-ES"><value lang="es-ES">WebManager</value></string>','Articles/List',0,0,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',1,'News')

/* ENTITYTYPES */

INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[isProtected])VALUES('e336a95d-1d1c-4129-8960-f9759433ca01','article','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootArticleType',0,GETUTCDATE(),GETUTCDATE(),'',null,1)
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[isProtected])VALUES('6E1A82D2-2407-4CA3-B158-C5D06FC3049B','webPage','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootWebPageType',0,GETUTCDATE(),GETUTCDATE(),'',null,1)


/* PERMISSIONS */
/* ALL */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Article')
/* ADMIN */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Archive','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','ResetWorkflow','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','WebPageType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPageType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPageType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPageType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Archive','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','ResetWorkflow','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Gallery')



/* Configuration */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('90E4CC79-88A2-4DFE-BEA7-6B147B8880E0','Cms','SupportedNewsExtensions','doc,docx,txt,rtf,htm,html,css,dot,eml,msg,zip,rar,arj,xls,xlsx,ppt,pptx,pps,vsd,pdf,rtf,xml,tif,jpg,jpeg,gif,png','String',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9B5770F5-0344-4828-B272-C8A07A46EDC3','Cms','UserComments','0','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BF0C29BD-5B81-404F-9848-29399787164E','Cms','HasArticleWorkflow','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('34DCF020-CBE3-42B6-992C-9481CD9CDF31','Cms','HasArticleTypes','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6BDC3009-78BC-4A36-99C6-A8645552CEE9','Cms','HasArticleRelations','1','Boolean',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C49196DE-C329-440E-A9A6-D1AA47D457EF','Cms','ArticleTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('CC71F132-2684-4ECE-829C-A84CCBBEB94D','Cms','ArticleCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9EAC833A-1103-4BC2-AB68-A40107D943C3','Cms','EventCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('173194CA-DAEF-4187-B94B-E9BB3F522778','Cms','CategoryCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('DA071846-8757-49CD-9047-44EF51E5D979','Cms','WebPagesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('3DBCB021-D1A2-45D1-AEBD-15A374462E4B','Cms','WebPageTypesCodeGenerator','BasicCodeGenerator','String',0,1)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B60BAC35-FA4E-4875-8AFF-3D919E67E533','Cms','HasWebPageWorkflow','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('D5B23DCD-3B2F-4F9B-B6A5-A42ECFBA4AF4','Cms','HasWebPageTypes','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BF6034BC-19AD-4168-A800-297E8C732A30','Cms','HasWebPageRelations','1','Boolean',1,0)


/* CATEGORIES */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','rootCategory',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [ARTICLECATEGORIES] ([categoryId],[title],[description],[position])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Category root</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',0)

/* STATIC PERMISSIONS */
/* Permisos para la categoría root*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,'View')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'View')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,'Edit')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Edit')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,'New')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'New')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,'Delete')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Delete')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','897145AE-FF22-4777-A0EC-607ABBA64732',1,'View')

INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('D5906FCA-CA07-4A7A-88F6-9F260095AA36',1,'Delete','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('9AB366FF-D53E-47AA-9663-9F260095AA36',1,'Edit','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('8935F9CB-F42E-4458-98C5-9F260095AA36',1,'Delete','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('E7666F25-F9D5-4E77-98E6-9F260095AA36',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('3648AA33-B39B-43F2-9949-9F260095AA36',1,'View','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('16B566A4-EF93-4A6B-9EA0-9F260095AA36',1,'New','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('E4305770-F31B-442D-A466-9F260095AA36',1,'Edit','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('4F31C0FA-B037-4250-A9A8-9F260095AA36',1,'New','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('7041ABA4-FCF0-4B23-AB58-9F260095AA36',1,'View','897145AE-FF22-4777-A0EC-607ABBA64732','19D058CA-5A0A-4D89-83E3-A3C26007B335')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('AA03E857-7A5D-40D9-BFDA-9F260095AA36',1,'View','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','19D058CA-5A0A-4D89-83E3-A3C26007B335')

/*Plantilla básica de páginas*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',NULL,'text/html','E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5','Templates',48,'c3982761-f78c-43f8-86b2-abad9bfb5621_BasicWMTemplate.html')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('08623BDB-3827-4DDD-91B7-9EEC00B1654E','Básico',GETUTCDATE(),GETUTCDATE(),0,'WebPage','E8500E59-7D61-43B8-8B06-9EEC00C616FA')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('5CD4F0BF-71EF-4655-97E3-9F260095AA00',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','E8500E59-7D61-43B8-8B06-9EEC00C616FA')

/*Plantilla básica de noticias*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','BasicArticleTemplate.html','form_634462397312597523',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','BasicArticleTemplate.html','form_634462397312597523',NULL,'text/html','E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5','Templates',48,'0479422a-f2a7-4c19-a607-5eeacbc5b0e8_BasicArticleTemplate.html')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('2e28591b-cd2b-4d2b-8182-9f2000bd334d','Básica',GETUTCDATE(),GETUTCDATE(),0,'Article','58245a31-93be-4ada-9407-9f2000bd332f')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('3AA64C99-7F33-4677-B389-9F260095AA09',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','58245A31-93BE-4ADA-9407-9F2000BD332F')

/*Plantilla básica de eventos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','BasicEventTemplate.html','form_634468545101389831',GETUTCDATE(),GETUTCDATE(),0,NULL,NULL)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','BasicEventTemplate.html','form_634468545101389831',NULL,'text/html','946BD45E514D7528A7CAE2ECCF297FF4AAA5652D','Templates',1097,'07acd734-f685-42f2-bcec-909ec33f0eba_BasicEventTemplate.html')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[IsDefault],[TemplateType],[TemplateFile])VALUES('2917c9e0-3f3e-4e17-bb64-9f2700eae14f','Básica eventos',GETUTCDATE(),GETUTCDATE(),0,'Event','5ee342ae-a11e-40cf-bc74-9f2700eae12f')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('50968B27-DB0B-4953-99EB-9F50A2C9BF49',1,'View','911843F4-C638-4E86-A466-2D7B043AFC39','5ee342ae-a11e-40cf-bc74-9f2700eae12f')


/*WebPages*/
INSERT INTO [StaticContents] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','rootWebPage','rootWebPage',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [WebPages] ([webPageId],[title],[body],[bodybackup],[isArchived],[webPageTypeId],[WorkflowStateDate])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>',0,'6E1A82D2-2407-4CA3-B158-C5D06FC3049B',GETUTCDATE())

INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','1658FED5-EF2A-40CC-A322-29E170124793',1,'View')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','1658FED5-EF2A-40CC-A322-29E170124793',1,'Edit')
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','1658FED5-EF2A-40CC-A322-29E170124793',1,'Delete')

INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('695438B2-ED96-4E83-8BB6-9F2600959CEE',1,'Edit','1658FED5-EF2A-40CC-A322-29E170124793','BE402B88-B72F-4AE0-85EC-1A8844692FAB')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('72E736B8-1FCA-429B-9BAA-9F2600959CEE',1,'View','1658FED5-EF2A-40CC-A322-29E170124793','BE402B88-B72F-4AE0-85EC-1A8844692FAB')
INSERT INTO [AclCacheEntries] ([Id],[Allow],[PermissionName],[RoleId],[contentId])VALUES('4AF96ED9-5098-4F60-B784-9F2600959CEE',1,'Delete','1658FED5-EF2A-40CC-A322-29E170124793','BE402B88-B72F-4AE0-85EC-1A8844692FAB')



 