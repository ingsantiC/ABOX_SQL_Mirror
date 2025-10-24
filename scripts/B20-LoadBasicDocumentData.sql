/* Workflow para documentos */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('9B0F033D-5AAC-462C-8837-9CA200DB6F05','Básico','workflowBase',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('9B0F033D-5AAC-462C-8837-9CA200DB6F05','Básico','workflowBase',NULL,'text/xml',1587,'64da157d-7158-469f-ab1c-2faf422fddc5_workflowBase.xml','Workflow')
INSERT INTO [Workflows] ([Id],[Code],[Name],[IsAvailable],[IsFrozen],[DateCreated],[DateModified],[WorkflowFile])VALUES('2D01D74A-F56E-433B-9872-9CA200DB6F0B','01','<string default="es-ES"><value lang="es-ES">Básico</value><value lang="en-GB">Basic</value><value lang="de-de">Basic</value></string>',1,0,GETUTCDATE(),GETUTCDATE(),'9B0F033D-5AAC-462C-8837-9CA200DB6F05')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('9B0F033D-5AAC-462C-8837-9CA200DB6F05','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('1BEFA456-B07D-434A-8E0D-9F260095A98E',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','9B0F033D-5AAC-462C-8837-9CA200DB6F05')

/* MENUENTRIES */
/* Document */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('5B717702-D86F-4070-91C0-34481573127A','Root','<string default="es-ES"><value lang="es-ES">Root Document</value><value lang="en-GB">Root Document</value></string>',0,0,'',NULL,NULL,NULL,NULL,NULL,'Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('56C9A434-021F-401E-A769-0508C9B52464','Action','<string default="es-ES"><value lang="es-ES">Explorador</value><value lang="en-GB">Explorer</value><value lang="de-de">Explorer</value></string>',1,1,'id=RootFolder','5B717702-D86F-4070-91C0-34481573127A',NULL,'Browser','Explore','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F4E80645-00E9-4DAC-9752-0AF892CCFD72','Action','<string default="es-ES"><value lang="es-ES">Carpeta raíz</value><value lang="en-GB">Root folder</value><value lang="de-de">Root folder</value></string>',1,1,'id=RootFolder','56C9A434-021F-401E-A769-0508C9B52464',NULL,'Browser','Explore','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('15716551-24A9-4F52-9525-475184B1FCC8','Action','<string default="es-ES"><value lang="es-ES">Bandeja de entrada</value><value lang="en-GB">Inbox</value></string>',1,2,'id=Inbox','56C9A434-021F-401E-A769-0508C9B52464',NULL,'Browser','Explore','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('C76335FF-0D0A-4B1E-B5E0-5954DF6A2C04','Action','<string default="es-ES"><value lang="es-ES">Nueva carpeta</value><value lang="en-GB">New folder</value></string>',1,3,'','56C9A434-021F-401E-A769-0508C9B52464',NULL,'Folders','New','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('BB387AF3-C887-4C99-9019-BEC23182CE46','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value></string>',1,2,'module=Document&entity=document','5B717702-D86F-4070-91C0-34481573127A',NULL,'Search','AdvancedSearch','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('CD8B1DEA-DCC8-4134-9071-328F27D6E334','Action','<string default="es-ES"><value lang="es-ES">Búsqueda avanzada</value><value lang="en-GB">Advanced search</value></string>',1,1,'module=Document&entity=document','BB387AF3-C887-4C99-9019-BEC23182CE46',NULL,'Search','AdvancedSearch','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('DE08E0CD-CA31-4352-88B0-3D5DBB7018BE','Action','<string default="es-ES"><value lang="es-ES">Nuevo documento</value><value lang="en-GB">New document</value></string>',1,2,'','BB387AF3-C887-4C99-9019-BEC23182CE46',NULL,'Documents','New_Step1','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('5A9E7112-DB5D-4917-933E-323676CC31F8','Action','<string default="es-ES"><value lang="es-ES">Alta rápida</value><value lang="en-GB">Quick add</value></string>',1,3,NULL,'BB387AF3-C887-4C99-9019-BEC23182CE46',NULL,'Documents','QuickNew','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('C9DDCCB3-DB66-4AA6-B4F0-8320980DC9CF','Action','<string default="es-ES"><value lang="es-ES">Listado de tipos</value><value lang="en-GB">Type list</value></string>',1,4,NULL,'BB387AF3-C887-4C99-9019-BEC23182CE46',NULL,'DocumentTypes','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('123B4E15-3FA2-4F8E-B1BB-69FDA05D895E','Action','<string default="es-ES"><value lang="es-ES">Nuevo tipo</value><value lang="en-GB">New type</value></string>',1,5,NULL,'BB387AF3-C887-4C99-9019-BEC23182CE46',NULL,'DocumentTypes','New','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('D08E9002-048F-4B7B-BB84-13BBDF3490CE','Action','<string default="es-ES"><value lang="es-ES">Expedientes</value><value lang="en-GB">Case folders</value></string>',1,3,'','5B717702-D86F-4070-91C0-34481573127A',NULL,'CaseFolders','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('9E16FE5B-64E0-4212-BE0A-3825B300F553','Action','<string default="es-ES"><value lang="es-ES">Listado</value><value lang="en-GB">List</value></string>',1,1,'','D08E9002-048F-4B7B-BB84-13BBDF3490CE',NULL,'CaseFolders','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('A43D2758-A0AE-483D-BEAE-D53A21A5DA22','Action','<string default="es-ES"><value lang="es-ES">Nuevo expediente</value><value lang="en-GB">New case folder</value></string>',1,2,'','D08E9002-048F-4B7B-BB84-13BBDF3490CE',NULL,'CaseFolders','New_Step1','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('85EDAA76-C49C-41F8-9E96-EBAC8E863CF3','Action','<string default="es-ES"><value lang="es-ES">Listado de tipos</value><value lang="en-GB">Type list</value></string>',1,3,'','D08E9002-048F-4B7B-BB84-13BBDF3490CE',NULL,'CaseFolderTypes','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('14C7EB27-BBCF-4C37-8910-25637FD52127','Action','<string default="es-ES"><value lang="es-ES">Nuevo tipo</value><value lang="en-GB">New type</value></string>',1,4,NULL,'D08E9002-048F-4B7B-BB84-13BBDF3490CE',NULL,'CaseFolderTypes','New','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('AB4CF53C-7F3C-4D53-A3B4-023FD1798A43','Action','<string default="es-ES"><value lang="es-ES">Carpetas</value><value lang="en-GB">Folders</value></string>',1,4,'','5B717702-D86F-4070-91C0-34481573127A',NULL,'FolderTypes','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('DC5CB4B7-21DF-47A4-AB56-2D7AB6BE8FA3','Action','<string default="es-ES"><value lang="es-ES">Listado de tipos</value><value lang="en-GB">Type list</value></string>',1,1,'','AB4CF53C-7F3C-4D53-A3B4-023FD1798A43',NULL,'FolderTypes','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('57A2B401-F1DB-427E-8E45-BF53CA91324C','Action','<string default="es-ES"><value lang="es-ES">Nuevo tipo</value><value lang="en-GB">New type</value></string>',1,2,NULL,'AB4CF53C-7F3C-4D53-A3B4-023FD1798A43',NULL,'FolderTypes','New','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('88324A96-ACE4-4230-B70F-77A895188635','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,5,'entity=Document','5B717702-D86F-4070-91C0-34481573127A',NULL,'Schemas','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('459F54B4-9BFF-40F0-A887-DBF35FAED4A6','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value></string>',1,1,'entity=Document','88324A96-ACE4-4230-B70F-77A895188635',NULL,'Schemas','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('A669C1A6-4B2C-446A-B15D-320FF759C7C4','Action','<string default="es-ES"><value lang="es-ES">Expedientes</value><value lang="en-GB">Case folders</value></string>',1,2,'entity=CaseFolder','88324A96-ACE4-4230-B70F-77A895188635',NULL,'Schemas','List','Network','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('2939D8FE-F1A6-45EC-8DE0-906BFE172047','Action','<string default="es-ES"><value lang="es-ES">Carpetas</value><value lang="en-GB">Folders</value></string>',1,3,'entity=Folder','88324A96-ACE4-4230-B70F-77A895188635',NULL,'Schemas','List','Network','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('84F445A5-6DCE-4323-BDE7-80D0C5E1365F','Action','<string default="es-ES"><value lang="es-ES">Diccionario</value><value lang="en-GB">Dictionary</value></string>',1,6,NULL,'5B717702-D86F-4070-91C0-34481573127A',NULL,'Keywords','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('5A4FBCD2-3060-454A-8CFB-AE83099D8A97','Action','<string default="es-ES"><value lang="es-ES">Palabras clave</value><value lang="en-GB">Keywords</value></string>',1,1,NULL,'84F445A5-6DCE-4323-BDE7-80D0C5E1365F',NULL,'Keywords','List','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC','Action','<string default="es-ES"><value lang="es-ES">Correspondencia</value><value lang="en-GB">I/O Registry</value></string>',1,7,NULL,'5B717702-D86F-4070-91C0-34481573127A',NULL,'Tags','Step1','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F69648B1-4FA5-436D-BBC0-BDF7FB8DC245','Action','<string default="es-ES"><value lang="es-ES">Entrada rápida</value><value lang="en-GB">Quick add</value></string>',1,1,'mode=In','17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC',NULL,'Documents','QuickNew','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('32E025F4-C9D4-4523-B3B5-CA1BE0B0F588','Action','<string default="es-ES"><value lang="es-ES">Salida rápida</value><value lang="en-GB">Quick out</value></string>',1,2,'mode=Out','17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC',NULL,'Documents','QuickNew','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('629930E5-1298-459C-AC36-E350BAC604F8','Action','<string default="es-ES"><value lang="es-ES">Etiquetar</value><value lang="en-GB">Labelling</value></string>',1,3,NULL,'17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC',NULL,'Tags','InitLabeled','Core','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('702CACE0-C79D-4981-848A-C99EDC994F41','Action','<string default="es-ES"><value lang="es-ES">Importar anexos</value><value lang="en-GB">Import annexes</value></string>',1,4,NULL,'17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC',NULL,'FileImporter','Import','Document','Internal')

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[LinkType]) VALUES ('14987AE4-80D8-4B1A-BEFD-D96C37551CBC','Action','<string default="es-ES"><value lang="es-ES">Papelera</value><value lang="en-GB">Recycle bin</value><value lang="de-de">Recycle bin</value></string>',0,8,'','5b717702-d86f-4070-91c0-34481573127a','http://','NoAction')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[LinkType]) VALUES ('4C56A2F2-C325-41D2-8609-CA80C00D45D3','Action','<string default="es-ES"><value lang="es-ES">Documentos</value><value lang="en-GB">Documents</value><value lang="de-de">Documents</value></string>',1,1,'includeRemoved=true','14987AE4-80D8-4B1A-BEFD-D96C37551CBC',NULL,'Documents','List','Document','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[LinkType]) VALUES ('C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13','Action','<string default="es-ES"><value lang="es-ES">Expedientes</value><value lang="en-GB">Casefolders</value><value lang="de-de">Casefolders</value></string>',1,2,'includeRemoved=true','14987AE4-80D8-4B1A-BEFD-D96C37551CBC',NULL,'CaseFolders','List','Document','Internal')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5B717702-D86F-4070-91C0-34481573127A','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('56C9A434-021F-401E-A769-0508C9B52464','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('15716551-24a9-4f52-9525-475184b1fcc8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F4E80645-00E9-4DAC-9752-0AF892CCFD72','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C76335FF-0D0A-4B1E-B5E0-5954DF6A2C04','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('BB387AF3-C887-4C99-9019-BEC23182CE46','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('CD8B1DEA-DCC8-4134-9071-328F27D6E334','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('DE08E0CD-CA31-4352-88B0-3D5DBB7018BE','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5A9E7112-DB5D-4917-933E-323676CC31F8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C9DDCCB3-DB66-4AA6-B4F0-8320980DC9CF','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('123B4E15-3FA2-4F8E-B1BB-69FDA05D895E','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('D08E9002-048F-4B7B-BB84-13BBDF3490CE','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('9E16FE5B-64E0-4212-BE0A-3825B300F553','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A43D2758-A0AE-483D-BEAE-D53A21A5DA22','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('85EDAA76-C49C-41F8-9E96-EBAC8E863CF3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('14C7EB27-BBCF-4C37-8910-25637FD52127','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('AB4CF53C-7F3C-4D53-A3B4-023FD1798A43','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('DC5CB4B7-21DF-47A4-AB56-2D7AB6BE8FA3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('57A2B401-F1DB-427E-8E45-BF53CA91324C','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('88324A96-ACE4-4230-B70F-77A895188635','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('459F54B4-9BFF-40F0-A887-DBF35FAED4A6','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('A669C1A6-4B2C-446A-B15D-320FF759C7C4','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('2939D8FE-F1A6-45EC-8DE0-906BFE172047','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('84F445A5-6DCE-4323-BDE7-80D0C5E1365F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5A4FBCD2-3060-454A-8CFB-AE83099D8A97','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('17DA3AD8-F1E5-465A-82A0-FE623E1A8CFC','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F69648B1-4FA5-436D-BBC0-BDF7FB8DC245','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('32E025F4-C9D4-4523-B3B5-CA1BE0B0F588','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('629930E5-1298-459C-AC36-E350BAC604F8','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('702CACE0-C79D-4981-848A-C99EDC994F41','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('14987AE4-80D8-4B1A-BEFD-D96C37551CBC','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('4C56A2F2-C325-41D2-8609-CA80C00D45D3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('C90512B1-81BA-4C3B-BA36-D9DB9DBAEC13','1658FED5-EF2A-40CC-A322-29E170124793')

/* Invoice */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[url],[module])VALUES('EB640FC9-0486-44D5-94B6-5E313430EA58','Root','<string default="es-ES"><value lang="es-ES">RootInvoice</value></string>',0,0,NULL,NULL,NULL,NULL,NULL,NULL,NULL)
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('8533675B-A653-4A3D-B7CC-CBA9D316F52F','Action','<string default="es-ES"><value lang="es-ES">Explorador</value><value lang="en-GB">Explorer</value><value lang="de-de">Explorer</value></string>',1,1,'id=A5DB0235-240A-4CF3-B655-3D274A068D6E','EB640FC9-0486-44D5-94B6-5E313430EA58',NULL,'Browser','Explore','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('BF76CDB6-9BC0-4822-996C-9F96E6E12D1E','Action','<string default="es-ES"><value lang="es-ES">Bandeja de entrada</value><value lang="en-GB">Inbox</value></string>',1,1,'id=A5DB0235-240A-4CF3-B655-3D274A068D6E','8533675B-A653-4A3D-B7CC-CBA9D316F52F',NULL,'Browser','Explore','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('D9AF30D9-F976-4D5C-B742-9F28901E9CAA','Action','<string default="es-ES"><value lang="es-ES">Carpeta raíz</value><value lang="en-GB">Root folder</value><value lang="de-de">Root folder</value></string>',1,2,'id=b4a9a3a8-8ed7-4609-9a17-1f2b9896262c','8533675B-A653-4A3D-B7CC-CBA9D316F52F',NULL,'Browser','Explore','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('B9BED336-40B5-4D4F-AA3B-FCF3A0B67D33','Action','<string default="es-ES"><value lang="es-ES">Nueva carpeta</value><value lang="en-GB">New folder</value></string>',1,3,'','8533675B-A653-4A3D-B7CC-CBA9D316F52F',NULL,'Folders','New','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9','Action','<string default="es-ES"><value lang="es-ES">Facturas</value><value lang="en-GB">Invoices</value></string>',1,2,'documentTypeId=4e8bb086-b6c7-4c86-a314-9c7900cd55ae','EB640FC9-0486-44D5-94B6-5E313430EA58',NULL,'Documents','New_Step1','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('6468CC39-2982-49F5-87BE-04DE05C1F04C','Action','<string default="es-ES"><value lang="es-ES">Nueva facturae</value><value lang="en-GB">New facturae</value></string>',1,1,'documentType=8cc9d512-e801-4d23-af10-13d2dd3ae88d','AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9',NULL,'Documents','New_Step1','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('650CCEEF-1A36-4046-A074-FB77FEB40996','Action','<string default="es-ES"><value lang="es-ES">Importar facturae</value><value lang="en-GB">Import facturae</value></string>',1,2,'','AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9',NULL,'','','Document')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('49BFCDB2-C3F5-48BB-B3C5-414EA8978907','Action','<string default="es-ES"><value lang="es-ES">Metadatos</value><value lang="en-GB">Metadata</value></string>',1,3,'id=18&entity=Document','AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9',NULL,'Schemas','Show','Core')
/*INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('14BF4D04-58F5-46B4-BBA3-D56F7F9CFE87','Action','<string default="es-ES"><value lang="es-ES">Presentar facturae</value><value lang="en-GB">Send invoices</value></string>',1,4,'','AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9',NULL,'','','Document')*/

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('86BB712D-3BC1-491A-A287-A3BC548EBA56','Action','<string default="es-ES"><value lang="es-ES">Cierre fiscal</value><value lang="en-GB">Fiscal closure</value></string>',1,2,'','EB640FC9-0486-44D5-94B6-5E313430EA58',NULL,'FiscalClosure','FiscalClosure','Document')
/*INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('E14B1310-BB22-477F-ADAC-7F83A46E3471','Action','<string default="es-ES"><value lang="es-ES">Conciliar</value><value lang="en-GB">Conciliate</value></string>',1,1,'','86BB712D-3BC1-491A-A287-A3BC548EBA56',NULL,'FiscalClosure','FiscalClosure','Document')*/
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('62853B12-A07C-4DA2-8564-0797F634C16A','Action','<string default="es-ES"><value lang="es-ES">Cierre fiscal</value><value lang="en-GB">Fiscal clousure</value></string>',1,2,'','86BB712D-3BC1-491A-A287-A3BC548EBA56',NULL,'FiscalClosure','FiscalClosure','Document')



INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('8533675B-A653-4A3D-B7CC-CBA9D316F52F','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('BF76CDB6-9BC0-4822-996C-9F96E6E12D1E','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('D9AF30D9-F976-4D5C-B742-9F28901E9CAA','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('B9BED336-40B5-4D4F-AA3B-FCF3A0B67D33','1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('AE5B625A-5F85-43FA-9FCA-D3432D4AC8F9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6468CC39-2982-49F5-87BE-04DE05C1F04C','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('650CCEEF-1A36-4046-A074-FB77FEB40996','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('49BFCDB2-C3F5-48BB-B3C5-414EA8978907','1658FED5-EF2A-40CC-A322-29E170124793')
/*INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('14BF4D04-58F5-46B4-BBA3-D56F7F9CFE87',1)*/

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('86BB712D-3BC1-491A-A287-A3BC548EBA56','1658FED5-EF2A-40CC-A322-29E170124793')
/*INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('E14B1310-BB22-477F-ADAC-7F83A46E3471',1)*/
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('62853B12-A07C-4DA2-8564-0797F634C16A','1658FED5-EF2A-40CC-A322-29E170124793')


/* MENU */
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[siteViewId],[ModuleName])VALUES('Document',2,'<string default="es-ES"><value lang="es-ES">Document</value></string>','Home/Index','5B717702-D86F-4070-91C0-34481573127A',1,'Document') 
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[siteViewId],[ModuleName])VALUES('Invoice',3,'<string default="es-ES"><value lang="es-ES">Invoice</value></string>','Home/Invoice','EB640FC9-0486-44D5-94B6-5E313430EA58',1,'Document') 
INSERT INTO [menu] ([code],[position],[name],[defaultRoute],[root],[siteViewId],[ModuleName])VALUES('Workflow',4,'<string default="es-ES"><value lang="es-ES">Workflow</value></string>','Workflow/List','56050C2A-280A-497A-8271-9CA101060A4F',1,'Network') 

INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (13,'1658fed5-ef2a-40cc-a322-29e170124793') /* Document, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (14,'1658fed5-ef2a-40cc-a322-29e170124793') /* Invoice, __ALL__ */
INSERT INTO [menuViewRoles] ([menuId],[roleId]) VALUES (15,'1658fed5-ef2a-40cc-a322-29e170124793') /* Workflow, __ALL__ */

/* CASEFOLDERTYPES */
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[versionable],[record],[parentId],[workflowId],[isProtected])VALUES('ACF60619-E5DF-49F2-834F-EE02D2341CD4','caseFolder','<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root type</value></string>','RootCaseFolderType', 0,GETUTCDATE(),GETUTCDATE(),'',0,0,null,NULL,1)

/*FOLDERTYPE*/
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[versionable],[record],[parentId],[workflowId],[isProtected])VALUES('07459F23-4F75-46A5-A1C4-640C6F3CA0F1','folder','<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root type</value></string>','RootFolderType', 0,GETUTCDATE(),GETUTCDATE(),'',0,0,null,NULL,1)


/* FOLDERS */
/* RootFolder */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('b4a9a3a8-8ed7-4609-9a17-1f2b9896262c','Abox','RootFolder',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL);
INSERT INTO [Folders] ([title], [description], [folderId], [isProtected], [author], [isClosed], [isArchived],[entityTypeId]) VALUES ('<string default="es-ES"><value lang="es-ES">Abox</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','b4a9a3a8-8ed7-4609-9a17-1f2b9896262c',1,'super',0,0,'07459F23-4F75-46A5-A1C4-640C6F3CA0F1');
/* Bandeja de entrada */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('A5DB0235-240A-4CF3-B655-3D274A068D6E','Bandeja de entrada','Inbox',GETUTCDATE(),GETUTCDATE(),'es-ES',null);
INSERT INTO [Folders] (title, description, folderId, isProtected, author, isClosed, isArchived, entityTypeId) VALUES ('<string default="es-ES"><value lang="es-ES">Bandeja de entrada</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','A5DB0235-240A-4CF3-B655-3D274A068D6E',1,'super',0,0,'07459F23-4F75-46A5-A1C4-640C6F3CA0F1');

/* ENTITY TYPES */
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[versionable],[record],[parentId],[image],[workflowId],[defaultFolderId],[isProtected])VALUES('aa78dfd7-d166-4596-ba71-fe2748dae5ac','document','<string default="es-ES"><value lang="es-ES">Tipo raíz</value><value lang="en-GB">Root Type</value></string>', 'RootDocumentType', 0,GETUTCDATE(),GETUTCDATE(),'',0,0,NULL,NULL,NULL,'B4A9A3A8-8ED7-4609-9A17-1F2B9896262C',1)

INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[versionable],[record],[parentId],[image],[isProtected])VALUES('B3F19AE8-3C28-4016-9EB3-49B2AF199F42','document','<string default="es-ES"><value lang="es-ES">Mails</value><value lang="en-GB">Mails</value></string>', 'mail', 0,GETUTCDATE(),GETUTCDATE(),'',0,0,'aa78dfd7-d166-4596-ba71-fe2748dae5ac',NULL,0)


/* STATIC PERMISSIONS */
/* Permisos para carpeta root*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('B4A9A3A8-8ED7-4609-9A17-1F2B9896262C','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0) /*REG*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('B4A9A3A8-8ED7-4609-9A17-1F2B9896262C','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,1,1) /*ADMIN*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('B4a9a3a8-8ed7-4609-9a17-1f2b9896262c','897145AE-FF22-4777-A0EC-607ABBA64732',1,0,0) /*PASIVO*/

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('9F99DDB7-08F2-425F-8EFD-9F2600959D65',1,0,0,'897145AE-FF22-4777-A0EC-607ABBA64732','B4A9A3A8-8ED7-4609-9A17-1F2B9896262C')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('89FAFC07-FF94-4C7C-9976-9F2600959D65',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','B4A9A3A8-8ED7-4609-9A17-1F2B9896262C')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('D274CA47-EB55-41D8-958F-9F2600959D65',1,1,1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','B4A9A3A8-8ED7-4609-9A17-1F2B9896262C')

/* Permisos para bandeja de entrada */
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('A5DB0235-240A-4CF3-B655-3D274A068D6E','F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,1,0) /*ADMIN*/
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('A5DB0235-240A-4CF3-B655-3D274A068D6E','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0) /*REG*/

INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('396EB53B-0236-4E50-81D9-9F260095A409',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','A5DB0235-240A-4CF3-B655-3D274A068D6E')
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('615267E5-30C3-427F-A1EE-9F260095A409',1,1,0,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC','A5DB0235-240A-4CF3-B655-3D274A068D6E')


/*SCHEMAS*/

/*METADATAS*/
INSERT INTO [schemas] ([code],[name],[entity],[dateCreated],[dateModified],[description],[hidden],[position],[isProtected])VALUES('captureData','<string default="es-ES"><value lang="es-ES">Datos captura</value><value lang="en-GB">Capture data</value></string>','document',GETUTCDATE(),GETUTCDATE(),NULL,0,1,1)
INSERT INTO [schemas] ([code],[name],[entity],[dateCreated],[dateModified],[description],[hidden],[position],[isProtected])VALUES('mailData','<string default="es-ES"><value lang="es-ES">Datos mail</value><value lang="en-GB">Mail data</value></string>','document',GETUTCDATE(),GETUTCDATE(),NULL,0,2,1)

INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId]) VALUES ('aa78dfd7-d166-4596-ba71-fe2748dae5ac',1)
INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId]) VALUES ('B3F19AE8-3C28-4016-9EB3-49B2AF199F42',2)


/* campos captura */
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('deviceCode','<string default="es-ES"><value lang="es-ES">Código dispositivo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,1,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*1*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('deviceName','<string default="es-ES"><value lang="es-ES">Nombre dispositivo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,2,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*2*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('deviceVersion','<string default="es-ES"><value lang="es-ES">Versión dispositivo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,3,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*3*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('transactionSignature','<string default="es-ES"><value lang="es-ES">Firma transacción</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,4,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*4*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('captureIp','<string default="es-ES"><value lang="es-ES">IP captura</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,5,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*5*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('captureMac','<string default="es-ES"><value lang="es-ES">MAC captura</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,6,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*6*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('captureDate','<string default="es-ES"><value lang="es-ES">Fecha</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,7,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())/*7*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('originalFormat','<string default="es-ES"><value lang="es-ES">Formato original</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,8,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*8*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('fileResolution','<string default="es-ES"><value lang="es-ES">Resolución fichero</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,9,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*9*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('digitalCert','<string default="es-ES"><value lang="es-ES">Certificado digital</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,10,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*10*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('copyrightAuthor','<string default="es-ES"><value lang="es-ES">Autor copyright</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,11,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*11*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('codeGenerator','<string default="es-ES"><value lang="es-ES">Generador de código</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,1,0,12,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*12*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryDate','<string default="es-ES"><value lang="es-ES">Fecha registro E/S</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,13,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())/*13*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryDevice','<string default="es-ES"><value lang="es-ES">Dispositivo del registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,14,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*14*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryAuthor','<string default="es-ES"><value lang="es-ES">Autor del registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,15,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*15*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('registryPreviousCode','<string default="es-ES"><value lang="es-ES">Código previo al registro</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,16,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*16*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('importId','<string default="es-ES"><value lang="es-ES">Código importación</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,17,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*17*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('copySourceId','<string default="es-ES"><value lang="es-ES">Origen de la copia</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',1,NULL,NULL,NULL,0,0,18,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*18*/


INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(1,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(2,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(3,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(4,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(5,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(6,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(7,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(8,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(9,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(10,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(11,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(12,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(13,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(14,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(15,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(16,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(17,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(18,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')



/*Campos email*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailFrom','<string default="es-ES"><value lang="es-ES">From</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,1,1,'Email',NULL,0,GETUTCDATE(),GETUTCDATE())/*19*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailTo','<string default="es-ES"><value lang="es-ES">To</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,1,2,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())/*20*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailCC','<string default="es-ES"><value lang="es-ES">Cc</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,0,0,3,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())/*21*/

INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailDate','<string default="es-ES"><value lang="es-ES">Fecha</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,4,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())/*22*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailSize','<string default="es-ES"><value lang="es-ES">Tamaño</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,5,'Int',NULL,0,GETUTCDATE(),GETUTCDATE())/*23*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailAllHeaders','<string default="es-ES"><value lang="es-ES">Cabeceras</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,10,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())/*24*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailMessageId','<string default="es-ES"><value lang="es-ES">Id correo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,7,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*25*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailContentType','<string default="es-ES"><value lang="es-ES">Content-Type</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,8,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*26*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailMimeVersion','<string default="es-ES"><value lang="es-ES">Mime version</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,9,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*27*/
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[dateCreated],[dateModified])VALUES('mailSourceFolder','<string default="es-ES"><value lang="es-ES">Carpeta origen</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',2,NULL,NULL,NULL,1,0,6,'String',NULL,0,GETUTCDATE(),GETUTCDATE())/*28*/


INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(19,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(20,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')

INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(21,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(22,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(23,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(24,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(25,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(26,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(27,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(28,'F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC')

/*Campos de la carpeta de organización*/
INSERT INTO [Schemas] ([code],[name],[entity],[description],[hidden],[isProtected],[position],[dateCreated],[dateModified])VALUES('relOrgData','<string default="es-ES"><value lang="es-ES">Organización Relacionada</value></string>','folder','',0,0,1,GETUTCDATE(),GETUTCDATE())

INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId])VALUES('07459F23-4F75-46A5-A1C4-640C6F3CA0F1',3)

/*RelatedOrganization by default*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Organization','relatedOrganization','<string default="es-ES"><value lang="es-ES">Organización</value></string>','<string default="es-ES" />','','','',0,0,0,1,3,NULL,0,GETUTCDATE(),GETUTCDATE())/*29*/
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(29,'1658FED5-EF2A-40CC-A322-29E170124793')
/* Correspondencia carpeta RootFolder con organización rootOrganization*/
INSERT INTO FieldValues VALUES ('rootOrganization', '29', 'B4A9A3A8-8ED7-4609-9A17-1F2B9896262C')

/*Campos del automatismo de carpeta*/
INSERT INTO [Schemas] ([code],[name],[entity],[description],[hidden],[isProtected],[position],[dateCreated],[dateModified])VALUES('folderData','<string default="es-ES"><value lang="es-ES">Automatismos de carpeta</value></string>','folder','',0,0,1,GETUTCDATE(),GETUTCDATE())

INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId])VALUES('07459F23-4F75-46A5-A1C4-640C6F3CA0F1',4)

INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','relatedDocumentType','<string default="es-ES"><value lang="es-ES">Tipo documental (mínimo) permitido</value></string>','<string default="es-ES" />','','','',0,0,0,1,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*30*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Boolean','isDocumentTypeFixed','<string default="es-ES"><value lang="es-ES">Sólo tipo documental indicado, sin hijos?</value></string>','<string default="es-ES" />','','','',0,0,0,2,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*31*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','relatedCaseFolderType','<string default="es-ES"><value lang="es-ES">Serie/ subserie (mínima) permitida</value></string>','<string default="es-ES" />','','','',0,0,0,3,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*32*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('Folder','defaultFolderPopupSelected','<string default="es-ES"><value lang="es-ES">Carpeta por defecto para cargar el popup de seleccion de carpetas (opcional)</value></string>','<string default="es-ES" />','','','',0,0,0,4,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*33*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','relatedDocumentMode','<string default="es-ES"><value lang="es-ES">Modo de alta por defecto de los documentos</value></string>','<string default="es-ES"><value lang="es-ES">Es el modo (entrada/ salida/ normal) con el que se crean por defecto los documentos en la carpeta. Si no existe, se toma el modo normal por defecto.</value></string>','','','',0,0,0,5,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*34*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','subFolderCreationType','<string default="es-ES"><value lang="es-ES">Tipo de automatismo de subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,6,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*35*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('List','subFolderCreationChildType','<string default="es-ES"><value lang="es-ES">Tipo de subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,7,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*36*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','subFolderCreationEntityType','<string default="es-ES"><value lang="es-ES">Código del tipo de entidad para las subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,8,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*37*/
INSERT INTO [Fields] ([type],[code],[name],[Description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[featured],[position],[schemaId],[masterListId],[showChildLists],[dateCreated],[dateModified])VALUES('String','subFolderCreationPrefix','<string default="es-ES"><value lang="es-ES">Prefijo para agregar al nombre de las subcarpetas</value></string>','<string default="es-ES" />','','','',0,0,0,9,4,NULL,0,GETUTCDATE(),GETUTCDATE())/*38*/
/*Valores del listado del metadato relatedDocumentMode 34*/
INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
     VALUES ('<string default="es-ES"><value lang="es-ES">NORMAL</value></string>',1,34,'field'),
			('<string default="es-ES"><value lang="es-ES">IN</value></string>',2,34,'field'),
			('<string default="es-ES"><value lang="es-ES">OUT</value></string>',3,34,'field')
/*FIN Valores listado*/
/*Valores del listado del metadato subFolderCreationType 35*/
INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
     VALUES ('<string default="es-ES"><value lang="es-ES">AAAA</value></string>',0,35,'field'),
			('<string default="es-ES"><value lang="es-ES">AAAA-MM</value></string>',1,35,'field'),
			('<string default="es-ES"><value lang="es-ES">AAAA-MM-1-NIVEL</value></string>',2,35,'field'),
			('<string default="es-ES"><value lang="es-ES">AAAA-MM-DD</value></string>',3,35,'field'),
			('<string default="es-ES"><value lang="es-ES">AAAA-DD</value></string>',4,35,'field')
/*FIN Valores listado*/
/*Valores del listado del metadato subFolderCreationChildType 36*/
INSERT INTO [dbo].[ListElements]([value],[position],[fieldId],[Type])
     VALUES ('<string default="es-ES"><value lang="es-ES">Carpetas</value></string>',0,36,'field'),
			('<string default="es-ES"><value lang="es-ES">Expedientes</value></string>',1,36,'field')			
/*FIN Valores listado*/

/*Permisos metadatos*/
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(30,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(31,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(32,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(33,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(34,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(35,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(36,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(37,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(38,'1658FED5-EF2A-40CC-A322-29E170124793')

/* Xml de configuración del Generador de códigos */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId],[HasCachedAcl])VALUES('0526D069-EFBB-46F3-A8CC-7FB117DD4FE6','Xml para generación de códigos','DocumentCodeConfiguration',GETUTCDATE(),GETUTCDATE(),'es-ES',null,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('0526D069-EFBB-46F3-A8CC-7FB117DD4FE6','XmlDocumentCodeConfiguration.xml','DocumentCodeConfiguration',NULL,'text/xml','762C4D02237A21ABB44A6E8CD2D26902D69BE880','Document',0,'XmlDocumentCodeConfiguration.xml')

/* Modulo de informes Schema y metadatos */
DECLARE @I INT;

INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'document', N'', 0, 0, 13, CAST(0x0000A0E7011CB974 AS DateTime), CAST(0x0000A0E7011CB974 AS DateTime), 0)

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Título</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7011E09C8 AS DateTime), CAST(0x0000A0E7011E09C8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E7011E1580 AS DateTime), CAST(0x0000A0E7011E1580 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Tipo documental</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7011E32CC AS DateTime), CAST(0x0000A0E7011E32CC AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E7011E83A8 AS DateTime), CAST(0x0000A0E7011E83A8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E7011E8E34 AS DateTime), CAST(0x0000A0E7011E8E34 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E7011EA220 AS DateTime), CAST(0x0000A0E7011EA220 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E7011EADD8 AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E7011EB60C AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E7011EC674 AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017F76CC AS DateTime), CAST(0x0000A102017FFA0C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED59B8 AS DateTime), CAST(0x0000A10E00ED59B8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E046D8 AS DateTime), CAST(0x0000A11700E046D8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A118014442F0 AS DateTime), CAST(0x0000A118014442F0 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A118014471D0 AS DateTime), CAST(0x0000A118014471D0 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.BarCode', N'<string default="es-ES"><value lang="es-ES">Código de barras</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 15, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Result', N'<string default="es-ES"><value lang="es-ES">Resultado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 16, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Workflow', N'<string default="es-ES"><value lang="es-ES">Workflow</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 17, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.RelatedDocs', N'<string default="es-ES"><value lang="es-ES">Documentos relacionados</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 18, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportBasicData.Comment', N'<string default="es-ES"><value lang="es-ES">Comentarios</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 19, @I, NULL, 0, CAST(0x0000A28F01495434 AS DateTime), CAST(0x0000A28F01495434 AS DateTime))

INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportCaseFolderBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'casefolder', N'', 0, 0, 4, CAST(0x0000A0E7011F4054 AS DateTime), CAST(0x0000A0E7011F4054 AS DateTime), 0)

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Titulo</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7011F4E64 AS DateTime), CAST(0x0000A0E7011F4E64 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E7011F5698 AS DateTime), CAST(0x0000A0E7011F5698 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Serie documental</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7011F6F34 AS DateTime), CAST(0x0000A0E7011F6F34 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E7011FBC8C AS DateTime), CAST(0x0000A0E7011FFD00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E7011F9CE8 AS DateTime), CAST(0x0000A0E7011FFD00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E7011FA3F0 AS DateTime), CAST(0x0000A0E7011FFAA8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E7011FD3FC AS DateTime), CAST(0x0000A0E7011FDE88 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E7011FEB6C AS DateTime), CAST(0x0000A0E7011FF01C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E7011FAD50 AS DateTime), CAST(0x0000A0E7011FF01C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017FB998 AS DateTime), CAST(0x0000A102017FB998 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED4E00 AS DateTime), CAST(0x0000A10E00ED4E00 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E04480 AS DateTime), CAST(0x0000A11700E04480 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A11801444674 AS DateTime), CAST(0x0000A11801444674 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A11801447428 AS DateTime), CAST(0x0000A11801447428 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.BarCode', N'<string default="es-ES"><value lang="es-ES">Código de barras</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 15, @I, NULL, 0, CAST(0x0000A28F014981E8 AS DateTime), CAST(0x0000A28F014981E8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Result', N'<string default="es-ES"><value lang="es-ES">Resultado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 16, @I, NULL, 0, CAST(0x0000A28F014981E8 AS DateTime), CAST(0x0000A28F014981E8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Workflow', N'<string default="es-ES"><value lang="es-ES">Workflow</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 17, @I, NULL, 0, CAST(0x0000A28F014981E8 AS DateTime), CAST(0x0000A28F014981E8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DocTypeCodesList', N'<string default="es-ES"><value lang="es-ES">Lista de tipos documentales</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra en la columna un listado de códigos de tipos documentales (sin repetición) separados por coma y ordenados alfabéticamente por código.</value></string>', N'', N'', N'', 0, 0, 0, 25, @I, NULL, 0, CAST(0x0000A3FD0158A9FC AS DateTime), CAST(0x0000A3FD0158A9FC AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.DownloadZip', N'<string default="es-ES"><value lang="es-ES">Descargar zip</value></string>', N'<string default="es-ES"><value lang="es-ES">Enlace para descargar el zip de los documentos.</value></string>', N'', N'', N'', 0, 0, 0, 26, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.RelatedDocs', N'<string default="es-ES"><value lang="es-ES">Expedientes relacionados</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra los expedientes relacionados</value></string>', N'', N'', N'', 0, 0, 0, 27, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportCaseFolderBasicData.Comment', N'<string default="es-ES"><value lang="es-ES">Comentarios</value></string>', N'<string default="es-ES"><value lang="es-ES">Muestra los comentarios del expediente</value></string>', N'', N'', N'', 0, 0, 0, 28, @I, NULL, 0, CAST(0x0000A40D0103CC98 AS DateTime), CAST(0x0000A40D0103CC98 AS DateTime))

INSERT [dbo].[Schemas] ( [code], [name], [entity], [description], [hidden], [isProtected], [position], [dateCreated], [dateModified], [showInForm]) VALUES ( N'AboxReportFolderBasicData', N'<string default="es-ES"><value lang="es-ES">Datos básicos</value></string>', N'folder', N'', 0, 0, 3, CAST(0x0000A0E70120447C AS DateTime), CAST(0x0000A0E70120447C AS DateTime), 0)

SELECT @I = MAX([id]) 
FROM [dbo].[Schemas]

INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Title', N'<string default="es-ES"><value lang="es-ES">Titulo</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 1, @I, NULL, 0, CAST(0x0000A0E7012054E4 AS DateTime), CAST(0x0000A0E7012054E4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Code', N'<string default="es-ES"><value lang="es-ES">Código</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 2, @I, NULL, 0, CAST(0x0000A0E701205E44 AS DateTime), CAST(0x0000A0E701205E44 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.EntityType', N'<string default="es-ES"><value lang="es-ES">Tipo de carpeta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 3, @I, NULL, 0, CAST(0x0000A0E7012067A4 AS DateTime), CAST(0x0000A0E7012067A4 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Author', N'<string default="es-ES"><value lang="es-ES">Autor</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 4, @I, NULL, 0, CAST(0x0000A0E701207104 AS DateTime), CAST(0x0000A0E701207104 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.DateCreated', N'<string default="es-ES"><value lang="es-ES">Fecha de alta</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 5, @I, NULL, 0, CAST(0x0000A0E701207DE8 AS DateTime), CAST(0x0000A0E701207DE8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.DateModified', N'<string default="es-ES"><value lang="es-ES">Fecha de modificación</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 6, @I, NULL, 0, CAST(0x0000A0E70120861C AS DateTime), CAST(0x0000A0E70120861C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.Parent', N'<string default="es-ES"><value lang="es-ES">Carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 7, @I, NULL, 0, CAST(0x0000A0E701209D8C AS DateTime), CAST(0x0000A0E701209D8C AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.WorkflowState', N'<string default="es-ES"><value lang="es-ES">Estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 8, @I, NULL, 0, CAST(0x0000A0E70120A818 AS DateTime), CAST(0x0000A0E70120A818 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.WorkflowStateDate', N'<string default="es-ES"><value lang="es-ES">Fecha de llegada del estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 9, @I, NULL, 0, CAST(0x0000A0E70120AF20 AS DateTime), CAST(0x0000A0E70120AF20 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.TimeInLastState', N'<string default="es-ES"><value lang="es-ES">Tiempo de permanecia en último estado</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 10, @I, NULL, 0, CAST(0x0000A102017F9C4C AS DateTime), CAST(0x0000A102017FCD84 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.HistoryStates', N'<string default="es-ES"><value lang="es-ES">Estados históricos</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 11, @I, NULL, 0, CAST(0x0000A10E00ED4BA8 AS DateTime), CAST(0x0000A10E00ED4BA8 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.ParentCaseFolder', N'<string default="es-ES"><value lang="es-ES">Expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 12, @I, NULL, 0, CAST(0x0000A11700E04354 AS DateTime), CAST(0x0000A11700E04354 AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.FolderCode', N'<string default="es-ES"><value lang="es-ES">Código de carpeta padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 13, @I, NULL, 0, CAST(0x0000A118014448CC AS DateTime), CAST(0x0000A118014448CC AS DateTime))
INSERT [dbo].[Fields] ( [type], [code], [name], [Description], [defaultValue], [minValue], [maxValue], [compulsory], [searchable], [featured], [position], [schemaId], [masterListId], [showChildLists], [dateCreated], [dateModified]) VALUES ( N'String', N'AboxReportFolderBasicData.CaseFolderCode', N'<string default="es-ES"><value lang="es-ES">Código de expediente padre</value></string>', N'<string default="es-ES" />', N'', N'', N'', 0, 0, 0, 14, @I, NULL, 0, CAST(0x0000A11801447680 AS DateTime), CAST(0x0000A11801447680 AS DateTime))

/* CONFIGURATION */
/* Para Administradores */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('846E0DC2-C1D3-4DF7-B58D-1CEC7AF82F0B','Document','SupportedDocumentExtensions','doc,docx,txt,rtf,htm,html,css,dot,eml,msg,zip,rar,arj,xls,xlsx,ppt,pptx,pps,vsd,pdf,rtf,xml,tif,jpg,jpeg,gif,png','String',1,0)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('8DEAA861-9E00-406D-BFD7-68099E988F60','Network','IndexFilesEver','0', 'Boolean',1, 0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4EFD0CDE-4E51-4490-94DC-531A53B2281C','Document','DocumentsCodeGenerator','CodeByDateGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('A95A8A7A-8C92-496D-AD08-F55C6E5F61F1','Document','CaseFoldersCodeGenerator','CodeByDateGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('D3C7C210-3B55-4946-B375-FAC2B0B3E347','Document','DocumentTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('73F1D1D3-FDED-4E9E-BFB3-EC2F56D2E351','Document','CaseFolderTypesCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9EAACDED-718A-43BC-AA7B-A5EA05E81FE8','Document','FoldersCodeGenerator','BasicCodeGenerator','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B929BDDE-9798-4886-BAC1-37A7716DCAA5','Document','WriteFolderNameInCreateZipFolder','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9154FA21-B705-4BEB-A071-05CDFAA33791','Document','OrderDocumentTypesByName','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('13C8109E-7683-48F3-B817-A83F2B245460','Network','FoldersPaginationSizes','10,20,50,100','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('23DBCBAF-1747-44ED-954B-352360FDFEDA','Network','FoldersPageSize','10','String',1,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5A1B079A-E5B6-407E-A922-02E98B94D13D','Document','ChangeDocTypeOnHolder','0','Boolean',0,1)

/* Para Partners */
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('0A0672F1-6507-40D3-A600-DFD8FF3DBFA3','Document','Versions','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('76BBC887-77BE-45F8-87B1-7A5458192DB8','Document','DocumentTypes','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5A7E6FDF-1FAC-49D0-8802-A4D1EE625FDE','Document','DocumentMetadata','1','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('204510C9-4763-4658-8D1F-3EC49BEF0105','Document','AutomaticFolders','1','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('37E87C75-4AAD-49DE-BFDF-C44441EB72AF','Document','Relations','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('27D2DDB1-7A90-46E5-8389-DF370A3611B1','Document','HasCaseFolderRelations','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('9A3F4489-CFB0-4727-B525-2DBC1A8C5100','Document','OldVersionsAreAvailable','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4A650DED-849F-447A-92FE-B065389F5ADD','Document','LockDocuments','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('139FB6B3-4372-4B48-8FCD-255AC6B364DD','Document','CaseFolders','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('8589DBB1-D11B-4232-8506-4B81B700A583','Document','IsDocumentRegistryEnabled','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4D27A841-9C36-403B-A2AC-7905C63E71A4','Document','DocumentWorkflow','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('065153AF-F8A3-42B9-A855-DF75043E4AFD','Document','CaseFolderWorkflow','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5A8A7AD8-040F-42B6-94F8-2322A6B92760','Document','Tasks','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('E6C5FAA8-9408-4C7F-A8F5-B9AA4DD9EEF8','Document','DocumentWebServices','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('C9B4A56F-2AB0-4F41-8472-211F161E70DE','Document','ImportAnnexesService','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('3EF24F8E-F04A-4A6A-BA00-46F50B5B2F96','Document','Records','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('6CA598E1-35EB-4198-BDA3-83DD023BF073','Document','PDFAVersion','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('60562C6C-BD96-4FB3-BAF1-1958AA3FAB03','Document','LockFolders','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('8E03D0A4-5B6F-403C-AA9B-CB4E7BE23E1A','Document','WebServiceEFactura','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('1C242808-1074-4CB4-972B-4D4420645CB2','Document','UserSignature','0','Boolean',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5A3DC235-67FB-4398-9033-625C3906A987','Document','FiscalClosureWorkflowId','2D01D74A-F56E-433B-9872-9CA200DB6F0B','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('4A4624DA-00BA-40C9-922B-A3E2495ABF35','Document','FiscalClosureDocumentState','Approved','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('F641052A-A2C8-4569-BAA1-EEFD65DABB6A','Document','FiscalClosureDocumentTransitionName','Archive','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('87629A43-DBBD-4255-83F1-0BEBEB98D2B7','Document','LastDocumentCode','','String',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('2CD37974-0733-4BE8-9D61-D6708FF4C8EC','Document','LastDocumentCodeDate','08/06/2010','Date',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('5E914FBD-2CF4-4FF3-9301-AE37EBB4FF87','Document','OrganizationFieldCode','relatedOrganization','String',0,0)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('A03C3451-4C90-44C4-B715-714EF0BF37A9','Document','NumSubfoldersOnBrowser','25','Int',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('55ED0862-BB02-4D7F-98FD-6A97006C0A13','Document','IsEnabledSeeMoreOnBrowser','0','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('95B41BD8-27A7-4B9C-9758-C547FE4CFA83','Document','HideFolderBrowserToRoles','__PAS__','String',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('B500E8DF-C707-4AB2-B5A1-DF7E71BEF284','Document','ShowDocumentRenderViewFormOptions','1','Boolean',0,1)
INSERT INTO [configuration] ([Id],[section],[keyWord],[value],[format],[admin],[partner])VALUES('BD8F606B-1BE3-461C-B95E-10BC6E03D328','Document','OrderHoldersListToCreateDocumentDate','0','Boolean',0,1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('657D8AED-A811-4B57-9F5A-C308A8C8B6D5','Document','MetadataCodeForDocsTransitions','','String',0,1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('705784D2-2A2F-44CD-9083-0B96A26E7D8A','Document','DocumentTypesListInDownloadZip','','String',1,0)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('45E8461D-BDEF-4969-BF8F-9E7D311A677C','Document','FolderCodeToUserFolders','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('E96505C2-0F92-4632-B29A-002E0E2393EE','Document','MetadataForCountPageAnnexSecondary','', 'String',0, 1)
INSERT INTO [Configuration] ([Id],[section],[keyword],[value],[format],[admin],[partner])VALUES('6E6655F9-5C15-4CAC-9218-38FEC1E035E8','Document','SuggestTitleContent','', 'Boolean',0, 1)

/* PERMISSIONS */

/* PAS */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','View','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','View','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','Notify','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','Download','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','View','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('897145AE-FF22-4777-A0EC-607ABBA64732',1,'Document','View','Explore')

/* TODOS */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','DocumentType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','CaseFolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','Explore')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('1658FED5-EF2A-40CC-A322-29E170124793',1,'Document','View','FolderType')

/* REG */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39',1,'Document','View','Home')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('911843F4-C638-4E86-A466-2D7B043AFC39',1,'Document','View','Task')

/* ADMIN */
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Lock','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Unlock','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Version','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','ConvertToRecord','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Notify','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Send','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Archive','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','ResetWorkflow','Document')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Download','Document')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Scheme')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','Scheme')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','Scheme')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','Scheme')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Explore')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Close','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Archive','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','AvoidClousure','Folder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Download','Folder')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','FiscalClosure','FiscalClosure')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','DocumentType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','DocumentType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','DocumentType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','DocumentType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','CaseFolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','CaseFolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','CaseFolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','CaseFolderType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','FolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','FolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','FolderType')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','FolderType')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','CaseFolderRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','CaseFolderRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','CaseFolderRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','CaseFolderRelation')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Close','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','AvoidClousure','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','ResetWorkflow','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Archive','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Download','CaseFolder')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Notify','CaseFolder')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','CaseFolderElement')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','CaseFolderElement')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','CaseFolderElement')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','CaseFolderElement')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','DocumentRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','DocumentRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','DocumentRelation')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','DocumentRelation')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','DocumentAnnex')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','DocumentAnnex')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','DocumentAnnex')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','DocumentAnnex')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','DocumentWorkflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','DocumentWorkflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','DocumentWorkflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','DocumentWorkflow')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','DocumentHistory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','DocumentHistory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','DocumentHistory')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','DocumentHistory')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Form')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','Form')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','Form')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','Form')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Workflow','New','Workflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Workflow','View','Workflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Workflow','Edit','Workflow')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Workflow','Delete','Workflow')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Keyword')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','New','Keyword')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Delete','Keyword')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Edit','Keyword')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','View','Tools')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Import','FileImporter')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','ToLabel','Tag')
INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Export','Tag')

INSERT INTO [PERMISSIONS] ([Role],[allow],[module],[action],[entity])VALUES('F0EFD0DF-B1CE-438C-829A-E9EE0FA88FFC',1,'Document','Report','PermissionReport')


/* TEMPLATES */
--/*Plantilla básica de listado de documentos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','Basic_List_Documents.html','form_634725891002175840',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','Basic_List_Documents.html','form_634725891002175840',NULL,'text/html','5BEE72CFBF40DD7EA7C1B83C628C480AEE178C78','Templates',4629,'957b6c2b-f64a-4af3-a08c-a9cd7cff5112_Basic_List_Documents.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('026a8768-1713-4b20-9562-a05100b128e4','tmp-019','Listado documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','List')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('f459c9d9-9af7-49f3-b48c-a05100b127f0','026a8768-1713-4b20-9562-a05100b128e4')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('f459c9d9-9af7-49f3-b48c-a05100b127f0','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('DC17B1BA-E699-4001-9194-42A32AED03D2',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','f459c9d9-9af7-49f3-b48c-a05100b127f0')


--/*Plantilla básica de detalle de listado de documentos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','Basic_DetailList_Documents.html','form_634725894334058995',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','Basic_DetailList_Documents.html','form_634725894334058995',NULL,'text/html','23D5713F6DBF1B8D10DD0E6DAD9641107A610105','Templates',1311,'e6f6f5ce-ab8f-4f8b-8d34-49068ff1d5b3_Basic_DetailList_Documents.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('7ca9e133-149c-4845-82e1-a05100b2af54','tmp-020','Detalle en listado de documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','ListSummary')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('6adde87d-ca07-4241-a7b8-a05100b2ae61','7ca9e133-149c-4845-82e1-a05100b2af54')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('6adde87d-ca07-4241-a7b8-a05100b2ae61','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('2ACF5C0B-CAB4-410E-9C43-61FC604FBD0D',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','6adde87d-ca07-4241-a7b8-a05100b2ae61')

--/*Plantilla básica de documentos*/
INSERT INTO [StaticContents] ([Id],[Name],[Code],[DateCreated],[DateModified],[NoInheritPermissions],[language],[parentId],[HasCachedAcl])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','Basic_Document_Template.html','form_634725933936061853',GETUTCDATE(),GETUTCDATE(),0,'es-ES',NULL,0)
INSERT INTO [FileContents] ([contentId],[Name],[Code],[Description],[MimeType],[Hash],[RepositoryName],[Size],[Path])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','Basic_Document_Template.html','form_634725933936061853',NULL,'text/html','C678E027CDA4D12085E80599869E7D7EC8073217','Templates',66,'a15d9c83-c1c8-468d-8e86-fff9dee79025_Basic_Document_Template.html')
INSERT INTO [Templates] ([Id],[Code],[Name],[DateCreated],[DateModified],[IsDefault],[Entity],[TemplateType])VALUES('2256d8b0-846a-4dfd-a5e2-a05100c4d0a8','tmp-021','Básica de documentos',GETUTCDATE(),GETUTCDATE(),1,'Document','Content')
INSERT INTO [FilesTemplates] ([fileId],[templateId]) VALUES ('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','2256d8b0-846a-4dfd-a5e2-a05100c4d0a8')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[ViewPermission],[EditPermission],[DeletePermission])VALUES('e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42','911843F4-C638-4E86-A466-2D7B043AFC39',1,0,0)
INSERT INTO [AclCacheEntries] ([Id],[ViewPermission],[EditPermission],[DeletePermission],[RoleId],[contentId])VALUES('524064CB-67EA-4372-AAF5-77E98977E2C9',1,0,0,'911843F4-C638-4E86-A466-2D7B043AFC39','e8fa38f6-1ad7-4aed-b5f7-a05100c4cf42')


/* Asignamos plantilla al tipo raíz de documentos */
update [EntityTypes] set TemplateId = '2256d8b0-846a-4dfd-a5e2-a05100c4d0a8' where id = 'aa78dfd7-d166-4596-ba71-fe2748dae5ac'

/*Añadimos la plantilla básica de resumen del listado al tipo genérico*/
UPDATE [EntityTypes] SET ListSummaryTemplateId='7ca9e133-149c-4845-82e1-a05100b2af54' WHERE id='aa78dfd7-d166-4596-ba71-fe2748dae5ac'

/* Entradas de menú para Informes */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('6BE07C4F-6FC7-4387-A459-A22919F734B3','Action','<string default="es-ES"><value lang="es-ES">Informes</value><value lang="en-GB">Reports</value></string>',1,8,'module=document','5B717702-D86F-4070-91C0-34481573127A',NULL,'StaticContentLog','List','Core','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('3252DDC7-C630-4DEE-8906-140DB7CD6544','Action','<string default="es-ES"><value lang="es-ES">Estadísticas</value><value lang="en-GB">Statistics</value></string>',1,1,'module=document','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'StaticContentLog','List','Core','Internal')
INSERT INTO [MenuEntry] ([id],[entryType],[name],[active],[position],[parameters],[target],[parentId],[controllerName],[actionName],[module],[url],[linkType])VALUES('B6FD9D84-2061-4890-9245-9D7B009F396F','Action','<string default="es-ES"><value lang="es-ES">Permisos</value><value lang="en-GB">Permissions</value><value lang="fr-fr">Permissions</value><value lang="de-de">Permissions</value></string>',0,2,'','','6BE07C4F-6FC7-4387-A459-A22919F734B3','PermissionReport','SelectEntity','Document','','Internal')
/*INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('74C25017-48C1-411A-803C-5EC743538FF7','Action','<string default="es-ES"><value lang="es-ES">Indicadores de carga</value><value lang="en-GB">System load</value></string>',0,2,NULL,'4F0701A0-06AB-4A83-87C4-123432A0FA47',NULL,'','','Document')*/

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('6BE07C4F-6FC7-4387-A459-A22919F734B3','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('3252DDC7-C630-4DEE-8906-140DB7CD6544','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([MenuEntryId],[RoleId])VALUES('B6FD9D84-2061-4890-9245-9D7B009F396F','1658FED5-EF2A-40CC-A322-29E170124793')
/*INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('74C25017-48C1-411A-803C-5EC743538FF7','1658FED5-EF2A-40CC-A322-29E170124793')*/

INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('70E783B1-2669-4D96-959A-C29DA0AA1EF9','Action','<string default="es-ES"><value lang="es-ES">Categorías</value><value lang="en-GB">Categories</value></string>',1,1,'','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'AboxReportCategories','List','AboxReport','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('91D3BFCF-8006-4E64-AC84-59FF7D2376A7','Action','<string default="es-ES"><value lang="es-ES">Listado de informes</value><value lang="en-GB">Report List</value></string>',1,2,'','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'AboxReports','List','AboxReport','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('5CF4D5A2-65A5-4329-A0C9-C7909087A8BA','Action','<string default="es-ES"><value lang="es-ES">Nuevo informe</value><value lang="en-GB">New report</value></string>',1,3,'','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'AboxReports','New','AboxReport','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('1428AF59-9140-40DF-BDE4-FDB8EDFED3E4','Action','<string default="es-ES"><value lang="es-ES">Tipos de informes</value><value lang="en-GB">Report types</value></string>',1,4,'','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'AboxReportTypes','List','AboxReport','Internal')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module],[linkType])VALUES('F251F4B8-E0EB-4979-BB73-C18CBAE14A5D','Action','<string default="es-ES"><value lang="es-ES">Nuevo tipo de informe</value><value lang="en-GB">New report type</value></string>',1,5,'','6BE07C4F-6FC7-4387-A459-A22919F734B3',NULL,'AboxReportTypes','New','AboxReport','Internal')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('70E783B1-2669-4D96-959A-C29DA0AA1EF9','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('91D3BFCF-8006-4E64-AC84-59FF7D2376A7','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('5CF4D5A2-65A5-4329-A0C9-C7909087A8BA','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('1428AF59-9140-40DF-BDE4-FDB8EDFED3E4','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('F251F4B8-E0EB-4979-BB73-C18CBAE14A5D','1658FED5-EF2A-40CC-A322-29E170124793')

