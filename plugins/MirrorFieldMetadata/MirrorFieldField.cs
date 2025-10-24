using System.Text.RegularExpressions;
using System.Web;
using Adapting.Core.Web.Extensions;

namespace MirrorFieldMetadata
{
	using Adapting.Common.Util;
	using FluentNHibernate.Automapping;
    using System;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc.Html;
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Adapting.Common.Culture;
    using Adapting.Core.Attributes;
    using Adapting.Core.Contents;
    using Adapting.Core.Interfaces;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Metadata;
    using Adapting.Core.Workflow;
    using Adapting.Document.Domain;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Network.Providers;
    using System.ComponentModel.Composition.Hosting;

    [FieldImpl("MirrorField", Description = "Metadato espejo")]
    public class MirrorFieldField:Field
    {
        private ICustomFieldService customFieldService;

        private ICustomFieldService CustomFieldService
        {
            get
            {
                return customFieldService ?? (customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>());
            }
        }

        
        public override string Type
        {
            get { return "MirrorField"; }
        }

        public override IDictionary<string,string> ValidateDefinition()
        {
            return new Dictionary<string, string>();
        }

        public override string ValidateValue(string attemptedValue)
        {
            return string.Empty;
        }

        public override object Clone()
        {
            var mirrorField = new MirrorFieldField();
            return CloneValues(mirrorField);
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            return helper.TextBox("field" + field.Id + "_" + field.Schema.Id, fieldValue.Value);
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent staticContent)
        {
            var metadataCode = GetMetadataCode(value);

            if (staticContent == null) return ViewValue(helper, value);

            if (metadataCode.StartsWith("this."))
            {

                if (value.ToLower().StartsWith("this.author["))
                {
                    var internalCode = GetInternalMetadataCode(value);
                    var propertyAuthor = staticContent.GetType().GetProperty("Author");
                    string authorName = "";
                    FieldValue fieldvalueUser = null;
                    StaticContent actualContent5 = null;
                    if (propertyAuthor != null)
                    {
                        object authorObject = propertyAuthor.GetValue(staticContent, null);
                        authorName = authorObject.ToString();
                    }
                    var authorUser = GetUser(authorName);
                    if (authorUser != null) {
                        fieldvalueUser = GetFieldValue(internalCode, authorUser.Content, out actualContent5, false, authorUser);
                    }
                    if (fieldvalueUser == null) return MvcHtmlString.Empty;
                    return new MvcHtmlString(SpecialFunctions(value, fieldvalueUser.Field.ViewValue(helper, fieldvalueUser.Value, actualContent5).ToHtmlString()));
                }

                var realCode = metadataCode.Substring(5, metadataCode.Length - 5);
                string metadataValue = GetObjectValue(staticContent, staticContent.GetType(), realCode,helper);

                if (!string.IsNullOrEmpty(metadataValue))
                {
                    Field field = new StringField();
                    return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, metadataValue, staticContent).ToHtmlString()));
                }
            }

            if (metadataCode.StartsWith("parent."))
            {
                if (staticContent.Parent == null) return MvcHtmlString.Empty;
                var realCode = metadataCode.Substring(7, metadataCode.Length - 7);
                string metadataValue = string.Empty;

                if (realCode.ToLower() != "isrecord" && realCode.ToLower() != "mode")
                {
                    metadataValue = GetObjectValue(staticContent.Parent, staticContent.Parent.GetType(), realCode, helper);
                }                         

                Field field = new StringField();
                return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, metadataValue, staticContent).ToHtmlString()));                
            }


            //Buscando el padre que contenga el metadato
            StaticContent actualContent;
            var fv = GetFieldValue(value, staticContent, out actualContent);
            if (fv == null) return MvcHtmlString.Empty;

            if (value.ToLower().Contains("user(") && value.ToLower().EndsWith(")]") && fv.Field.Type == "RoleLink")
            {
                return new MvcHtmlString(SpecialFunctionsUserRoleLink(value, fv.Value, helper));
            }

            if (value.ToLower().Contains("groupsorg(") && value.ToLower().EndsWith(")"))
            {
                return new MvcHtmlString(SpecialFunctions(value, fv.Value));
            }
            if (fv.Field.Type == FieldType.ContactDataBaseLink)
            {
                return new MvcHtmlString(fv.Value);
            }
            else
            {
                return new MvcHtmlString(SpecialFunctions(value, fv.Field.ViewValue(helper, fv.Value, actualContent).ToHtmlString()));
            }

        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {
            var metadataCode = GetMetadataCode(value);
            var model = helper.ViewData.Model;
            var typeTmp = model.GetType().BaseType;
            var item = (typeTmp != null) ? typeTmp.GetProperty("Item") : null;

            if (item != null && item.CanRead)
            {
                StaticContent staticContent = item.GetValue(model, null) as StaticContent;

                if(staticContent == null)
                {
                    object ob = item.GetValue(model, null);

                    if(ob != null)
                    {
                        var hasContent = ob as IHasContent;

                        if(hasContent != null)
                        {
                            staticContent = hasContent.Content;
                        }
                    }
                }

                if (staticContent != null)
                {
                    if (metadataCode.StartsWith("this."))
                    {
                        if (value.ToLower().StartsWith("this.author["))
                        {
                            var internalCode = GetInternalMetadataCode(value);
                            var propertyAuthor = staticContent.GetType().GetProperty("Author");
                            string authorName = "";
                            FieldValue fieldvalueUser = null;
                            StaticContent actualContent5 = null;
                            if (propertyAuthor != null)
                            {
                                object authorObject = propertyAuthor.GetValue(staticContent, null);
                                authorName = authorObject.ToString();
                            }
                            var authorUser = GetUser(authorName);
                            if (authorUser != null)
                            {
                                fieldvalueUser = GetFieldValue(internalCode, authorUser.Content, out actualContent5, false, authorUser);
                            }
                            if (fieldvalueUser == null) return MvcHtmlString.Empty;
                            return new MvcHtmlString(SpecialFunctions(value, fieldvalueUser.Field.ViewValue(helper, fieldvalueUser.Value, actualContent5).ToHtmlString()));
                        }

                        Field field = null;
                        object o = item.GetValue(model, null);

                        if(o == null)
                        {
                            field = new StringField();
                            return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, string.Empty, staticContent).ToHtmlString()));
                        }

                        Type type = o.GetType();

                        var realCode = metadataCode.Substring(5, metadataCode.Length - 5);
                        string metadataValue = GetObjectValue(o, type, realCode,helper);

                        if(!string.IsNullOrEmpty(metadataValue))
                        {
                            field = new StringField();
                            return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, metadataValue, staticContent).ToHtmlString()));
                        }
                    }

                    if (metadataCode.StartsWith("parent."))
                    {
                        Field field = null;                        

                        if (staticContent.Parent == null)
                        {
                            field = new StringField();
                            return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, string.Empty, staticContent).ToHtmlString()));
                        }

                        Type type = staticContent.Parent.GetType();

                        var realCode = metadataCode.Substring(5, metadataCode.Length - 5);
                        string metadataValue = GetObjectValue(staticContent.Parent, type, realCode, helper);
                       
                        field = new StringField();
                        return new MvcHtmlString(SpecialFunctions(value, field.ViewValue(helper, metadataValue, staticContent).ToHtmlString()));                                            
                    }

                    //Buscando el padre que contenga el metadato
                    StaticContent actualContent;
                    var fv = GetFieldValue(value, staticContent, out actualContent);
                    if (fv == null) return MvcHtmlString.Empty;

                    if (value.ToLower().Contains("user(") && value.ToLower().EndsWith(")]") && fv.Field.Type == "RoleLink")
                    {
                        return new MvcHtmlString(SpecialFunctionsUserRoleLink(value, fv.Value, helper));
                    }
                    else
                    {
                        return new MvcHtmlString(SpecialFunctions(value, fv.Field.ViewValue(helper, fv.RawValue, actualContent).ToHtmlString()));
                    }
                }
            }

            return MvcHtmlString.Empty;
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            //if (content == null) return ViewValue(helper, value).ToHtmlString();
            ////Buscando el padre que contenga el metadato
            //StaticContent actualContent;
            //var fv = GetFieldValue(value, content, out actualContent);
            //if(fv == null) return ViewValue(helper, value).ToHtmlString();
            //return SpecialFunctions(value,fv.Field.StringValue(helper, fv.RawValue, actualContent));
            var metadataCode = GetMetadataCode(value);

            if (content == null) return string.Empty;

            if (metadataCode.StartsWith("this."))
            {
                if (value.ToLower().StartsWith("this.author["))
                {
                    var internalCode = GetInternalMetadataCode(value);
                    var propertyAuthor = content.GetType().GetProperty("Author");
                    string authorName = "";
                    FieldValue fieldvalueUser = null;
                    StaticContent actualContent5 = null;
                    if (propertyAuthor != null)
                    {
                        object authorObject = propertyAuthor.GetValue(content, null);
                        authorName = authorObject.ToString();
                    }
                    var authorUser = GetUser(authorName);
                    if (authorUser != null)
                    {
                        fieldvalueUser = GetFieldValue(internalCode, authorUser.Content, out actualContent5, false, authorUser);
                    }
                    if (fieldvalueUser == null) return string.Empty;
                    return SpecialFunctions(value, fieldvalueUser.Field.StringValue(helper, fieldvalueUser.Value, actualContent5));
                }

                var realCode = metadataCode.Substring(5, metadataCode.Length - 5);
                string metadataValue = GetObjectValue(content, content.GetType(), realCode, helper);

                if (!string.IsNullOrEmpty(metadataValue))
                {
                    Field field = new StringField();
                    return SpecialFunctions(value, field.StringValue(helper, metadataValue, content));
                }
            }

            if (metadataCode.StartsWith("parent."))
            {
                if (content.Parent == null) return string.Empty;
                var realCode = metadataCode.Substring(7, metadataCode.Length - 7);
                string metadataValue = string.Empty;

                if (realCode.ToLower() != "isrecord" && realCode.ToLower() != "mode")
                {
                    metadataValue = GetObjectValue(content.Parent, content.Parent.GetType(), realCode, helper);
                }
                
                Field field = new StringField();
                return SpecialFunctions(value, field.StringValue(helper, metadataValue, content));        
            }

            //Buscando el padre que contenga el metadato
            StaticContent actualContent;
            var fv = GetFieldValue(value, content, out actualContent);
            if (fv == null) return string.Empty;

            if (value.ToLower().Contains("user(") && value.ToLower().EndsWith(")]") && fv.Field.Type == "RoleLink")
            {
                return SpecialFunctionsUserRoleLink(value, fv.Value != null ? fv.Value : string.Empty, helper, true);
            }
            if (fv != null && fv.Field.Type == FieldType.ContactDataBaseLink)
            {
                return fv.Value != null ? fv.Value : string.Empty;
            }
            if (value.ToLower().Contains("groupsorg(") && value.ToLower().EndsWith(")"))
            {
                return SpecialFunctions(value, fv.Value != null ? fv.Value : string.Empty);
            }
            else
            {
                return SpecialFunctions(value, fv.Field.StringValue(helper, fv.Value != null ? fv.Value : string.Empty, actualContent));
            }
        }

        public override string GetFieldType(string value, StaticContent content)
        {         
            StaticContent actualContent;
            var fv = GetFieldValue(value, content, out actualContent);

            if (value.ToLower().Contains("user(") && fv.Field.Type == "RoleLink" && InternalUserRoleLinkTypeIsImage(value, fv.Value))
            {
                return "Image";
            }

            if (actualContent == null) return base.Type;
            return fv.Field.GetFieldType(fv.Value, actualContent);
        }

        public override string GetFieldRawValue(string value, StaticContent content)
        {
            StaticContent actualContent;
            var fv = GetFieldValue(value, content, out actualContent);
            if (actualContent == null) return base.GetFieldRawValue(value, content);
            return fv.Field.GetFieldRawValue(fv.Value, actualContent);
        }

        private string GetMetadataCode(string value)
        {
            if (value.ToLower().StartsWith("org(") && value.ToLower().EndsWith(")"))
            {
                value = value.Substring(4, value.Length - 5);
            }
            if (value.Contains('[') && value.Contains(']'))
            {
                return value.Split('[')[0];
            }
            if (value.ToLower().StartsWith("groupsorg(") && value.ToLower().EndsWith(")"))
            {
                value = value.Substring(10, value.Length - 11);
            }

            return value;
        }

        private string GetInternalMetadataCode(string value)
        {
            if (value.Contains('[') && value.Contains(']'))
            {
                return value.Split('[')[1].Split(']')[0].Split(',')[0];
            }
            return string.Empty;
        }

        private FieldValue GetFieldValue(string value, StaticContent content, out StaticContent contentResult, bool parents = true, object obj = null)
        {
            var metadataCode = GetMetadataCode(value);
            var internalMetadataCode = GetInternalMetadataCode(value);

            if (metadataCode.StartsWith("this."))
            {
                contentResult = content;
                Field field = null;
                object objToSearch = obj ?? content;
                Type type = objToSearch.GetType();

                var realCode = metadataCode.Substring(5, metadataCode.Length - 5);
                string metadataValue = GetObjectValue(objToSearch, type, realCode);

                if (string.IsNullOrEmpty(metadataValue))
                {
                    StaticContent actualContent1;
                    var realvalue = value.Substring(5, value.Length - 5);
                    var fv1 = GetFieldValue(realvalue, content, out actualContent1, false);
                    if (fv1 != null)
                    {
                        return fv1;
                    }
                    else
                    {
                        field = new StringField();
                        return new FieldValue { Field = field, RawValue = metadataValue };
                    }
                }
                else
                {
                    field = new StringField();
                    return new FieldValue {Field = field, RawValue = metadataValue};
                }
            }

            if (metadataCode.StartsWith("parent."))
            {
                contentResult = content;
                Field field = null;
                field = new StringField();
                string metadataValue = string.Empty;

                if (content.Parent == null) return new FieldValue { Field = field, RawValue = metadataValue };
                var realCode = metadataCode.Substring(7, metadataCode.Length - 7);                

                if (realCode.ToLower() != "isrecord" && realCode.ToLower() != "mode")
                {
                    metadataValue = GetObjectValue(content.Parent, content.Parent.GetType(), realCode);
                }
                
                return new FieldValue { Field = field, RawValue = metadataValue };                
            }

            //Buscando el padre que contenga el metadato
            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
            if (parents)
            {
                contentResult = GetParentMetadata(content, metadataCode, documentService);
                if (contentResult == null) return null;
            }
            else
            {
                contentResult = content;
            }
            //var fv = contentResult.FieldValues.FirstOrDefault(x => x.Field.Code == metadataCode);
            var fv = CustomFieldService.GetFieldValueContent(contentResult, metadataCode);
            if (fv == null) return null;
            if (!internalMetadataCode.IsNullOrEmpty())
            {
                StaticContent actualContent;

                switch (fv.Field.GetFieldType(fv.Value, contentResult))
                {
                    case "OrganizationDataBaseLink":
                    case "CustomOrganizationDataBaseLink":
                    case "Organization":
                        if (string.IsNullOrEmpty(fv.Value)) return null;
                        var organization = GetOrganization(fv.Value);
                        if (organization == null) return null;                   
                        var fvOrg = GetFieldValue(internalMetadataCode, organization.Content, out actualContent, false, organization);
                        if (fvOrg != null) return fvOrg;
                        break;
                    case "User":
                        if (string.IsNullOrEmpty(fv.Value)) return null;
                        var user = GetUser(fv.Value);
                        if (user == null) return null;                    
                        var fvUser = GetFieldValue(internalMetadataCode, user.Content, out actualContent, false, user);
                        if (fvUser != null) return fvUser;
                        break;
                    case "CaseFolder":
                        if (string.IsNullOrEmpty(fv.Value)) return null;
                        Guid cfId;
                        var caseFolder = Guid.TryParse(fv.Value, out cfId) ? documentService.GetCaseFolder(cfId) : documentService.GetCaseFolder(fv.Value);
                        if (caseFolder == null) return null;                 
                        var fvCf = GetFieldValue(internalMetadataCode, caseFolder, out actualContent, false, caseFolder);
                        if (fvCf != null) return fvCf;
                        break;
                    case "Document":
                        if (string.IsNullOrEmpty(fv.Value)) return null;
                        Guid id;
                        var document = Guid.TryParse(fv.Value, out id) ? documentService.GetDocument(id) : documentService.GetDocument(fv.Value);
                        if (document == null) return null;              
                        var fvDc = GetFieldValue(internalMetadataCode, document, out actualContent, false, document);
                        if (fvDc != null) return fvDc;
                        break;                    
                    case "ContactDataBaseLink":
                        if (string.IsNullOrEmpty(fv.Value)) return null;
                        var baseContact = GetBaseContact(fv.Value, fv.Field);                      
                        if (baseContact == null) return null;
                        var property = internalMetadataCode;
                        string msgSplit = string.Empty;
                        if (internalMetadataCode.StartsWith("this."))
                        {
                            property = internalMetadataCode.Split('.')[1];
                            if(property.Contains("|"))
                            {
                                msgSplit = property;
                                property = property.Split('|')[0];
                            }
                        }
                        string metadataValue = GetObjectValue(baseContact, baseContact.GetType(), property);

                        if(property.ToLower() == "country")
                        {
                            metadataValue = GetCountryViewValue(metadataValue);
                            string metadataValueDev = string.Empty;

                            if (!string.IsNullOrEmpty(metadataValue))
                            {
                                try
                                {
                                    if (!string.IsNullOrEmpty(msgSplit))
                                    {
                                        msgSplit = msgSplit.ToLower().Replace("country|", "");
                                        var val = msgSplit.Split('|');
                                        var countrys = metadataValue.Split(',');

                                        for (int i = 0; i < countrys.Length; i++)
                                        {
                                            if (val.Length < i) break;

                                            if (val[i].ToLower() == "true")
                                            {
                                                if (i == (val.Length - 1))
                                                {
                                                    metadataValueDev = metadataValueDev + countrys[i];
                                                }
                                                else
                                                {
                                                    metadataValueDev = metadataValueDev + countrys[i] + ", ";
                                                }
                                            }
                                        }
                                        metadataValue = metadataValueDev;
                                    }
                                }
                                catch (Exception e)
                                {
                                    metadataValue = "   ";
                                }
                            }

                        }
                        var field = new ContactDataBaseLinkField();
                        return new FieldValue { Field = field, RawValue = metadataValue };                       
                        break;                     

                }
            }
            return fv;
        }

        private Folder GetParentMetadata(StaticContent content, string value, IDocumentService documentService)
        {
            var isParent = false;
            Folder folder;
            while (true)
            {
                if (content == null || content.Parent == null) return null;
                folder = documentService.GetFolder(!isParent ? content.Parent.Id : content.Id);
                //if (folder.FieldValues.Any(x => x.Field.Code == value)) return folder;
                if (CustomFieldService.GetFieldValueContent(folder, value) != null) return folder;
                content = folder.Parent;
                isParent = true;
            }
        }

        public override MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Empty;
        }

        public override MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            return MvcHtmlString.Empty;
        }

        private static string GetObjectValue(object obj, Type type, string propertyName)
        {
            return GetObjectValue(obj, type, propertyName, null);
        }

        private static string GetObjectValue(object obj, Type type, string propertyName,HtmlHelper helper)
        {
            string value = string.Empty;
            PropertyInfo propertyInfo;

            switch (propertyName.ToLower())
            {
                case "title":

                    propertyInfo = type.GetProperty("Title");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            var cultureString = o as CultureString;

                            if (cultureString != null)
                                value = cultureString.SingleString;
                        }
                        
                    }

                    break;

                case "entitytypename":

                    propertyInfo = type.GetProperty("EntityType");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            var entityType = o as EntityTypeBase;

                            if (entityType != null)
                                value = entityType.Name.ToString();
                        }
                        
                    }

                    break;

                case "code":
                    propertyInfo = type.GetProperty("Code");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "author":
                    propertyInfo = type.GetProperty("Author");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "datecreated":
                    propertyInfo = type.GetProperty("DateCreated");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            var date = (DateTime)o;
                            value = date.ToLocalTime().ToString();
                        }
                    }
                    break;
                case "officialdate":
                    propertyInfo = type.GetProperty("OfficialDate");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o!=null)
                        {
                            var date = (DateTime)o;
                            value = date.ToLocalTime().ToString();
                        }
                        
                    }
                    break;

                case "datemodified":
                    propertyInfo = type.GetProperty("DateModified");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            var date = (DateTime)o;
                            value = date.ToLocalTime().ToString();
                        }
                    }
                    break;

                case "description":
                    propertyInfo = type.GetProperty("Description");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            CultureString culture = (CultureString)o;
                            value = culture.SingleString;
                        }
                    }
                    break;

                case "workflowstate":
                    propertyInfo = type.GetProperty("WorkflowState");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (helper!= null)
                        {
                            value = helper.Resource("Workflow, " + o.ToString()).SanitizeWorkflow();
                            break;
                        }
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "workflowstatedate":
                    propertyInfo = type.GetProperty("WorkflowStateDate");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "isrecord":
                    propertyInfo = type.GetProperty("IsRecord");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "mode":
                    propertyInfo = type.GetProperty("Mode");

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;
                case "entitytypecode":

                    propertyInfo = type.GetProperty("EntityType");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            var entityType = o as EntityTypeBase;

                            if (entityType != null)
                                value = string.Format("{0} ({1})", entityType.Name.ToString(), entityType.Code);
                        }
                       
                    }

                    break;
                case "email":
                    propertyInfo = type.GetProperty("Email");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                            value = o != null ? o.ToString() : string.Empty;
                    }
                    break;
                case "fullname":
                    propertyInfo = type.GetProperty("FullName");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            string fullName = o.ToString();
                            var nameAndLastName = "";
                            if (fullName.Contains(","))
                            {
                                nameAndLastName = string.Format("{0} {1}", fullName.Split(',').Last().Trim(), fullName.Split(',').First());
                            }
                            else
                            {
                                nameAndLastName = fullName;
                            }
                            value = nameAndLastName;
                        }
                    }
                    break;
                case "logonexpirationdate":
                    propertyInfo = type.GetProperty("LogOnExpirationDate");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                            value = o != null ? o.ToString() : string.Empty;
                    }
                    break;

                case "trdentitytype":
                    var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                    propertyInfo = type.GetProperty("TrdEntityType");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            Guid.TryParse(o.ToString(), out Guid idEntityType);
                            var entityType = customFieldService.GetEntityType(idEntityType);
                            if (entityType != null)
                            {
                                if (entityType != null)
                                    value = entityType.Code.ToString();
                            }
                        }
                        
                    }

                    break;
                case "trdversionid":
                    var trdversionService = ServiceLocator.Current.GetInstance<ITrdVersionService>();
                    propertyInfo = type.GetProperty("TrdVersionId");

                    if (propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        if (o != null)
                        {
                            Guid.TryParse(o.ToString(), out Guid idTrdVersion);
                            var trdVersion = trdversionService.GetTrdVersion(idTrdVersion);
                            if (trdVersion != null)
                            {
                                if (trdVersion != null)
                                    value = trdVersion.VersionLabel.ToString();
                            }
                        }
                    }

                    break;
                default :
                    propertyInfo = type.GetProperty(propertyName);

                    if(propertyInfo != null)
                    {
                        object o = propertyInfo.GetValue(obj, null);
                        value = o != null ? o.ToString() : string.Empty;
                    }
                    break;
            }

            var result = Regex.Replace(HttpUtility.HtmlDecode(value), @"<.*?>", String.Empty);
            return result;
        }

        private Organization GetOrganization(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            var org = Guid.TryParse(iden, out id) ? userService.GetOrganization(id) : userService.GetOrganization(iden);

            return org;
        }

        private BaseContact GetBaseContact(string value, Field field)
        {

            BaseContact baseContact = null;

            if (!string.IsNullOrEmpty(field.MinValue) && !string.IsNullOrEmpty(value))
            {
                var typesSelected = field.MinValue.Split(',');
                var provider = ServiceLocator.Current.GetInstance<BaseContactProvider>();

                foreach (var typeSelected in typesSelected)
                {
                    var type = provider.GetContactType(typeSelected);

                    if (type != null)
                    {
                        var catalog = new AssemblyCatalog(type.Assembly);
                        var container = new CompositionContainer(catalog);

                        var baseContactService = container.GetExportedValues<IBaseContactService>().FirstOrDefault();

                        Guid guid;

                        if (baseContactService != null)
                        {
                            baseContact = Guid.TryParse(value, out guid) ? baseContactService.GetBaseContact(guid) : baseContactService.GetBaseContact(value);
                        }

                        if (baseContact != null)
                        {
                            break;
                        }
                    }
                }
            }

            return baseContact;
        }

        private User GetUser(string value)
        {
            var iden = value;

            if (value.EndsWith(","))
            {
                iden = value.Substring(0, value.Length - 1);
            }

            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            Guid id;
            var user = Guid.TryParse(iden, out id) ? userService.GetUser(id) : userService.GetUser(iden);

            return user;
        }

        private string SpecialFunctions(string originalMetadata, string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            if (originalMetadata.ToLower().StartsWith("org(") && originalMetadata.ToLower().EndsWith(")"))
            {
                return SpecialFunctionsOrg(value);
            }
            if (originalMetadata.ToLower().Contains("groupsorg(") && originalMetadata.ToLower().EndsWith(")"))
            {
                return SpecialFuntionsGroupsorg(value);
            }
            return value;
        }

        private string SpecialFunctionsOrg(string value)
        {
            var result = "";
            var first = true;
            var some = false;
            foreach (var codeOrg in value.Split(','))
            {
                if (!first)
                {
                    result += ", ";
                }

                var org = GetOrganization(codeOrg);
                if (org != null)
                {
                    some = true;
                    result += string.Format("{0} ({1})", org.Name, org.Code);
                }
                else
                {
                    result += codeOrg;
                }

                first = false;
            }
            return some ? result : value;
        }

        private string SpecialFunctionsUserRoleLink(string originalMetadata, string value, HtmlHelper helper, bool isStringValue = false)
        {
            //Traer un metadato de los usuarios dentro de un RoleLink
            if (string.IsNullOrEmpty(value)) return string.Empty;
            var userMetadataCode = originalMetadata.Split('(')[1].Split(')')[0].Split(',')[0];
            string[] roleLink = value.Split(',');
            List<User> usersRol = new List<User>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            StaticContent actualContent6 = null;
            FieldValue fvUserMetadata = null;
            var result = "";
            //Obtener los usuarios que hay en el RoleLink
            foreach (var role in roleLink)
            {
                var startsWith = role.Substring(0, 1);
                var Id = role.Substring(2, role.Length - 2);
                if (startsWith == "u")
                {
                    var userRol = userService.GetUser(Guid.Parse(Id));
                    actualContent6 = null;
                    fvUserMetadata = null;
                    if (userRol != null)
                    {
                        usersRol.Add(userRol);
                    }
                }
            }

            if (usersRol.Count > 0)
            {
                for (int i = 0; i < usersRol.Count; i++)
                {
                    var userR = usersRol[i];
                    fvUserMetadata = GetFieldValue(userMetadataCode, userR.Content, out actualContent6, false, userR);
                    if (fvUserMetadata != null)
                    {
                        if (Guid.TryParse(fvUserMetadata.Value, out Guid _value))
                        {
                            var documentService = ServiceLocator.Current.GetInstance<IDocumentService>();
                            switch (fvUserMetadata.Field.Type)
                            {
                                case "Folder":
                                    var folder = documentService.GetFolder(_value);
                                    result += string.Format("{0}", folder.Name);
                                    break;
                                case "Document":                                   
                                    var doc = documentService.GetDocument(_value);                                 
                                    result += string.Format("{0}", doc.Name);
                                    break;
                                case "CaseFolder":
                                    var caseFolder = documentService.GetCaseFolder(_value);
                                    result += string.Format("{0}", caseFolder.Name);
                                    break;
                                case "OrganizationDataBaseLink":
                                case "CustomOrganizationDataBaseLink":
                                case "Organization":
                                    var organization = userService.GetOrganization(_value);
                                    result += string.Format("{0}", organization.Name);
                                    break;
                                case "Image":
                                    if (isStringValue)
                                    {                                        
                                        return fvUserMetadata.Field.StringValue(helper, fvUserMetadata.Value, userR.Content);
                                    }
                                    else
                                    {
                                        return fvUserMetadata.Field.ViewValue(helper, fvUserMetadata.Value, userR.Content).ToHtmlString();
                                    }                                 
                                    break;
                            }                     
                        }
                        else
                        {
                            result += string.Format("{0}", fvUserMetadata.Value);
                        }
                       
                    }

                    if (i != usersRol.Count - 1)
                    {
                        result += " | ";
                    }
                }
            }

            return result;
        }

        private bool InternalUserRoleLinkTypeIsImage(string originalMetadata, string value)
        {
            //Traer un metadato de los usuarios dentro de un RoleLink
            if (string.IsNullOrEmpty(value)) return false;
            var userMetadataCode = originalMetadata.Split('(')[1].Split(')')[0].Split(',')[0];
            string[] roleLink = value.Split(',');
            List<User> usersRol = new List<User>();
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            StaticContent actualContent6 = null;
            FieldValue fvUserMetadata = null;
            var result = "";
            //Obtener los usuarios que hay en el RoleLink
            foreach (var role in roleLink)
            {
                var startsWith = role.Substring(0, 1);
                var Id = role.Substring(2, role.Length - 2);
                if (startsWith == "u")
                {
                    var userRol = userService.GetUser(Guid.Parse(Id));
                    actualContent6 = null;
                    fvUserMetadata = null;
                    if (userRol != null)
                    {
                        usersRol.Add(userRol);
                    }
                }
            }

            if (usersRol.Count > 0)
            {
                for (int i = 0; i < usersRol.Count; i++)
                {
                    var userR = usersRol[i];
                    fvUserMetadata = GetFieldValue(userMetadataCode, userR.Content, out actualContent6, false, userR);
                    if (fvUserMetadata != null)
                    {
                        if (Guid.TryParse(fvUserMetadata.Value, out Guid _value))
                        {                                        
                                                     
                            if(fvUserMetadata.Field.Type == "Image")
                            {
                                return true;
                            }
                        }                    

                    }                   
                }
            }

            return false;
        }

        private string SpecialFuntionsGroupsorg (string value)
        {
            var result = "";
            var first = true;
            var orgGroups = new HashSet<string>();

            foreach (var orgcod in value.Split(','))
            {
                var organization = GetOrganization(orgcod);
                if (organization != null)
                {
                    var orggroup = organization.OrganizationGroups;
                    if (orggroup != null)
                    {
                        foreach (var organizationGroup in orggroup)
                        {
                            orgGroups.Add(string.Format("{1} ({0})", organizationGroup.Code, organizationGroup.Name));
                        }
                    }/*
                    else
                    {
                        orgGroups.Add(organization.Name + " (" + organization.Code + ")");
                    }*/
                }
            }

            foreach (var orgGroup in orgGroups)
            {
               if (!first)
                {
                    result += ", ";
                }

                result += orgGroup;
                first = false;
            }

            return result;
        }

        private string GetCountryViewValue(string value)
        {
            var listlevel = 1;
            var nameResult = string.Empty;
            var countries = CustomFieldService.GetMasterList("Countries");
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            var currentList = countries;

            if (countries != null)
            {
                foreach (var reference in value.Split(','))
                {
                    if (listlevel == 1)
                    {
                        var rootElement = (from e in countries.ListElements
                                           where e.Id == int.Parse(reference)
                                           select e).FirstOrDefault();

                        if (rootElement != null)
                        {
                            if (rootElement.IsInactive)
                            {
                                nameResult = string.Format("{0} (Inactivo)", rootElement.Value.SingleString);
                            }
                            else
                            {
                                nameResult = string.Format("{0}", rootElement.Value.SingleString);
                            }

                            currentList = rootElement.ChildList;
                        }
                    }
                    else
                    {
                        if (reference != null && !string.IsNullOrEmpty(reference))
                        {
                            var result =
                                currentList.ListElements.SingleOrDefault(x => x.Id == int.Parse(reference));

                            if (result != null)
                            {
                                currentList = result.ChildList;

                                if (result.IsInactive)
                                {
                                    nameResult = nameResult + ", " + string.Format("{0} (Inactivo)", result.Value.SingleString);
                                }
                                else
                                {
                                    nameResult = nameResult + ", " + string.Format("{0}", result.Value.SingleString);
                                }
                            }
                        }
                    }
                    listlevel++;
                }
            }

            return nameResult;
        }

    }
}