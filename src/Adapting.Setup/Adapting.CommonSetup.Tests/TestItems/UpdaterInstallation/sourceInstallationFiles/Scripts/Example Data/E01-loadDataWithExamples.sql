/* Añadimos el servicio de correo de apating*/

UPDATE [configuration] set value='tierra.adapting.local' WHERE id='C0107B69-DC73-4301-8849-2B40327E3C12' /* WebServer */
UPDATE [configuration] set value='0' WHERE id='5FDE21AE-0A3F-4A70-8C9E-767C41E667A9' /* IsAuthenticated */

UPDATE [configuration] set value='dev@adapting.com' WHERE id='2045B69B-BC4C-47C9-A8F0-6D9C6D15769E' /* MailWebMaster */
UPDATE [configuration] set value='dev@adapting.com' WHERE id='B2453F4A-3580-4E89-B1B3-50E9BFB2962C' /* MailSupport */
UPDATE [configuration] set value='dev@adapting.com' WHERE id='BB3C94DF-5A38-497D-B1C7-B8AE8407CBBC' /* MailContact */
UPDATE [configuration] set value='dev@adapting.com' WHERE id='0F915B06-2FEC-44E5-ABD5-C0765680B65B' /* MailNewsletter */
UPDATE [configuration] set value='dev@adapting.com' WHERE id='C68181EF-BE8C-4CFA-8B97-11E117A4C584' /* MailMailing */ 
UPDATE [configuration] set value='dev@adapting.com' WHERE id='2B00645D-1112-49A5-A4DF-30B7E3F1613C' /* MailPartner */




/* MenuEntry */
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('7BC81FFA-EE62-4941-A971-94E69C7A8DEB','Action','<string default="es-ES"><value lang="es-ES">Internos</value><value lang="en-GB">Internal</value><value lang="de-de">Interne</value></string>',1,2,'userType=ad05bd15-e730-42b0-be69-b82776facf51','CEE5B2DE-E119-46AE-AC81-8B65FE1EC230',NULL,'Users','List','Network')
INSERT INTO [menuentry] ([id],[entryType],[name],[active],[position],[parameters],[parentId],[url],[controllerName],[actionName],[module])VALUES('50B4BE61-E759-4F6A-99CF-BB94330B6DFB','Action','<string default="es-ES"><value lang="es-ES">Externos</value><value lang="en-GB">External</value><value lang="de-de">Externe</value></string>',1,3,'userType=650cb3ae-8c76-43b1-81a0-ee5ca7e8848d','CEE5B2DE-E119-46AE-AC81-8B65FE1EC230',NULL,'Users','List','Network')

INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('7BC81FFA-EE62-4941-A971-94E69C7A8DEB','1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [MenuEntryViewRoles] ([menuEntryId],[roleId])VALUES('50B4BE61-E759-4F6A-99CF-BB94330B6DFB','1658FED5-EF2A-40CC-A322-29E170124793')



/* ROLES */
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902','Administrativo','ADV',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('4FAB4B2C-5BD8-4145-BF75-0D39CF751261','Becario','BEC',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('032F4644-C2B2-4B21-9282-5427FB1EF6DE','Comercial','COM',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('745F89E6-DB95-4AD1-A1C9-C14275DEF08B','Director','DIR',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('EF9A3489-6C67-478A-B70F-6228522BD084','Gerente','GER',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E','Responsable de área','RES',NULL,0,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [roles] ([id],[name],[code],[description],[hidden],[protected],[dateCreated],[dateModified])VALUES('A8004E0F-6954-4AF1-9DC0-07483FDE9516','Mecánico','MEC',NULL,0,0,GETUTCDATE(),GETUTCDATE())


/* ENTITYTYPES */
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[passive],[isProtected])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','user','<string default="es-ES"><value lang="es-ES">Internos</value><value lang="en-GB">Internal</value></string>','INT',0,GETUTCDATE(),GETUTCDATE(),'',null, 0,0)
INSERT INTO [entitytypes] ([id],[type],[name],[code],[isLocked],[dateCreated],[dateModified],[description],[parentId],[passive],[isProtected])VALUES('650cb3ae-8c76-43b1-81a0-ee5ca7e8848d','user','<string default="es-ES"><value lang="es-ES">Externo</value><value lang="en-GB">External</value></string>','EXT',0,GETUTCDATE(),GETUTCDATE(),'',null, 0,0)


/* USERCONTENTS */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('7C526BF5-A6CB-4B90-9C28-9B9100D376D4','user',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('4F3C223D-CB8F-4227-99C9-9B9100D376D9','jlopez',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('047AA8F5-33D5-45C4-9209-9B9100D376D9','psoler',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('4E3E1F4D-E83A-4526-8700-9B9100D376D9','jramos',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('52C23D1C-FF38-4B94-A572-9B9100D376DE','lvidal',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('389E85F7-C370-418E-A9DE-9B9100D376DE','user disabled',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('359B6923-E440-4B41-97F9-DA1AC4B678AE','amoreno',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('4655B69E-D398-43DE-8A5F-4FB0F7F56D59','drodriguez',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('F188A85D-D433-4F7D-8347-DA78C10AB783','mferreira',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('B1610CBC-906A-441D-BE33-8EF9000FAB23','jgomez',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('80C70F7D-930E-4015-BCEF-8D8C9119B373','lpuchal',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('2DC5687F-02FE-40B8-9564-64BCAB7DECF2','rnavarro',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('EDF70DAF-0687-4A4D-A6AC-27C837894011','amartinez',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('42451182-C5CA-457A-A63F-9E35739FF463','mrodriguez',GETUTCDATE(),GETUTCDATE(),NULL)


/* USERS */
/* userphoto */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('6D0E4045-1422-46C4-B240-F639C415630B','usuariox.gif','userx',GETUTCDATE(),GETUTCDATE(),'es-ES',NULL)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('6D0E4045-1422-46C4-B240-F639C415630B','usuariox.gif','usuariox.gif',NULL,'image/jpeg',100,'usuariox.gif','Network')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('6D0E4045-1422-46C4-B240-F639C415630B','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')


INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('D5B81F8B-927E-4AD4-8A52-5D3FD3855F37','user','','user','FxEMymxwjiITZrhDsEUQHWD98Pc=','IgUHI7FbKGA=','user@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','7C526BF5-A6CB-4B90-9C28-9B9100D376D4','es-ES','user', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('7CD54DED-68B2-43AF-AD70-C2ADD6F56C46','Jose','López','jlopez','1Iw7D1walBABRYIYCXaKFRAQUr0=','uqC64MfS+UU=','j.lopez@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','4F3C223D-CB8F-4227-99C9-9B9100D376D9','es-ES','López, Jose', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('DE76E7CD-80DD-4D36-A362-48F92DFF39FE','Pedro','Soler','psoler','jhDrKoRWqNS4gRCuh3yf+1aeLVY=','KHGZryxgYAk=','p.soler@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','047AA8F5-33D5-45C4-9209-9B9100D376D9','es-ES','Soler, Pedro', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('72665DAE-D19C-4491-BB1C-E24AA622AF9B','Javi','Ramos','jramos','/Zmv9sfdhy24etnEzRAQehTBiNY=','EXlY6ngQWQs=','j.ramos@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','4E3E1F4D-E83A-4526-8700-9B9100D376D9','es-ES','Ramos, Javi', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('8FA95D45-B1CA-435F-AEA2-94E812662323','Lucas','Vidal','lvidal','nPyrrQafA5pnE1j3N4HpcXTwNnE=','R/VPvZqFurA=','l.vidal@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','52C23D1C-FF38-4B94-A572-9B9100D376DE','es-ES','Vidal, Lucas', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('E887BB0A-9342-4B7D-ADDD-23684B715508','Jesus','García','user disabled','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','j.garcia@adapting.com',0,0,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','389E85F7-C370-418E-A9DE-9B9100D376DE','es-ES','García, Jesus', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('27A5F1BA-05E4-44FB-94F1-572B6C368099','Antonio','Moreno','amoreno','qrp+ZWYYTQYUNmXVR/DQoC3+hwk=','g6IDVMQCXzI=','a.moreno@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','359B6923-E440-4B41-97F9-DA1AC4B678AE','es-ES','Moreno, Antonio', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('3428E0F1-4D89-4E71-9FB3-1CAD4CA1641A','David','Rodríguez','drodriguez','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','d.rodriguez@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','4655B69E-D398-43DE-8A5F-4FB0F7F56D59','es-ES','Rodríguez, David', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('D21DB598-8A72-461C-8E4A-6D5A9E58D449','María','Ferreira','mferreira','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','m.ferreira@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','F188A85D-D433-4F7D-8347-DA78C10AB783','es-ES','Ferreira, María', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('C94D03AD-5407-4DED-8C44-197C7D9CFD0D','Jaime','Gómez','jgomez','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','j.gomez@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','B1610CBC-906A-441D-BE33-8EF9000FAB23','es-ES','Gómez, Jaime', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('FFB4815C-A6C8-4CA3-A434-669B365C4F68','Lorenzo','Puchal','lpuchal','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','l.puchal@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','80C70F7D-930E-4015-BCEF-8D8C9119B373','es-ES','Puchal, Lorenzo', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('9A3477B9-963C-49DE-AC30-B8CD6DE1E256','Raquel','Navarro','rnavarro','VdIa8IBePeeXpJo0z/uHq+inV/M=','g6IDVMQCXzI=','r.navarro@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','2DC5687F-02FE-40B8-9564-64BCAB7DECF2','es-ES','Navarro, Raquel', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('26CDB224-F48D-44DB-9F48-8145F084AC1B','Aurora','Martínez','amartinez','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','a.martinez@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','EDF70DAF-0687-4A4D-A6AC-27C837894011','es-ES','Martínez, Aurora', 1,0)
INSERT INTO [users] ([id],[firstName],[lastName],[username],[password],[salt],[email],[hidden],[enabled],[photo],[dateCreated],[dateModified],[lastLogOnDate],[logOnExpirationDate],[userTypeId],[contentId],[defaultLanguage],[FullName],[allowMailing],[isProtected])VALUES('F5FD6897-09D8-4F39-8CB0-1A4A11B693E9','Mario','Rodríguez','mrodriguez','RWZ866SCqmKSlGT/5SCLDK16OL8=','g6IDVMQCXzI=','m.rodriguez@adapting.com',0,1,NULL,GETUTCDATE(),GETUTCDATE(),NULL,NULL,'ad05bd15-e730-42b0-be69-b82776facf51','42451182-C5CA-457A-A63F-9E35739FF463','es-ES','Rodríguez, Mario', 1,0)


INSERT INTO [usercontents] ([userContentId])VALUES('7C526BF5-A6CB-4B90-9C28-9B9100D376D4')
INSERT INTO [usercontents] ([userContentId])VALUES('4E3E1F4D-E83A-4526-8700-9B9100D376D9')
INSERT INTO [usercontents] ([userContentId])VALUES('047AA8F5-33D5-45C4-9209-9B9100D376D9')
INSERT INTO [usercontents] ([userContentId])VALUES('4F3C223D-CB8F-4227-99C9-9B9100D376D9')
INSERT INTO [usercontents] ([userContentId])VALUES('52C23D1C-FF38-4B94-A572-9B9100D376DE')
INSERT INTO [usercontents] ([userContentId])VALUES('389E85F7-C370-418E-A9DE-9B9100D376DE')
INSERT INTO [usercontents] ([userContentId])VALUES('359B6923-E440-4B41-97F9-DA1AC4B678AE')
INSERT INTO [usercontents] ([userContentId])VALUES('4655B69E-D398-43DE-8A5F-4FB0F7F56D59')
INSERT INTO [usercontents] ([userContentId])VALUES('F188A85D-D433-4F7D-8347-DA78C10AB783')
INSERT INTO [usercontents] ([userContentId])VALUES('B1610CBC-906A-441D-BE33-8EF9000FAB23')
INSERT INTO [usercontents] ([userContentId])VALUES('80C70F7D-930E-4015-BCEF-8D8C9119B373')
INSERT INTO [usercontents] ([userContentId])VALUES('2DC5687F-02FE-40B8-9564-64BCAB7DECF2')
INSERT INTO [usercontents] ([userContentId])VALUES('EDF70DAF-0687-4A4D-A6AC-27C837894011')
INSERT INTO [usercontents] ([userContentId])VALUES('42451182-C5CA-457A-A63F-9E35739FF463')

/* ROLESUSERS */
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('7CD54DED-68B2-43AF-AD70-C2ADD6F56C46','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('DE76E7CD-80DD-4D36-A362-48F92DFF39FE','032F4644-C2B2-4B21-9282-5427FB1EF6DE')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('DE76E7CD-80DD-4D36-A362-48F92DFF39FE','4FAB4B2C-5BD8-4145-BF75-0D39CF751261')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('DE76E7CD-80DD-4D36-A362-48F92DFF39FE','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('72665DAE-D19C-4491-BB1C-E24AA622AF9B','4FAB4B2C-5BD8-4145-BF75-0D39CF751261')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('8FA95D45-B1CA-435F-AEA2-94E812662323','4FAB4B2C-5BD8-4145-BF75-0D39CF751261')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('8FA95D45-B1CA-435F-AEA2-94E812662323','032F4644-C2B2-4B21-9282-5427FB1EF6DE')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('27A5F1BA-05E4-44FB-94F1-572B6C368099','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('3428E0F1-4D89-4E71-9FB3-1CAD4CA1641A','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('D21DB598-8A72-461C-8E4A-6D5A9E58D449','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('C94D03AD-5407-4DED-8C44-197C7D9CFD0D','CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('FFB4815C-A6C8-4CA3-A434-669B365C4F68','CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('FFB4815C-A6C8-4CA3-A434-669B365C4F68','A8004E0F-6954-4AF1-9DC0-07483FDE9516')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('9A3477B9-963C-49DE-AC30-B8CD6DE1E256','4FAB4B2C-5BD8-4145-BF75-0D39CF751261')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('26CDB224-F48D-44DB-9F48-8145F084AC1B','032F4644-C2B2-4B21-9282-5427FB1EF6DE')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('26CDB224-F48D-44DB-9F48-8145F084AC1B','CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E')
INSERT INTO [rolesusers] ([userId],[roleId])VALUES('F5FD6897-09D8-4F39-8CB0-1A4A11B693E9','CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E')


/* ROLESUSERTYPES */
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','07F36EAB-BB7E-4D2E-B20F-A13B8C2B2902')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','4FAB4B2C-5BD8-4145-BF75-0D39CF751261')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','032F4644-C2B2-4B21-9282-5427FB1EF6DE')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','745F89E6-DB95-4AD1-A1C9-C14275DEF08B')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','EF9A3489-6C67-478A-B70F-6228522BD084')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','CEFEE9B9-3679-40F5-A402-D31D6ECE7D9E')
INSERT INTO [rolesusertypes] ([userTypeId],[roleId])VALUES('ad05bd15-e730-42b0-be69-b82776facf51','A8004E0F-6954-4AF1-9DC0-07483FDE9516')


/* ORGANIZATIONCONTENTS */
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('BFC06C26-33CA-4465-8166-9B9100D376C2','org1',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('6EE37CA3-470A-43F0-9240-9B9100D376CB','org2',GETUTCDATE(),GETUTCDATE(),NULL)
INSERT INTO [STATICCONTENTS] ([id],[code],[dateCreated],[dateModified],[parentId])VALUES('96D9AAD3-60FC-4237-BC42-9B9100D376CB','org3',GETUTCDATE(),GETUTCDATE(),NULL)


INSERT INTO [organizationCONTENTs] ([organizationContentId])VALUES('BFC06C26-33CA-4465-8166-9B9100D376C2')
INSERT INTO [organizationCONTENTs] ([organizationContentId])VALUES('6EE37CA3-470A-43F0-9240-9B9100D376CB')
INSERT INTO [organizationCONTENTs] ([organizationContentId])VALUES('96D9AAD3-60FC-4237-BC42-9B9100D376CB')


/* ORGANIZATIONS */
INSERT INTO [organizations] ([id],[name],[description],[Code],[dateCreated],[dateModified],[idOrganizationType],[contentId],[parentId])VALUES('72A7B2D0-6EA0-45BA-8D29-83D4E193101B','Organización 1',NULL,'org1',GETUTCDATE(),GETUTCDATE(),'40c504bc-220e-4d17-b1af-a3b31a2605ce','BFC06C26-33CA-4465-8166-9B9100D376C2','103D09DE-CC6D-42E0-BA7A-9E2F377F4896')
INSERT INTO [organizations] ([id],[name],[description],[Code],[dateCreated],[dateModified],[idOrganizationType],[contentId],[parentId])VALUES('CC671D03-BC14-4A06-AD46-E0A4E02C2D58','Organización 2',NULL,'org2',GETUTCDATE(),GETUTCDATE(),'40c504bc-220e-4d17-b1af-a3b31a2605ce','6EE37CA3-470A-43F0-9240-9B9100D376CB','103D09DE-CC6D-42E0-BA7A-9E2F377F4896')
INSERT INTO [organizations] ([id],[name],[description],[Code],[dateCreated],[dateModified],[idOrganizationType],[contentId],[parentId])VALUES('D583487E-1339-4357-B95C-2AC1B2729B01','Organización 3',NULL,'org3',GETUTCDATE(),GETUTCDATE(),'40c504bc-220e-4d17-b1af-a3b31a2605ce','96D9AAD3-60FC-4237-BC42-9B9100D376CB','103D09DE-CC6D-42E0-BA7A-9E2F377F4896')


/* USERSORGANIZATIONS */
INSERT INTO [usersorganizations] ([organizationId],[userId])VALUES('72A7B2D0-6EA0-45BA-8D29-83D4E193101B','7CD54DED-68B2-43AF-AD70-C2ADD6F56C46')
INSERT INTO [usersorganizations] ([organizationId],[userId])VALUES('CC671D03-BC14-4A06-AD46-E0A4E02C2D58','7CD54DED-68B2-43AF-AD70-C2ADD6F56C46')
INSERT INTO [usersorganizations] ([organizationId],[userId])VALUES('72A7B2D0-6EA0-45BA-8D29-83D4E193101B','DE76E7CD-80DD-4D36-A362-48F92DFF39FE')
INSERT INTO [usersorganizations] ([organizationId],[userId])VALUES('D583487E-1339-4357-B95C-2AC1B2729B01','72665DAE-D19C-4491-BB1C-E24AA622AF9B')
INSERT INTO [usersorganizations] ([organizationId],[userId])VALUES('D583487E-1339-4357-B95C-2AC1B2729B01','8FA95D45-B1CA-435F-AEA2-94E812662323')


/* MASTERLISTS */
INSERT INTO [MasterLists] ([id],[code],[name],[isProtected],[dateCreated],[dateModified])VALUES('B8466BBF-83B0-46BB-BF23-3721A01844D6','Harbours','Puertos deportivos',0,GETUTCDATE(),GETUTCDATE())

/* MASTERLISTSELEMENTS */
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('P01','<string default="es-ES"><value lang="es-ES">Puerto Valencia</value><value lang="en-GB">Puerto Valencia</value></string>',NULL,'B8466BBF-83B0-46BB-BF23-3721A01844D6',1)
INSERT INTO [MasterListElements] ([reference],[value],[childMasterId],[masterId],[position])VALUES('P02','<string default="es-ES"><value lang="es-ES">Puerto Port Saplaya</value><value lang="en-GB">Port Saplaya</value></string>',NULL,'B8466BBF-83B0-46BB-BF23-3721A01844D6',2)


/* SCHEMAS */
/*Users*/
INSERT INTO [schemas] ([code],[name],[entity],[dateCreated],[dateModified],[description],[hidden],[position])VALUES('01','<string default="es-ES"><value lang="es-ES">Campos variables usuario interno</value><value lang="en-GB">Variable fields internal user</value></string>','user',GETUTCDATE(),GETUTCDATE(),NULL,0,1)
INSERT INTO [schemas] ([code],[name],[entity],[dateCreated],[dateModified],[description],[hidden],[position])VALUES('02','<string default="es-ES"><value lang="es-ES">Campos contacto</value><value lang="en-GB">Contact</value></string>','user',GETUTCDATE(),GETUTCDATE(),NULL,0,2)

/*Organizations*/
INSERT INTO [schemas] ([code],[name],[entity],[dateCreated],[dateModified],[description],[hidden],[position])VALUES('03','<string default="es-ES"><value lang="es-ES">Datos de facturación</value><value lang="en-GB">Datos de facturación</value></string>','organization',GETUTCDATE(),GETUTCDATE(),NULL,0,1)

/* ENTITYTYPESSCHEMAS */
INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId]) VALUES ('ad05bd15-e730-42b0-be69-b82776facf51',4)
INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId]) VALUES ('ad05bd15-e730-42b0-be69-b82776facf51',5)
INSERT INTO [EntityTypesSchemas] ([EntityTypeBaseId],[SchemaId]) VALUES ('40c504bc-220e-4d17-b1af-a3b31a2605ce',6)

/* FIELD */
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.01','<string default="es-ES"><value lang="es-ES">Campo texto</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,1,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.02','<string default="es-ES"><value lang="es-ES">Campo memo</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,2,'Memo',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.03','<string default="es-ES"><value lang="es-ES">Campo entero</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,3,'Int',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.04','<string default="es-ES"><value lang="es-ES">Campo decimal</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,4,'Decimal',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.05','<string default="es-ES"><value lang="es-ES">Campo fecha</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,5,'Date',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.06','<string default="es-ES"><value lang="es-ES">Campo boleano</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,6,'Boolean',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.07','<string default="es-ES"><value lang="es-ES">Campo lista</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,7,'List',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.08','<string default="es-ES"><value lang="es-ES">Campo email</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,8,'Email',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.09','<string default="es-ES"><value lang="es-ES">Campo url</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,9,'Url',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.10','<string default="es-ES"><value lang="es-ES">Campo imagen</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,10,'Image',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.11','<string default="es-ES"><value lang="es-ES">Campo descargable</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,11,'File',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.12','<string default="es-ES"><value lang="es-ES">Campo lista maestra</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,12,'MasterList','80683AAF-8519-474A-A8C6-DBDBF94FEDD4',0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.13','<string default="es-ES"><value lang="es-ES">Campo NIF</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,13,'Nif',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.14','<string default="es-ES"><value lang="es-ES">Campo moneda</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,NULL,0,0,14,'Currency',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.15','<string default="es-ES"><value lang="es-ES">Campo tabla</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,NULL,NULL,'Nº Pedido;12;15#Pedido;12;15#Descripción 1;12;50#Descripción 2;12;50#Descripción 3;12;50#Unidad;6;10#Fecha;9;10#Tipo IVA 1;5;5#Tipo IVA 2;5;5#Tipo IVA 3;5;5#Tipo IVA 4;5;5#Importe 1;7;15#Importe 2;7;15#Importe 3;7;15#Importe 4;7;15#Total;8;15',0,0,15,'Table',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('01.16','<string default="es-ES"><value lang="es-ES">Campo video</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',4,100,150,NULL,0,0,16,'Video',NULL,0,GETUTCDATE(),GETUTCDATE())

INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.01','<string default="es-ES"><value lang="es-ES">Província</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,1,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.02','<string default="es-ES"><value lang="es-ES">Población</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,2,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.03','<string default="es-ES"><value lang="es-ES">Dirección</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,3,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.04','<string default="es-ES"><value lang="es-ES">Teléfono habitual</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,4,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.05','<string default="es-ES"><value lang="es-ES">Teléfono secundario</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,5,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.06','<string default="es-ES"><value lang="es-ES">Fax</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,6,'String',NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([code],[name],[description],[schemaId],[minValue],[maxValue],[defaultValue],[compulsory],[searchable],[position],[type],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('02.07','<string default="es-ES"><value lang="es-ES">Web</value></string>','<string default="es-ES"><value lang="es-ES"></value></string>',5,NULL,NULL,NULL,0,0,7,'Url',NULL,0,GETUTCDATE(),GETUTCDATE())


INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('String','17.01','<string default="es-ES"><value lang="es-ES">Nombre / Razón Social</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','','','',0,0,1,6,NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('String','17.02','<string default="es-ES"><value lang="es-ES">CIF/NIF/DNI</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','','','',0,0,2,6,NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('String','17.03','<string default="es-ES"><value lang="es-ES">Dirección </value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','','','',0,0,3,6,NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('String','17.04','<string default="es-ES"><value lang="es-ES">Localidad</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','','','',0,0,4,6,NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('String','17.05','<string default="es-ES"><value lang="es-ES">Código postal</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','','','',0,0,5,6,NULL,0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('MasterList','17.06','<string default="es-ES"><value lang="es-ES">País</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','',NULL,NULL,0,0,6,6,'80683AAF-8519-474A-A8C6-DBDBF94FEDD4',0,GETUTCDATE(),GETUTCDATE())
INSERT INTO [fields] ([type],[code],[name],[description],[defaultValue],[minValue],[maxValue],[compulsory],[searchable],[position],[schemaId],[masterListId],[ShowChildLists],[DateCreated],[DateModified])VALUES('MasterList','17.07','<string default="es-ES"><value lang="es-ES">Provincia</value><value lang="en-US"></value><value lang="en-GB"></value><value lang="fr"></value></string>','<string default="es-ES"><value lang="es-ES"></value></string>','',NULL,NULL,0,0,7,6,NULL,0,GETUTCDATE(),GETUTCDATE())

/* FIELDROLES */
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(30,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(31,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(32,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(33,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(34,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(35,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(36,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(37,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(38,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(39,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(40,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(41,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(42,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(43,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(44,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(45,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(46,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(47,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(48,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(49,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(50,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(51,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(52,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(53,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(54,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(55,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldViewRoles] ([fieldId],[roleId])VALUES(56,'1658FED5-EF2A-40CC-A322-29E170124793')

INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(30,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(31,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(32,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(33,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(34,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(35,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(36,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(37,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(38,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(39,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(40,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(41,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(42,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(43,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(44,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(45,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(46,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(47,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(48,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(49,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(50,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(51,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(52,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(53,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(54,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(55,'1658FED5-EF2A-40CC-A322-29E170124793')
INSERT INTO [FieldEditRoles] ([fieldId],[roleId])VALUES(56,'1658FED5-EF2A-40CC-A322-29E170124793')

/* LISTELEMENTS */
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 1</value><value lang="en-GB">valor 1</value></string>',1,30)
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 2</value><value lang="en-GB">valor 2</value></string>',2,30)
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 3</value><value lang="en-GB">valor 3</value></string>',3,30)
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 4</value><value lang="en-GB">valor 4</value></string>',4,30)
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 5</value><value lang="en-GB">valor 5</value></string>',5,30)
INSERT INTO [listelements] ([value],[position],[fieldId])VALUES('<string default="es-ES"><value lang="es-ES">valor 6</value><value lang="en-GB">valor 6</value></string>',6,30)


/* TEMPLATES */
INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('c4abf431-f4dc-41ad-bd75-9d1e0097ab73','formulario.docx','formulario.docx',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('c4abf431-f4dc-41ad-bd75-9d1e0097ab73','formulario.docx','formulario.docx',NULL,'application/vnd.openxmlformats-officedocument.wordprocessingml.document',93385,'baa7bc3f-9536-431a-8281-b82bbf6605bf_formulario.docx','Templates')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[TemplateFile],[TemplateType])VALUES('e7e82af5-48a7-4a06-8c5c-9d1e0097ab77','Plantilla fútbol',GETUTCDATE(),GETUTCDATE(),'c4abf431-f4dc-41ad-bd75-9d1e0097ab73','Form')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('c4abf431-f4dc-41ad-bd75-9d1e0097ab73','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')

INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('527e0536-2ccd-41ef-a991-9d1e0099ae11','plantillaexcel.xlsx','plantillaexcel.xlsx',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('527e0536-2ccd-41ef-a991-9d1e0099ae11','plantillaexcel.xlsx','plantillaexcel.xlsx',NULL,'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',53235,'9a3bdf2e-a763-4402-b86c-bf0c332a0301_plantillaexcel.xlsx','Templates')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[TemplateFile],[TemplateType])VALUES('f9496605-8ad5-460a-a708-9d1e0099ae11','Plantilla excel',GETUTCDATE(),GETUTCDATE(),'527e0536-2ccd-41ef-a991-9d1e0099ae11','Form')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('527e0536-2ccd-41ef-a991-9d1e0099ae11','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')

INSERT INTO [STATICCONTENTS] ([id],[name],[code],[dateCreated],[dateModified],[language],[parentId])VALUES('cb71266c-0296-4d31-9c9a-9d1e009aee39','template1.html','template1.html',GETUTCDATE(),GETUTCDATE(),NULL,NULL)
INSERT INTO [FileContents] ([contentId],[name],[code],[description],[mimetype],[size],[path],[repositoryName])VALUES('cb71266c-0296-4d31-9c9a-9d1e009aee39','template1.html','template1.html',NULL,'text/html',342,'60e8bc94-5607-4a47-9832-bf61797eca75_template1.html','Templates')
INSERT INTO [Templates] ([Id],[Name],[DateCreated],[DateModified],[TemplateFile],[TemplateType])VALUES('cca1a2fa-595d-44a8-947e-9d1e009aee39','Plantilla 1 HTML',GETUTCDATE(),GETUTCDATE(),'cb71266c-0296-4d31-9c9a-9d1e009aee39','Form')
INSERT INTO [contentpermissions] ([staticContentId],[roleId],[allow],[permission])VALUES('cb71266c-0296-4d31-9c9a-9d1e009aee39','911843F4-C638-4E86-A466-2D7B043AFC39',1,'View')

