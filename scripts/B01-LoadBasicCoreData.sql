/* SITEVIEW */
INSERT INTO [SITEVIEW] ([name],[theme],[domain],[defaultRoute],[defaultLanguage],[languages],[isDefault],[isProtected],[dateCreated],[dateModified],[Title])VALUES('Administración','Admin','admin','Home/Index','es-ES','es-ES,en-GB,de-DE,fr-FR',1,1,GETUTCDATE(),GETUTCDATE(),'<string default="es-ES"><value lang="es-ES">Panel de administración de Abox</value></string>')
INSERT INTO [SITEVIEW] ([name],[theme],[domain],[defaultRoute],[defaultLanguage],[languages],[isDefault],[dateCreated],[dateModified],[Title])VALUES('Sitio web','UserBlue','public','Document/HomeDocument/HomeExtranet','es-ES','es-ES,en-GB,de-DE,fr-FR',0,GETUTCDATE(),GETUTCDATE(),'<string default="es-ES"><value lang="es-ES">Sitio web</value></string>')
INSERT INTO [SITEVIEW] ([name],[theme],[domain],[defaultRoute],[defaultLanguage],[languages],[isDefault],[dateCreated],[dateModified],[Title])VALUES('Gestión Documental','UserOrange','docs','Document/HomeDocument/Index','es-ES','es-ES,en-GB,de-DE,fr-FR',0,GETUTCDATE(),GETUTCDATE(),'<string default="es-ES"><value lang="es-ES">Intranet</value></string>')



/* ROLES */
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('1658FED5-EF2A-40CC-A322-29E170124793','Todos','__ALL__',NULL,1,1,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39','Registrados','__REG__',NULL,1,1,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('E26924D3-03D4-4F50-A2CF-173D751A9E22','SuperAdmin','__SUP__',NULL,1,1,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','Partner','__PART__',NULL,1,1,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','Admin','__ADM__',NULL,0,1,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732','Pasivo','__PAS__',NULL,1,1,GETUTCDATE(),GETUTCDATE())


/* ROLESSITEVIEW */
INSERT INTO [ROLESSITEVIEWS] ([siteViewId], [roleId]) VALUES ('1','911843F4-C638-4E86-A466-2D7B043AFC39')
INSERT INTO [ROLESSITEVIEWS] ([siteViewId], [roleId]) VALUES ('2','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [ROLESSITEVIEWS] ([siteViewId], [roleId]) VALUES ('3','1658FED5-EF2A-40CC-A322-29E170124793')


/* MENUENTRIES - VIEWROLES - MENU */
/* Admin Document */
/* MenuEntry */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('980BA00D-0B38-48FF-BA3F-675FABAFD9FD','Root','<string default="es-ES"><value lang="es-ES">Root</value><value lang="en-GB">Root</value></string>',0,1,'',NULL,NULL,NULL,NULL,NULL,'Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('4910F09A-1DDA-4754-861B-65717275137F','Action','<string default="es-ES"><value lang="es-ES">Usuarios</value><value lang="en-GB">Users</value><value lang="de-de">Benutzer</value></string>',1,1,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Users','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('CEE5B2DE-E119-46AE-AC81-8B65FE1EC230','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value><value lang="de-de">Liste</value></string>',1,1,'','4910F09A-1DDA-4754-861B-65717275137F',NULL,'Users','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6726DBB7-39A1-4267-B9C9-DE8A181DF82C','Action','<string default="es-ES"><value lang="es-ES">Tipos</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,4,'','4910F09A-1DDA-4754-861B-65717275137F',NULL,'UserTypes','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('1CC043DA-A13E-48BE-B464-0C190DD1A854','Action','<string default="es-ES"><value lang="es-ES">Grupos</value><value lang="en-GB">Groups</value><value lang="de-de">Gruppen</value></string>',1,5,'','4910F09A-1DDA-4754-861B-65717275137F',NULL,'UserGroups','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('2B46899B-F63C-48A5-BBF7-84BE755B89E3','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value><value lang="de-de">Metadaten</value></string>',1,5,'entity=User','4910F09A-1DDA-4754-861B-65717275137F',NULL,'Schemas','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('58B51B50-0627-4C8E-B4A7-6FB9666195B1','Action','<string default="es-ES"><value lang="es-ES">Contactos</value><value lang="en-GB">Contacts</value></string>',1,1,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Contact','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('35C84C20-2056-48DA-98F8-4265676D2503','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value><value lang="de-de">Liste</value></string>',1,1,'','58B51B50-0627-4C8E-B4A7-6FB9666195B1',NULL,'Contact','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('E22611CA-F8E3-4721-8F6E-EAC669ADB57C','Action','<string default="es-ES"><value lang="es-ES">Nuevo contacto</value><value lang="en-GB">New Contact</value></string>',1,2,'','58B51B50-0627-4C8E-B4A7-6FB9666195B1',NULL,'Contact','New','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('08757AAB-AA29-41D2-8617-3133AE446697','Action','<string default="es-ES"><value lang="es-ES">Roles</value><value lang="en-GB">Roles</value><value lang="de-de">Rollen</value></string>',1,2,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Roles','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('EE3AFC3F-C739-4B3F-AF16-D6424E7DBA20','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value><value lang="de-de">Liste</value></string>',1,1,'','08757AAB-AA29-41D2-8617-3133AE446697',NULL,'Roles','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6A683255-483C-4A14-B069-2A3AD979D48F','Action','<string default="es-ES"><value lang="es-ES">Permisos</value><value lang="en-GB">Permissions</value><value lang="de-de">Erlaubnisse</value></string>',1,2,'','08757AAB-AA29-41D2-8617-3133AE446697',NULL,'Permissions','Step1','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('17C1CB2D-D253-4875-8DC7-3FFE703323CF','Action','<string default="es-ES"><value lang="es-ES">Organizaciones</value><value lang="en-GB">Organizations</value><value lang="de-de">Organisationen</value></string>',1,3,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Organizations','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('9B451708-7746-487E-A714-1BF1509639E9','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value><value lang="de-de">Liste</value></string>',1,1,'','17C1CB2D-D253-4875-8DC7-3FFE703323CF',NULL,'Organizations','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('FBA6062E-32B3-40D0-9F5B-2E6AB9D1AFBF','Action','<string default="es-ES"><value lang="es-ES">Tipos</value><value lang="en-GB">Types</value><value lang="de-de">Typen</value></string>',1,2,'','17C1CB2D-D253-4875-8DC7-3FFE703323CF',NULL,'OrganizationTypes','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('69383B7A-9626-4C13-8F92-AFCD0B2ADDDE','Action','<string default="es-ES"><value lang="es-ES">Grupos</value><value lang="en-GB">Groups</value><value lang="de-de">Gruppen</value></string>',1,3,'','17C1CB2D-D253-4875-8DC7-3FFE703323CF',NULL,'OrganizationGroups','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('BFD7F014-C9CE-4229-8570-AC27405475D0','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value><value lang="de-de">Metadaten</value></string>',1,4,'entity=Organization','17C1CB2D-D253-4875-8DC7-3FFE703323CF',NULL,'Schemas','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('C971F649-40EE-4641-88C7-B604FE073F17','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value><value lang="de-de">Metadaten</value></string>',1,9,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Schemas','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('2BFB242E-2300-4F4A-86D3-B1CCE6023557','Action','<string default="es-ES"><value lang="es-ES">Esquemas</value><value lang="en-GB">Schemas</value><value lang="de-de">Schemas</value></string>',1,1,'','C971F649-40EE-4641-88C7-B604FE073F17',NULL,'Schemas','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('90824836-2C7E-49D1-96E5-986F7AF5CC4E','Action','<string default="es-ES"><value lang="es-ES">Listas maestras</value><value lang="en-GB">Master lists</value><value lang="de-de">Master lists</value></string>',1,2,'','C971F649-40EE-4641-88C7-B604FE073F17',NULL,'MasterLists','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('215231C5-FC52-4CFE-A164-662249917DAE','Action','<string default="es-ES"><value lang="es-ES">Estadísticas</value><value lang="en-GB">Statistics</value><value lang="de-de">Stadistiken</value></string>',1,11,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'AccessLog','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('9CB478E4-DDD1-44AA-9A8F-081D3D276AC9','Action','<string default="es-ES"><value lang="es-ES">Accesos</value><value lang="en-GB">Logs</value><value lang="de-de">Logs</value></string>',1,1,'','215231C5-FC52-4CFE-A164-662249917DAE',NULL,'AccessLog','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('7F57668B-3174-4C86-A7A9-3EB32251839B','Action','<string default="es-ES"><value lang="es-ES">Auditoría</value><value lang="en-GB">Audit</value><value lang="de-de">Audit</value></string>',1,2,'','215231C5-FC52-4CFE-A164-662249917DAE',NULL,'EventLog','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('47B592CB-E843-4059-B7BE-A2B9E4B3A859','Action','<string default="es-ES"><value lang="es-ES">Herramientas</value><value lang="en-GB">Tools</value><value lang="de-de">Werkzeuge</value></string>',1,12,'','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Configuration','AdminPanel','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('A74E5EED-E768-412D-879C-ECC77A13864B','Action','<string default="es-ES"><value lang="es-ES">Configuración</value><value lang="en-GB">Configuration</value></string>',1,1,'','47B592CB-E843-4059-B7BE-A2B9E4B3A859',NULL,'Configuration','AdminPanel','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('367DCEFC-FD5C-4AF1-8F14-CD963D706966','Action','<string default="es-ES"><value lang="es-ES">Exportar</value><value lang="en-GB">Export</value></string>',1,2,'','47B592CB-E843-4059-B7BE-A2B9E4B3A859',NULL,'DataImporter','InitAdvancedExport','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('601834F9-C3D7-4ADE-8E95-FFD12E8D0377','Action','<string default="es-ES"><value lang="es-ES">Importar</value><value lang="en-GB">Import</value></string>',1,3,'','47B592CB-E843-4059-B7BE-A2B9E4B3A859',NULL,'DataImporter','Import','Network','Internal')


/*Gestor de ficheros e imágenes*/
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('A078A3C3-09F5-4710-87C5-9F190104880A','Action','<string default="es-ES"><value lang="es-ES">Librería</value></string>',0,13,'','',NULL,'980BA00D-0B38-48FF-BA3F-675FABAFD9FD','Downloads','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('843CCF4B-E597-4C12-9C15-9F190104B0D1','Action','<string default="es-ES"><value lang="es-ES">Categorias</value></string>',0,1,'','',NULL,'A078A3C3-09F5-4710-87C5-9F190104880A','FileCategories','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('05D10ADE-BB62-4FB0-8994-7CADD1B894C7','Action','<string default="es-ES"><value lang="es-ES">Nueva imagen</value></string>',0,2,'FileType=Image','',NULL,'A078A3C3-09F5-4710-87C5-9F190104880A','Downloads','New','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('6E2B9F1F-3ABA-43CC-9CC6-143CBF16F5C5','Action','<string default="es-ES"><value lang="es-ES">Nuevo fichero</value></string>',0,3,'FileType=File','',NULL,'A078A3C3-09F5-4710-87C5-9F190104880A','Downloads','New','Network','','Internal')

/*Gestor de banners*/
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('E7839466-92EB-45F6-8E05-A84A612F2A75','Action','<string default="es-ES"><value lang="es-ES">Ticker de Banners</value></string>',0,14,'','',NULL,'980BA00D-0B38-48FF-BA3F-675FABAFD9FD','Banners','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('420A96FD-0D7B-45F6-B213-32E1EDCFB430','Action','<string default="es-ES"><value lang="es-ES">Listado</value></string>',0,1,'','',NULL,'E7839466-92EB-45F6-8E05-A84A612F2A75','Banners','List','Network','','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[staticContentId],[parentId],[controllerName],[actionName],[module],[url],[LinkType])VALUES('7DAD5489-C048-47E7-B2EB-94B0C22417E7','Action','<string default="es-ES"><value lang="es-ES">Nuevo ticker</value></string>',0,2,'','',NULL,'E7839466-92EB-45F6-8E05-A84A612F2A75','Banners','New','Network','','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F8265444-9520-457E-A0AD-91093F927BDD','Action','<string default="es-ES"><value lang="es-ES">Formularios</value><value lang="en-GB">Forms</value></string>',0,15,NULL,'980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Forms','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('2A10491F-EC9E-472B-A8E7-4789DBD68D4A','Action','<string default="es-ES"><value lang="es-ES">Plantillas formularios</value><value lang="en-GB">Templates</value></string>',0,1,'entity=Form','F8265444-9520-457E-A0AD-91093F927BDD',NULL,'Templates','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('EE607BCA-CC3C-4FF2-BCBA-D45BC5811755','Action','<string default="es-ES"><value lang="es-ES">Plantillas</value><value lang="en-GB">Templates</value><value lang="de-de">Templates</value></string>',0,16,NULL,'980BA00D-0B38-48FF-BA3F-675FABAFD9FD',NULL,'Templates','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('79D84BD6-B7AF-47F1-8920-D90EB6A30366','Action','<string default="es-ES"><value lang="es-ES">Nueva</value><value lang="en-GB">New</value><value lang="de-de">New</value></string>',0,1,NULL,'EE607BCA-CC3C-4FF2-BCBA-D45BC5811755',NULL,'Templates','New','Network','Internal')


/* MenuEntryViewRoles */
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('79D84BD6-B7AF-47F1-8920-D90EB6A30366','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('980BA00D-0B38-48FF-BA3F-675FABAFD9FD','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('4910F09A-1DDA-4754-861B-65717275137F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('CEE5B2DE-E119-46AE-AC81-8B65FE1EC230','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6726DBB7-39A1-4267-B9C9-DE8A181DF82C','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('1CC043DA-A13E-48BE-B464-0C190DD1A854','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('2B46899B-F63C-48A5-BBF7-84BE755B89E3','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('58B51B50-0627-4C8E-B4A7-6FB9666195B1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('35C84C20-2056-48DA-98F8-4265676D2503','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E22611CA-F8E3-4721-8F6E-EAC669ADB57C','1658FED5-EF2A-40CC-A322-29E170124793')



INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('08757AAB-AA29-41D2-8617-3133AE446697','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('EE3AFC3F-C739-4B3F-AF16-D6424E7DBA20','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6A683255-483C-4A14-B069-2A3AD979D48F','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('17C1CB2D-D253-4875-8DC7-3FFE703323CF','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9B451708-7746-487E-A714-1BF1509639E9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FBA6062E-32B3-40D0-9F5B-2E6AB9D1AFBF','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('69383B7A-9626-4C13-8F92-AFCD0B2ADDDE','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('BFD7F014-C9CE-4229-8570-AC27405475D0','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C971F649-40EE-4641-88C7-B604FE073F17','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('2BFB242E-2300-4F4A-86D3-B1CCE6023557','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('90824836-2C7E-49D1-96E5-986F7AF5CC4E','1658FED5-EF2A-40CC-A322-29E170124793')


INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('EE607BCA-CC3C-4FF2-BCBA-D45BC5811755','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('215231C5-FC52-4CFE-A164-662249917DAE','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9CB478E4-DDD1-44AA-9A8F-081D3D276AC9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('7F57668B-3174-4C86-A7A9-3EB32251839B','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('47B592CB-E843-4059-B7BE-A2B9E4B3A859','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A74E5EED-E768-412D-879C-ECC77A13864B','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('367DCEFC-FD5C-4AF1-8F14-CD963D706966','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('601834F9-C3D7-4ADE-8E95-FFD12E8D0377','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('A078A3C3-09F5-4710-87C5-9F190104880A','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('843CCF4B-E597-4C12-9C15-9F190104B0D1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('05D10ADE-BB62-4FB0-8994-7CADD1B894C7','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('6E2B9F1F-3ABA-43CC-9CC6-143CBF16F5C5','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F8265444-9520-457E-A0AD-91093F927BDD','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('2A10491F-EC9E-472B-A8E7-4789DBD68D4A','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('E7839466-92EB-45F6-8E05-A84A612F2A75','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('420A96FD-0D7B-45F6-B213-32E1EDCFB430','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[roleId])VALUES('7DAD5489-C048-47E7-B2EB-94B0C22417E7','1658FED5-EF2A-40CC-A322-29E170124793')

/* Workflow */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('56050C2A-280A-497A-8271-9CA101060A4F','Root','<string default="es-ES"><value lang="es-ES">RootWorkflow</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('3B25999F-B94D-4902-B2C2-9CA101075A9D','Action','<string default="es-ES"><value lang="es-ES">Workflows</value><value lang="en-GB">Workflows</value></string>',0,1,'','','56050C2A-280A-497A-8271-9CA101060A4F','Workflow','List','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('A8530230-564F-4685-B314-9CA10107B5FC','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',0,1,'','','3B25999F-B94D-4902-B2C2-9CA101075A9D','Workflow','List','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('85C9DD8B-2F85-45A3-9C3C-9CA1010840C1','Action','<string default="es-ES"><value lang="es-ES">Nuevo workflow</value><value lang="en-GB">New workflow</value></string>',0,2,'','','3B25999F-B94D-4902-B2C2-9CA101075A9D','Workflow','New','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('625F9929-3B35-4D1A-BDBE-F75309684E37','Action','<string default="es-ES"><value lang="es-ES">Transiciones masivas</value><value lang="en-GB">Multiple transition</value></string>',0,4,'','','3B25999F-B94D-4902-B2C2-9CA101075A9D','Workflow','MultipleTransition','','Network')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('66FCE906-6AA2-493B-BEB2-17666AF26014','Action','<string default="es-ES"><value lang="es-ES">Tareas</value><value lang="en-GB">Pending tasks</value></string>',0,2,'showAll=true','','56050C2A-280A-497A-8271-9CA101060A4F','Tasks','List','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('425F3EA5-B221-4AA1-B8C1-82119C7FD9B8','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',0,1,'','','66FCE906-6AA2-493B-BEB2-17666AF26014','TaskCategories','List','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('DF7FE68E-BB53-4C53-968E-9D88280D0B8B','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',0,2,'showAll=true','','66FCE906-6AA2-493B-BEB2-17666AF26014','Tasks','List','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('5FFC94FA-BFF9-4308-9164-F425D633DB30','Action','<string default="es-ES"><value lang="es-ES">Nueva tarea</value><value lang="en-GB">List</value></string>',0,3,'','','66FCE906-6AA2-493B-BEB2-17666AF26014','Tasks','New','','Network')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('56050C2A-280A-497A-8271-9CA101060A4F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('3B25999F-B94D-4902-B2C2-9CA101075A9D','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A8530230-564F-4685-B314-9CA10107B5FC','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('85C9DD8B-2F85-45A3-9C3C-9CA1010840C1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('66FCE906-6AA2-493B-BEB2-17666AF26014','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('425F3EA5-B221-4AA1-B8C1-82119C7FD9B8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('DF7FE68E-BB53-4C53-968E-9D88280D0B8B','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5FFC94FA-BFF9-4308-9164-F425D633DB30','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('625F9929-3B35-4D1A-BDBE-F75309684E37','1658FED5-EF2A-40CC-A322-29E170124793')


/* Menu */
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[siteViewId],[ModuleName])VALUES('Core',1,'<string default="es-ES"><value lang="es-ES">Core</value></string>','Home/Index','980BA00D-0B38-48FF-BA3F-675FABAFD9FD',1,'Network')
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (1,'1658fed5-ef2a-40cc-a322-29e170124793')

/* User Document */
/* MenuEntry */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('B169244F-85F7-485C-8FE0-9C86009F85F8','Root','<string default="es-ES"><value lang="es-ES">RootIncio</value></string>',1,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('CF700623-18DF-4561-B1F3-9C860100867E','Action','<string default="es-ES"><value lang="es-ES">Explorador</value><value lang="en-GB">Explorer</value><value lang="de-de">Explorer</value></string>',1,1,'id=RootFolder','','B169244F-85F7-485C-8FE0-9C86009F85F8','Browser','Explore','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('6F305A57-F9AE-431C-B5E8-BA3AEBA10E7F','Action','<string default="es-ES"><value lang="es-ES">Bandeja de entrada</value><value lang="en-GB">Inbox</value></string>',1,1,'id=Inbox','','CF700623-18DF-4561-B1F3-9C860100867E','Browser','Explore','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('8FBD63D3-BE6B-4F75-A269-9C860100AFCA','Action','<string default="es-ES"><value lang="es-ES">Carpeta raíz</value><value lang="en-GB">Root folder</value><value lang="de-de">Root folder</value></string>',1,2,'id=RootFolder','','CF700623-18DF-4561-B1F3-9C860100867E','Browser','Explore','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('52FBE3D2-48F0-47F1-9A90-AADEDA562DDC','Action','<string default="es-ES"><value lang="es-ES">Nueva carpeta</value><value lang="en-GB">New folder</value></string>',1,3,'','CF700623-18DF-4561-B1F3-9C860100867E',NULL,'Folders','New','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('749C699A-F285-4184-A71A-9C860100CCEB','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value></string>',1,2,'module=Document&entity=document','','B169244F-85F7-485C-8FE0-9C86009F85F8','Search','AdvancedSearch','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('2EB43F98-FAA1-4FF2-A23B-92E677726631','Action','<string default="es-ES"><value lang="es-ES">Búsqueda avanzada</value><value lang="en-GB">Advanced search</value></string>',1,1,'module=Document&entity=document','','749C699A-F285-4184-A71A-9C860100CCEB','Search','AdvancedSearch','','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('AA0A60BB-CF23-45FB-B27D-B2FAC3063DC9','Action','<string default="es-ES"><value lang="es-ES">Nuevo documento</value><value lang="en-GB">New document</value></string>',1,2,'','','749C699A-F285-4184-A71A-9C860100CCEB','Documents','New_Step1','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('42186A00-EF71-4319-A5D2-1B5248803CAD','Action','<string default="es-ES"><value lang="es-ES">Alta rápida</value><value lang="en-GB">Quick add</value></string>',1,3,'','','749C699A-F285-4184-A71A-9C860100CCEB','Documents','QuickNew','','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('6CC21EC9-B941-457B-9A0D-9C860100E604','Action','<string default="es-ES"><value lang="es-ES">Expedientes</value><value lang="en-GB">Case folders</value></string>',1,1,'','','B169244F-85F7-485C-8FE0-9C86009F85F8','CaseFolders','New_Step1','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('73026327-EDFD-43E0-8BD0-C75AFF870F79','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,2,'','','6CC21EC9-B941-457B-9A0D-9C860100E604','CaseFolders','List','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('80923946-0DDC-4D37-8896-3A9E55FC9204','Action','<string default="es-ES"><value lang="es-ES">Nuevo expediente</value><value lang="en-GB">New case folder</value></string>',1,3,'','','6CC21EC9-B941-457B-9A0D-9C860100E604','CaseFolders','New_Step1','','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('8AD18044-D5B1-4BAF-956A-6624B2E472F7','Action','<string default="es-ES"><value lang="es-ES">Registro E/S</value><value lang="en-GB">I/O Registry</value></string>',1,4,NULL,'B169244F-85F7-485C-8FE0-9C86009F85F8',NULL,'Tags','Step1','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('B318036D-BA95-4054-AC32-E3D2874E5601','Action','<string default="es-ES"><value lang="es-ES">Alta rápida</value><value lang="en-GB">Quick add</value></string>',1,1,'','','8AD18044-D5B1-4BAF-956A-6624B2E472F7','Documents','QuickNew','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('43CC355C-69EC-4CEE-9B86-FCEA3DDCB5CC','Action','<string default="es-ES"><value lang="es-ES">Etiquetar</value><value lang="en-GB">Labelling</value></string>',1,2,NULL,'8AD18044-D5B1-4BAF-956A-6624B2E472F7',NULL,'Tags','Step1','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('36718B75-0729-4C26-B5D8-BC6780E756A1','Action','<string default="es-ES"><value lang="es-ES">Importar anexos</value><value lang="en-GB">Import annexes</value></string>',1,3,NULL,'8AD18044-D5B1-4BAF-956A-6624B2E472F7',NULL,'FileImporter','Import','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('DF5F41DF-A34B-4CF6-86D5-63027203BDF6','Action','<string default="es-ES"><value lang="es-ES">Diccionario</value><value lang="en-GB">Dictionary</value></string>',1,5,NULL,'B169244F-85F7-485C-8FE0-9C86009F85F8',NULL,'Keywords','List','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('C2D4302E-9F7D-49F2-8DAB-E887138678F0','Action','<string default="es-ES"><value lang="es-ES">Palabras clave</value><value lang="en-GB">Keywords</value></string>',1,1,NULL,'DF5F41DF-A34B-4CF6-86D5-63027203BDF6',NULL,'Keywords','List','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('28A3AD16-A222-4AF3-BAF0-552152C3803F','Action','<string default="es-ES"><value lang="es-ES">Formularios</value><value lang="en-GB">Forms</value></string>',1,6,NULL,'B169244F-85F7-485C-8FE0-9C86009F85F8',NULL,'FormUsers','List','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('015A199E-1109-471D-8AF5-16704B216121','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,1,NULL,'28A3AD16-A222-4AF3-BAF0-552152C3803F',NULL,'FormUsers','List','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('6CEDFC94-D327-49ED-9DDA-9C8600A0962F','Root','<string default="es-ES"><value lang="es-ES">RootAdmin</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('EED8FA4D-0501-4260-B282-AD5147A9180C','Root','<string default="es-ES"><value lang="es-ES">RootWeb</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('67F06959-19D5-46FF-9E0C-9C8600A0BEF6','Root','<string default="es-ES"><value lang="es-ES">RootAyuda</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('9F03DDC0-6816-4420-9F17-9C8600A0F59B','Root','<string default="es-ES"><value lang="es-ES">RootContacto</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)


/* MenuEntryViewRoles */
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('B169244F-85F7-485C-8FE0-9C86009F85F8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('CF700623-18DF-4561-B1F3-9C860100867E','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6F305A57-F9AE-431C-B5E8-BA3AEBA10E7F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('8FBD63D3-BE6B-4F75-A269-9C860100AFCA','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('749C699A-F285-4184-A71A-9C860100CCEB','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('2EB43F98-FAA1-4FF2-A23B-92E677726631','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('AA0A60BB-CF23-45FB-B27D-B2FAC3063DC9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('42186A00-EF71-4319-A5D2-1B5248803CAD','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6CC21EC9-B941-457B-9A0D-9C860100E604','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('80923946-0DDC-4D37-8896-3A9E55FC9204','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('73026327-EDFD-43E0-8BD0-C75AFF870F79','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('8AD18044-D5B1-4BAF-956A-6624B2E472F7','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('43CC355C-69EC-4CEE-9B86-FCEA3DDCB5CC','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('36718B75-0729-4C26-B5D8-BC6780E756A1','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('B318036D-BA95-4054-AC32-E3D2874E5601','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('DF5F41DF-A34B-4CF6-86D5-63027203BDF6','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C2D4302E-9F7D-49F2-8DAB-E887138678F0','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('28A3AD16-A222-4AF3-BAF0-552152C3803F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('015A199E-1109-471D-8AF5-16704B216121','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6CEDFC94-D327-49ED-9DDA-9C8600A0962F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('67F06959-19D5-46FF-9E0C-9C8600A0BEF6','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9F03DDC0-6816-4420-9F17-9C8600A0F59B','1658FED5-EF2A-40CC-A322-29E170124793')

/* Menu */
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('UserHome',1,'<string default="es-ES"><value lang="es-ES">Inicio</value></string>','HomeDocument/Index?','B169244F-85F7-485C-8FE0-9C86009F85F8',3,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('UserAdmin',2,'<string default="es-ES"><value lang="es-ES">Admin</value></string>','Home/Index?','6CEDFC94-D327-49ED-9DDA-9C8600A0962F',3,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('UserWeb',3,'<string default="es-ES"><value lang="es-ES">Web</value></string>','http://www.adapting.com','EED8FA4D-0501-4260-B282-AD5147A9180C',3,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('UserHelp',4,'<string default="es-ES"><value lang="es-ES">Ayuda</value></string>','HomeDocument/Index?','67F06959-19D5-46FF-9E0C-9C8600A0BEF6',3,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('UserContact',5,'<string default="es-ES"><value lang="es-ES">Contacto</value></string>','Contact/Contact','9F03DDC0-6816-4420-9F17-9C8600A0F59B',3,'Document')

INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (2,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserHome, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (3,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserAdmin, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (4,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserWeb, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (5,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserHelp, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (6,'1658fed5-ef2a-40cc-a322-29e170124793') /* UserContact, __ALL__ */

/* Extranet Document */
/* MenuEntry */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('9F569055-A5FA-426D-8032-E23DF9CC5128','Root','<string default="es-ES"><value lang="es-ES">RootIncio</value></string>',1,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('3F787C82-9CDB-4EE7-A957-96C49633F36A','Action','<string default="es-ES"><value lang="es-ES">Explorador</value><value lang="en-GB">Explorer</value><value lang="de-de">Explorer</value></string>',1,1,'id=RootFolder','9F569055-A5FA-426D-8032-E23DF9CC5128',NULL,'Browser','Explore','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('A35FBC4B-C76F-4ED7-952A-F16409CA1929','Action','<string default="es-ES"><value lang="es-ES">Bandeja de entrada</value><value lang="en-GB">Inbox</value></string>',1,1,'id=Inbox','3F787C82-9CDB-4EE7-A957-96C49633F36A',NULL,'Browser','Explore','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('8198C196-8D03-48A2-A78C-406AD07692BE','Action','<string default="es-ES"><value lang="es-ES">Carpeta raíz</value><value lang="en-GB">Root folder</value><value lang="de-de">Root folder</value></string>',1,2,'id=RootFolder','3F787C82-9CDB-4EE7-A957-96C49633F36A',NULL,'Browser','Explore','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('860D1433-B867-491D-A0A9-9A58BDACAB61','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value></string>',1,2,'module=Document&entity=document','9F569055-A5FA-426D-8032-E23DF9CC5128',NULL,'Search','AdvancedSearch','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('44F1CA27-0D91-43FC-8726-164BEAC89A1A','Action','<string default="es-ES"><value lang="es-ES">Búsqueda avanzada</value><value lang="en-GB">Advanced search</value></string>',1,1,'module=Document&entity=document','860D1433-B867-491D-A0A9-9A58BDACAB61',NULL,'Search','AdvancedSearch','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('FE99B779-803C-4267-9BBA-D9E09325CD53','Action','<string default="es-ES"><value lang="es-ES">Nueva propuesta</value><value lang="en-GB">New document</value></string>',1,2,'','860D1433-B867-491D-A0A9-9A58BDACAB61',NULL,'Documents','New_Step1','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('0876BB2D-B153-48C7-BF06-A631B4396766','Action','<string default="es-ES"><value lang="es-ES">Formularios</value><value lang="en-GB">Forms</value></string>',1,3,NULL,'9F569055-A5FA-426D-8032-E23DF9CC5128',NULL,'FormUsers','List','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('22F180C9-A800-4BF4-A0EC-1BCEA9C2A5F7','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,1,NULL,'0876BB2D-B153-48C7-BF06-A631B4396766',NULL,'FormUsers','List','Document')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('237BEF10-D48D-4ED5-A4F5-6E9C05DD2CC5','Action','<string default="es-ES"><value lang="es-ES">Noticias</value><value lang="en-GB">News</value></string>',1,4,NULL,'9F569055-A5FA-426D-8032-E23DF9CC5128',NULL,'Articles','List','News')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('C6D77517-384A-493F-B863-D28EB54E777C','Action','<string default="es-ES"><value lang="es-ES">Últimas noticias</value><value lang="en-GB">Latest news</value></string>',1,1,NULL,'237BEF10-D48D-4ED5-A4F5-6E9C05DD2CC5',NULL,'Articles','List','News')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('E8EE6357-DB8B-49DE-8A05-2FA2425763AB','Action','<string default="es-ES"><value lang="es-ES">Categoría 1</value><value lang="en-GB">Category 1</value></string>',1,1,'category=DEAFF2A9-4506-4CCC-BBEF-9B9100DECE7C','C6D77517-384A-493F-B863-D28EB54E777C',NULL,'Articles','List','News')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('FE745BE2-31EB-4DE5-993A-07DC22D3BE17','Action','<string default="es-ES"><value lang="es-ES">Categoría 2</value><value lang="en-GB">Category 2</value></string>',1,2,'category=76A6311C-6F04-4CF2-B1FC-9B9100DECE7F','C6D77517-384A-493F-B863-D28EB54E777C',NULL,'Articles','List','News')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('09570CD1-AE80-4CC7-8321-B935B368E2CD','Root','<string default="es-ES"><value lang="es-ES">RootAdmin</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('D33814A3-623C-4A4F-9906-69410CCE37DB','Root','<string default="es-ES"><value lang="es-ES">RootWeb</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('9C681B69-7F6D-4AD2-85CB-B4406000C12C','Root','<string default="es-ES"><value lang="es-ES">RootAyuda</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('D4243CA8-5FFF-47ED-BE63-47EAC6F5E9A1','Root','<string default="es-ES"><value lang="es-ES">RootContacto</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)

/* MenuEntryViewRoles */
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9F569055-A5FA-426D-8032-E23DF9CC5128','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('3F787C82-9CDB-4EE7-A957-96C49633F36A','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A35FBC4B-C76F-4ED7-952A-F16409CA1929','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('8198C196-8D03-48A2-A78C-406AD07692BE','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('860D1433-B867-491D-A0A9-9A58BDACAB61','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('44F1CA27-0D91-43FC-8726-164BEAC89A1A','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FE99B779-803C-4267-9BBA-D9E09325CD53','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('0876BB2D-B153-48C7-BF06-A631B4396766','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('22F180C9-A800-4BF4-A0EC-1BCEA9C2A5F7','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('237BEF10-D48D-4ED5-A4F5-6E9C05DD2CC5','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C6D77517-384A-493F-B863-D28EB54E777C','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E8EE6357-DB8B-49DE-8A05-2FA2425763AB','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('FE745BE2-31EB-4DE5-993A-07DC22D3BE17','1658FED5-EF2A-40CC-A322-29E170124793')

/* Menu */
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('ExtranetHome',1,'<string default="es-ES"><value lang="es-ES">Inicio</value></string>','HomeDocument/HomeExtranet','9F569055-A5FA-426D-8032-E23DF9CC5128',2,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('ExtranetAdmin',2,'<string default="es-ES"><value lang="es-ES">Admin</value></string>','HomeDocument/HomeExtranet','09570CD1-AE80-4CC7-8321-B935B368E2CD',2,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('ExtranetWeb',3,'<string default="es-ES"><value lang="es-ES">Web</value></string>','http://www.adapting.com','D33814A3-623C-4A4F-9906-69410CCE37DB',2,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('ExtranetHelp',4,'<string default="es-ES"><value lang="es-ES">Ayuda</value></string>','HomeDocument/HomeExtranet','9C681B69-7F6D-4AD2-85CB-B4406000C12C',2,'Document')
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[SiteViewId],[ModuleName])VALUES('ExtranetContact',5,'<string default="es-ES"><value lang="es-ES">Contacto</value></string>','Contact/Contact','D4243CA8-5FFF-47ED-BE63-47EAC6F5E9A1',2,'Document')

INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (7,'1658fed5-ef2a-40cc-a322-29e170124793') /* ExtranetHome, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (8,'1658fed5-ef2a-40cc-a322-29e170124793') /* ExtranetAdmin, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (9,'1658fed5-ef2a-40cc-a322-29e170124793') /* ExtranetWeb, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (10,'1658fed5-ef2a-40cc-a322-29e170124793') /* ExtranetHelp, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (11,'1658fed5-ef2a-40cc-a322-29e170124793') /* ExtranetContact, __ALL__ */

/*CONTACTS*/
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','rootContact',GETUTCDATE(),'01/12/2009',NULL)
INSERT INTO [Contacts] ([contactid],[email],[firstName], [lastName]) VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','contactRoot@adapting.com','Contacto genérico','Contacto genérico')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','911843F4-C638-4E86-A466-2D7B043AFC39',1,1,1)

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('B4DF262E-25E9-4BFA-91B2-9F260095AA2C',1,1,1,'911843F4-C638-4E86-A466-2D7B043AFC39','40C504BC-220E-4D17-B1AF-A3B31A2605CE')

/* ENTITYTYPES */
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[passive],[isProtected])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','user','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootUserType',0,GETUTCDATE(),GETUTCDATE(),'',null, 0,1)
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[passive],[isProtected])VALUES('2E442E10-8879-433F-B098-C6D686759D43','user','<string default="es-ES"><value lang="es-ES">Pasivos</value><value lang="en-GB">Passives</value></string>','PAS',0,GETUTCDATE(),GETUTCDATE(),'',null, 1,0)


/* ORGANIZATIONTYPES */
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[isProtected])VALUES('40c504bc-220e-4d17-b1af-a3b31a2605ce','organization','<string default="es-ES"><value lang="es-ES">Tipo genérico</value><value lang="en-GB">Generic type</value></string>','RootOrganizationType',0,GETUTCDATE(),GETUTCDATE(),'',NULL,1)


/* USERCONTENTS */

INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('6262D406-0651-414A-9E28-3EBF978A3111','RootUser',GETUTCDATE(),GETUTCDATE(),NULL)

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6262D406-0651-414A-9E28-3EBF978A3111','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('1738FD55-E4DF-446C-9CBE-F8B6ED1ECCE8',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','6262D406-0651-414A-9E28-3EBF978A3111')


INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('0D81DBC3-DF06-476C-AEEA-9B9100D376D0','super',GETUTCDATE(),GETUTCDATE(),'6262D406-0651-414A-9E28-3EBF978A3111')
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('9A53AD23-4CA9-4DE3-A715-9B9100D376D0','partner',GETUTCDATE(),GETUTCDATE(),'6262D406-0651-414A-9E28-3EBF978A3111')
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('580275DE-EBC7-4A19-B166-9B9100D376D4','admin',GETUTCDATE(),GETUTCDATE(),'6262D406-0651-414A-9E28-3EBF978A3111')
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('74F9A7C7-CF8F-44BE-80F1-350E9DFB6656','test',GETUTCDATE(),GETUTCDATE(),'6262D406-0651-414A-9E28-3EBF978A3111')


/* USERS */
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('7B0F62AD-287A-4E90-9B1B-109E59356132','superuser','','super','P49Qa23b2bTC7Adr4PFRtDJuHX0=','Vor1K0I7rz8=','super@adapting.com',1,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','0D81DBC3-DF06-476C-AEEA-9B9100D376D0','es-ES','superuser', 1,1)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('BBFB28D4-6F0B-4701-86FA-3C694526C229','partner','','partner','qKUL1Fbo23e1C7BD0jLQwEQKNjE=','HRJVWr7dF2c=','partner@adapting.com',1,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','9A53AD23-4CA9-4DE3-A715-9B9100D376D0','es-ES','partner', 1,1)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('01FCBFD3-6FAD-4AC8-89A5-1542B8EC4262','admin','','admin','ktyvoVuuhZFpUvf9n9pcd1VMmsk=','9pB/ynUUbLU=','admin0@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','580275DE-EBC7-4A19-B166-9B9100D376D4','es-ES','admin', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('1DD1C3A7-DB9D-4AB0-8394-2F3E600DB58E','test','','test','4dIPk0fVHZfl7KRtJuAvcq55jxE=','7ifl/+MyK/I=','test@adapting.com',1,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','74F9A7C7-CF8F-44BE-80F1-350E9DFB6656','es-ES','test', 1,1)

INSERT INTO [usercontents] ([userContentId])VALUES('6262D406-0651-414A-9E28-3EBF978A3111')
INSERT INTO [usercontents] ([userContentId])VALUES('9A53AD23-4CA9-4DE3-A715-9B9100D376D0')
INSERT INTO [usercontents] ([userContentId])VALUES('0D81DBC3-DF06-476C-AEEA-9B9100D376D0')
INSERT INTO [usercontents] ([userContentId])VALUES('580275DE-EBC7-4A19-B166-9B9100D376D4')
INSERT INTO [usercontents] ([userContentId])VALUES('74F9A7C7-CF8F-44BE-80F1-350E9DFB6656')

/* ROLESUSERS */
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('7B0F62AD-287A-4E90-9B1B-109E59356132','E26924D3-03D4-4F50-A2CF-173D751A9E22') /*SUPER - __SUP__*/
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('BBFB28D4-6F0B-4701-86FA-3C694526C229','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD') /*PARTNER - __PART__*/
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('01FCBFD3-6FAD-4AC8-89A5-1542B8EC4262','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC') /*ADMIN - __ADM__*/
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('1DD1C3A7-DB9D-4AB0-8394-2F3E600DB58E','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC') /*TEST - __ADM__*/

/* ROLESUSERTYPES */
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','1658FED5-EF2A-40CC-A322-29E170124793') /*TODOS*/
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','911843F4-C638-4E86-A466-2D7B043AFC39') /*REG*/
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','E26924D3-03D4-4F50-A2CF-173D751A9E22') /*SUPER*/
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD') /*PARTNER*/
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('BE89A9AE-DAD5-46F2-BF36-8BAC080AD49F','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC') /*ADMIN*/
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('2E442E10-8879-433F-B098-C6D686759D43','897145AE-FF22-4777-A0EC-607ABBA64732') /*PASIVO*/

/* ORGANIZATIONCONTENTS */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('42E83A89-3A26-466B-9E45-EA9D6CFC134B','rootOrganization',GETUTCDATE(),'10/01/2009',NULL)
INSERT INTO [ORGANIZATIONCONTENTS] ([organizationContentId])VALUES('42E83A89-3A26-466B-9E45-EA9D6CFC134B')

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('42E83A89-3A26-466B-9E45-EA9D6CFC134B','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('88C90746-9694-468D-9C50-BF0246ECE867',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','42E83A89-3A26-466B-9E45-EA9D6CFC134B')


/* ORGANIZATIONS */
INSERT INTO [organizations] ([id],[name],[description],[Code],[dateCreated],[dateModified],[idOrganizationType],[contentId],[parentId])VALUES('103D09DE-CC6D-42E0-BA7A-9E2F377F4896','Organización raíz',NULL,'rootOrganization',GETUTCDATE(),GETUTCDATE(),'40c504bc-220e-4d17-b1af-a3b31a2605ce','42E83A89-3A26-466B-9E45-EA9D6CFC134B',NULL)

/* MASTERLISTS */
INSERT INTO [MasterLists] ([id],[code],[name],[isProtected],[dateCreated],[dateModified])VALUES('80683AAF-8519-474A-A8C6-DBDBF94FEDD4','Countries','Paises',0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [MasterLists] ([id],[code],[name],[isProtected],[dateCreated],[dateModified])VALUES('2868C991-0ACD-4F73-8266-ABA1C2AAC9A5','States','Provincias de España',0,GETUTCDATE(),GETUTCDATE())

/* MASTERLISTSELEMENTS */
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AF','<string default="es-ES"><value lang="es-ES">Afganistán</value><value lang="en-GB">Afghanistan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',1)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AX','<string default="es-ES"><value lang="es-ES">Islas Åland</value><value lang="en-GB">Åland Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',2)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AL','<string default="es-ES"><value lang="es-ES">Albania</value><value lang="en-GB">Albania</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',3)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DZ','<string default="es-ES"><value lang="es-ES">Argelia</value><value lang="en-GB">Algeria</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',4)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AS','<string default="es-ES"><value lang="es-ES">Samoa Americana</value><value lang="en-GB">American Samoa</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',5)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AD','<string default="es-ES"><value lang="es-ES">Andorra</value><value lang="en-GB">Andorra</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',6)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AO','<string default="es-ES"><value lang="es-ES">Angola</value><value lang="en-GB">Angola</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',7)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AI','<string default="es-ES"><value lang="es-ES">Anguila</value><value lang="en-GB">Anguilla</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',8)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AQ','<string default="es-ES"><value lang="es-ES">Antártida</value><value lang="en-GB">Antarctica</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',9)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AG','<string default="es-ES"><value lang="es-ES">Antigua y Barbuda</value><value lang="en-GB">Antigua And Barbuda</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',10)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AR','<string default="es-ES"><value lang="es-ES">Argentina</value><value lang="en-GB">Argentina</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',11)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AM','<string default="es-ES"><value lang="es-ES">Armenia</value><value lang="en-GB">Armenia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',12)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AW','<string default="es-ES"><value lang="es-ES">Aruba</value><value lang="en-GB">Aruba</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',13)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AU','<string default="es-ES"><value lang="es-ES">Australia</value><value lang="en-GB">Australia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',14)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AT','<string default="es-ES"><value lang="es-ES">Austria</value><value lang="en-GB">Austria</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',15)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AZ','<string default="es-ES"><value lang="es-ES">Azerbaiyán</value><value lang="en-GB">Azerbaijan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',16)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BS','<string default="es-ES"><value lang="es-ES">Bahamas</value><value lang="en-GB">Bahamas</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',17)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BH','<string default="es-ES"><value lang="es-ES">Bahréin</value><value lang="en-GB">Bahrain</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',18)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BD','<string default="es-ES"><value lang="es-ES">Bangladesh</value><value lang="en-GB">Bangladesh</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',19)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BB','<string default="es-ES"><value lang="es-ES">Barbados</value><value lang="en-GB">Barbados</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',20)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BY','<string default="es-ES"><value lang="es-ES">Bielorrusia</value><value lang="en-GB">Belarus</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',21)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BE','<string default="es-ES"><value lang="es-ES">Bélgica</value><value lang="en-GB">Belgium</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',22)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BZ','<string default="es-ES"><value lang="es-ES">Belice</value><value lang="en-GB">Belize</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',23)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BJ','<string default="es-ES"><value lang="es-ES">Benín</value><value lang="en-GB">Benin</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',24)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BM','<string default="es-ES"><value lang="es-ES">Bermudas</value><value lang="en-GB">Bermuda</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',25)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BT','<string default="es-ES"><value lang="es-ES">Bután</value><value lang="en-GB">Bhutan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',26)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BO','<string default="es-ES"><value lang="es-ES">Bolivia</value><value lang="en-GB">Bolivia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',27)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BA','<string default="es-ES"><value lang="es-ES">Bosnia y Herzegovina</value><value lang="en-GB">Bosnia And Herzegovina</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',28)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BW','<string default="es-ES"><value lang="es-ES">Botsuana</value><value lang="en-GB">Botswana</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',29)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BV','<string default="es-ES"><value lang="es-ES">Isla Bouvet</value><value lang="en-GB">Bouvet Island</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',30)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BR','<string default="es-ES"><value lang="es-ES">Brasil</value><value lang="en-GB">Brazil</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',31)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IO','<string default="es-ES"><value lang="es-ES">Territorio Británico del Océano Índico</value><value lang="en-GB">British Indian Ocean Territory</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',32)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BN','<string default="es-ES"><value lang="es-ES">Brunei Darussalam</value><value lang="en-GB">Brunei Darussalam</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',33)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BG','<string default="es-ES"><value lang="es-ES">Bulgaria</value><value lang="en-GB">Bulgaria</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',34)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BF','<string default="es-ES"><value lang="es-ES">Burkina Faso</value><value lang="en-GB">Burkina Faso</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',35)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BI','<string default="es-ES"><value lang="es-ES">Burundi</value><value lang="en-GB">Burundi</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',36)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KH','<string default="es-ES"><value lang="es-ES">Camboya</value><value lang="en-GB">Cambodia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',37)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CM','<string default="es-ES"><value lang="es-ES">Camerún</value><value lang="en-GB">Cameroon</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',38)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CA','<string default="es-ES"><value lang="es-ES">Canadá</value><value lang="en-GB">Canada</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',39)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CV','<string default="es-ES"><value lang="es-ES">Cabo Verde</value><value lang="en-GB">Cape Verde</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',40)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KY','<string default="es-ES"><value lang="es-ES">Islas Caimán</value><value lang="en-GB">Cayman Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',41)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CF','<string default="es-ES"><value lang="es-ES">República Centroafricana</value><value lang="en-GB">Central African Republic</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',42)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TD','<string default="es-ES"><value lang="es-ES">Chad</value><value lang="en-GB">Chad</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',43)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CL','<string default="es-ES"><value lang="es-ES">Chile</value><value lang="en-GB">Chile</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',44)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CN','<string default="es-ES"><value lang="es-ES">China</value><value lang="en-GB">China</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',45)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CX','<string default="es-ES"><value lang="es-ES">Isla Christmas</value><value lang="en-GB">Christmas Island</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',46)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CC','<string default="es-ES"><value lang="es-ES">Islas Cocos (Keeling)</value><value lang="en-GB">Cocos (Keeling) Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',47)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CO','<string default="es-ES"><value lang="es-ES">Colombia</value><value lang="en-GB">Colombia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',48)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KM','<string default="es-ES"><value lang="es-ES">Comoras</value><value lang="en-GB">Comoros</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',49)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CG','<string default="es-ES"><value lang="es-ES">Congo</value><value lang="en-GB">Congo</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',50)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CD','<string default="es-ES"><value lang="es-ES">Congo, La República Democrática del</value><value lang="en-GB">Congo, The Democratic Republic Of The</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',51)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CK','<string default="es-ES"><value lang="es-ES">Islas Cook</value><value lang="en-GB">Cook Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',52)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CR','<string default="es-ES"><value lang="es-ES">Costa Rica</value><value lang="en-GB">Costa Rica</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',53)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CI','<string default="es-ES"><value lang="es-ES">Côte D´Ivoire</value><value lang="en-GB">Côte D´Ivoire</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',54)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HR','<string default="es-ES"><value lang="es-ES">Croacia</value><value lang="en-GB">Croatia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',55)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CU','<string default="es-ES"><value lang="es-ES">Cuba</value><value lang="en-GB">Cuba</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',56)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CY','<string default="es-ES"><value lang="es-ES">Chipre</value><value lang="en-GB">Cyprus</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',57)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CZ','<string default="es-ES"><value lang="es-ES">República Checa</value><value lang="en-GB">Czech Republic</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',58)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DK','<string default="es-ES"><value lang="es-ES">Dinamarca</value><value lang="en-GB">Denmark</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',59)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DJ','<string default="es-ES"><value lang="es-ES">Yibuti</value><value lang="en-GB">Djibouti</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',60)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DM','<string default="es-ES"><value lang="es-ES">Dominica</value><value lang="en-GB">Dominica</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',61)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DO','<string default="es-ES"><value lang="es-ES">República Dominicana</value><value lang="en-GB">Dominican Republic</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',62)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('EC','<string default="es-ES"><value lang="es-ES">Ecuador</value><value lang="en-GB">Ecuador</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',63)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('EG','<string default="es-ES"><value lang="es-ES">Egipto</value><value lang="en-GB">Egypt</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',64)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SV','<string default="es-ES"><value lang="es-ES">El Salvador</value><value lang="en-GB">El Salvador</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',65)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GQ','<string default="es-ES"><value lang="es-ES">Guinea Ecuatorial</value><value lang="en-GB">Equatorial Guinea</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',66)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ER','<string default="es-ES"><value lang="es-ES">Eritrea</value><value lang="en-GB">Eritrea</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',67)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('EE','<string default="es-ES"><value lang="es-ES">Estonia</value><value lang="en-GB">Estonia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',68)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ET','<string default="es-ES"><value lang="es-ES">Etiopía</value><value lang="en-GB">Ethiopia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',69)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FK','<string default="es-ES"><value lang="es-ES">Islas Malvinas (Falkland)</value><value lang="en-GB">Falkland Islands (Malvinas)</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',70)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FO','<string default="es-ES"><value lang="es-ES">Islas Feroe</value><value lang="en-GB">Faroe Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',71)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FJ','<string default="es-ES"><value lang="es-ES">Fiji</value><value lang="en-GB">Fiji</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',72)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FI','<string default="es-ES"><value lang="es-ES">Finlandia</value><value lang="en-GB">Finland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',73)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FR','<string default="es-ES"><value lang="es-ES">Francia</value><value lang="en-GB">France</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',74)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GF','<string default="es-ES"><value lang="es-ES">Francés Guayana</value><value lang="en-GB">French Guiana</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',75)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PF','<string default="es-ES"><value lang="es-ES">Polinesia francés</value><value lang="en-GB">French Polynesia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',76)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TF','<string default="es-ES"><value lang="es-ES">Sur francés territorios</value><value lang="en-GB">French Southern Territories</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',77)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GA','<string default="es-ES"><value lang="es-ES">Gabón</value><value lang="en-GB">Gabon</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',78)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GM','<string default="es-ES"><value lang="es-ES">Gambia</value><value lang="en-GB">Gambia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',79)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GE','<string default="es-ES"><value lang="es-ES">Georgia</value><value lang="en-GB">Georgia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',80)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('DE','<string default="es-ES"><value lang="es-ES">Alemania</value><value lang="en-GB">Germany</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',81)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GH','<string default="es-ES"><value lang="es-ES">Ghana</value><value lang="en-GB">Ghana</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',82)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GI','<string default="es-ES"><value lang="es-ES">Gibraltar</value><value lang="en-GB">Gibraltar</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',83)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GR','<string default="es-ES"><value lang="es-ES">Grecia</value><value lang="en-GB">Greece</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',84)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GL','<string default="es-ES"><value lang="es-ES">Groenlandia</value><value lang="en-GB">Greenland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',85)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GD','<string default="es-ES"><value lang="es-ES">Granada</value><value lang="en-GB">Grenada</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',86)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GP','<string default="es-ES"><value lang="es-ES">Guadalupe</value><value lang="en-GB">Guadeloupe</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',87)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GU','<string default="es-ES"><value lang="es-ES">Guam</value><value lang="en-GB">Guam</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',88)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GT','<string default="es-ES"><value lang="es-ES">Guatemala</value><value lang="en-GB">Guatemala</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',89)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GG','<string default="es-ES"><value lang="es-ES">Guernesey</value><value lang="en-GB">Guernsey</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',90)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GN','<string default="es-ES"><value lang="es-ES">Guinea</value><value lang="en-GB">Guinea</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',91)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GW','<string default="es-ES"><value lang="es-ES">Guinea-Bissau</value><value lang="en-GB">Guinea-Bissau</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',92)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GY','<string default="es-ES"><value lang="es-ES">Guyana</value><value lang="en-GB">Guyana</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',93)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HT','<string default="es-ES"><value lang="es-ES">Haití</value><value lang="en-GB">Haiti</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',94)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HM','<string default="es-ES"><value lang="es-ES">Islas Heard y McDonald</value><value lang="en-GB">Heard Island And Mcdonald Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',95)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VA','<string default="es-ES"><value lang="es-ES">Santa Sede (Ciudad del Vaticano)</value><value lang="en-GB">Holy See (Vatican City State)</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',96)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HN','<string default="es-ES"><value lang="es-ES">Honduras</value><value lang="en-GB">Honduras</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',97)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HK','<string default="es-ES"><value lang="es-ES">Hong Kong</value><value lang="en-GB">Hong Kong</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',98)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HU','<string default="es-ES"><value lang="es-ES">Hungría</value><value lang="en-GB">Hungary</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',99)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IS','<string default="es-ES"><value lang="es-ES">Islandia</value><value lang="en-GB">Iceland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',100)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IN','<string default="es-ES"><value lang="es-ES">India</value><value lang="en-GB">India</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',101)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ID','<string default="es-ES"><value lang="es-ES">Indonesia</value><value lang="en-GB">Indonesia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',102)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IR','<string default="es-ES"><value lang="es-ES">Irán, República Islámica del</value><value lang="en-GB">Iran, Islamic Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',103)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IQ','<string default="es-ES"><value lang="es-ES">Iraq</value><value lang="en-GB">Iraq</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',104)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IE','<string default="es-ES"><value lang="es-ES">Irlanda</value><value lang="en-GB">Ireland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',105)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IM','<string default="es-ES"><value lang="es-ES">Isla de Man</value><value lang="en-GB">Isle Of Man</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',106)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IL','<string default="es-ES"><value lang="es-ES">Israel</value><value lang="en-GB">Israel</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',107)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('IT','<string default="es-ES"><value lang="es-ES">Italia</value><value lang="en-GB">Italy</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',108)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('JM','<string default="es-ES"><value lang="es-ES">Jamaica</value><value lang="en-GB">Jamaica</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',109)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('JP','<string default="es-ES"><value lang="es-ES">Japón</value><value lang="en-GB">Japan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',110)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('JE','<string default="es-ES"><value lang="es-ES">Jersey</value><value lang="en-GB">Jersey</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',111)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('JO','<string default="es-ES"><value lang="es-ES">Jordania</value><value lang="en-GB">Jordan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',112)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KZ','<string default="es-ES"><value lang="es-ES">Kazajistán</value><value lang="en-GB">Kazakhstan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',113)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KE','<string default="es-ES"><value lang="es-ES">Kenia</value><value lang="en-GB">Kenya</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',114)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KI','<string default="es-ES"><value lang="es-ES">Kiribati</value><value lang="en-GB">Kiribati</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',115)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KP','<string default="es-ES"><value lang="es-ES">Corea, República Popular Democrática</value><value lang="en-GB">Korea, Democratic People´s Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',116)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KR','<string default="es-ES"><value lang="es-ES">Corea del Sur</value><value lang="en-GB">Korea, Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',117)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KW','<string default="es-ES"><value lang="es-ES">Kuwait</value><value lang="en-GB">Kuwait</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',118)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KG','<string default="es-ES"><value lang="es-ES">Kirguistán</value><value lang="en-GB">Kyrgyzstan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',119)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LA','<string default="es-ES"><value lang="es-ES">República Democrática Popular Lao</value><value lang="en-GB">Lao People´s Democratic Republic</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',120)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LV','<string default="es-ES"><value lang="es-ES">Letonia</value><value lang="en-GB">Latvia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',121)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LB','<string default="es-ES"><value lang="es-ES">Líbano</value><value lang="en-GB">Lebanon</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',122)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LS','<string default="es-ES"><value lang="es-ES">Lesoto</value><value lang="en-GB">Lesotho</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',123)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LR','<string default="es-ES"><value lang="es-ES">Liberia</value><value lang="en-GB">Liberia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',124)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LY','<string default="es-ES"><value lang="es-ES">Jamahiriya Árabe Libia</value><value lang="en-GB">Libyan Arab Jamahiriya</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',125)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LI','<string default="es-ES"><value lang="es-ES">Liechtenstein</value><value lang="en-GB">Liechtenstein</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',126)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LT','<string default="es-ES"><value lang="es-ES">Lituania</value><value lang="en-GB">Lithuania</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',127)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LU','<string default="es-ES"><value lang="es-ES">Luxemburgo</value><value lang="en-GB">Luxembourg</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',128)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MO','<string default="es-ES"><value lang="es-ES">Macao</value><value lang="en-GB">Macao</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',129)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MK','<string default="es-ES"><value lang="es-ES">Macedonia, Antigua República Yugoslava de</value><value lang="en-GB">Macedonia, The Former Yugoslav Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',130)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MG','<string default="es-ES"><value lang="es-ES">Madagascar</value><value lang="en-GB">Madagascar</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',131)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MW','<string default="es-ES"><value lang="es-ES">Malaui</value><value lang="en-GB">Malawi</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',132)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MY','<string default="es-ES"><value lang="es-ES">Malasia</value><value lang="en-GB">Malaysia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',133)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MV','<string default="es-ES"><value lang="es-ES">Maldivas</value><value lang="en-GB">Maldives</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',134)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ML','<string default="es-ES"><value lang="es-ES">Malí</value><value lang="en-GB">Mali</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',135)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MT','<string default="es-ES"><value lang="es-ES">Malta</value><value lang="en-GB">Malta</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',136)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MH','<string default="es-ES"><value lang="es-ES">Islas Marshall</value><value lang="en-GB">Marshall Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',137)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MQ','<string default="es-ES"><value lang="es-ES">Martinica</value><value lang="en-GB">Martinique</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',138)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MR','<string default="es-ES"><value lang="es-ES">Mauritania</value><value lang="en-GB">Mauritania</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',139)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MU','<string default="es-ES"><value lang="es-ES">Mauricio</value><value lang="en-GB">Mauritius</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',140)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('YT','<string default="es-ES"><value lang="es-ES">Mayotte</value><value lang="en-GB">Mayotte</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',141)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MX','<string default="es-ES"><value lang="es-ES">Mexico</value><value lang="en-GB">Mexico</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',142)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('FM','<string default="es-ES"><value lang="es-ES">Micronesia, Estados Federados de</value><value lang="en-GB">Micronesia, Federated States Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',143)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MD','<string default="es-ES"><value lang="es-ES">Moldova, República de</value><value lang="en-GB">Moldova, Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',144)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MC','<string default="es-ES"><value lang="es-ES">Mónaco</value><value lang="en-GB">Monaco</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',145)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MN','<string default="es-ES"><value lang="es-ES">Mongolia</value><value lang="en-GB">Mongolia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',146)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ME','<string default="es-ES"><value lang="es-ES">Montenegro</value><value lang="en-GB">Montenegro</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',147)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MS','<string default="es-ES"><value lang="es-ES">Montserrat</value><value lang="en-GB">Montserrat</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',148)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MA','<string default="es-ES"><value lang="es-ES">Marruecos</value><value lang="en-GB">Morocco</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',149)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MZ','<string default="es-ES"><value lang="es-ES">Mozambique</value><value lang="en-GB">Mozambique</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',150)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MM','<string default="es-ES"><value lang="es-ES">Myanmar</value><value lang="en-GB">Myanmar</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',151)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NA','<string default="es-ES"><value lang="es-ES">Namibia</value><value lang="en-GB">Namibia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',152)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NR','<string default="es-ES"><value lang="es-ES">Nauruano</value><value lang="en-GB">Nauru</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',153)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NP','<string default="es-ES"><value lang="es-ES">Nepal</value><value lang="en-GB">Nepal</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',154)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NL','<string default="es-ES"><value lang="es-ES">Países Bajos</value><value lang="en-GB">Netherlands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',155)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AN','<string default="es-ES"><value lang="es-ES">Antillas Neerlandesas</value><value lang="en-GB">Netherlands Antilles</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',156)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NC','<string default="es-ES"><value lang="es-ES">Nueva Caledonia</value><value lang="en-GB">New Caledonia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',157)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NZ','<string default="es-ES"><value lang="es-ES">Nueva Zelanda</value><value lang="en-GB">New Zealand</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',158)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NI','<string default="es-ES"><value lang="es-ES">Nicaragua</value><value lang="en-GB">Nicaragua</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',159)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NE','<string default="es-ES"><value lang="es-ES">Níger</value><value lang="en-GB">Niger</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',160)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NG','<string default="es-ES"><value lang="es-ES">Nigeria</value><value lang="en-GB">Nigeria</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',161)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MP','<string default="es-ES"><value lang="es-ES">Islas Marianas del Norte</value><value lang="en-GB">Northern Mariana Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',162)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NO','<string default="es-ES"><value lang="es-ES">Noruega</value><value lang="en-GB">Norway</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',163)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('OM','<string default="es-ES"><value lang="es-ES">Omán</value><value lang="en-GB">Oman</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',164)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PK','<string default="es-ES"><value lang="es-ES">Pakistán</value><value lang="en-GB">Pakistan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',165)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PW','<string default="es-ES"><value lang="es-ES">Palau</value><value lang="en-GB">Palau</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',166)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PS','<string default="es-ES"><value lang="es-ES">Palestina, ocupado</value><value lang="en-GB">Palestinian Territory, Occupied</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',167)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PA','<string default="es-ES"><value lang="es-ES">Panamá</value><value lang="en-GB">Panama</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',168)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PG','<string default="es-ES"><value lang="es-ES">Papua Nueva Guinea</value><value lang="en-GB">Papua New Guinea</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',169)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PY','<string default="es-ES"><value lang="es-ES">Paraguay</value><value lang="en-GB">Paraguay</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',170)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PE','<string default="es-ES"><value lang="es-ES">Perú</value><value lang="en-GB">Peru</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',171)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PH','<string default="es-ES"><value lang="es-ES">Filipinas</value><value lang="en-GB">Philippines</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',172)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PL','<string default="es-ES"><value lang="es-ES">Polonia</value><value lang="en-GB">Poland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',173)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PT','<string default="es-ES"><value lang="es-ES">Portugal</value><value lang="en-GB">Portugal</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',174)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PR','<string default="es-ES"><value lang="es-ES">Puerto Rico</value><value lang="en-GB">Puerto Rico</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',175)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('QA','<string default="es-ES"><value lang="es-ES">Qatar</value><value lang="en-GB">Qatar</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',176)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('RE','<string default="es-ES"><value lang="es-ES">Reunión</value><value lang="en-GB">Réunion</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',177)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('RO','<string default="es-ES"><value lang="es-ES">Rumanía</value><value lang="en-GB">Romania</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',178)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('RU','<string default="es-ES"><value lang="es-ES">Rusia</value><value lang="en-GB">Russian Federation</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',179)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('RW','<string default="es-ES"><value lang="es-ES">Ruanda</value><value lang="en-GB">Rwanda</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',180)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BL','<string default="es-ES"><value lang="es-ES">San Bartolomé</value><value lang="en-GB">Saint Barthélemy</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',181)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SH','<string default="es-ES"><value lang="es-ES">Santa Elena</value><value lang="en-GB">Saint Helena</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',182)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('KN','<string default="es-ES"><value lang="es-ES">San Cristóbal y Nieves</value><value lang="en-GB">Saint Kitts And Nevis</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',183)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LC','<string default="es-ES"><value lang="es-ES">Santa Lucía</value><value lang="en-GB">Saint Lucia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',184)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MF','<string default="es-ES"><value lang="es-ES">San Martín</value><value lang="en-GB">Saint Martin</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',185)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PM','<string default="es-ES"><value lang="es-ES">San Pedro y Miquelón</value><value lang="en-GB">Saint Pierre And Miquelon</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',186)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VC','<string default="es-ES"><value lang="es-ES">San Vicente y las Granadinas</value><value lang="en-GB">Saint Vincent And The Grenadines</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',187)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('WS','<string default="es-ES"><value lang="es-ES">Samoa</value><value lang="en-GB">Samoa</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',188)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SM','<string default="es-ES"><value lang="es-ES">San Marino</value><value lang="en-GB">San Marino</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',189)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ST','<string default="es-ES"><value lang="es-ES">Santo Tomé y Príncipe</value><value lang="en-GB">Sao Tome And Principe</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',190)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SA','<string default="es-ES"><value lang="es-ES">Arabia Saudita</value><value lang="en-GB">Saudi Arabia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',191)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SN','<string default="es-ES"><value lang="es-ES">Senegal</value><value lang="en-GB">Senegal</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',192)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('RS','<string default="es-ES"><value lang="es-ES">Serbia</value><value lang="en-GB">Serbia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',193)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SC','<string default="es-ES"><value lang="es-ES">Seychelles</value><value lang="en-GB">Seychelles</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',194)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SL','<string default="es-ES"><value lang="es-ES">Sierra Leona</value><value lang="en-GB">Sierra Leone</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',195)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SG','<string default="es-ES"><value lang="es-ES">Singapur</value><value lang="en-GB">Singapore</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',196)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SK','<string default="es-ES"><value lang="es-ES">Eslovaquia</value><value lang="en-GB">Slovakia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',197)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SI','<string default="es-ES"><value lang="es-ES">Eslovenia</value><value lang="en-GB">Slovenia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',198)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SB','<string default="es-ES"><value lang="es-ES">Islas Salomón</value><value lang="en-GB">Solomon Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',199)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SO','<string default="es-ES"><value lang="es-ES">Somalia</value><value lang="en-GB">Somalia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',200)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ZA','<string default="es-ES"><value lang="es-ES">Sudáfrica</value><value lang="en-GB">South Africa</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',201)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GS','<string default="es-ES"><value lang="es-ES">Islas Georgia del Sur y Sandwich del Sur</value><value lang="en-GB">South Georgia And The South Sandwich Islands</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',202)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ES','<string default="es-ES"><value lang="es-ES">España</value><value lang="en-GB">Spain</value></string>','2868C991-0ACD-4F73-8266-ABA1C2AAC9A5','80683AAF-8519-474A-A8C6-DBDBF94FEDD4',203)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LK','<string default="es-ES"><value lang="es-ES">Sri Lanka</value><value lang="en-GB">Sri Lanka</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',204)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SD','<string default="es-ES"><value lang="es-ES">Sudán</value><value lang="en-GB">Sudan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',205)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SR','<string default="es-ES"><value lang="es-ES">Surinam</value><value lang="en-GB">Suriname</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',206)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SZ','<string default="es-ES"><value lang="es-ES">Suazilandia</value><value lang="en-GB">Swaziland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',207)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SE','<string default="es-ES"><value lang="es-ES">Suecia</value><value lang="en-GB">Sweden</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',208)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CH','<string default="es-ES"><value lang="es-ES">Suiza</value><value lang="en-GB">Switzerland</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',209)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SY','<string default="es-ES"><value lang="es-ES">República Árabe Siria</value><value lang="en-GB">Syrian Arab Republic</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',210)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TW','<string default="es-ES"><value lang="es-ES">Taiwán, provincia de China</value><value lang="en-GB">Taiwan, Province Of China</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',211)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TJ','<string default="es-ES"><value lang="es-ES">Tayikistán</value><value lang="en-GB">Tajikistan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',212)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TZ','<string default="es-ES"><value lang="es-ES">Tanzania, República Unida de</value><value lang="en-GB">Tanzania, United Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',213)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TH','<string default="es-ES"><value lang="es-ES">Tailandia</value><value lang="en-GB">Thailand</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',214)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TL','<string default="es-ES"><value lang="es-ES">Timor Oriental</value><value lang="en-GB">Timor-Leste</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',215)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TG','<string default="es-ES"><value lang="es-ES">Togo</value><value lang="en-GB">Togo</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',216)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TO','<string default="es-ES"><value lang="es-ES">Tonga</value><value lang="en-GB">Tonga</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',217)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TT','<string default="es-ES"><value lang="es-ES">Trinidad y Tobago</value><value lang="en-GB">Trinidad And Tobago</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',218)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TN','<string default="es-ES"><value lang="es-ES">Túnez</value><value lang="en-GB">Tunisia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',219)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TR','<string default="es-ES"><value lang="es-ES">Turquía</value><value lang="en-GB">Turkey</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',220)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TM','<string default="es-ES"><value lang="es-ES">Turkmenistán</value><value lang="en-GB">Turkmenistan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',221)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('UG','<string default="es-ES"><value lang="es-ES">Uganda</value><value lang="en-GB">Uganda</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',222)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('UA','<string default="es-ES"><value lang="es-ES">Ucrania</value><value lang="en-GB">Ukraine</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',223)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AE','<string default="es-ES"><value lang="es-ES">Emiratos Árabes Unidos</value><value lang="en-GB">United Arab Emirates</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',224)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GB','<string default="es-ES"><value lang="es-ES">Reino Unido</value><value lang="en-GB">United Kingdom</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',225)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('US','<string default="es-ES"><value lang="es-ES">Estados Unidos</value><value lang="en-GB">United States</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',226)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('UY','<string default="es-ES"><value lang="es-ES">Uruguay</value><value lang="en-GB">Uruguay</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',227)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('UZ','<string default="es-ES"><value lang="es-ES">Uzbekistán</value><value lang="en-GB">Uzbekistan</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',228)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VU','<string default="es-ES"><value lang="es-ES">Vanuatu</value><value lang="en-GB">Vanuatu</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',229)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VE','<string default="es-ES"><value lang="es-ES">Venezuela, República Bolivariana de</value><value lang="en-GB">Venezuela, Bolivarian Republic Of</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',230)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VN','<string default="es-ES"><value lang="es-ES">Viet Nam</value><value lang="en-GB">Viet Nam</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',231)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('EH','<string default="es-ES"><value lang="es-ES">Sahara Occidental</value><value lang="en-GB">Western Sahara</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',232)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('YE','<string default="es-ES"><value lang="es-ES">Yemen</value><value lang="en-GB">Yemen</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',233)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ZM','<string default="es-ES"><value lang="es-ES">Zambia</value><value lang="en-GB">Zambia</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',234)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ZW','<string default="es-ES"><value lang="es-ES">Zimbabue</value><value lang="en-GB">Zimbabwe</value></string>',NULL,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',235)




INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('C','<string default="es-ES"><value lang="es-ES">La Coruña</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',1)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VI','<string default="es-ES"><value lang="es-ES">Álava</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',2)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AB','<string default="es-ES"><value lang="es-ES">Albacete</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',3)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AC','<string default="es-ES"><value lang="es-ES">Alicante</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',4)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AL','<string default="es-ES"><value lang="es-ES">Almería</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',5)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('O','<string default="es-ES"><value lang="es-ES">Asturias</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',6)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('AV','<string default="es-ES"><value lang="es-ES">Ávila</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',7)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BA','<string default="es-ES"><value lang="es-ES">Badajoz</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',8)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PM','<string default="es-ES"><value lang="es-ES">Islas Baleares</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',9)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('B','<string default="es-ES"><value lang="es-ES">Barcelona</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',10)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BU','<string default="es-ES"><value lang="es-ES">Burgos</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',11)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CC','<string default="es-ES"><value lang="es-ES">Cáceres</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',12)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CA','<string default="es-ES"><value lang="es-ES">Cádiz</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',13)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('S','<string default="es-ES"><value lang="es-ES">Cantabria</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',14)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CS','<string default="es-ES"><value lang="es-ES">Castellón</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',15)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CE','<string default="es-ES"><value lang="es-ES">Ceuta</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',16)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CR','<string default="es-ES"><value lang="es-ES">Ciudad Real</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',17)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CO','<string default="es-ES"><value lang="es-ES">Córdoba</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',18)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('CU','<string default="es-ES"><value lang="es-ES">Cuenca</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',19)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GI','<string default="es-ES"><value lang="es-ES">Gerona</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',20)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GR','<string default="es-ES"><value lang="es-ES">Granada</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',21)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GU','<string default="es-ES"><value lang="es-ES">Guadalajara</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',22)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SS','<string default="es-ES"><value lang="es-ES">Guipúzcoa</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',23)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('H','<string default="es-ES"><value lang="es-ES">Huelva</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',24)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('HU','<string default="es-ES"><value lang="es-ES">Huesca</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',25)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('J','<string default="es-ES"><value lang="es-ES">Jaén</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',26)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LO','<string default="es-ES"><value lang="es-ES">La Rioja</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',27)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('GC','<string default="es-ES"><value lang="es-ES">Las Palmas</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',28)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LE','<string default="es-ES"><value lang="es-ES">León</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',29)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('L','<string default="es-ES"><value lang="es-ES">Lérida</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',30)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('LU','<string default="es-ES"><value lang="es-ES">Lugo</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',31)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('M','<string default="es-ES"><value lang="es-ES">Madrid</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',32)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MA','<string default="es-ES"><value lang="es-ES">Málaga</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',33)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ML','<string default="es-ES"><value lang="es-ES">Melilla</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',34)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('MU','<string default="es-ES"><value lang="es-ES">Murcia</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',35)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('NA','<string default="es-ES"><value lang="es-ES">Navarra</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',36)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('OR','<string default="es-ES"><value lang="es-ES">Orense</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',37)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('P','<string default="es-ES"><value lang="es-ES">Palencia</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',38)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('PO','<string default="es-ES"><value lang="es-ES">Pontevedra</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',39)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SA','<string default="es-ES"><value lang="es-ES">Salamanca</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',40)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TF','<string default="es-ES"><value lang="es-ES">Santa Cruz de Tenerife</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',41)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SG','<string default="es-ES"><value lang="es-ES">Segovia</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',42)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SE','<string default="es-ES"><value lang="es-ES">Sevilla</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',43)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('SO','<string default="es-ES"><value lang="es-ES">Soria</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',44)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('T','<string default="es-ES"><value lang="es-ES">Tarragona</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',45)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TE','<string default="es-ES"><value lang="es-ES">Teruel</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',46)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('TO','<string default="es-ES"><value lang="es-ES">Toledo</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',47)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('V','<string default="es-ES"><value lang="es-ES">Valencia</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',48)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('VA','<string default="es-ES"><value lang="es-ES">Valladolid</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',49)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('BI','<string default="es-ES"><value lang="es-ES">Vizcaya</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',50)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('ZA','<string default="es-ES"><value lang="es-ES">Zamora</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',51)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('Z','<string default="es-ES"><value lang="es-ES">Zaragoza</value></string>',NULL,'2868C991-0ACD-4F73-8266-ABA1C2AAC9A5',52)


/* CONFIGURATION */
/* Para Administradores */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('09093501-87B6-4D30-8EED-12EDE65CB2AD','Network','SiteViewMode','domain','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('CA7C298E-76CF-48FC-9E94-87A10E17A11F','Network','SiteUrl','','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5B9413F2-0CA9-4E83-9176-A1CC4061FD4D','Network','PageSize','10','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2D230AEA-7D22-403D-9F4A-8EB34848C200','Network','PaginationSizes','10,20,50,100','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1C8E95E3-BA0C-419F-817F-E29D06D36D05','Network','SupportedImageExtensions','ico,jpe,jpg,jpeg,gif,bmp,tif,tiff,png,pcx,pcd,pct,pic,psd','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C4584456-515A-4F0D-9BCF-BB817F10E939','Network','SupportedMediaExtensions','mpg,mpeg,mpe,asf,wmv,wma,avi,mp3,m3u,mp2,midi,mid,wav,mov,swf,qt,qti','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('473F7C63-AF25-433C-9BE8-2E3C0E5EAB89','Network','SupportedExtensions','doc,docx,txt,rtf,htm,html,dat,css,dot,eml,msg,wri,f64,zip,rar,arj,xls,xlsx,ppt,pptx,pps,mdb,ttf,ttc,vsd,vdx,pdf,xml','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('046691F1-EBE9-4CC9-8E05-95D7FE80BAA9','Network','SupportedIndexedExtensions','pdf,doc,docx,xsl,xslx,ppt,pptx,html,htm,txt,xml,csv,rtf,css','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('CCB6F980-C0B1-4347-9029-AB1FAF10025C','Network','MaxFileSize','4194304','String',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6E86190D-2939-493B-96B5-2E384EB136EE','Network','Client','Adapting S.L.','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('D7A20A0F-12F0-4CCB-A494-E30BAC6788F1','Network','AddressClient','C/Charles Robert Darwin nº20','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6B52E5D6-9885-43CC-9453-DA4B138CC4FC','Network','PhoneNumber','+34 961 318 244','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('11E59681-5EA1-4037-B2C2-C4F4AAEA04F3','Network','PartnerName','Adapting S.L.','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1A995230-A517-4D7B-8863-15C32559C09A','Network','PartnerSite','http://www.adapting.com','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('D41CB41F-8C54-4C27-B37D-F66B1848B9C0','Network','TwitterUser','gestdoc','String',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('95C0A18C-9DEF-4BB6-88CE-DD11165F81C6','Network','FieldsCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('FAAC8D8E-FBF6-4F7E-B205-49F8A3B36B86','Network','SchemasCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('486D5B94-D428-43F0-AB60-2EE521ADE06C','Network','UserTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('54A7807C-0521-49A7-9616-E96A2DEE7A64','Network','TaskCategoriesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('85FAC659-EC90-4B43-AD64-8AFADDA39AD5','Network','OrganizationsCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('F6CCCB03-2694-4B7C-9756-73CE6CED8E2C','Network','FileCategoryCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6536A5E7-4D93-4D52-9CEB-596C36407EF1','Network','DownloadsCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1756C000-EA6F-4C3E-9866-AD71728398BE','Network','BannersCodeGenerator','BasicCodeGenerator','String',0,1)


INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9FD38493-EC45-4C28-B6FA-38EF2B7BA975','Network','DaysToShowAlarmTask','3','Int',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('70AC27D3-2E5E-4D05-AFD7-9A0E3F21B702','Network','DaysToExpireTask','30','Int',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('A50B0EAB-0FF4-4C2B-9FF5-14E25D7DAA4F','Network','PasswordMinLength','5','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('FF50B608-4E7A-4C61-9EAE-DB182FCC4588','Network','PasswordMaxLength','10','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('E057B1F7-6A82-4D46-9D70-75A54841D59B','Network','PasswordExpirationDays','0','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9B5770F5-0344-4828-B272-C8A07A46EDC3','Network','UserComments','0','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('546BCE1C-7577-4820-BEE4-17B41726B7A5','Network','MySpace','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6BB9CCCC-8CBD-481D-82CE-201C0AEA4CE4','Network','Show404Image','1','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('06AAF376-7C5D-4867-BAE6-5D92BB49C39D','Network','ShowLowDiskSpaceMessage','0','Boolean',1,0)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C0107B69-DC73-4301-8849-2B40327E3C12','MailService','Server','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5FDE21AE-0A3F-4A70-8C9E-767C41E667A9','MailService','IsAuthenticated','','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4670808D-3C71-41B3-918F-B4E5FEFA81D5','MailService','IsEnableSsl','','Boolean',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('30F6AB79-0436-4526-9443-E032075DBAD7','MailService','UserName','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('FCD4DDAC-1783-440C-9427-C07FC77E5AD7','MailService','Password','','Password',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B50E73AA-1F5D-4C5E-B007-6317A9262E29','MailService','Port','25','Int',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2045B69B-BC4C-47C9-A8F0-6D9C6D15769E','MailService','MailWebMaster','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B2453F4A-3580-4E89-B1B3-50E9BFB2962C','MailService','MailSupport','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BB3C94DF-5A38-497D-B1C7-B8AE8407CBBC','MailService','MailContact','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('0F915B06-2FEC-44E5-ABD5-C0765680B65B','MailService','MailNewsletter','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C68181EF-BE8C-4CFA-8B97-11E117A4C584','MailService','MailMailing','','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2B00645D-1112-49A5-A4DF-30B7E3F1613C','MailService','MailPartner','','String',1,0)


INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('22F92C66-681D-4D49-BD20-BE420E5C771A','Network','ShowVersion','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5C9F529E-FC86-4A57-B80B-3A37D01E7EAE','Network','FailedAttemptNumber','5','Int',0,1)

INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('EC010077-06F3-447F-9A80-231B44F8FFA5','Network','NotSupportedMimeTypes','','String',1,0)

INSERT INTO [dbo].[Configuration] ([Id], [section], [keyword], [value], [format], [admin], [partner]) VALUES ('6213496D-97A4-4B01-B085-8381E3587863', N'Network', N'EulaWebPage', N'', N'String', 1, 0)

/* Para Partners */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('052DC98A-1ED1-4D45-B15D-202A65E67CB7','Network','LicenseControlByNumUsers','','String',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('DC0C0598-061F-4586-BB26-84315565E95A','Network','ExternalUsersRolesAndOrganizations','','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2977C07F-DE91-4B12-B14B-12136060519B','Network','OrganizationGroups','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('EE360408-BE88-42BE-A430-03655E9C5B9C','Network','Organizations','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('54137B2C-FBA1-4237-B203-CD058EC44191','Network','AvailableCultures','es-ES,en-GB,fr-FR,de-DE,es-CO','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('25415848-E244-438B-BDF9-245B03B0E7E4','Network','ShowCultureSelector','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('75EE2F5E-845E-4E2C-AAB8-0C3C9812888E','Network','CurrencyCulture','es-ES','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BA110B84-56F7-49EE-A532-C37109ACEBF7','Network','OrganizationsHierarchy','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1141F8E4-61A7-4BBD-B15D-432A35F28E73','Network','AllowChangeEntityTypeUp','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('50C500C6-F98F-4D18-ACFC-8000E7A34F99','Network','OrganizationTypes','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('AC14FDE6-63B8-41B6-987B-AB11B38175D1','Network','UserGroups','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('175DF067-6F6D-4DDF-A07E-B2EA2C7B2095','Network','UserTypes','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9400BD35-6A38-4E0D-A0C2-4B09535D0F82','Network','CaptureWebServices','','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('A3991457-ACD6-4B22-B465-600B424F1A40','Network','SystemMetadata','1','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('CED3282F-70EF-4DF7-98E6-7E0A8A0848D4','Network','SystemWebServices','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('3B757B73-4E16-46D6-A632-2C01A55038B0','Network','SiteViews','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('094D5661-0E4A-4733-BDD1-1838498E9486','Network','LDAP','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('367224CD-8224-4036-A92C-773A98A7FA60','Network','DNIe','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9FDC8727-115A-4573-BFB3-6E803925D828','Network','ExplorerMaxLevel','2','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('23613B98-DF91-4A4D-93EE-31338F5C9A93','Network','NumMonthAllowResetStats','22','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('AE40A735-8D12-4F19-9622-DDF205D1A196','Network','EnableCaptureDownloads','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('E8B0AC3C-2F9E-4C52-A9CE-B660170229A9','Network','SiteUrlForJobs','','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('25D6EED4-7247-4BF0-8F0B-9592F6303D1A','Network','SendNotificationWhenATaskExpires','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('7B716E82-467C-4E04-9C9B-62355B0DB498','Network','SendAlarmTaskNotification','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4C2610D9-D4DF-4F8C-A08B-174995522F8E','Network','ShowOrganizationsTreeDropDownList','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4CEA7A9C-1F29-4F01-A31D-D496CB9AF6D5','Network','Error500Image','Error500.gif','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('68253962-415A-4955-88C1-B8FDCFF09372','Network','FancyBoxCssId','fancyBoxElastic','String',0,1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('94D4B652-FC16-4175-BBE0-7BC3BE528148','Network','ShowGoForwardOrBacKToState','0', 'Boolean',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('5A1E3796-9EEB-4F75-9D86-CC70E60FC803','Network','ReportDocumentsCodeBeforeMassiveTransitions','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('39F8F2C6-0253-400C-A5CB-5FEFEE6982CB','Network','ReportDocumentsCodeAfterMassiveTransitions','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('970A4F97-BDC9-49FA-850D-83245802AF58','Network','ReportCaseFoldersCodeBeforeMassiveTransitions','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('0BD6C356-E88C-4F15-8C98-657A0BF0DE39','Network','ReportCaseFoldersCodeAfterMassiveTransitions','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('3AB62AEF-C40F-4826-BED9-D9C571FC1246','Network','UseRecycleBin','0', 'Boolean',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('45D4BE50-29C5-4F4D-8510-8ADAA85891D9','Document','ModeInRegularExpression','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('EDAA5F74-FC5D-4684-AF7F-E9449173243E','Document','ModeOutRegularExpression','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('77E050D5-76CE-44EA-8B97-F4E9B23A9980','Document','ModeNormalRegularExpression','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('952A2F23-7A91-4C91-9085-EB6483179FD4','Document','ChooseDocumentTypeByTree','0', 'Boolean',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('50CBD153-CB95-44BC-93AE-B37BC67A4C98','Network','MaxPassiveUsers','', 'MaxPassiveUsers',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('1A5C8FAC-106D-4E97-AEF1-040A4E608B12','Network','MaxActiveUsers','', 'MaxActiveUsers',0, 1)


/* PERMISSIONS */
/* ALL */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658fed5-ef2a-40cc-a322-29e170124793',1,'Network','View','Comment')

/* REG */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39',1,'Network','Edit','Account')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39',1,'Network','View','Home')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39',1,'Network','New','Comment')

/* PAS */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','SimpleSearch','Search')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','AdvancedSearch','Search')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','View','SavedSearch')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','View','Organization')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','View','User')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','View','Task')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Network','New','Task')

/* ADM */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','OrganizationGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','OrganizationGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','OrganizationGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','OrganizationGroup')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','UserGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','UserGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','UserGroup')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','UserGroup')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Role')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Role')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Role')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Role')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Contact')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Contact')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Contact')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Contact')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','User')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','User')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','User')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','User')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','ChangeUserType','User')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Organization')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Organization')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Organization')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Organization')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Permission')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Permission')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Permission')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Permission')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','OrganizationType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','OrganizationType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','OrganizationType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','OrganizationType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','EventLog')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','EventLog')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','EventLog')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','EventLog')


INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Menu')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Menu')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Menu')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Menu')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Configuration')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Configuration')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Configuration')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Configuration')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','SiteView')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','SiteView')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Change','SiteView')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','SiteView')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','SiteView')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Copy','SiteView')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','MenuEntry')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','MenuEntry')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','MenuEntry')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','MenuEntry')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Field')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Field')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Field')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Field')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','AccessLog')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','AccessLog')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','StaticContentLog')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','StaticContentLog')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Metadata')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Metadata')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Metadata')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Metadata')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Duplicate','Metadata')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Copy','Metadata')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Account')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','UserType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','UserType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','UserType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','UserType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Tools')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Configuration')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','SimpleSearch','Search')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','AdvancedSearch','Search')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Import','DataImporter')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Export','DataImporter')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','DataImporter')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','DataImporter')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','SavedSearch')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','SavedSearch')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','SavedSearch')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','SavedSearch')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','MasterList')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','MasterList')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','MasterList')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','MasterList')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Downloads')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Downloads')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Downloads')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Downloads')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','FileCategories')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','FileCategories')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','FileCategories')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','FileCategories')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Task')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Task')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Task')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Task')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Supervise','Task')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Banner')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Banner')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Banner')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Banner')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Edit','Template')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','New','Template')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','Delete','Template')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Template')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Network','View','Comment')

/* MailTemplates */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('78DA4C93-5FB3-4E98-8EDD-613BE4FCD306','BasicNotificationTemplate.html','BasicNotificationTemplate.html',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('78DA4C93-5FB3-4E98-8EDD-613BE4FCD306','BasicNotificationTemplate.html','BasicNotificationTemplate.html',NULL,'text/html',342,'27D40C07-AF86-43C5-A7DC-0BBF9464A7D6_BasicNotificationTemplate.html','Templates')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[Entity],[TemplateType],[IsDefault])VALUES('AF3C8A29-8957-4B6D-B271-A66C95A672C0','tmp-01','Plantilla genérica para notificaciones',GETUTCDATE(),GETUTCDATE(),'Notify','Content',1)
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('78DA4C93-5FB3-4E98-8EDD-613BE4FCD306','AF3C8A29-8957-4B6D-B271-A66C95A672C0')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('78DA4C93-5FB3-4E98-8EDD-613BE4FCD306','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('B41CBCAF-CDAF-4D18-8069-9F260095A8F1',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','78DA4C93-5FB3-4E98-8EDD-613BE4FCD306')

/*ContactTemplates*/
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','BasicContactTemplate.html','BasicContactTemplate.html',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','BasicContactTemplate.html','BasicContactTemplate.html',NULL,'text/html',342,'971D07B8-415A-484E-A9B3-7051FC451C24_BasicContactTemplate.html','Templates')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[Entity],[TemplateType],[IsDefault])VALUES('6F4F557F-FC9E-4E15-8FD8-4091AC8E3E16','tmp-02','Plantilla genérica para contactos',GETUTCDATE(),GETUTCDATE(),'Contact','Content',1)
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('6E124E60-B28D-4B05-8C5E-528637358661','6F4F557F-FC9E-4E15-8FD8-4091AC8E3E16')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6E124E60-B28D-4B05-8C5E-528637358661','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('720F5F94-CE75-4994-BFDA-9F260095A8E9',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','6E124E60-B28D-4B05-8C5E-528637358661')


/*FILE CATEGORIES */ 
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5','RootFileCategory',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTCATEGORIES] ([categoryId],[title],[description],[isProtected],[entity])VALUES('D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5','<string default="es-ES"><value lang="es-ES">Categoría raíz</value><value lang="en-GB">Root Category</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,'FileCategory')
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('E48878FE-110B-48E0-AFE6-0EF54C1F4AD7','FileCat_01',GETUTCDATE(),GETUTCDATE(),'D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
INSERT INTO [StaticContentCategories] ([categoryId],[title],[description],[isProtected],[entity])VALUES('E48878FE-110B-48E0-AFE6-0EF54C1F4AD7','<string default="es-ES"><value lang="es-ES">Imágenes</value><value lang="en-GB">Images</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',0,'FileCategory')
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('BDB4F89F-1991-40E4-B04A-14DD66B037CC','FileCat_02',GETUTCDATE(),GETUTCDATE(),'D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')
INSERT INTO [StaticContentCategories] ([categoryId],[title],[description],[isProtected],[entity])VALUES('BDB4F89F-1991-40E4-B04A-14DD66B037CC','<string default="es-ES"><value lang="es-ES">Ficheros</value><value lang="en-GB">Files</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',0,'FileCategory')

INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0) /* _ALL_ */
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5','AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD',1,1,1) /* _PART_ */
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,1,1) /* _ADM_ */

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('6B048186-AA6A-4D1A-B237-9F260095AAB0',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('5762A436-9D20-4692-998F-FA3C808FD42E',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('D03FC057-0775-4D9C-80D7-9F260095AAB0',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','D9D47E9F-8C93-4612-B7AF-B4D4D55EA5A5')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('33CF6D81-F452-403D-8239-1E41B5A2F1F8',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','E48878FE-110B-48E0-AFE6-0EF54C1F4AD7')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('2C9444CD-E678-4581-AA09-0D338FB60E41',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','E48878FE-110B-48E0-AFE6-0EF54C1F4AD7')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('322281A2-F9F7-4AF1-B743-64FB11675668',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','E48878FE-110B-48E0-AFE6-0EF54C1F4AD7')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('F7ED655F-5986-4AE9-9987-E1057C834A9A',1,1,1,'AEDB352C-8132-4DF5-80A6-F8EFA39AB4BD','BDB4F89F-1991-40E4-B04A-14DD66B037CC')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('C76378C0-E5F8-4E94-8E03-82922E94B9DE',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','BDB4F89F-1991-40E4-B04A-14DD66B037CC')

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('2ECFB9ED-F72E-411E-BEF7-72A0444311E7',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','BDB4F89F-1991-40E4-B04A-14DD66B037CC')


 /* Imagen 404 por defecto*/

INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('084f9a66-145a-4e6e-a947-9f9b00a44004','404.gif','404Image_Default_634568614809637247',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('084f9a66-145a-4e6e-a947-9f9b00a44004','404.gif','404Image_Default_634568614809637247',NULL,'image/jpeg',3632,'e8f53c9f-d24e-4872-a56c-d7f1f10975db_404.gif','SiteViewLogos')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('084f9a66-145a-4e6e-a947-9f9b00a44004','1658fed5-ef2a-40cc-a322-29e170124793',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('A9E126CD-4EDA-4335-9870-9F7EBD58A304',1,0,0,'1658fed5-ef2a-40cc-a322-29e170124793','084f9a66-145a-4e6e-a947-9f9b00a44004')


--/*Plantilla básica de listado de descargables*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','Basic_List_Downloads.html','form_634723338163996362',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','Basic_List_Downloads.html','form_634723338163996362',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',76,'1c490e47-efdd-4da9-9327-125047988225_Basic_List_Downloads.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('7eca2d91-213d-44a4-85b1-a04e00c316c3','tmp-017','Básica listado descargables',GETUTCDATE(),GETUTCDATE(),1,'DownloadFileContent','List')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('26dfa48f-4189-4df1-8007-a04e00c3154c','7eca2d91-213d-44a4-85b1-a04e00c316c3')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('26dfa48f-4189-4df1-8007-a04e00c3154c','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('F72309EF-6449-4E26-B738-3D44EB14AFB7',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','26dfa48f-4189-4df1-8007-a04e00c3154c')


--/*Plantilla básica de detalle de listado de descargables*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','Basic_Details_Downloads.html','form_634725842693863350',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','Basic_Details_Downloads.html','form_634725842693863350',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',46,'a817a3fa-94b7-4b8e-90ac-50d347044e40_Basic_Details_Downloads.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('74ad8394-fc15-4578-a76d-a04e00cc9d85','tmp-018','Básica detalle de listado descargables',GETUTCDATE(),GETUTCDATE(),1,'DownloadFileContent','ListSummary')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','74ad8394-fc15-4578-a76d-a04e00cc9d85')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('5d8fa0dc-ceb8-4bff-8710-a051009b0ae2','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('A1A381F9-2346-4493-AF65-23F546C402A6',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','5d8fa0dc-ceb8-4bff-8710-a051009b0ae2')


/* Insertar primera catgoria */
INSERT INTO [SavedSearchCategories] ([Id], [Code], [Name], [Description]) VALUES ('DBCEECD3-A79A-4000-80D3-CB897A0FEE44','bcat_01','<string default="es-ES"><value lang="es-ES">Búsquedas comunes</value></string>', '<string default="es-ES" />')

/* Entrada de menú para categorías de búsquedas */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module]) VALUES ('099C7DC1-700C-4D12-9EF1-A5A98BA72184','Action','<string default="es-ES"><value lang="es-ES">Categorías de búsquedas</value><value lang="en-GB">Search Categories</value><value lang="de-de">Search Categories</value></string>',1,4,'','47B592CB-E843-4059-B7BE-A2B9E4B3A859',NULL,'SavedSearchCategories','List','Network')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('099C7DC1-700C-4D12-9EF1-A5A98BA72184','1658FED5-EF2A-40CC-A322-29E170124793')