
namespace Adapting.Network.Web.Helpers
{
    using Adapting.Common.Licensing;
    using Adapting.Common.Providers;
    using System.Collections.Generic;
    using System;
    using System.Text;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using System.Linq;
    using Common.Culture;
    using Common.Interfaces;
    using Core.Contents;
    using Core.Interfaces;
    using Core.Metadata;
    using System.Threading;
    using Core.Web.Extensions;
    using Core.Web.Settings;
    using Microsoft.Practices.ServiceLocation;
    using Core.Membership;
    using MvcContrib.UI.Html;
    using Microsoft.Web.Mvc;
    using Network.Helpers;
    using System.Text.RegularExpressions;
    using System.Configuration;
    using System.IO;
    using System.Xml;
    using System.Reflection;
    using Adapting.Core.Web.Helpers;
    using System.Collections;

    public static class CustomFieldExtensions
    {
        public static MvcHtmlString CustomFieldTabs(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode)
        {
            return CustomFieldTabs(helper, type, content, editMode, "BasicData", "Metadata");
        }

        public static MvcHtmlString CustomFieldTabsWithComments(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode)
        {
            return CustomFieldTabs(helper, type, content, editMode, "BasicData", "Metadata", "Comments");
        }

        /// <summary>
        /// Dibuja las pestañas de la ficha ( Datos básico y Metadatos )
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <param name="editMode">Dependiendo de los permisos de los campos en View o Edit puede que no haga falta pintar la pestaña</param>
        /// <param name="divIdBasicData"></param>
        /// <param name="divIdMetadata"></param>
        /// <returns></returns>       
        public static MvcHtmlString CustomFieldTabs(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, string divIdBasicData, string divIdMetadata)
        {
            return EntityTabs(helper, type, content, editMode, divIdBasicData, divIdMetadata, string.Empty);
        }

        /// <summary>
        /// Dibuja las pestañas de la ficha ( Datos básico, Metadatos y Comentarios )
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <param name="editMode">Dependiendo de los permisos de los campos en View o Edit puede que no haga falta pintar la pestaña</param>
        /// <param name="divIdBasicData"></param>
        /// <param name="divIdMetadata"></param>
        /// <param name="divIdComments"></param>
        /// <returns></returns>       
        public static MvcHtmlString CustomFieldTabs(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, string divIdBasicData, string divIdMetadata, string divIdComments)
        {
            return EntityTabs(helper, type, content, editMode, divIdBasicData, divIdMetadata, string.Empty, divIdComments);
        }

        public static MvcHtmlString CustomFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode)
        {
            return CustomFields(helper, type, content, editMode, "tabMetadata");
        }
        public static MvcHtmlString CustomFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, string divId)
        {
            return CustomFields(helper, type, content, editMode, divId, null);
        }

        /// <summary>
        /// Devuelve el HTML correspondiente a los metadatos de una entidad y a la información de SEO
        /// <remarks>Para que muestre los campos de SEO la entidad tiene que implementar <see cref="IHasSeoEntity"/></remarks>
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="entity"></param>
        /// <param name="editMode"></param>
        /// <returns></returns>
        public static MvcHtmlString DrawEntityFields(this HtmlHelper helper, IEntityBase entity, bool editMode)
        {
            var sb = new StringBuilder();

            //Primero pinto los metadatos
            var content = entity as StaticContent;
            if (content != null)
            {
                //Solo se pueden pintar metadatos si la entidad es un Contenido.

                EntityTypeBase etype = null;
                var typedContent = content as ITypedNode;

                if (typedContent != null)
                {
                    etype = typedContent.EntityType;
                }

                var metadataHtml = CustomFields(helper, etype, content, editMode);

                sb.Append(metadataHtml.ToHtmlString());
            }

            //Despues pinto los campos para el SEO
            var seoEntity = entity as IHasSeoEntity;

            if (seoEntity != null)
            {
                sb.AppendFormat("<div id=\"{0}\" class=\"tab-content hidden_tabcontent\">", "tabSeoData");
                sb.Append("<table class=\"grid\">");

                //Si tiene rutas amigables si pone un culturestring para recojer los valores
                var friendryEntity = entity as IHasFriendlyUrl;

                if (friendryEntity != null)
                {
                    sb.AppendFormat("<td class=\"tcolumna1\">{0}</td>", helper.Resource("Core, FriendlyUrl"));

                    if (editMode)
                    {
                        sb.AppendFormat("<td class=\"tcolumna2\">{0} {1} </td>",
                                    helper.Action("CreateLocalizationPopup", "Dialogs",
                                                        new
                                                        {
                                                            area = "Network",
                                                            labelName = "friendlyUrl",
                                                            value =
                                                        friendryEntity.FriendlyUrl ??
                                                        new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                            cultures = GlobalSettings.Current.AvailableCultures,
                                                            hideOtherCultures = false
                                                        }),
                                    helper.ValidationMessage("friendlyUrl"));
                    }
                    else
                    {
                        sb.AppendFormat("<td class=\"tcolumna2\">{0}</td>", friendryEntity.FriendlyUrl != null ? friendryEntity.FriendlyUrl.SingleString : string.Empty);
                    }

                }

                //Esto pone el popup para asignar el meta title en varios idiomas
                sb.Append("<tr>");
                sb.AppendFormat("<td class=\"tcolumna1\">{0}</td>", helper.Label(entity, "MetaTitle", helper.Resource("Core, Title")));

                if (editMode)
                {
                    sb.AppendFormat("<td class=\"tcolumna2\">{0} {1} </td>",
                                helper.Action("CreateLocalizationPopup", "Dialogs",
                                                    new
                                                    {
                                                        area = "Network",
                                                        labelName = "metaTitle",
                                                        value =
                                                    seoEntity.MetaTitle ??
                                                    new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                        cultures = GlobalSettings.Current.AvailableCultures,
                                                        hideOtherCultures = false
                                                    }),
                                helper.ValidationMessage("MetaTitle"));
                }
                else
                {
                    sb.AppendFormat("<td class=\"tcolumna2\">{0}</td>", seoEntity.MetaTitle.SingleString);
                }

                sb.Append("</tr>");

                //Esto pone el popup para asignar el meta description en varios idiomas
                sb.Append("<tr>");
                sb.AppendFormat("<td class=\"tcolumna1\">{0}</td>", helper.Label(entity, "MetaDescription", helper.Resource("Core, Description")));

                if (editMode)
                {
                    sb.AppendFormat("<td class=\"tcolumna2\">{0} {1} </td>",
                                    helper.Action("CreateLocalizationPopup", "Dialogs",
                                                  new
                                                  {
                                                      area = "Network",
                                                      labelName = "metaDescription",
                                                      value =
                                                      seoEntity.MetaDescription ??
                                                      new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                      cultures = GlobalSettings.Current.AvailableCultures,
                                                      hideOtherCultures = false
                                                  }),
                                    helper.ValidationMessage("MetaDescription"));
                }
                else
                {
                    sb.AppendFormat("<td class=\"tcolumna2\">{0}</td>", seoEntity.MetaDescription.SingleString);
                }

                sb.Append("</tr>");
                //Esto pone el popup para asignar el meta description en varios idiomas
                sb.Append("<tr>");

                sb.AppendFormat("<td class=\"tcolumna1\">{0}</td>", helper.Label(entity, "MetaKeyWords", helper.Resource("Core, MetaKeyWords")));

                var listhtml = CreateKeywordTags(helper, seoEntity, editMode);

                sb.AppendFormat("<td class=\"tcolumna2\">{0}</td>", listhtml.ToHtmlString());

                sb.Append("</tr>");

                sb.Append("</table>");
                sb.Append("</div><!-- Fin de tab de SEO-->");
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        private static MvcHtmlString CreateKeywordTags(HtmlHelper helper, IHasSeoEntity entity, bool editMode)
        {
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var sb = new StringBuilder();

            sb.AppendFormat("<div id=\"divListElements\"><table class=\"grid\"><tr><td class=\"tcolumna2\" colspan=\"2\"><b>{0}</b>", helper.Resource("Core, ListElements"));
            sb.AppendFormat("<input type=\"button\" class=\"iBoton1\" name=\"Button\" value=\"Nuevo elemento\" onclick=\"javascript:CreateListElement('','{0}');\" />", GlobalSettings.Current.AvailableCultures.ParseArrayStringToString());
            sb.Append("<br /><input type=\"hidden\" name=\"listValues\" id=\"listValues\" value=\"\" /><br /><ul id=\"ulListElements\" class=\"dragdroplist\">");

            if (!editMode)
            {
                var keywords = new StringBuilder();

                foreach (var keyWord in entity.MetaKeyWords)
                {
                    keywords.AppendFormat("{0},", keyWord.Value.SingleString);
                }

                return MvcHtmlString.Create(keywords.ToString());
            }

            var item = entity;
            if (item != null && item.MetaKeyWords.Count > 0)
            {
                foreach (var element in item.MetaKeyWords)
                {
                    sb.AppendFormat("<li id=\"liElement{0}\" class=\"item\">", element.Id);



                    sb.Append(helper.Action("CreateLocalizationPopup", "Dialogs",
                                             new
                                             {
                                                 area = "Network",
                                                 labelName = string.Format("listElement{0}", element.Id),
                                                 value =
                                             element.Value ??
                                             new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                 cultures = GlobalSettings.Current.AvailableCultures,
                                                 hideOtherCultures = false
                                             }));

                    sb.AppendFormat("{0}",
                                    helper.Image("~/Content/Images/delete.png", "Borrar Elemento", new
                                    {
                                        onclick = string.Format("RemoveListElement('{0}', '{1}');", element.Id, urlhelper.Action("CanRemoveEntry", "MasterLists",
                                            new { Area = "Network", entryId = element.Id, isMasterList = "False" }))
                                    }).ToHtmlString());

                    sb.Append("</li>");

                }
            }
            else
            {
                sb.Append("<li id=\"liElementNew1\" class=\"item\">");



                sb.Append(helper.Action("CreateLocalizationPopup", "Dialogs",
                                             new
                                             {
                                                 area = "Network",
                                                 labelName = "listElementNew1",
                                                 value = new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                 cultures = GlobalSettings.Current.AvailableCultures,
                                                 hideOtherCultures = false
                                             }));
                sb.Append("</li>");
            }
            sb.Append("</ul>");

            sb.AppendFormat("<input type=\"hidden\" name=\"listOrder\" id=\"listOrder\" value=\"{0}\" />",
                            item != null && item.MetaKeyWords != null ? item.MetaKeyWords.ToIdList() : string.Empty);
            if (item != null)
            {

                sb.AppendFormat(
                    "<input type=\"hidden\" name=\"listElementsCount\" id=\"listElementsCount\" value=\"{0}\" />",
                    item.MetaKeyWords.Count == 0 ? 1 : item.MetaKeyWords.Count);

            }
            else
            {

                sb.Append(
                    "<input type=\"hidden\" name=\"listElementsCount\" id=\"listElementsCount\" value=\"0\" />");
            }

            sb.Append("</td></tr></table></div>");

            return MvcHtmlString.Create(sb.ToString());
        }

        public static MvcHtmlString EntityTabs(this HtmlHelper helper, EntityTypeBase type, IEntityBase entity, bool editMode, string divIdBasicData, string divIdMetadata, string divSeoData)
        {
            return EntityTabs(helper, type, entity, editMode, divIdBasicData, divIdMetadata, divSeoData, string.Empty);
        }

        public static MvcHtmlString EntityTabs(this HtmlHelper helper, EntityTypeBase type, IEntityBase entity, bool editMode, string divIdBasicData, string divIdMetadata, string divSeoData, string divComments)
        {
            var sb = new StringBuilder();

            sb.Append("<div class=\"tabs\">");
            sb.Append("<ul>");

            sb.Append(string.Format("<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\" class=\"selected\" onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>", divIdBasicData, helper.Resource("Core, BasicData")));

            if (type != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                bool showTabMetadata = customFieldService.SomeSchemaAvailable(type, editMode);
                // Si hay alguna sección visible y con campos
                if (!showTabMetadata)
                {
                    // Comprobamos si hay alguna sección heredada                
                    do
                    {
                        // Obtenemos el tipo padre
                        var propInfo = type.GetType().GetProperty("Parent");

                        if (propInfo != null)
                        {
                            var parent = propInfo.GetValue(type, null);
                            if (parent != null && customFieldService.SomeSchemaAvailable((parent as EntityTypeBase), editMode))
                            {
                                showTabMetadata = true;
                                break;
                            }
                            type = parent as EntityTypeBase;
                        }
                        else
                        {
                            type = null;
                        }

                    } while (type != null);
                }

                if (showTabMetadata)
                {
                    sb.Append(string.Format("<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\" onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>", divIdMetadata, helper.Resource("Core, Metadatas")));
                }
            }

            if (GlobalSettings.Current.HasUserComments && !string.IsNullOrWhiteSpace(divComments) && entity is StaticContent)
            {
                var loguedUser = helper.ViewContext.HttpContext.User;
                var authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>();

                if (authorizationService.CheckAccess(loguedUser, new[] { "Comment_View" }))
                {
                    var numComments = ((StaticContent)entity).Comments != null
                        ? ((StaticContent)entity).Comments.Count
                        : 0;
                    sb.Append(
                    string.Format(
                        "<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\" onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>",
                        divComments, helper.Resource("Core, Comments") + " (" + numComments + ")"));
                }
            }

            var seoEntity = entity as IHasSeoEntity;

            if (seoEntity != null)
            {
                if (string.IsNullOrEmpty(divSeoData))
                {
                    divSeoData = "seoData";
                }

                sb.Append(string.Format("<li id=\"li{0}\"><a href=\"#tab{0}\" id=\"atab{0}\"  onclick=\"ShowTab('tab{0}');return false;\">{1}</a></li>", divSeoData, helper.Resource("Core, Seo")));
            }

            sb.Append("</ul>");
            sb.Append("</div>");

            return new MvcHtmlString(sb.ToString());
        }



        /// <summary>
        /// Pinta los campos variables para crear el formulario de alta de documentos a través de plantillas.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public static MvcHtmlString CustomFormFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content)
        {
            var sb = new StringBuilder();

            var numSchemas = HasMenuSchemas(type, true);

            var schemas = GetAllSchemasType(type);

            sb.Append(CustomFieldsRecursive(helper, type, content, true, null, true, numSchemas, schemas, true));

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString CreateFormFromEntityType(this HtmlHelper helper, EntityTypeBase type, StaticContent content)
        {

            var sb = new StringBuilder();

            var schemas = GetAllSchemasForForm(type);

            var numSchemas = schemas.Count();

            sb.Append(CustomFieldsRecursive(helper, type, content, true, null, true, numSchemas, schemas, true));

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString DrawCompulsoryMetadatasFromEntityType(this HtmlHelper helper, EntityTypeBase type, StaticContent content)
        {
            var sb = new StringBuilder();

            var schemas = GetAllSchemasForForm(type);

            var numSchemas = schemas.Count();

            sb.Append(CustomFieldsRecursive(helper, type, content, true, null, true, numSchemas, schemas, true, true));

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString DrawFieldValue(this HtmlHelper helper, string contentCode, string fieldCode)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var content = contentService.GetContentByCode(contentCode);
            return DrawFieldValue(helper, content, fieldCode);
        }
        public static MvcHtmlString DrawFieldValue(this HtmlHelper helper, Guid contentId, string fieldCode)
        {
            var contentService = ServiceLocator.Current.GetInstance<IContentService>();

            var content = contentService.GetContent(contentId);
            return DrawFieldValue(helper, content, fieldCode);
        }

        public static MvcHtmlString DrawFieldValue(this HtmlHelper helper, StaticContent sc, string fieldCode)
        {
            if (sc != null)
            {
                var fieldvalue = sc.FieldValues.FirstOrDefault(x => x.Field.Code == fieldCode);

                if (fieldvalue != null)
                {
                    var field = fieldvalue.Field;
                    if (field != null)
                    {
                        return field.ViewValue(helper, fieldvalue.Value, sc);
                    }
                }
            }
            return MvcHtmlString.Empty;
        }



        /// <summary>
        /// Pinta los campos variables en modo Ver o Edición
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="type"></param>
        /// <param name="content"></param>
        /// <param name="editMode">Indica si esta en modo edición o vista</param>
        /// <param name="divId">Id de la capa que contendrá los campos variables</param>
        /// <returns></returns>
        public static MvcHtmlString CustomFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, string divId, string workflowState)
        {
            var sb = new StringBuilder();

            var numSchemas = HasMenuSchemas(type, editMode);

            sb.AppendFormat("<div id=\"{0}\" class=\"tab-content hidden_tabcontent\">", divId);

            var schemas = GetAllSchemasType(type, content);

            if (numSchemas > 1)
            {

                sb.Append(DrawMenuSchemas(helper, schemas, editMode, content.Id, workflowState));
            }

            sb.Append(CustomFieldsRecursive(helper, type, content, editMode, null, editMode, numSchemas, schemas, false, false, workflowState));

            sb.Append("</div><!-- Fin de tabMetadata-->");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString CustomSignFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode)
        {
            var sb = new StringBuilder();

            var schemas = GetAllSchemasType(type);

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            if (customFieldService.SomeSchemaAvailable(schemas, editMode, false))
            {
                var signs = CustomFeaturedSignFieldsRecursive(helper, type, editMode, content, null, schemas);
                if (!string.IsNullOrEmpty(signs))
                {
                    sb.Append("<table>");
                    sb.Append("<tr>");
                    sb.Append("<td>");

                    sb.AppendFormat("<span class=\"signField\">{0}</span>", helper.Resource("Core, FeaturedSign"));
                    sb.Append("<hr>");

                    sb.Append("</td>");
                    sb.Append("</tr>");
                    sb.Append("</table>");

                    sb.Append("<div class=\"FeaturedSign\">");
                    sb.Append("</div>");
                    sb.Append(signs);

                   
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string CustomFeaturedFieldsRecursive(HtmlHelper helper, EntityTypeBase type, bool editMode, StaticContent content, StringBuilder sb, IEnumerable<Schema> schemas)
        {
            sb = sb ?? new StringBuilder();

            if (type != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (customFieldService.SomeSchemaAvailable(schemas, editMode, true))
                {
                    foreach (var schema in schemas.Where(x => !x.Hidden).OrderBy(x => x.Position))
                    {
                        if (customFieldService.HasSchemaVisibleFields(schema, editMode, true))
                        {
                            var featuredFields = schema.Fields.Where(x => x.Featured && x.Type != FieldType.SigninContent && x.Type != FieldType.SignToken && x.Type != FieldType.SignPdf);

                            if (!schema.Hidden && featuredFields.Count() > 0)
                            {
                                if (editMode)
                                {


                                    sb.Append("<table class=\"grid\">");
                                    sb.AppendFormat("<caption>{0}</caption>", schema.Name.SingleString);
                                    sb.Append("<tbody>");
                                    foreach (Field field in featuredFields.OrderBy(x => x.Position))
                                    {
                                        bool printCaption;
                                        sb.Append(EditField(helper, schema, field, content, out printCaption));
                                    }
                                    sb.Append("</tbody>");
                                    sb.Append("</table>");
                                }
                                else
                                {
                                    sb.Append("<table class=\"grid\">");
                                    sb.Append("<tbody>");

                                    sb.AppendFormat("<tr><td><table id=\"sec-table-{0}-featured\" class=\"schema_table {1}\">", schema.Id, "hidden_schema_table");
                                    sb.Append("</table></td></tr>");

                                    sb.Append("</tbody>");

                                    sb.AppendFormat("<caption id=\"caption-{1}-featured\">{0}&nbsp;<a href=\"javascript:DisplaySchemaAjaxFeatured('{1}', '{2}');\" id=\"cap-{1}\" class=\"" +  "despliega" + "\"></a></caption>",
                                    schema.Name.SingleString, schema.Id, content.Id);
                                    sb.Append("</table>");
                                }
                            }
                        }
                    }
                }
            }

            return sb.ToString();
        }

        public static MvcHtmlString MaxUsers(this HtmlHelper helper, bool pasiveUser, string value, string name)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            var sb = new StringBuilder();
            var cont = 0;
            if (!pasiveUser)
            {  
                cont = userService.GetCountUserWithoutUserSpecial(false);
            }
            else
            {
                cont = userService.GetCountUserWithoutUserSpecial(true);
            }

            var dataPath = FileRepositoryRegistry.GetFullRepositoryPath(FileRepository.DataRepository);

            License license;

            try
            {
                license = License.Load(dataPath);
            }
            catch (LicenseException ex)
            {
                return new MvcHtmlString(ex.Message);
            }

            if (!pasiveUser)
            {
                if (license.MaxActiveUsers == -1)
                {
                    sb.AppendFormat("<input type=\"number\" id=\"{3}\" name=\"{2}\" min=\"{0}\" value=\"{1}\"> (min:{0} - Max:Ilimitado)", cont, value, name, name.Replace(".", "_"));
                }
                else
                {
                    sb.AppendFormat("<input type=\"number\" id=\"{4}\" name=\"{3}\" min=\"{0}\" max=\"{1}\" value=\"{2}\" > (min:{0} - Max:{1})", cont, license.MaxActiveUsers, value, name, name.Replace(".", "_"));
                }
            }
            else
            {
                if (license.MaxPassiveUsers == -1)
                {
                    sb.AppendFormat("<input type=\"number\" id=\"{3}\" name=\"{2}\" min=\"{0}\" value=\"{1}\"> (min:{0} - Max:Ilimitado)", cont, value, name, name.Replace(".", "_"));
                }
                else
                {
                    sb.AppendFormat("<input type=\"number\" id=\"{4}\" name=\"{3}\" min=\"{0}\" max=\"{1}\" value=\"{2}\"> (min:{0} - Max:{1})", cont, license.MaxPassiveUsers, value, name, name.Replace(".", "_"));
                }
            }


            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString CustomFeaturedFields(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode)
        {
            var sb = new StringBuilder();

            var schemas = GetAllSchemasType(type, content);

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            if (HasFeatured(type, editMode, schemas) && customFieldService.SomeSchemaAvailable(schemas, editMode, true))
            {
                sb.Append("<table>");
                sb.Append("<tr>");
                sb.Append("<td>");

                sb.AppendFormat("<span class=\"featuredField\">{0}</span>", helper.Resource("Core, FeaturedP"));
                sb.Append("<hr>");

                sb.Append("</td>");
                sb.Append("</tr>");
                sb.Append("</table>");

                sb.Append(CustomFeaturedFieldsRecursive(helper, type, editMode, content, null, schemas));
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string CustomFeaturedSignFieldsRecursive(HtmlHelper helper, EntityTypeBase type, bool editMode, StaticContent content, StringBuilder sb, IEnumerable<Schema> schemas)
        {
            sb = sb ?? new StringBuilder();

            if (type != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (customFieldService.SomeSchemaAvailable(schemas, editMode, true))
                {
                    foreach (var schema in schemas.Where(x => !x.Hidden).OrderBy(x => x.Position))
                    {
                        if (customFieldService.HasSchemaVisibleFields(schema, editMode, true))
                        {
                            var signFields = schema.Fields.Where(x => x.Type == FieldType.SigninContent || x.Type == FieldType.SignToken || x.Type == FieldType.SignPdf);

                            if (!schema.Hidden && signFields.Count() > 0)
                            {
                                if (editMode)
                                {
                                    sb.Append("<table class=\"grid\">");
                                    sb.AppendFormat("<caption>{0} {1}</caption>", schema.Name.SingleString, helper.Image("~/Content/Images/featured-digital-signature.png"), new { height = "14", width = "16" });
                                    sb.Append("<tbody>");
                                    foreach (Field field in signFields.OrderBy(x => x.Position))
                                    {
                                        bool printCaption;
                                        sb.Append(EditField(helper, schema, field, content, out printCaption));
                                    }
                                    sb.Append("</tbody>");
                                    sb.Append("</table>");
                                }
                                else
                                {
                                    sb.Append("<table class=\"grid\">");
                                    sb.AppendFormat("<caption>{0} {1}</caption>", schema.Name.SingleString, helper.Image("~/Content/Images/featured-digital-signature.png", new { height = "14", width = "16" }));
                                    sb.Append("<tbody>");

                                    foreach (Field field in signFields.OrderBy(x => x.Position))
                                    {

                                        sb.Append(ViewField(helper, schema, field, content));
                                    }
                                    sb.Append("</tbody>");

                                }
                            }
                        }

                    }
                }
            }

            return sb.ToString();
        }


        private static bool HasFeatured(EntityTypeBase type, bool editMode, IEnumerable<Schema> schemas)
        {
            if (type != null)
            {
                // Si el tipo tiene la propiedad Parent, y es distinta de null, mostramos recursivamente los campos heredados

                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (customFieldService.SomeSchemaAvailable(schemas, editMode))
                {
                    foreach (var schema in schemas.Where(x => !x.Hidden).OrderBy(x => x.Position))
                    {
                        var featuredFields = schema.Fields.Where(x => x.Featured && x.Type != FieldType.SigninContent && x.Type != FieldType.SignToken && x.Type != FieldType.SignPdf);

                        if (featuredFields.Count() > 0)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static int HasMenuSchemas(EntityTypeBase type, bool editMode)
        {
            var numSchemas = 0;

            if (type != null)
            {
                // En realidad no hace falta, porque SomeSchemaAvailable, ya cuenta si hay esquemas en los padres

                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        numSchemas = HasMenuSchemas((EntityTypeBase)parent, editMode);
                    }
                }

                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (customFieldService.SomeSchemaAvailable(type, editMode))
                {
                    numSchemas = numSchemas + type.Schemas.Where(x => !x.Hidden).ToList().Count;
                }
            }

            return numSchemas;
        }
        private static string DrawMenuSchemas(HtmlHelper helper, IEnumerable<Schema> schemas, bool isEditMode, Guid contentId)
        {
            return DrawMenuSchemas(helper, schemas, isEditMode, contentId, null);
        }
        private static string DrawMenuSchemas(HtmlHelper helper, IEnumerable<Schema> schemas, bool isEditMode, Guid contentId, string workflowState)
        {
            var sb = new StringBuilder();

            sb.Append("<a name=\"inicioanclas\"></a>");

            sb.Append("<ul id=\"Menuanclas\">");

            sb.Append(GetSchemasMenu(helper, schemas, isEditMode, contentId, workflowState));

            sb.Append("</ul>");

            return sb.ToString();
        }


        private static IEnumerable<Schema> GetAllSchemasType(EntityTypeBase type, StaticContent content = null)
        {
            var schemaList = new List<Schema>();

            if (type != null)
            {
                var propInfo = type.GetType().GetProperty("Parent");

                if (propInfo != null)
                {
                    var parent = propInfo.GetValue(type, null);
                    if (parent != null)
                    {
                        schemaList.AddRange(GetAllSchemasType((EntityTypeBase)parent, content!= null ? content : null));
                    }
                }

                schemaList.AddRange(type.Schemas);
            }


            if (content != null)
            {

                var propertiesSource = content.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
                var entity = GetPropertyValue(propertiesSource, content, "EntityDiscriminator");
                if (entity != null)
                {
                    string codeSchema = string.Format("{0}.Trd.Schema", entity.ToString().ToLower() == "document" ? "Doc" : entity.ToString().ToLower() == "casefolder" ? "Exp" : "Fol");
                    var schemasTrd = content.Schemas.Where(x => x != null && x.Code.Contains(codeSchema));
                    foreach (var schema in schemasTrd)
                    {
                        if (schema != null && !schemaList.Contains(schema))
                        {
                            //var property = propertiesSource.Where(x => x.Name == "Metadata").FirstOrDefault();
                            //var fields = (IDictionary)property.GetValue(content, null);
                            //if (fields.Count > 0)
                            //{
                            //    schema.Fields = fields.Keys.Cast<Field>().Where(x => x.Schema == schema).ToList(); 
                            //}

                            schemaList.Add(schema);
                        }
                    }

                }

            }

            return schemaList.OrderBy(x => x.Position);
        }

        private static object GetPropertyValue(PropertyInfo[] properties, object item, string propertyName)
        {
            var property = properties.FirstOrDefault(x => x.Name == propertyName);

            if (property != null)
            {
                return property.GetValue(item, null);
            }

            return null;
        }

        private static IEnumerable<Schema> GetAllSchemasForForm(EntityTypeBase type)
        {
            var schemas = GetAllSchemasType(type);
            // Esto se hace para incluir los metadatos obligatorios en los formularios, aunque no se halla definido el esquema para mostrarse (ShowInForm)
            var schemasForForm = new List<Schema>();

            foreach (var schema in schemas)
            {
                if (schema.ShowInForm)
                {
                    schemasForForm.Add(schema);
                }
                else
                {
                    var add = false;
                    var newSchema = (Schema)schema.Clone();
                    newSchema.Fields = new List<Field>();
                    foreach (var field in schema.Fields)
                    {
                        if (field.Compulsory)
                        {
                            newSchema.Fields.Add(field);
                            add = true;
                        }
                    }
                    if (add)
                    {
                        schemasForForm.Add(newSchema);
                    }
                }
            }

            return schemasForForm;

        }
        private static string GetSchemasMenu(HtmlHelper helper, IEnumerable<Schema> schemas, bool isEditMode, Guid contentId)
        {
            return GetSchemasMenu(helper, schemas, isEditMode, contentId, null);
        }

        /// <summary>
        /// Obtiene las anclas html a las secciones visibles
        /// </summary>        
        private static string GetSchemasMenu(HtmlHelper helper, IEnumerable<Schema> schemas, bool isEditMode, Guid contentId, string workflowState)
        {
            var sb = new StringBuilder();

            var isnew = contentId == Guid.Empty;

            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            foreach (var schema in schemas)
            {
                if (isnew)
                {
                    if (!customFieldService.HasVisibleFieldsOnNewMode(schema))
                    {
                        continue;
                    }
                }
                else
                {
                    if (!customFieldService.HasSchemaVisibleFields(schema, isEditMode))
                    {
                        continue;
                    }
                }

                var isSchemaBlockedByStates = false;
                var user = helper.ViewContext.HttpContext.User;
                if (!(user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner)) && !string.IsNullOrEmpty(workflowState) && !string.IsNullOrEmpty(schema.StatesWithoutEdition))
                {
                    var states = schema.StatesWithoutEdition;
                    if (states.Contains(','))
                    {
                        states = string.Join("|", states.Split(',').Select(state => state.Trim()).ToArray());
                    }
                    isSchemaBlockedByStates = Regex.IsMatch(workflowState, states);
                }

                sb.AppendFormat("<li id='shortMenu-{0}'>", schema.Id);

                if ((isEditMode && !isSchemaBlockedByStates) || isnew)
                {
                    sb.AppendFormat(
                    "<a class=\"desplegado\" onclick=\"javascript:DisplaySchema('{0}',true);\" href=\"#{0}\">&nbsp;{1}</a>",
                    schema.Id, schema.Name.SingleString);
                }
                else
                {
                    sb.AppendFormat(
                    "<a class=\"desplegado\" onclick=\"javascript:DisplaySchemaAjax('{0}','{2}');\" href=\"#{0}\">&nbsp;{1}</a>",
                    schema.Id, schema.Name.SingleString, contentId);
                }

                if (isSchemaBlockedByStates)
                {
                    var image = helper.Image(helper.ResolveUrl("~/Content/Images/alert.png"), helper.Resource("Core, SchemaBlockedByState", workflowState), new { heigth = 12, width = 12 });

                    sb.Append(image);
                }

                if (!string.IsNullOrEmpty(schema.Description))
                {
                    var descriptionIcon = helper.Image(helper.ResolveUrl("~/Content/Images/info.png"), schema.Description, new { heigth = 12, width = 12 }).ToString();

                    sb.Append(descriptionIcon);
                }

                sb.Append("</li>");
            }


            return sb.ToString();
        }


        public static string CustomFieldsRecursive(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, StringBuilder sb, bool block, int numSchemas, IEnumerable<Schema> schemas)
        {
            return CustomFieldsRecursive(helper, type, content, editMode, sb, block, numSchemas, schemas, false);
        }


        public static string CustomFieldsRecursive(this HtmlHelper helper, EntityTypeBase type, StaticContent content,
            bool editMode, StringBuilder sb, bool block, int numSchemas, IEnumerable<Schema> schemas,
            bool isCreateDocumentByType)
        {
            return CustomFieldsRecursive(helper, type, content, editMode, sb, block, numSchemas, schemas,
                isCreateDocumentByType, false, null);
        }
        public static string CustomFieldsRecursive(this HtmlHelper helper, EntityTypeBase type, StaticContent content,
            bool editMode, StringBuilder sb, bool block, int numSchemas, IEnumerable<Schema> schemas,
            bool isCreateDocumentByType, bool onlyCompulsoryMetadatas)
        {
            return CustomFieldsRecursive(helper, type, content, editMode, sb, block, numSchemas, schemas,
                isCreateDocumentByType, onlyCompulsoryMetadatas, null);
        }

        /// <summary>
        /// Pinta recursivamente los campos variables según la jerarquía de tipos
        /// </summary>  
        public static string CustomFieldsRecursive(this HtmlHelper helper, EntityTypeBase type, StaticContent content, bool editMode, StringBuilder sb, bool block, int numSchemas, IEnumerable<Schema> schemas, bool isCreateDocumentByType, bool onlyCompulsoryMetadatas, string workflowState)
        {
            sb = sb ?? new StringBuilder();

            if (type != null)
            {
                var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

                if (onlyCompulsoryMetadatas)
                {
                    schemas = schemas.Where(schema => schema.Code != "captureData" && customFieldService.HasSchemaCompulsoryFields(schema, editMode));
                }

                schemas =
                    schemas.Where(schema => customFieldService.HasSchemaVisibleFields(schema, editMode)).OrderBy(
                        x => x.Position);

                foreach (var schema in schemas)
                {
                    var isFirst = schema.Equals(schemas.First());
                    sb.AppendFormat("<a name={0}></a>", schema.Id);

                    sb.Append("<table class=\"grid\">");

                    var image = string.Empty;
                    var isSchemaBlockedByStates = false;
                    var user = helper.ViewContext.HttpContext.User;
                    if (!(user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner)) && !string.IsNullOrEmpty(workflowState) && !string.IsNullOrEmpty(schema.StatesWithoutEdition))
                    {
                        var states = schema.StatesWithoutEdition;
                        if (states.Contains(','))
                        {
                            states = string.Join("|", states.Split(',').Select(state => state.Trim()).ToArray());
                        }
                        isSchemaBlockedByStates = Regex.IsMatch(workflowState, states);
                    }
                    if (isSchemaBlockedByStates)
                    {
                        image = helper.Image(helper.ResolveUrl("~/Content/Images/alert.png"), helper.Resource("Core, SchemaBlockedByState", workflowState), new { heigth = 12, width = 12 }).ToString();
                    }

                    const bool compulsory = false;

                    bool printCaption = true;
                    var metadatas = "";
                    if (editMode && !isSchemaBlockedByStates)
                    {
                        metadatas = DrawFieldsInEditModeBySection(helper, content, schema, block, numSchemas,
                                                             out printCaption, compulsory, onlyCompulsoryMetadatas);
                    }
                    else
                    {
                        //Solo se va a mostrar el primer esquema
                        if (isFirst)
                        {
                            metadatas = DrawFieldsBySection(helper, content, schema, block, numSchemas, true);
                        }
                        else
                        {
                            sb.AppendFormat("<tr><td><table id=\"sec-table-{0}\" class=\"schema_table {1}\">", schema.Id, block ? "visible_schema_table" : "hidden_schema_table");
                            sb.Append("</table></td></tr>");
                        }
                    }
                    var schemaDiv = new TagBuilder("div");
                    sb.Append(schemaDiv.ToString(TagRenderMode.Normal));

                    var descriptionIcon = string.Empty;

                    if (!string.IsNullOrEmpty(schema.Description))
                    {
                        descriptionIcon = helper.Image(helper.ResolveUrl("~/Content/Images/info.png"), schema.Description, new { heigth = 12, width = 12 }).ToString();
                    }

                    if (printCaption)
                    {
                        if ((editMode || isFirst) && !isSchemaBlockedByStates)
                        {
                            sb.AppendFormat(
                              "<caption id=\"caption-{1}\">{0}&nbsp;{2}&nbsp;{3}<a href=\"javascript:DisplaySchema('{1}');\" id=\"cap-{1}\" class=\"" + (block || isFirst ? "desplegado" : "despliega") + "\"></a></caption>",
                              schema.Name.SingleString, schema.Id, image, descriptionIcon);

                        }
                        else
                        {
                            sb.AppendFormat(
                            "<caption id=\"caption-{1}\">{0}&nbsp;{2}&nbsp;{3}<a href=\"javascript:DisplaySchemaAjax('{1}', '{4}');\" id=\"cap-{1}\" class=\"" + (block ? "desplegado" : "despliega") + "\"></a></caption>",
                            schema.Name.SingleString, schema.Id, image, descriptionIcon, content.Id);
                        }
                    }

                    if (editMode || isFirst)
                    {
                        sb.Append(metadatas);

                        if (editMode && isSchemaBlockedByStates)
                        {
                            sb.Append(DrawFieldsInEditModeBySection(helper, content, schema, false, numSchemas,
                                                             out printCaption, compulsory, onlyCompulsoryMetadatas));
                        }
                    }

                    sb.Append("</table>");

                    if (!isCreateDocumentByType)
                    {
                        block = false;
                    }
                }
            }

            return sb.ToString();
        }

        public static string DrawFieldsInEditModeBySection(HtmlHelper helper, StaticContent content, Schema schema,
            bool block, int numSchemas, out bool print, bool isCompulsorySchema)
        {
            return DrawFieldsInEditModeBySection(helper, content, schema, block, numSchemas, out print, isCompulsorySchema, false);
        }

        public static string DrawFieldsInEditModeBySection(HtmlHelper helper, StaticContent content, Schema schema, bool block, int numSchemas, out bool print, bool isCompulsorySchema, bool onlyCompulsoryMetadatas)
        {
            var sb = new StringBuilder();
            print = false;
            var metadatas = string.Empty;
            bool printCaption = false;
            var nameschema = schema.Name.SingleString;
            int.TryParse(schema.NumbersColumns, out int cantidadcolumnas);
            double metadatos = schema.Fields.Count;
            int contmetadatos = 0;
            int columnsnumber = 1;
            double cantmetadatos = 1;
            double residuo;


            var viewAndEdit = helper.ViewContext.RequestContext.HttpContext.Request.FilePath;
            if (cantidadcolumnas != 0)
            {
                cantmetadatos = metadatos / Convert.ToDouble(cantidadcolumnas);
                cantmetadatos = (int)Math.Ceiling(cantmetadatos);
                residuo = metadatos / cantidadcolumnas;
                if (residuo == 0)
                {
                    cantmetadatos = cantmetadatos + 1;
                }

            }
            else
            {
                cantidadcolumnas = 1;
            }

            foreach (Field field in schema.Fields.OrderBy(x => x.Position))
            {
                if (onlyCompulsoryMetadatas && !field.Compulsory) continue;

                if (columnsnumber <= cantidadcolumnas)
                {
                    if (contmetadatos == 1)
                    {
                        metadatas = "<tbody>" + string.Format("{0} {1}", metadatas, EditField(helper, schema, field, content, out printCaption));
                    }
                    else if (contmetadatos == cantmetadatos)
                    {
                        contmetadatos = 0;
                        columnsnumber++;
                        metadatas = string.Format("{0} {1}", metadatas, EditField(helper, schema, field, content, out printCaption)) + "</tbody>";
                    }
                    else
                    {
                        metadatas = string.Format("{0} {1}", metadatas, EditField(helper, schema, field, content, out printCaption));
                    }
                    contmetadatos++;
                }

                print = print || printCaption;
            }

            if (print)
            {

                sb.AppendFormat("<tr><td><table id=\"sec-table-{0}\" class=\"schema_table {1}\" >", schema.Id,
                              block || isCompulsorySchema ? "visible_schema_table" : "hidden_schema_table");
                sb.Append(metadatas);

                if (numSchemas > 1)
                {
                    sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                    sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                            helper.Resource("Core, Up")));
                }

                sb.Append("</table></td></tr>");
            }
            else
            {
             sb.Append(metadatas);
            }

            return sb.ToString();
        
        }

        private static string EditField(HtmlHelper helper, Schema schema, Field field, StaticContent content, out bool print)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();

            var sb = new StringBuilder();

            print = true;

            if (string.IsNullOrEmpty(field.LevelConfidentiality))
            {
                field.LevelConfidentiality = "0";
            }

            var user = helper.ViewContext.HttpContext.User;

            bool drawField = customFieldService.CheckFieldEditPermission(user, field);

            bool notEditPermissionsButIAmSuper = (field.EditRoles.Count == 0 && (user.IsInRole(Role.SuperUser) || user.IsInRole(Role.Partner)));

            string compulsory = (field.Compulsory && field.Type != FieldType.Boolean) ? "*" : string.Empty;


            var propertiesSource = content.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entity = GetPropertyValue(propertiesSource, content, "EntityDiscriminator");
            if (entity == null)
                entity = string.Empty;

            string codeSchema = string.Format("{0}.Trd.Schema", entity.ToString().ToLower() == "document" ? "Doc" : entity.ToString().ToLower() == "casefolder" ? "Exp" : "Fol");
            bool isSchemaTrd = schema.Code.Contains(codeSchema);
            List<Field> printFieldsTrd = new List<Field>();
            bool printMetadata = true;
            if (isSchemaTrd)
            {
                var property = propertiesSource.Where(x => x.Name == "Metadata").FirstOrDefault();
                var listFields = (IDictionary)property.GetValue(content, null);
                if (listFields.Count > 0)
                {
                    printFieldsTrd = listFields.Keys.Cast<Field>().Where(x => x.Schema == schema).ToList();
                }

                printMetadata = printFieldsTrd.Any() && printFieldsTrd.Contains(field);
            }

            var html = string.Empty;
            if (printMetadata)
            {
               html = string.Format("<tr id=\"trField{0}_{1}\"><td class=\"tcolumna1\" style=\"width: 220px; cursor:pointer\"><span title=\"{4}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{4}\">{2}{3}</span>:</td><td class=\"tcolumna2\" id=\"tdfield{0}_{1}\">", field.Id, schema.Id, field.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), compulsory, field.Code);
            }
           

            switch (field.LevelConfidentiality.ToString())
            {

                case "0":
                    if(printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);

                            if (field.Type.ToLower() == "image")
                            {

                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                }
                                else
                                {
                                    sb.Append("<div class=\"sizeImageEdit\">");

                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));

                                    sb.Append("</div>");

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImageEdit > span').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");
                                }
                            }
                            else
                            {
                                sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));

                                sb.Append("</td></tr>");
                            }

                        }
                        else
                        {
                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {

                                    sb.Append(html);
                                    sb.Append(field.ViewValue(helper, value.ToString(), content));
                                    //se crea un campo oculto para solucionar tiquet #4375
                                    sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                            string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));
                                    sb.Append("</td></tr>");
                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }
                        }
                    }
                   

                    return sb.ToString();

                case "1":
                    if (printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                }
                                else
                                {
                                    sb.Append("<div class=\"sizeImageEdit\">");

                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato semiprivado\" src=\"/Content/Images/Confidencialidad1.png\"></td></tr>");

                                    sb.Append("</div>");

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImageEdit > span').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");
                                }
                            }
                            else
                            {
                                sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato semiprivado\" src=\"/Content/Images/Confidencialidad1.png\"></td></tr>");
                            }

                        }
                        else
                        {

                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {
                                    sb.Append(html);
                                    sb.Append(field.ViewValue(helper, value.ToString(), content));
                                    //se crea un campo oculto para solucionar tiquet #4375
                                    sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                            string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));
                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato semiprivado\" src=\"/Content/Images/Confidencialidad1.png\"></td></tr>");
                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }

                        }
                    }
                    

                    return sb.ToString();

                case "2":
                    if (printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);


                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                }
                                else
                                {
                                    sb.Append("<div class=\"sizeImageEdit\">");

                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));

                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato privado\" src=\"/Content/Images/Confidencialidad2.png\"></td></tr>");

                                    sb.Append("</div>");

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImageEdit > span').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");
                                }
                            }
                            else
                            {
                                sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato privado\" src=\"/Content/Images/Confidencialidad2.png\"></td></tr>");
                            }

                        }
                        else
                        {

                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {
                                    sb.Append(html);
                                    sb.Append(field.ViewValue(helper, value.ToString(), content));
                                    //se crea un campo oculto para solucionar tiquet #4375
                                    sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                            string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));
                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato privado\" src=\"/Content/Images/Confidencialidad2.png\"></td></tr>");
                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }
                        }
                    }
                    

                    return sb.ToString();

                case "3":
                    if (printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                }
                                else
                                {
                                    sb.Append("<div class=\"sizeImageEdit\">");

                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato personal\" src=\"/Content/Images/Confidencialidad3.png\"></td></tr>");

                                    sb.Append("</div>");

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImageEdit > span').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");
                                }
                            }
                            else
                            {
                                sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato personal\" src=\"/Content/Images/Confidencialidad3.png\"></td></tr>");
                            }
                        }
                        else
                        {

                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {
                                    sb.Append(html);
                                    sb.Append(field.ViewValue(helper, value.ToString(), content));
                                    //se crea un campo oculto para solucionar tiquet #4375
                                    sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                            string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));

                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato personal\" src=\"/Content/Images/Confidencialidad3.png\"></td></tr>");

                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }

                        }
                    }
                   

                    return sb.ToString();

                case "4":
                    if (printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                }
                                else
                                {
                                    sb.Append("<div class=\"sizeImageEdit\">");

                                    sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));
                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato sensible\" src=\"/Content/Images/Confidencialidad4.png\"></td></tr>");

                                    sb.Append("</div>");

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImageEdit > span').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");
                                }
                            }
                            else
                            {

                                sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));

                                sb.Append("<script type=\"text/javascript\">");
                                sb.Append("$('.tcolumna2').bind('cut copy paste', function (e) {");
                                sb.Append("e.preventDefault();");
                                sb.Append("});");
                                sb.Append(" </script>");

                                sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato sensible\" src=\"/Content/Images/Confidencialidad4.png\"></td></tr>");
                            }

                        }

                        else
                        {

                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {
                                    if (!notEditPermissionsButIAmSuper)
                                    {
                                        value = field.ViewValue(helper, value.ToString(), content);

                                        var password = value.ToString();

                                        password = "@@@@@@@@@@@";

                                        password = new string(password.Select(x => char.IsLetter(x) ? x : '*').ToArray());
                                        password = new string(password.Select(x => char.IsDigit(x) ? x : '*').ToArray());

                                        html = string.Format("<tr id=\"trField{0}_{1}\"><td class=\"tcolumna1\" style=\"width: 220px;\">{2}{3}:</td><td class=\"tcolumna2\" id=\"tdfield{0}_{1}\"> " + password + "", field.Id, schema.Id, field.Name.ToString(Thread.CurrentThread.CurrentCulture.Name), compulsory);
                                    }

                                    sb.Append(html);
                                    if (notEditPermissionsButIAmSuper)
                                    {
                                        sb.Append(field.ViewValue(helper, value.ToString(), content));
                                        //se crea un campo oculto para solucionar tiquet #4375
                                        sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                                string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));
                                    }

                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.tcolumna2').bind('cut copy paste', function (e) {");
                                    sb.Append("e.preventDefault();");
                                    sb.Append("});");
                                    sb.Append(" </script>");

                                    sb.Append("</td><td class=\"tcolumna3\"><img title=\"Dato sensible\" src=\"/Content/Images/Confidencialidad4.png\"></td></tr>");
                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }

                        }
                    }
                    

                    return sb.ToString();

                default:
                    if (printMetadata)
                    {
                        if (drawField || notEditPermissionsButIAmSuper)
                        {
                            sb.Append(html);

                            sb.Append(helper.CustomField(new StringBuilder(), field, schema, content));

                            sb.Append("</td>/tr>");
                        }
                        else
                        {
                            var value = MvcHtmlString.Empty;
                            bool isDefault = false;

                            if (content != null)
                            {
                                foreach (var fieldValue in content.FieldValues)
                                {
                                    if (field == fieldValue.Field)
                                    {
                                        value = MvcHtmlString.Create(fieldValue.Value);
                                        break;
                                    }
                                }
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(field.DefaultValue))
                                {
                                    value = MvcHtmlString.Create(field.DefaultValue);
                                    isDefault = true;
                                }
                            }

                            if (value != MvcHtmlString.Empty)
                            {
                                var viewField = customFieldService.CheckFieldAccess(user, field);
                                if (viewField)
                                {
                                    sb.Append(html);
                                    sb.Append(field.ViewValue(helper, value.ToString(), content));
                                    //se crea un campo oculto para solucionar tiquet #4375
                                    sb.Append(string.Format("<input id=\"{0}\" type=\"hidden\" value=\"{1}\" name=\"{0}\" >",
                                                            string.Format("field{0}_{1}", field.Id, schema.Id), value.ToString()));
                                    sb.Append("</td></tr>");
                                }

                                if (isDefault)
                                {
                                    sb.Append(field.SetDefaultValue(helper, field));
                                }
                            }
                            else
                            {
                                sb.Append(field.SetDefaultValue(helper, field));
                                print = false;
                            }
                        }
                    }
 
                    return sb.ToString();
            }
        }

        public static string DrawFieldsBySection(HtmlHelper helper, StaticContent content, Schema schema, bool block, int numSchemas, bool isCompulsorySchema)
        {
            var sb = new StringBuilder();
            var nameschema = schema.Name.SingleString;
            int.TryParse(schema.NumbersColumns, out int cantidadcolumnas);
            double metadatos = schema.Fields.Count;
            int contmetadatos = 0;
            int columnsnumber = 1;
            double cantmetadatos = 1;

            if (cantidadcolumnas != 0)
            {
                cantmetadatos = metadatos / Convert.ToDouble(cantidadcolumnas);
                cantmetadatos = (int)Math.Ceiling(cantmetadatos);

            }
            else
            {
                cantidadcolumnas = 1;
                cantmetadatos = metadatos;
            }


            if (cantidadcolumnas == 1)
            {
                sb.AppendFormat("<tr><td><table id=\"sec-table-{0}\" class=\"schema_table {1}\"  style=\"width: 100%;\">", schema.Id, block || isCompulsorySchema ? "visible_schema_table" : "hidden_schema_table");

                var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                for (int j = 1; j <= cantidadcolumnas; j++)
                {
                    sb.Append("<tbody style=\"width: 100%;\">");
                    for (int i = 1; i <= cantmetadatos; i++)
                    {
                        if (contmetadatos < fields.Count)
                        {
                            sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                            contmetadatos++;
                        }
                    }
                    if (j == cantidadcolumnas)
                    {
                        sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                        sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                helper.Resource("Core, Up")));
                    }
                    sb.Append("</tbody>");
                    columnsnumber++;
                }

            }
            if (cantidadcolumnas == 2)
            {
                sb.AppendFormat("<tr><td><table id=\"sec-table-{0}\" class=\"schema_table {1}\"  style=\"width: 100%;\">", schema.Id, block || isCompulsorySchema ? "visible_schema_table" : "hidden_schema_table");

                var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                for (int j = 1; j <= cantidadcolumnas; j++)
                {
                    sb.Append("<tbody style=\"width: 50%;\">");
                    for (int i = 1; i <= cantmetadatos; i++)
                    {

                        if (contmetadatos < fields.Count)
                        {
                            sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                            contmetadatos++;
                        }
                    }
                    if (j == cantidadcolumnas)
                    {
                        sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                        sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                helper.Resource("Core, Up")));
                    }
                    sb.Append("</tbody>");
                    columnsnumber++;
                }
            }
            if (cantidadcolumnas == 3)
            {

                sb.AppendFormat("<tr><td><table id=\"sec-table-{0}\" class=\"schema_table {1}\"  style=\"width: 100%;\">", schema.Id, block || isCompulsorySchema ? "visible_schema_table" : "hidden_schema_table");

                var fields = schema.Fields.OrderBy(x => x.Position).ToList();
                for (int j = 1; j <= cantidadcolumnas; j++)
                {
                    sb.Append("<tbody style=\"width: 33%;\">");
                    for (int i = 1; i <= cantmetadatos; i++)
                    {
                        if (contmetadatos < fields.Count)
                        {
                            sb.Append(CustomFieldExtensions.ViewField(helper, schema, fields[contmetadatos], content));
                            contmetadatos++;
                        }

                    }
                    if (j == cantidadcolumnas)
                    {
                        sb.Append("<tr><td></td><td class=\"tcolumna2\">");
                        sb.Append(string.Format("<a href=\"#inicioanclas\">&uarr; {0}</a></td></tr>",
                                                helper.Resource("Core, Up")));
                    }

                    sb.Append("</tbody>");
                    columnsnumber++;
                }

            }

            sb.Append("</table></td></tr>");

            return sb.ToString();
        }

        public static string ViewField(HtmlHelper helper, Schema schema, Field field, StaticContent content)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            var sb = new StringBuilder();

            var user = helper.ViewContext.HttpContext.User;

            var haspermission = customFieldService.CheckFieldAccess(user, field);

            if (string.IsNullOrEmpty(field.LevelConfidentiality))
            {
                field.LevelConfidentiality = "0";
            }

            var propertiesSource = content.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var entity = GetPropertyValue(propertiesSource, content, "EntityDiscriminator");
            if (entity == null)
                entity = string.Empty;

            string codeSchema = string.Format("{0}.Trd.Schema", entity.ToString().ToLower() == "document" ? "Doc" : entity.ToString().ToLower() == "casefolder" ? "Exp" : "Fol");
            bool isSchemaTrd = schema.Code.Contains(codeSchema);
            List<Field> printFieldsTrd = new List<Field>();
            bool printMetadata = true;
            if (isSchemaTrd)
            {
                var property = propertiesSource.Where(x => x.Name == "Metadata").FirstOrDefault();
                var listFields = (IDictionary)property.GetValue(content, null);
                if (listFields.Count > 0)
                {
                    printFieldsTrd = listFields.Keys.Cast<Field>().Where(x => x.Schema == schema).ToList();
                }

                printMetadata = printFieldsTrd.Any() && printFieldsTrd.Contains(field);
            }

            if (haspermission)
            {
                var value = MvcHtmlString.Empty;
                bool hasValue = false;

                foreach (var fieldValue in content.FieldValues)
                {
                    if (field == fieldValue.Field)
                    {
                        // Se hace esto para evitar ataques XSS
                        value = MvcHtmlString.Create(Microsoft.Security.Application.Encoder.HtmlEncode(fieldValue.Value));
                        hasValue = true;
                        break;
                    }
                }

                if (!hasValue)
                {
                    // Se hace esto para evitar ataques XSS
                    value = MvcHtmlString.Create(Microsoft.Security.Application.Encoder.HtmlEncode(field.GetDefaultValue()));
                }

                switch (field.LevelConfidentiality.ToString())
                {
                    case "0":
                        if (printMetadata)
                        {
                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><span title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\" >" + field.Name.SingleString + "</span>:</td>", field.Code);
                            value = field.ViewValue(helper, value.ToString(), content);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("</tr>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImage').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");

                                    sb.Append("</tr>");
                                }

                            }
                            else
                            {
                                if (field.Type.ToLower() == "url" && field.MaxValue.ToLower() == "true,false")
                                {
                                    string linkWithTarget = value.ToString();
                                    linkWithTarget = linkWithTarget.Replace("<a ", "<a target=\"_blank\" ");
                                    MvcHtmlString modifiedLink = new MvcHtmlString(linkWithTarget);
                                    sb.Append("<td class=\"tcolumna2\"> " + modifiedLink + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2\"> " + value + "</td>");
                                }

                                sb.Append("</tr>");
                            }

                        }
                        break;

                    case "1":

                        if (printMetadata)
                        {
                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><span title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\" >" + field.Name.SingleString + "</span>:</td>", field.Code);

                            value = field.ViewValue(helper, value.ToString(), content);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("</tr>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImage').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");

                                    sb.Append("<td class=\"tcolumna3\"><img title=\"Dato semiprivado\" src=\"/Content/Images/Confidencialidad1.png\"></td>");
                                    sb.Append("</tr>");
                                }
                            }
                            else
                            {
                                if (field.Type.ToLower() == "url" && field.MaxValue.ToLower() == "true,false")
                                {
                                    string linkWithTarget = value.ToString();
                                    linkWithTarget = linkWithTarget.Replace("<a ", "<a target=\"_blank\" ");
                                    MvcHtmlString modifiedLink = new MvcHtmlString(linkWithTarget);
                                    sb.Append("<td class=\"tcolumna2\"> " + modifiedLink + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2\"> " + value + "</td>");
                                }
                                sb.Append("<td class=\"tcolumna3\"><img title=\"Dato semiprivado\" src=\"/Content/Images/Confidencialidad1.png\"></td>");
                                sb.Append("</tr>");
                            }

                        }

                        break;

                    case "2":

                        if (printMetadata)
                        {
                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><spam title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\" >" + field.Name.SingleString + ":</span></td>", field.Code);

                            value = field.ViewValue(helper, value.ToString(), content);

                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("</tr>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImage').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");

                                    sb.Append("<td class=\"tcolumna3\"><img title=\"Dato privado\" src=\"/Content/Images/Confidencialidad2.png\"></td>");

                                    sb.Append("</tr>");
                                }
                            }
                            else
                            {
                                if (field.Type.ToLower() == "url" && field.MaxValue.ToLower() == "true,false")
                                {
                                    string linkWithTarget = value.ToString();
                                    linkWithTarget = linkWithTarget.Replace("<a ", "<a target=\"_blank\" ");
                                    MvcHtmlString modifiedLink = new MvcHtmlString(linkWithTarget);
                                    sb.Append("<td class=\"tcolumna2\"> " + modifiedLink + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2\"> " + value + "</td>");
                                }
                                sb.Append("<td class=\"tcolumna3\"><img title=\"Dato privado\" src=\"/Content/Images/Confidencialidad2.png\"></td>");
                                sb.Append("</tr>");

                            }


                        }


                        break;

                    case "3":
                        if (printMetadata)
                        {
                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><span title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\" >" + field.Name.SingleString + ":</span></td>", field.Code);

                            value = field.ViewValue(helper, value.ToString(), content);


                            if (field.Type.ToLower() == "image")
                            {
                                if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("</tr>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                    sb.Append("<script type=\"text/javascript\">");
                                    sb.Append("$('.sizeImage').find('img').css({'height':'300px','width':'300px'})");
                                    sb.Append(" </script>");

                                    sb.Append("<td class=\"tcolumna3\"><img title=\"Dato personal\" src=\"/Content/Images/Confidencialidad3.png\"></td>");

                                    sb.Append("</tr>");
                                }

                            }
                            else
                            {
                                if (field.Type.ToLower() == "url" && field.MaxValue.ToLower() == "true,false")
                                {
                                    string linkWithTarget = value.ToString();
                                    linkWithTarget = linkWithTarget.Replace("<a ", "<a target=\"_blank\" ");
                                    MvcHtmlString modifiedLink = new MvcHtmlString(linkWithTarget);
                                    sb.Append("<td class=\"tcolumna2\"> " + modifiedLink + "</td>");
                                }
                                else
                                {
                                    sb.Append("<td class=\"tcolumna2\"> " + value + "</td>");
                                }
                                sb.Append("<td class=\"tcolumna3\"><img title=\"Dato personal\" src=\"/Content/Images/Confidencialidad3.png\"></td>");
                                sb.Append("</tr>");
                            }
                        }
           
                        break;

                    case "4":
                        if (printMetadata)
                        {
                            var super = helper.ViewContext.HttpContext.User.IsInRole(Role.SuperUser);
                            var partner = helper.ViewContext.HttpContext.User.IsInRole(Role.Partner);

                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><span title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\">" + field.Name.SingleString + ":</span></td>", field.Code);

                            if (super || partner)
                            {
                                value = field.ViewValue(helper, value.ToString(), content);

                                if (field.Type.ToLower() == "image")
                                {
                                    if (int.Parse((!string.IsNullOrEmpty(field.MinValue) ? field.MinValue : "400")) < 300 && int.Parse((!string.IsNullOrEmpty(field.MaxValue) ? field.MaxValue : "400")) < 300)
                                    {
                                        sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                        sb.Append("</tr>");
                                    }
                                    else
                                    {
                                        sb.Append("<td class=\"tcolumna2 sizeImage \"> " + value + "</td>");
                                        sb.Append("<script type=\"text/javascript\">");
                                        sb.Append("$('.sizeImage').find('img').css({'height':'300px','width':'300px'})");
                                        sb.Append(" </script>");

                                    }
                                }
                            }
                            else
                            {
                                value = field.ViewValue(helper, value.ToString(), content);

                                var password = value.ToString();

                                password = "@@@@@@@@@@@";

                                password = new string(password.Select(x => char.IsLetter(x) ? x : '*').ToArray());
                                password = new string(password.Select(x => char.IsDigit(x) ? x : '*').ToArray());

                                sb.Append("<td class=\"tcolumna2\"> " + password + "</td>");
                            }

                            sb.Append("<script type=\"text/javascript\">");
                            sb.Append("$('.tcolumna2').bind('cut copy paste', function (e) {");
                            sb.Append("e.preventDefault();");
                            sb.Append("});");
                            sb.Append(" </script>");
                            sb.Append("<td class=\"tcolumna3\"><img title=\"Dato sensible\" src=\"/Content/Images/Confidencialidad4.png\"></td>");
                            sb.Append("</tr>");
                        }
                       

                        break;

                    default:
                        if (printMetadata)
                        {
                            sb.AppendFormat("<tr id=\"trfield" + field.Id + "_" + schema.Id + "\"><td class=\"tcolumna1\" style=\"width: 220px;\"><span title=\"{0}\" class=\"tooltipMeta\" onclick=\"javascript:copy(this);\" style=\"cursor:pointer\" value=\"{0}\">" + field.Name.SingleString + ":</span></td>", field.Code);

                            value = field.ViewValue(helper, value.ToString(), content);

                            sb.Append("<td class=\"tcolumna2\"> " + value + "</td>");

                            sb.Append("</tr>");
                        }
                        
                        break;
                }
            }


            return sb.ToString();
        }

        /// <summary>
        /// Obtiene el valor del campo variable y llama a la función que lo pinta
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="sb"></param>
        /// <param name="field"></param>
        /// <param name="schema"></param>
        /// <param name="content">Contenido estático que contiene los campos variables</param>
        /// <returns></returns>
        public static string CustomField(this HtmlHelper helper, StringBuilder sb, Field field, Schema schema, StaticContent content)
        {
            // Obtengo el valor para este campo
            bool hasValue = false;
            FieldValue fieldValue = null;

            if (content != null)
            {
                foreach (var f in content.FieldValues)
                {
                    if (f.Field == field)
                    {
                        fieldValue = f;
                        hasValue = true;
                        break;
                    }
                }
            }

            if (!hasValue)
            {
                fieldValue = new FieldValue
                {
                    Field = field,
                    Value = field.GetDefaultValue()
                };
            }

            sb.Append(DrawField(helper, field, fieldValue, content));

            sb.Append(helper.ValidationMessage("field" + field.Id + "_" + schema.Id));

            return sb.ToString();
        }

        /// <summary>
        /// Pinta los controles de los campos variables en función del tipo ( TODO :: completar los tipos que faltan)
        /// </summary>
        /// <param name="helper"></param>        
        /// <param name="field"></param>
        /// <param name="fieldValue"></param>
        /// <param name="content"></param>
        private static StringBuilder DrawField(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            var sb = new StringBuilder();

            sb.Append(field.DrawHtml(helper, field, fieldValue, content));

            //Añadimos el tooltip
            if (!string.IsNullOrEmpty(field.Description.SingleString))
            {
                sb.AppendLine(helper.HelpTooltip(HttpUtility.HtmlDecode(field.Description.SingleString), 0, false, "help_field" + field.Id + "_" + field.Schema.Id, HttpUtility.HtmlDecode(field.Description.SingleString)).ToString());
            }

            return sb;
        }


        public static string UserSearchableFields(this HtmlHelper helper, IList<Schema> customSchemas)
        {
            var sb = new StringBuilder();

            foreach (var customSection in customSchemas)
            {
                SearchableFields(helper, sb, customSection.Fields);
            }

            return sb.ToString();
        }

        /// <summary>
        /// Función para obtener todos los campos variables que son buscables
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="sb"></param>
        /// <param name="fields"></param>
        /// <returns></returns>
        public static StringBuilder SearchableFields(this HtmlHelper helper, StringBuilder sb, IList<Field> fields)
        {
            foreach (var field in fields)
            {
                if (field.Searchable)
                {
                    sb.Append(field.Name.ToString(Thread.CurrentThread.CurrentCulture.Name));

                    // TODO :: arreglar esto para que no haga falta pasarle la sección
                    sb.Append(DrawField(helper, field, null, null));
                }
            }

            return sb;
        }

        public static string GetAttributesMetadataInfoRiskAssessment(this HtmlHelper helper, StaticContent content)
        {
            var type = content.GetTypeUnproxied().Name;
            var field = content.GetFieldValue("InfoRiskAssessment_" + type);
            if (field != null && field.Field.Type == "InfoRiskAssessment" && !string.IsNullOrEmpty(field.Value) && !string.IsNullOrEmpty(field.Field.MinValue))
            {
                var values = field.Value.Split('|');
                var list = (values.FirstOrDefault(x => x.Contains("list=")) ?? "").Replace("list=", "");
                if (!string.IsNullOrEmpty(list))
                {
                    var colors = field.Field.MinValue.Split(';');
                    var pos = Convert.ToInt16(list);
                    var infoRiskAssessment = new Core.Web.Metadata.InfoRiskAssessmentField();
                    return colors.Length >= pos ? "{\"style\": \"background-color: " + colors[pos - 1] + "\", \"title\":\"" + infoRiskAssessment.GetList()[list] + "\"}" : "";
                }
            }
            return "";
        }
        public static string GetColorAssignPermissions(this HtmlHelper helper, StaticContent content)
        {
            var EntityName = content.GetType().Name;
            var XmlPath = GetPathAssignPermission("AssignPermission");
            if (string.IsNullOrEmpty(XmlPath)) return string.Empty;

            XmlDocument XmlAssignPermission = ReadXmlAssignPermission(XmlPath);
            if (XmlAssignPermission != null)
            {
                var Entitys = LoadXmlAssignPermission(XmlAssignPermission);
                XmlNodeList AllEntity = ((XmlElement)Entitys[0]).GetElementsByTagName("Entity");
                if (AllEntity != null)
                {
                    foreach (XmlElement Entity in AllEntity)
                    {
                        if (Entity.GetAttribute("Name") == EntityName)
                        {
                            XmlNodeList AllLevelRisk = Entity.GetElementsByTagName("LevelRisk");
                            if (AllLevelRisk != null)
                            {
                                foreach (XmlElement LevelRisk in AllLevelRisk)
                                {
                                    if (LevelRisk.GetAttribute("Code") == (content.RiskLevelInformation ?? "0"))
                                    {
                                        return "{\"style\": \"background-color: " + LevelRisk.GetAttribute("Color") + "\", \"title\":\"" + LevelRisk.GetAttribute("Name") + "\"}";
                                    }
                                }
                            }
                        }
                    }
                }
            }

            return string.Empty;
        }
        public static XmlDocument ReadXmlAssignPermission(string file)
        //---------------------------------Funcion que lee el archivo de configuracion y lo devuelve cargado en un XmlDocument--------------------------------  
        {
            try
            {
                var xmlDocument = new XmlDocument();
                xmlDocument.XmlResolver = null;
                var xmlReaderSettings = new XmlReaderSettings();
                xmlReaderSettings.IgnoreComments = true;
                var xmlReader = XmlReader.Create(file, xmlReaderSettings);
                xmlDocument.Load(xmlReader);
                return xmlDocument;
            }
            catch (Exception)
            {
                return null;
            }

        }
        public static XmlNodeList LoadXmlAssignPermission(XmlDocument xmlDocument)
        {
            try
            {
                return xmlDocument.GetElementsByTagName("Entities");
            }
            catch (Exception)
            {
                return null;
            }
        }
        public static string GetPathAssignPermission(string Key)
        //------------------------------------Retorna la ruta del fichero de configuracion de la llave anteriormente ingresa------------------------------------------------------------------------------------------

        {
            var keyvalues = ConfigurationManager.AppSettings.Get(Key);
            if (keyvalues == null)
            {
                return string.Empty;
            }
            
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var fileRoute = Path.Combine(baseDirectory, keyvalues);
            if (!System.IO.File.Exists(fileRoute))
            {
                return string.Empty;
            }
            return fileRoute;
        }
        public static List<SelectListItem> ReadDescriptions()
        {
            List<SelectListItem> s1 = new List<SelectListItem>();
            s1.Add(new SelectListItem { Value = "1", Text = "1" });
            s1.Add(new SelectListItem { Value = "2", Text = "2" });
            s1.Add(new SelectListItem { Value = "3", Text = "3" });
           
            return s1;
        }
        public static List<SelectListItem> ConfidentialityType()
        {
            List<SelectListItem> s2 = new List<SelectListItem>();
            s2.Add(new SelectListItem { Value = "0", Text = "Dato público" });
            s2.Add(new SelectListItem { Value = "1", Text = "Dato semiprivado" });
            s2.Add(new SelectListItem { Value = "2", Text = "Dato privado" });
            s2.Add(new SelectListItem { Value = "3", Text = "Dato personal" });
            s2.Add(new SelectListItem { Value = "4", Text = "Dato sensible" });

            return s2;

        }
        public static List<SelectListItem> ShowFormat()
        {
            List<SelectListItem> s3 = new List<SelectListItem>();
            s3.Add(new SelectListItem { Value = "0", Text = "Seleccionar" });
            s3.Add(new SelectListItem { Value = "p1", Text = "Formato papel" });
            s3.Add(new SelectListItem { Value = "p2", Text = "Formato electronico" });
            s3.Add(new SelectListItem { Value = "p3", Text = "Formato objeto" });
            s3.Add(new SelectListItem { Value = "p4", Text = "otro formato" });

            
            return s3;

        }

    }
}
