/* MENUENTRIES */

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','Root','<string default="es-ES"><value lang="es-ES">Root CMS</value><value lang="en-GB">Root CMS</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,'Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','1658FED5-EF2A-40CC-A322-29E170124793')

/* Noticias */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('CD057A74-EF5F-4B18-94B4-2986414AA1A1','Action','<string default="es-ES"><value lang="es-ES">Noticias</value><value lang="en-GB">News</value></string>',1,1,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'Articles','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('CD057A74-EF5F-4B18-94B4-2986414AA1A1','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('A4085ACF-C89F-4115-9724-AD7DDE815793','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">News</value></string>',1,1,NULL,'CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Articles','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A4085ACF-C89F-4115-9724-AD7DDE815793','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('65C56BED-778B-4604-A0AC-9E109B4B9680','Action','<string default="es-ES"><value lang="es-ES">Nueva noticia</value><value lang="en-GB">New article</value></string>',1,2,NULL,'CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Articles','New','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('65C56BED-778B-4604-A0AC-9E109B4B9680','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('25F23BCF-1502-4CCA-8E51-9D61CCB538C9','Action','<string default="es-ES"><value lang="es-ES">Tipos</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,3,'','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'ArticleTypes','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('25F23BCF-1502-4CCA-8E51-9D61CCB538C9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('09BCD3FF-769F-4261-B5BC-00DC90F123B3','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',1,4,'','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Categories','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('09BCD3FF-769F-4261-B5BC-00DC90F123B3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('FEDB5EC5-16D7-4052-8282-02F9EF961110','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,5,'entity=Article','CD057A74-EF5F-4B18-94B4-2986414AA1A1',NULL,'Schemas','List','Network','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FEDB5EC5-16D7-4052-8282-02F9EF961110','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('C4156BFA-27E7-426F-8638-32FD612EDF92','Action','<string default="es-ES"><value lang="es-ES">Plantillas</value><value lang="en-GB">Templates</value><value lang="fr-FR">Templates</value><value lang="de-DE">Templates</value></string>',1,6,'entity=Article','','CD057A74-EF5F-4B18-94B4-2986414AA1A1','Templates','List','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C4156BFA-27E7-426F-8638-32FD612EDF92','1658FED5-EF2A-40CC-A322-29E170124793')

/* Páginas web */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('930F48E0-5FC5-46B0-8601-37576847A319','Action','<string default="es-ES"><value lang="es-ES">WebManager</value><value lang="en-GB">WebManager</value></string>',1,2,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'WebPages','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('930F48E0-5FC5-46B0-8601-37576847A319','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('9745259E-5C69-44C1-A5C3-A160C26A8C9A','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,1,NULL,'930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPages','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9745259E-5C69-44C1-A5C3-A160C26A8C9A','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('FA4D0D02-15A3-4C4A-945E-62AD2DBE1EB8','Action','<string default="es-ES"><value lang="es-ES">Nueva página web</value><value lang="en-GB">New WebPage</value></string>',1,2,NULL,'930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPages','New','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FA4D0D02-15A3-4C4A-945E-62AD2DBE1EB8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6D505C6E-CE7D-4D09-9D0B-6FB94D32A4B4','Action','<string default="es-ES"><value lang="es-ES">Tipos</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,3,'','930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPageTypes','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6D505C6E-CE7D-4D09-9D0B-6FB94D32A4B4','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('BAA31B46-C907-4709-9476-4E937F637103','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',1,4,'','930F48E0-5FC5-46B0-8601-37576847A319',NULL,'WebPageCategories','List','News','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('BAA31B46-C907-4709-9476-4E937F637103','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F6088E7A-80D7-4655-AEB8-E34177191A99','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,5,'entity=WebPage','930F48E0-5FC5-46B0-8601-37576847A319',NULL,'Schemas','List','Network','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F6088E7A-80D7-4655-AEB8-E34177191A99','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [menuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('59846B93-44DC-4B3F-A0F6-70F2F020805F','Action','<string default="es-ES"><value lang="es-ES">Plantillas</value><value lang="en-GB">Templates</value><value lang="fr-FR">Templates</value><value lang="de-DE">Templates</value></string>',1,6,'entity=WebPage','','930F48E0-5FC5-46B0-8601-37576847A319','Templates','List','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('59846B93-44DC-4B3F-A0F6-70F2F020805F','1658FED5-EF2A-40CC-A322-29E170124793')

/*Gestor de ficheros e imágenes*/
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('9FED45C1-EFE7-491F-96C1-41788D4E465B','Action','<string default="es-ES"><value lang="es-ES">Librería</value></string>',0,13,'','',NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','Downloads','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('C4DEBCAC-5FD1-48AF-B9A1-CAC8CF8EFB12','Action','<string default="es-ES"><value lang="es-ES">Categorias</value></string>',0,1,'','',NULL,'9FED45C1-EFE7-491F-96C1-41788D4E465B','FileCategories','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('1CBC7367-867C-48F6-A3FF-217FA3D701E1','Action','<string default="es-ES"><value lang="es-ES">Nueva imagen</value></string>',0,2,'FileType=Image','',NULL,'9FED45C1-EFE7-491F-96C1-41788D4E465B','Downloads','New','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('3C3D3427-DD1A-491D-BFB6-3E67A6437296','Action','<string default="es-ES"><value lang="es-ES">Nuevo fichero</value></string>',0,3,'FileType=File','',NULL,'9FED45C1-EFE7-491F-96C1-41788D4E465B','Downloads','New','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9FED45C1-EFE7-491F-96C1-41788D4E465B','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C4DEBCAC-5FD1-48AF-B9A1-CAC8CF8EFB12','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('1CBC7367-867C-48F6-A3FF-217FA3D701E1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('3C3D3427-DD1A-491D-BFB6-3E67A6437296','1658FED5-EF2A-40CC-A322-29E170124793')

/*Gestor de banners*/
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('8356CE45-1659-4167-902E-93E760B84554','Action','<string default="es-ES"><value lang="es-ES">Ticker de Banners</value></string>',0,14,'','',NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20','Banners','List','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('8356CE45-1659-4167-902E-93E760B84554','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('23C002C2-7457-45B4-9B0A-DF8749B89B6C','Action','<string default="es-ES"><value lang="es-ES">Listado</value></string>',0,1,'','',NULL,'8356CE45-1659-4167-902E-93E760B84554','Banners','List','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('23C002C2-7457-45B4-9B0A-DF8749B89B6C','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('D96B0E5E-0F66-4FD0-AD7A-C6EB602D8882','Action','<string default="es-ES"><value lang="es-ES">Nuevo ticker</value></string>',0,2,'','',NULL,'8356CE45-1659-4167-902E-93E760B84554','Banners','New','Network','','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('D96B0E5E-0F66-4FD0-AD7A-C6EB602D8882','1658FED5-EF2A-40CC-A322-29E170124793')

/* Sitios web y menus */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('E70A4B7D-A75A-42BC-9ADB-41BF070DD1A2','Action','<string default="es-ES"><value lang="es-ES">Sitios web y menús</value><value lang="en-GB">Websites and menus</value></string>',1,2,NULL,'7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',NULL,'SiteViews','List','Network','Internal')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E70A4B7D-A75A-42BC-9ADB-41BF070DD1A2','1658FED5-EF2A-40CC-A322-29E170124793')


/* MENU */

INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[siteViewId],[ModuleName])VALUES('Webmanager',5,'<string default="es-ES"><value lang="es-ES">WebManager</value></string>','Articles/List','7DCBF77A-886A-46D3-BB0A-6DE9D0E93F20',1,'News')
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (12,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserHome, __ALL__ */

/* ENTITYTYPES */

INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[isProtected])VALUES('e336a95d-1d1c-4129-8960-f9759433ca01','article','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootArticleType',0,GETUTCDATE(),GETUTCDATE(),'',null,1)
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[isProtected])VALUES('6E1A82D2-2407-4CA3-B158-C5D06FC3049B','webPage','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootWebPageType',0,GETUTCDATE(),GETUTCDATE(),'',null,1)


/* PERMISSIONS */
/* ALL */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'News','View','WebPageCategory')

/* PAS */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'News','View','Event')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'News','View','Article')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'News','View','Category')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'News','View','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'News','View','WebPageCategory')

/* ADMIN */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','ArticleType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','ArticleType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Article')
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
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Archive','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Copy','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','ResetWorkflow','WebPage')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','Gallery')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','View','WebPageCategory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Edit','WebPageCategory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','New','WebPageCategory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'News','Delete','WebPageCategory')


/* Configuration */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('90E4CC79-88A2-4DFE-BEA7-6B147B8880E0','Cms','SupportedNewsExtensions','doc,docx,txt,rtf,htm,html,css,dot,eml,msg,zip,rar,arj,xls,xlsx,ppt,pptx,pps,vsd,pdf,rtf,xml,tif,jpg,jpeg,gif,png','String',1,0)


INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BF0C29BD-5B81-404F-9848-29399787164E','Cms','HasArticleWorkflow','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('34DCF020-CBE3-42B6-992C-9481CD9CDF31','Cms','HasArticleTypes','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6BDC3009-78BC-4A36-99C6-A8645552CEE9','Cms','HasArticleRelations','1','Boolean',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C49196DE-C329-440E-A9A6-D1AA47D457EF','Cms','ArticleTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('CC71F132-2684-4ECE-829C-A84CCBBEB94D','Cms','ArticleCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9EAC833A-1103-4BC2-AB68-A40107D943C3','Cms','EventCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('173194CA-DAEF-4187-B94B-E9BB3F522778','Cms','CategoryCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('DA071846-8757-49CD-9047-44EF51E5D979','Cms','WebPagesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('3DBCB021-D1A2-45D1-AEBD-15A374462E4B','Cms','WebPageTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('7DA67221-0DF2-4117-870E-76B7A69441E5','Cms','WebPagesCategoryCodeGenerator','BasicCodeGenerator','String',0,1)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B60BAC35-FA4E-4875-8AFF-3D919E67E533','Cms','HasWebPageWorkflow','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('D5B23DCD-3B2F-4F9B-B6A5-A42ECFBA4AF4','Cms','HasWebPageTypes','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BF6034BC-19AD-4168-A800-297E8C732A30','Cms','HasWebPageRelations','1','Boolean',1,0)



/* CATEGORIES */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','rootCategory',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTCATEGORIES] ([categoryId],[title],[description],[entity],[isProtected])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Category root</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','Category',1)

/* STATIC PERMISSIONS */
/* Permisos para la categoría root*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,1,1)

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,1,1)

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('19D058CA-5A0A-4D89-83E3-A3C26007B335','897145AE-FF22-4777-A0EC-607ABBA64732',1,0,0)


INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('D5906FCA-CA07-4A7A-88F6-9F260095AA36',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','19D058CA-5A0A-4D89-83E3-A3C26007B335')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('8935F9CB-F42E-4458-98C5-9F260095AA36',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','19D058CA-5A0A-4D89-83E3-A3C26007B335')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('E7666F25-F9D5-4E77-98E6-9F260095AA36',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','19D058CA-5A0A-4D89-83E3-A3C26007B335')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('7041ABA4-FCF0-4B23-AB58-9F260095AA36',1,0,0,'897145AE-FF22-4777-A0EC-607ABBA64732','19D058CA-5A0A-4D89-83E3-A3C26007B335')

/* WEBPAGESCATEGORIES */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','rootWebPageCategory',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTCATEGORIES] ([categoryId],[title],[description],[entity],[isProtected])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Category root</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','WebPageCategory',1)

/* STATIC PERMISSIONS */
/* Permisos para la categoría root*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,1,1)
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,1,1)
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('95B6B14B-8C44-49A7-8298-FA49B6679987','897145AE-FF22-4777-A0EC-607ABBA64732',1,0,0)

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('EC57A9A2-EFEA-4EE2-A6E4-029A3593A4CD',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','95B6B14B-8C44-49A7-8298-FA49B6679987')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('40C1D1FB-712A-4053-B9DD-353146C9EEF8',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','95B6B14B-8C44-49A7-8298-FA49B6679987')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('1FB77B5C-7C02-4219-99C0-C6954727990B',1,0,0,'897145AE-FF22-4777-A0EC-607ABBA64732','95B6B14B-8C44-49A7-8298-FA49B6679987')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('C38163B6-8627-407B-B7BB-BA83056DC289',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','95B6B14B-8C44-49A7-8298-FA49B6679987')



/*Plantilla básica de páginas*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','BasicWMTemplate.html','form_634417488733563460',NULL,'text/html','E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5','Templates',48,'c3982761-f78c-43f8-86b2-abad9bfb5621_BasicWMTemplate.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('08623BDB-3827-4DDD-91B7-9EEC00B1654E','tmp-11','Básico',GETUTCDATE(),GETUTCDATE(),0,'WebPage','Content')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('E8500E59-7D61-43B8-8B06-9EEC00C616FA','08623BDB-3827-4DDD-91B7-9EEC00B1654E')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('E8500E59-7D61-43B8-8B06-9EEC00C616FA','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('5CD4F0BF-71EF-4655-97E3-9F260095AA00',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','E8500E59-7D61-43B8-8B06-9EEC00C616FA')

/*Plantilla básica de noticias*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','BasicArticleTemplate.html','form_634462397312597523',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','BasicArticleTemplate.html','form_634462397312597523',NULL,'text/html','E7D4110C1C8EC4A18911821C0EAC712C1E2BF5F5','Templates',48,'0479422a-f2a7-4c19-a607-5eeacbc5b0e8_BasicArticleTemplate.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('2e28591b-cd2b-4d2b-8182-9f2000bd334d','tmp-12','Básica',GETUTCDATE(),GETUTCDATE(),0,'Article','Content')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('58245a31-93be-4ada-9407-9f2000bd332f','2e28591b-cd2b-4d2b-8182-9f2000bd334d')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('58245a31-93be-4ada-9407-9f2000bd332f','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('3AA64C99-7F33-4677-B389-9F260095AA09',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','58245A31-93BE-4ADA-9407-9F2000BD332F')

/*Plantilla básica de eventos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','BasicEventTemplate.html','form_634468545101389831',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','BasicEventTemplate.html','form_634468545101389831',NULL,'text/html','946BD45E514D7528A7CAE2ECCF297FF4AAA5652D','Templates',1097,'07acd734-f685-42f2-bcec-909ec33f0eba_BasicEventTemplate.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('2917c9e0-3f3e-4e17-bb64-9f2700eae14f','tmp-13','Básica eventos',GETUTCDATE(),GETUTCDATE(),1,'Event','Content')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('5ee342ae-a11e-40cf-bc74-9f2700eae12f','2917c9e0-3f3e-4e17-bb64-9f2700eae14f')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('5ee342ae-a11e-40cf-bc74-9f2700eae12f','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('50968B27-DB0B-4953-99EB-9F50A2C9BF49',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','5ee342ae-a11e-40cf-bc74-9f2700eae12f')


/*Plantilla básica de listado de noticias*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('653880E4-C01E-40A1-BF11-F755EC6C8975','Basic_List_Articles.html','form_634546371259372691',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('653880E4-C01E-40A1-BF11-F755EC6C8975','Basic_List_Articles.html','form_634546371259372691',NULL,'text/html','15E715DC0DFFBC7670C5D16188E13E72BAA17818','Templates',69,'8c336951-3a3d-468a-97fd-76607c908a79_Basic_List_Articles.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('1abe574e-f14f-46a3-9299-9f8100b4152d','tmp-14','Básica listado noticias',GETUTCDATE(),GETUTCDATE(),1,'Article','List')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('653880E4-C01E-40A1-BF11-F755EC6C8975','1abe574e-f14f-46a3-9299-9f8100b4152d')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('653880E4-C01E-40A1-BF11-F755EC6C8975','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('13958844-1D7E-4440-945E-9FD1780F3F44',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','653880E4-C01E-40A1-BF11-F755EC6C8975')
 
/*Plantilla básica de resumen de listado de noticias*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('915fc900-7d48-45e4-bca1-9fac009364e2','summaryNewsList.html','form_634583265986183663',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('915fc900-7d48-45e4-bca1-9fac009364e2','summaryNewsList.html','form_634583265986183663',NULL,'text/html','51C533B742152989E08C410F873376946439CECA','Templates',226,'a7b9d528-f782-4b30-943e-9ff3761590cc_summaryNewsList.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('07a14f86-ee75-4d6a-ac3d-9fac00936517','tmp-15','Noticia listado item (básica)',GETUTCDATE(),GETUTCDATE(),0,'Article','ListSummary')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('915fc900-7d48-45e4-bca1-9fac009364e2','07a14f86-ee75-4d6a-ac3d-9fac00936517')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('915fc900-7d48-45e4-bca1-9fac009364e2','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('B1A87219-52FC-4F18-8D08-E11A02D56C28',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','915fc900-7d48-45e4-bca1-9fac009364e2')


/*WebPages*/
INSERT INTO [StaticContents] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','rootWebPage','rootWebPage',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [WebPages] ([webPageId],[title],[body],[bodybackup],[isArchived],[webPageTypeId],[WorkflowStateDate])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>','<string default="es-ES"><value lang="es-ES">RootWebPage</value></string>',0,'6E1A82D2-2407-4CA3-B158-C5D06FC3049B',GETUTCDATE())
INSERT INTO [ContentPermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('BE402B88-B72F-4AE0-85EC-1A8844692FAB','1658FED5-EF2A-40CC-A322-29E170124793',1,1,1)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('695438B2-ED96-4E83-8BB6-9F2600959CEE',1,1,1,'1658FED5-EF2A-40CC-A322-29E170124793','BE402B88-B72F-4AE0-85EC-1A8844692FAB')


-- WORKFLOWS 
-- Para noticias
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('54A462B0-F55E-474F-839A-995992CAB831','Básico Noticias','workflowNewsBase',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('54A462B0-F55E-474F-839A-995992CAB831','Básico news','workflowNewsBase',NULL,'text/xml',1587,'47D9E6F0-363F-418A-B75F-8FB50FEF6F0C_workflowNewsBase.xml','Workflow')
INSERT INTO [Workflows] ([Id],[Name],[code],[IsAvailable],[IsFrozen],[DateCreated],[DateModified],[WorkflowFile],[EntityName])VALUES('647247D8-16B1-4585-A44D-7C09061DD2F1','<string default="es-ES"><value lang="es-ES">Básico news</value><value lang="en-GB">Basic news</value><value lang="de-de">Basic news</value></string>','05',1,0,GETUTCDATE(),GETUTCDATE(),'54A462B0-F55E-474F-839A-995992CAB831','Article')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('54A462B0-F55E-474F-839A-995992CAB831','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)

-- Para páginas web
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('252AC52B-D331-4604-A4C9-C41B70F3A445','Básico Páginas Web','workflowWebPagesBase',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('252AC52B-D331-4604-A4C9-C41B70F3A445','Básico Páginas Web','workflowWebPagesBase',NULL,'text/xml',1587,'D81135DD-7FE5-4CAC-90EA-6D68816C5DDD_workflowWebPages.xml','Workflow')
INSERT INTO [Workflows] ([Id],[Name],[code],[IsAvailable],[IsFrozen],[DateCreated],[DateModified],[WorkflowFile],[EntityName])VALUES('2C2999A6-AB37-4B4E-BA72-420B5C57C20A','<string default="es-ES"><value lang="es-ES">Básico Páginas Web</value><value lang="en-GB">Basic Web Pages</value></string>','06',1,0,GETUTCDATE(),GETUTCDATE(),'252AC52B-D331-4604-A4C9-C41B70F3A445','WebPage')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('252AC52B-D331-4604-A4C9-C41B70F3A445','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)


/* Asignamos workflows al tipo raiz de noticias y páginas web*/
update EntityTypes set WorkflowId = '647247D8-16B1-4585-A44D-7C09061DD2F1' where id = 'e336a95d-1d1c-4129-8960-f9759433ca01' /* ArticleType */
update EntityTypes set WorkflowId = '2C2999A6-AB37-4B4E-BA72-420B5C57C20A' where id = '6E1A82D2-2407-4CA3-B158-C5D06FC3049B' /* WebPageType */
 
/* Asignamos plantilla al tipo raíz de noticias */
update [EntityTypes] set TemplateId = '2e28591b-cd2b-4d2b-8182-9f2000bd334d' where id = 'e336a95d-1d1c-4129-8960-f9759433ca01'

/*Añadimos la plantilla básica de resumen del listado al tipo genérico*/
UPDATE [EntityTypes] SET ListSummaryTemplateId='07a14f86-ee75-4d6a-ac3d-9fac00936517' WHERE id='e336a95d-1d1c-4129-8960-f9759433ca01'
