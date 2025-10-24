using Microsoft.Practices.ServiceLocation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Document.Metadata
{
    using Adapting.Common.Util;
    using Adapting.Core.Attributes;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;
    using Adapting.Core.Metadata;
    using Adapting.Core.Web.Extensions;
    using Adapting.Core.Web.Settings;
    using Adapting.Document.Domain;
    using Adapting.Document.Serializers;
    using Adapting.Document.Utils;
    using System.Configuration;
    using System.IO;
    using System.Net;
    using System.Security.Principal;
    using System.Xml;
    using System.Xml.Serialization;

    [FieldImpl("SignPdf", Description = "Campo para firmar Pdf de manera (digital/mecánica)")]
    public class SignPdfField : Field
    {
        public override string Type
        {
            get { return FieldType.SignPdf; }
        }

        public override IDictionary<string, string> ValidateDefinition()
        {
            var result = new Dictionary<string, string>();
            return result;
        }

        [Obsolete("Este método debe ser reemplazado por ValidateValue(string attemptedValue, StaticContent content)")]
        public override string ValidateValue(string attemptedValue)
        {
            return string.Empty;
        }

        public override string ValidateValue(string attemptedValue, StaticContent content)
        {
            return string.Empty;
        }

        public override object Clone()
        {
            var aboxSignTokenField = new SignPdfField();
            return CloneValues(aboxSignTokenField);
        }


        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var signatures = value.Split(',');

                foreach (var sign in signatures)
                {
                    var signatureState = new SignatureStatusStringBuilder(sign);
                    bool isboolean;

                    //Validamos 1 y 0 para el caso de los documentos creados desde formularios
                    var rvalue = signatureState.State == "1" ? "true" : signatureState.State == "0" ? "false" : signatureState.State;
                    if (Boolean.TryParse(rvalue, out isboolean))
                    {
                        if (isboolean == false)
                        {
                            return isboolean.ToString();
                        }
                    }
                }

                return "True";
            }

            return helper.Resource("Core, Empty");
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            return DrawHtml(helper, this, content.GetFieldValue(this.Code), content, true);
        }

        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (content == null)
            {
                return new MvcHtmlString(string.Empty);
            }

            return DrawHtml(helper, this, content.GetFieldValue(this.Code), content, false);
        }

        /// <summary>
        /// Verifica si el documento y el usuario actual este habilitado para firmar.
        /// </summary>
        /// <returns></returns>
        public virtual bool IsAvailableToSign(StaticContent content)
        {
            try
            {
                FieldValue fieldValue = content.GetFieldValue(this.Code);
                var stringBuilderMax = new SignPdfStringBuilder(fieldValue.Field.MaxValue);
                var doc = content as Document;

                if (doc == null || doc.MainFile == null)
                {
                    return false;
                }

                if (!doc.MainFile.Path.ToLower().Contains(".pdf"))
                {
                    return false;
                }

                if (stringBuilderMax.EnabledStates.ToLower() != doc.WorkflowState.ToLower())
                {
                    return false;
                }

                if (!ValidateFieldSign(stringBuilderMax.SignatureGraph))
                {
                    return false;
                }

                var stringBuilder = new SignPdfStringBuilder(fieldValue.Field.MinValue);
                if (!string.IsNullOrEmpty(fieldValue.Field.MinValue))
                {
                    var attempts = fieldValue?.Value?.Split(',').ToList().Count;
                    attempts = attempts == null ? 0 : attempts;

                    var maxNum = int.TryParse(stringBuilder.MaxNumberOfSignature, out int maxNumberOfSignature) ? maxNumberOfSignature : 0;

                    if (maxNum > 0 && attempts >= maxNum)
                    {
                        return false;
                    }
                }

                var userService = ServiceLocator.Current.GetInstance<IUserService>();
                var userName = userService.GetUser(HttpContext.Current.User.Identity.Name);
                if (doc.IsLocked && doc.LockedBy != userName.UserName)
                {
                    return false;
                }

                var tipo = userName.Content.GetFieldValue("signatureType");
                if (tipo != null && !string.IsNullOrEmpty(tipo.Value))
                {
                    bool.TryParse(tipo.Value, out bool _typeSign);

                    if (_typeSign)
                    {
                        //Digital
                        if (!string.IsNullOrEmpty(fieldValue?.Value))
                        {
                            var signers = fieldValue?.Value.Split(',');
                            var signatureStatus = signers.Select(x => new SignatureStatusStringBuilder(x));
                            var fieldva = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                            if (!string.IsNullOrEmpty(fieldva.Value))
                            {
                                var userSign = fieldva?.Value?.Split(',');

                                var userNoSign = string.Empty;
                                foreach (var idUser in userSign)
                                {
                                    if (!Guid.TryParse(idUser.Replace("u_", ""), out Guid g))
                                    {
                                        continue;
                                    }
                                    var user = userService.GetUser(g);
                                    if (!signatureStatus.Any(x => x.Author == user.UserName))
                                    {
                                        var tipoNoSign = user.Content.GetFieldValue("signatureType");
                                        if (tipoNoSign != null && !string.IsNullOrEmpty(tipoNoSign.Value))
                                        {
                                            bool.TryParse(tipoNoSign.Value, out bool _typeNoSign);

                                            if (!_typeNoSign)
                                            {
                                                if (stringBuilder.SignatureType == "digital")
                                                {
                                                    return false;
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(stringBuilderMax.SignatureRoles))
                            {
                                var fieldva = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                                if (!string.IsNullOrEmpty(fieldva.Value))
                                {
                                    var userSign = fieldva?.Value?.Split(',');
                                    foreach (var idUser in userSign)
                                    {
                                        if (!Guid.TryParse(idUser.Replace("u_", ""), out Guid g))
                                        {
                                            continue;
                                        }
                                        var user = userService.GetUser(g);
                                        var tipoNoSign = user.Content.GetFieldValue("signatureType");
                                        if (tipoNoSign != null && !string.IsNullOrEmpty(tipoNoSign.Value))
                                        {
                                            bool.TryParse(tipoNoSign.Value, out bool _typeNoSign);

                                            if (!_typeNoSign)
                                            {
                                                if (stringBuilder.SignatureType == "digital")
                                                {
                                                    return false;
                                                }
                                            }
                                        }

                                    }
                                }
                            }
                        }
                    }
                }

                var currentUser = HttpContext.Current.User;
                var perm = this.EditRoles.Cast<Role>().Any(role => (currentUser != null && (currentUser.IsInRole(role.Code) || currentUser.IsInRole(Role.Partner))) || role.Code == Role.All);
                if (!perm) return perm;

                if (stringBuilderMax != null && !string.IsNullOrEmpty(stringBuilderMax.SignatureRoles))
                {
                    FieldValue usersPerm = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                    if (usersPerm != null && !string.IsNullOrEmpty(usersPerm.Value))
                    {
                        return usersPerm.Value.Contains(userName.Id.ToString());
                    }
                }

            }
            catch (Exception)
            {
                return false;
            }

            return false;
        }

        private MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content, bool edit)
        {
            Document doc = (Document)content;
            var userService = ServiceLocator.Current.GetInstance<IUserService>();
            bool hasError = false;

            var currentUser = HttpContext.Current.User;
            var userName = userService.GetUser(HttpContext.Current.User.Identity.Name);
            var perm = this.EditRoles.Cast<Role>().Any(role => (currentUser != null && (currentUser.IsInRole(role.Code) || currentUser.IsInRole(Role.Partner))) || role.Code == Role.All);
            var userExist = false;
            var stringBuilderMax = new SignPdfStringBuilder(field.MaxValue);
            FieldValue usersPerm = null;
            if (stringBuilderMax != null && !string.IsNullOrEmpty(stringBuilderMax.SignatureRoles))
            {
                usersPerm = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                if (usersPerm != null && !string.IsNullOrEmpty(usersPerm.Value))
                {
                    userExist = usersPerm.Value.Contains(userName.Id.ToString());
                }



            }

            var sb = new StringBuilder();
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);


            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);

            sb.Append("<script>");

            sb.Append("var urlGetState = '" + urlhelper.Content("~/Document/SignPdf/GetStateSign") + "';");
            sb.Append("var urlSaveSignatureValueInMetadata = '" + urlhelper.Content("~/Document/SignPdf/SaveSignatureValueInMetadata") + "';");
            sb.Append("var urlRemoveState = '" + urlhelper.Content("~/Document/SignPdf/RemoveStateSign") + "';");
            sb.Append("var urlSignatureRejected = '" + urlhelper.Content("~/Document/SignPdf/SignatureRejected") + "';");
            sb.Append("var urlSignPdfTooltip = '" + urlhelper.Content("~/Document/SignPdf/GetTooltip") + "';");
            sb.Append("var urlSignPdfRemoveUserSigner = '" + urlhelper.Content("~/Document/SignPdf/RemoveSignatureRejected") + "';");
            sb.Append("var rejectButtonPopup = '" + helper.Resource("Core, RejectSignature") + "';");
            sb.Append("var signatureButtonPopup = '" + helper.Resource("Core, ConfirmSignature") + "';");
            sb.Append("var cancelSignatureButtonPopup = '" + helper.Resource("Core, CancelSignature") + "';");
            sb.Append("var messageAlert = '" + helper.Resource("Messages, DocumentWillBeSignedWithoutAnImage") + "';");

            sb.Append("</script>");


            sb.Append(helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.SignPdf.js")));

            var url = GetPath();
            var mainFieldName = "Idfield" + field.Id + "-" + field.Schema.Id;

            sb.Append("<div id=\"mainContainer" + mainFieldName + "\">");
            sb.Append($"<span id='{fieldName}'>");
            sb.Append($"<span id='{fieldName}sign'>");

            string title = $"<a href=\"javaScript:openDialogPopup_SignPdfField('Popupsignpdf','{mainFieldName}','{url}', 'signpdf','{helper.Resource("Core, SignDocument")}', '{field.Id}','{content.Id}');\">" + helper.Resource("Core, SignDocument") + "</a>";

            if (ValidateFieldSign(stringBuilderMax.SignatureGraph))
            {

                if (doc.MainFile != null)
                {
                    if (!doc.MainFile.Path.ToLower().Contains(".pdf"))
                    {
                        title = $"<span>{helper.Resource("Core, AnnnexNotAPdf")}</span>";
                        hasError = true;
                    }
                }
                else
                {
                    title = $"<span>{helper.Resource("Core, MainAnnexNotFound")}</span>";
                    hasError = true;
                }
            }
            else
            {
                title = $"<span>{helper.Resource("Core, SignatureNoFound")}</span>";
                hasError = true;
            }
            var stringBuilder = new SignPdfStringBuilder(field.MinValue);
            if (!string.IsNullOrEmpty(field.MinValue))
            {
                var attempts = fieldValue?.Value?.Split(',').ToList().Count;
                attempts = attempts == null ? 0 : attempts;

                var maxNum = int.TryParse(stringBuilder.MaxNumberOfSignature, out int maxNumberOfSignature) ? maxNumberOfSignature : 0;

                if (maxNum > 0 && attempts >= maxNum)
                {
                    title = $"<span>{helper.Resource("Core, SignersLimitReached")}</span>";
                    hasError = true;
                }
            }

            var value = fieldValue?.Value;

            var currentSigner = GetUserInValue(value);
            if (currentSigner != null)
            {
                if (bool.TryParse(currentSigner.State, out bool state))
                {
                    if (currentSigner.SignatureType != "0")
                    {
                        var popup = $"<a href=\"javaScript:openDialogPopup_SignPdfField('Popupsignpdf','{mainFieldName}','{url}', 'signpdf','Firmar documento', '{field.Id}','{content.Id}', true);\">" + helper.Resource("Core, AddNewSignature") + "</a>";
                        title = "<span>" + (state ? string.Format("{0} {1}", helper.Resource("Core, SigninComplete"), popup) : helper.Resource("Core, SignatureRejected")) + "</span>";
                    }
                    else
                    {
                        title = "<span>" + (state ? helper.Resource("Core, SigninComplete") : helper.Resource("Core, SignatureRejected")) + "</span>";
                    }
                }
            }
            var states = stringBuilderMax.EnabledStates?.Split(',');
            if (states != null && !states.Any(x => x.Equals(doc.WorkflowState)))
            {
                title = "<span>" + helper.Resource("Core, HasNotPermissionToSignDocument") + "</span>";
                hasError = true;
            }
            if (doc.IsLocked && doc.LockedBy != userName.UserName)
            {
                title = "<span>" + helper.Resource("Core, HasNotPermissionToSignDocument") + "</span>";
                hasError = true;
            }
            if (!perm)
            {
                title = "<span>" + helper.Resource("Core, HasNotPermissionToSignDocument") + "</span>";
                hasError = true;
            }
            else if (!userExist)
            {
                title = "<span>" + helper.Resource("Core, HasNotPermissionToSignDocument") + "</span>";
                hasError = true;
            }

            var tipo = userName.Content.GetFieldValue("signatureType");
            if (tipo != null && !string.IsNullOrEmpty(tipo.Value))
            {
                bool.TryParse(tipo.Value, out bool _typeSign);

                if (_typeSign)
                {
                    //Digital
                    if (!string.IsNullOrEmpty(fieldValue?.Value))
                    {
                        var signers = fieldValue?.Value.Split(',');
                        var signatureStatus = signers.Select(x => new SignatureStatusStringBuilder(x));
                        var fieldva = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                        if (!string.IsNullOrEmpty(fieldva?.Value))
                        {
                            var userSign = fieldva.Value?.Split(',');

                            var userNoSign = string.Empty;
                            foreach (var idUser in userSign)
                            {
                                if (!Guid.TryParse(idUser.Replace("u_", ""), out Guid g))
                                {
                                    continue;
                                }
                                var user = userService.GetUser(g);
                                if (!signatureStatus.Any(x => x.Author == user.UserName))
                                {
                                    var tipoNoSign = user.Content.GetFieldValue("signatureType");
                                    if (tipoNoSign != null && !string.IsNullOrEmpty(tipoNoSign.Value))
                                    {
                                        bool.TryParse(tipoNoSign.Value, out bool _typeNoSign);

                                        if (!_typeNoSign)
                                        {
                                            if (stringBuilder.SignatureType == "digital")
                                            {
                                                title = "<span>" + helper.Resource("Core, missingMechanicalSignatures") + "</span>";
                                                hasError = true;
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(stringBuilderMax.SignatureRoles))
                        {
                            var fieldva = content.GetFieldValue(stringBuilderMax.SignatureRoles);
                            if (!string.IsNullOrEmpty(fieldva.Value))
                            {
                                var userSign = fieldva.Value?.Split(',');
                                foreach (var idUser in userSign)
                                {
                                    if (!Guid.TryParse(idUser.Replace("u_", ""), out Guid g))
                                    {
                                        continue;
                                    }
                                    var user = userService.GetUser(g);
                                    var tipoNoSign = user.Content.GetFieldValue("signatureType");
                                    if (tipoNoSign != null && !string.IsNullOrEmpty(tipoNoSign.Value))
                                    {
                                        bool.TryParse(tipoNoSign.Value, out bool _typeNoSign);

                                        if (!_typeNoSign)
                                        {
                                            if (stringBuilder.SignatureType == "digital")
                                            {
                                                title = "<span>" + helper.Resource("Core, missingMechanicalSignatures") + "</span>";
                                                hasError = true;
                                                break;
                                            }
                                        }
                                    }

                                }
                            }


                        }


                    }



                }
            }
            if (HasDigitalSignature(value) && !hasError)
            {
                if (currentSigner != null)
                {
                    if (bool.TryParse(currentSigner.State, out bool state))
                        title = "<span>" + (state ? helper.Resource("Core, SigninComplete") : helper.Resource("Core, SignatureRejected")) + "</span>";
                }
                else
                {
                    if (!CurrentUserHasDigitalSignature(field))
                    {
                        title = $"<span><a href=\"javaScript:openDialogPopup_SignPdfField('Popupsignpdf','{mainFieldName}','{url}', 'signpdf','{helper.Resource("Core, SignDocument")}', '{field.Id}','{content.Id}', true, true);\">{helper.Resource("Core, SignDocument")}</a></span>";
                    }
                    else
                    {
                        title = $"<a href=\"javaScript:openDialogPopup_SignPdfField('Popupsignpdf','{mainFieldName}','{url}', 'signpdf','{helper.Resource("Core, SignDocument")}', '{field.Id}','{content.Id}');\">" + helper.Resource("Core, SignDocument") + "</a>";
                    }
                }
            }

            string botonaux = string.Empty;
            if (!hasError && currentSigner != null && currentSigner.State == "ErrorServer")
            {
                botonaux += $"<a href=\"javaScript:openDialogPopup_SignPdfField('Popupsignpdf','{mainFieldName}','{url + "Mec"}', 'signpdf','{helper.Resource("Core, SignDocument")}', '{field.Id}','{content.Id}');\">" + helper.Resource("Core, SignDocumentAuxiliar") + "</a>";
            }


            sb.Append("<div id=\"mainContainer" + mainFieldName + "\">");
            sb.Append("<span id=\"Cselectorpermisos\" style=\"text-align: left;\">");
            sb.Append(title);
            sb.Append(botonaux);
            sb.Append("</span>");
            sb.Append("<br /><br />");
            sb.Append("<b>" + helper.Resource("Core, AccessLog") + "</b>");
            sb.Append("<div id=\"Permisosseleccionados\">");
            sb.Append($"<div id=\"picker-target-holder-{mainFieldName}\" class=\"picker-target-list\" style=\"min-height: 50px; min-width: 100px;\">");


            if (!string.IsNullOrEmpty(value))
            {
                var signatures = value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();
                foreach (var sign in signatures)
                {
                    var user = userService.GetUser(sign.Author);
                    var fullName = user != null ? $"{user.FullName} ({user.UserName})" : sign.Author;

                    var isPartnerOrAdmin = currentUser.IsInRole(Role.Partner) || currentUser.IsInRole(Role.Admin) ? true : false;
                    var delDataSignUser = sign.State == "False" && isPartnerOrAdmin ? $" <a onclick=\"javaScript:deleteDataSignature('target-signatureValue-{field.Id}-{sign.Author}','{content.Id}','{field.Id}','{sign.Author}')\">({helper.Resource("Core, Delete")})</a>" : string.Empty;

                    var classState = sign.SignatureType == "2" ? "yellow" : sign.State;

                    switch (classState)
                    {
                        case "True":
                            sb.Append($"<span id=\"target-signatureValue-{field.Id}-{sign.Author}\" class=\"sign-{classState}\" user=\"{sign.Author}\" signpdfbody=\"{content.Id},{field.Id},{sign.Author}\">{fullName}{delDataSignUser}</span>");
                            break;
                        case "False":
                            sb.Append($"<span id=\"target-signatureValue-{field.Id}-{sign.Author}\" class=\"sign-{classState}\" user=\"{sign.Author}\" signpdfbody=\"{content.Id},{field.Id},{sign.Author}\">{fullName}{delDataSignUser}</span>");
                            break;
                        case "ErrorServer":
                            break;
                        default:
                            sb.Append($"<span id=\"target-signatureValue-{field.Id}-{sign.Author}\" class=\"sign-FailLogin\" user=\"{sign.Author}\" signpdfbody=\"{content.Id},{field.Id},{sign.Author}\">{fullName}{delDataSignUser}</span>");
                            break;
                    }



                }
            }

            sb.Append("</div>");
            sb.Append("</div>");
            sb.Append("</div>");

            sb.Append($"</span>");
            sb.Append($"</span>");
            sb.Append($"</div>");


            return MvcHtmlString.Create(sb.ToString());
        }
        private XmlConfigOfWebserviceSignature GetConfigXml()
        {
            XmlConfigOfWebserviceSignature config = null;

            var serializer = new XmlSerializer(typeof(XmlConfigOfWebserviceSignature));

            var pathConfig = ConfigurationManager.AppSettings["configOfWebserviceSignature"];

            if (!string.IsNullOrEmpty(pathConfig))
            {
                pathConfig = string.Format("{0}{1}", AppDomain.CurrentDomain.BaseDirectory, pathConfig);

                using (Stream stream = new FileStream(pathConfig, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    var reader = XmlReader.Create(stream);

                    try
                    {
                        config = serializer.Deserialize(reader) as XmlConfigOfWebserviceSignature;
                    }
                    catch (FormatException)
                    {
                        config = null;
                    }
                }
            }

            return config;
        }

        private bool HasDigitalSignature(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var signatures = value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();
                foreach (var sign in signatures)
                {
                    if (bool.TryParse(sign.State, out bool state))
                    {
                        if (state && sign.SignatureType == "0")
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        private static string GetPath()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Document/SignPdf/ShowPopupSignPdf" : string.Format("/{0}/Document/SignPdf/ShowPopupSignPdf", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        private static bool ValidateFieldSign(string codeField)
        {
            try
            {
                if (!string.IsNullOrEmpty(codeField))
                {
                    var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    var currentUser = userService.GetUser(HttpContext.Current.User.Identity.Name);

                    var fieldSign = customFieldService.GetFieldValueContent(currentUser.Content, codeField);

                    if (fieldSign != null)
                    {
                        var contentsService = ServiceLocator.Current.GetInstance<IContentService>();
                        var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();

                        var file = fieldSign.Value.IsGuid() ? contentsService.GetFile(new Guid(fieldSign.Value)) : contentsService.GetFile(fieldSign.Value);
                        var rep = repositoryService.GetRepository(FileRepository.CustomFileRepository);

                        var path = rep.GetFullPath(file.Path);

                        var bytes = System.IO.File.ReadAllBytes(path);

                        return bytes.Length > 0;
                    }
                }
            }
            catch (Exception)
            {

                return false;
            }
            return false;
        }

        private SignatureStatusStringBuilder GetUserInValue(string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                var username = HttpContext.Current.User.Identity.Name;
                var signersList = value.Split(',').Select(x => new SignatureStatusStringBuilder(x)).ToList();

                return signersList?.FirstOrDefault(x => x.Author == username);
            }

            return null;
        }

        private bool CurrentUserHasDigitalSignature(Field field)
        {
            var userService = ServiceLocator.Current.GetInstance<IUserService>();

            var currentUser = userService.GetUser(HttpContext.Current.User.Identity.Name);
            var signPdfBuilder = new SignPdfStringBuilder(field.MinValue);

            if (currentUser != null)
            {
                var _type = GetSignatureTypeInUser(signPdfBuilder, currentUser);
                signPdfBuilder.SignatureType = string.IsNullOrEmpty(_type) ? signPdfBuilder.SignatureType : _type;

                return signPdfBuilder.SignatureType == "digital";
            }

            return false;
        }

        private string GetSignatureTypeInUser(SignPdfStringBuilder signPdfBuilder, User currentUser)
        {
            var customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>();
            if (signPdfBuilder != null && currentUser != null)
            {
                if (!string.IsNullOrEmpty(signPdfBuilder.CodeFieldSignatureType))
                {
                    var fieldValueTypeSignature = customFieldService.GetFieldValueContent(currentUser.Content, signPdfBuilder.CodeFieldSignatureType);
                    if (fieldValueTypeSignature != null && !string.IsNullOrEmpty(fieldValueTypeSignature.Value))
                    {
                        if (bool.TryParse(fieldValueTypeSignature.Value, out bool _typeSign))
                        {
                            return _typeSign ? "digital" : "mechanics";
                        }
                    }
                }
            }

            return null;
        }
    }
}
