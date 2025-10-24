namespace Adapting.Core.Web.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using Core.Attributes;
    using Core.Contents;
    using Core.Metadata;
    using FluentNHibernate.Mapping;
    using System.Security.Cryptography.Pkcs;
    using System.Web;
    using System.Xml;
    using Membership;
    using Extensions;
    using Settings;
    using Microsoft.Practices.ServiceLocation;
    using Microsoft.Web.Mvc;

    [FieldImpl("SigninContent", Description = "Campo para firmar contenidos.")]
    public class SigninContentField : Field
    {
        private IContentService _contentService;
        private IContentService ContentService
        {
            get { return _contentService ?? (_contentService = ServiceLocator.Current.GetInstance<IContentService>()); }
        }

        private ICustomFieldService _customFieldService;
        private ICustomFieldService CustomFieldService
        {
            get{ return _customFieldService ?? (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
        }

        private IRepositoryService _repositoryService;
        private IRepositoryService RepositoryService
        {
            get { return _repositoryService ?? (_repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
        }
        
        public override string Type
        {
            get { return FieldType.SigninContent; }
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
            var signinContent = new SigninContentField();
            return CloneValues(signinContent);
        }


        public override MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (content == null)
            {
                return new MvcHtmlString(string.Empty);
            }
            var user = HttpContext.Current.User;
            //esto se omite cuando el value es diferente a vacio
            var perm = this.EditRoles.Cast<Role>().Any(role => (user != null && (user.IsInRole(role.Code) || user.IsInRole(Role.Partner))) || role.Code == Role.All);
            if (perm || !string.IsNullOrEmpty(value))
            {
                return DrawHtml(helper, this, content.GetFieldValue(this.Code), content, false);    
            }

            if (!this.EditRoles.Any())
            {
                return new MvcHtmlString(string.Format("{0}: {1}", helper.Resource("Core, RolesEnableSign"), helper.Resource("Core, none")));
            }
            var sb = new List<String>();
            foreach (Role role in this.EditRoles)
            {
                sb.Add(role.Name);
            }
            return new MvcHtmlString(string.Format("{1}: {0}", string.Join(",", sb), helper.Resource("Core, RolesEnableSign")));
        }

        private MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content,bool edit)
        {
            //solo si el valor del metadato es vacio podra agregar una firma.
            var scripts = string.Empty;
            var urlhelper = new UrlHelper(HttpContext.Current.Request.RequestContext);

            var fieldName = string.Format("{0}_{1}", field.Id, field.Schema.Id);
            var user = HttpContext.Current.User.Identity.Name;
            string completePath = GetPath();

            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.common.js"));
            scripts += helper.AddScript(urlhelper.Content("~/Content/Javascript/adapting.extensions.fields.SigninContent.js"));
            
            scripts += "<script type=\"text/javascript\"> " +
                       "var signinContentField = adapting.extensions.fields.SigninContent; " +
                       "</script>";
            if (string.IsNullOrEmpty(fieldValue.Value))
            {
                var sb = new StringBuilder();

                var maxValue = !string.IsNullOrEmpty(field.MaxValue) && StringAsBoolean(field.MaxValue);

                if (maxValue)
                {
                    var path = RepositoryService.GetRepository("Cert");

                    var rootPath = path.RootPath;

                    if (System.IO.Directory.Exists(rootPath))
                    {
                        var allCertificate = System.IO.Directory.GetFiles(rootPath,string.Format("{0}*",user.ToLower()));
                        sb.Append("<select id=\"" + fieldName + "certificate\" name=\"certificate\">");
                        sb.Append(string.Format("<option value=\"\">{0}</option>", helper.Resource("Core, SelectEntity",helper.Resource("Document, Certificate"))));
                        foreach (var certificate in allCertificate)
                        {
                            var certificateFile = new System.IO.FileInfo(certificate);
                            sb.Append(string.Format("<option value=\"{0}\">{1}</option>", certificate, certificateFile.Name.Replace(user.ToLower()+"_","")));    
                        }
                        sb.Append("</select>");
                    }
                }
                else
                {
                    sb.AppendFormat("<input type=\"file\" id=\"file{0}\" name=\"{0}\" class=\"{1}\" />",fieldName,
                                helper.ViewData.ModelState.ContainsKey("field" + field.Id + "_" + field.Schema.Id)
                                    ? "input-validation-error" : string.Empty);
                }

                sb.Append("<input type=\"password\" id='pass" + fieldName + "'>");
                
                sb.Append("<input id='" + fieldName + "' type=\"button\" value='" + helper.Resource("Core,SigninContent") + "' onclick=\"signinContentField.Signin('" + fieldName + "','" + content.Id + "','" + completePath + "');\" />");

                if (StringAsBoolean(field.MinValue))
                {
                    sb.Append(" " + helper.Image("~/Content/Images/help.png", string.Format("{1}: {0},Anexo", field.RawDefaultValue, helper.Resource("Core, FieldToSign"))) + "");
                }
                else
                {
                    sb.Append(" " + helper.Image("~/Content/Images/help.png", string.Format("{1}: {0}", field.RawDefaultValue, helper.Resource("Core, FieldToSign"))) + "");
                }
            return MvcHtmlString.Create(scripts + sb);
            }
            else
            {
                return MvcHtmlString.Create(scripts + GetHtmlViewSigninContent(content.Id.ToString(), field.Id, helper));
            }
        }

        private bool StringAsBoolean(string minValue)
        {
            if (!string.IsNullOrEmpty(minValue))
            {
                bool val;
                if (bool.TryParse(minValue, out val))
                {
                    return val;
                }
            }
            return false;
        }

        public override MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content)
        {
            return DrawHtml(helper, field, fieldValue, content, true);
        }

        
        private string GetHtmlViewSigninContent(string contentId, int fieldId,HtmlHelper helper)
        {
            //aqui estoy recreando la vista "/Areas/Network/Views/Fields/ViewSigninContent.cshtml", 
            //toca investigar a ver como cargar una vista parcial desde los metadatos
            StaticContent content = null;
            if (Guid.TryParse(contentId, out Guid guid))
            {
                content = ContentService.GetContent(guid);
            }
            
            Field field = CustomFieldService.GetField(fieldId);

            if (content == null)
            {
                return string.Empty;
            }

            if (field == null)
            {
                return string.Empty;
            }

            var fieldXml = content.GetFieldValue(field.Code);

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;
            xmlDocument.LoadXml(fieldXml.Value);

            

            var resultXml = xmlDocument.GetElementsByTagName("result");

            var signinXml = xmlDocument.GetElementsByTagName("sign");

            byte[] bytFirma = Convert.FromBase64String(resultXml[0].InnerText);

            SignedCms objDatos = new SignedCms();

            //Deserealizamos la firma
            objDatos.Decode(bytFirma);
            var signerInfo = objDatos.SignerInfos[0];
            
            var html = new StringBuilder();
            var name = string.Empty;
            //get name
            if (signerInfo.Certificate.SubjectName.Name != null)
            {
                var split = signerInfo.Certificate.SubjectName.Name.Split(',');
                foreach (var s in split.Where(x=> x.ToLower().Trim().StartsWith("cn=")))
                {
                    name = s.Trim().Remove(0, 3);
                }
            }

            var infoToValidate = string.Empty;

            infoToValidate = helper.Image("~/Content/Images/help.png", string.Format("{1}: {0}", signinXml[0].Attributes["infotovalidate"].InnerText, helper.Resource("Core, FieldSign"))).ToString();
            
            html.Append("<div><table>");
            var nameDate = string.Format("{0} {1}", name, signinXml[0].Attributes["datesignin"].InnerText);
            html.Append("<tr><td>Nombre firmante/Fecha firma " + helper.Image("~/Content/Images/signed.png", signerInfo.Certificate.Subject) + ":</td><td>" + nameDate + " " + infoToValidate + "</td></tr>");

            html.Append("<tr><td>" + helper.Resource("Core,SigninValidate") + " <a id=\"" + fieldId + "validateSignin\" href=\"javascript:signinContentField.ValidateSignin('" + contentId + "','" + fieldId + "')\"> " + helper.Image("~/Content/Images/authenticate.png", helper.Resource("Core,Validate")) + " </a></td>");
            html.Append("<td><div id=\"" + fieldId + "divValidateSign\"></div></td></tr>");
            html.Append("</table></div>");
            return html.ToString();
        }

        private static string GetPath()
        {
            var uri = HttpContext.Current.Request.Url;
            var url = uri.AbsoluteUri;

            string protocol = url.Split('/')[0];
            string host = url.Split('/')[2];
            string path = url.Split('/')[3];

            string siteViewMode = GlobalSettings.Current.SiteViewMode;
            string showPath = siteViewMode.ToLower() == "domain" ? "/Document/SigninContent/UploadFile" : string.Format("/{0}/Document/SigninContent/UploadFile", path);

            return string.Format("{0}//{1}{2}", protocol, host, showPath);
        }

        public virtual bool SigninFile
        {
            get
            {
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    bool val;
                    if (bool.TryParse(this.MinValue, out val))
                    {
                        return val;
                    }
                }
                return false;
            }
        }

        public override string GetDefaultValue()
        {
            // Anulamos el valor ya que el campo lo utilizamos con otro fin: definir los campos a preservar
            return string.Empty;
        }

        /// <summary>
        /// Gets or sets the default value que introduce el usuario sin modificar.
        /// </summary>
        /// <value>The default value.</value>
        public override string DefaultValue
        {
            get
            {
                /*Se retorna vacio porque realmente este metadato no tiene valor por defecto, este valor se usa solo para la definición*/
                return "";
            }
            set
            {
                this.RawDefaultValue = StoreValue(value);
            }
        }

        public override string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            if (string.IsNullOrEmpty(value))
            {
                if (!this.EditRoles.Any())
                {
                    return string.Format("{0}: {1}", helper.Resource("Core, RolesEnableSign"), helper.Resource("Core, none"));
                }
                var sb = (from Role role in this.EditRoles select role.Name).ToList();
                return string.Format("{1}: {0}", string.Join(",", sb), helper.Resource("Core, RolesEnableSign"));
            }

            var xmlDocument = new XmlDocument();
            xmlDocument.XmlResolver = null;
            xmlDocument.LoadXml(value);
            var resultXml = xmlDocument.GetElementsByTagName("result");
            var signinXml = xmlDocument.GetElementsByTagName("sign");

            byte[] bytFirma = Convert.FromBase64String(resultXml[0].InnerText);

            SignedCms objDatos = new SignedCms();

            //Deserealizamos la firma
            objDatos.Decode(bytFirma);
            var signerInfo = objDatos.SignerInfos[0];

            var name = string.Empty;
            //get name
            if (signerInfo.Certificate.SubjectName.Name != null)
            {
                var split = signerInfo.Certificate.SubjectName.Name.Split(',');
                foreach (var s in split.Where(x => x.ToLower().Trim().StartsWith("cn=")))
                {
                    name = s.Trim().Remove(0, 3);
                }
            }

            return string.Format("{0} {1}", name, signinXml[0].Attributes["datesignin"].InnerText);
        }
    }

    public class SigninContentFieldMap : SubclassMap<SigninContentField>
    {
        public SigninContentFieldMap()
        {
            DiscriminatorValue(FieldType.SigninContent);
        }
    }
}
