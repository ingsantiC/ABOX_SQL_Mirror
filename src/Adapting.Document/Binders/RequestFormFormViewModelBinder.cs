

using System.Collections.Generic;
using System.Linq;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Template;
using Adapting.Document.Domain;
using Adapting.Document.Services;

namespace Adapting.Document.Binders
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Binding;
    using Models;
    using Common.Util;

    public class RequestFormFormViewModelBinder : IFilteredModelBinder
    {
        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(RequestFormViewModel));
        }

        public IUserService UserService { get; set; }

        public IDocumentService DocumentService { get; set; }

        public ITemplateService TemplateService { get; set; }

        public IRequestFormService RequestFormService { get; set; }

        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as RequestFormViewModel ?? new RequestFormViewModel();

            model.Item = new RequestForm();

            model.Id = helper.BindGuid("id");

            model.ActionToRedirect = helper.BindText("actionToRedirect");

            model.Item.Name = helper.BindText("name");
            
            if (model.Id == Guid.Empty)
            {
                model.Code = helper.BindText("id") == "undefined" ? string.Empty : helper.BindText("id");
            }

            model.Item.Code = helper.BindText("code").SanitizeUrlParam();

            model.GoAnonymus = helper.BindBool("goAnonymus");
            model.EntityTypeCode = helper.BindText("EntityType");

            model.DocumentIdToRelation = helper.BindText("relation");

            model.Item.DefaultUser = helper.BindGuidList("hUsers", x => UserService.GetUser(x)).FirstOrDefault();

            model.Item.Template = helper.BindGuidList("template", x => TemplateService.GetTemplate(x)).FirstOrDefault();

            model.Item.DocTypes = helper.BindGuidList("rqtypes", x => (EntityTypeBase)DocumentService.GetDocumentType(x));

            model.FieldSelected = helper.BindEntityById("FieldId", x => RequestFormService.GetRequestFormField(x));

            model.FileTempToAnnexes = new List<Guid>();

            var guids = helper.BindText("filesTempId");

            foreach (var guid in guids.Split(','))
            {
                Guid gout;
                if (Guid.TryParse(guid, out gout))
                {
                    if (!model.FileTempToAnnexes.Contains(gout))
                    {
                        model.FileTempToAnnexes.Add(gout);
                    }
                }
                else
                {
                    model.UploadFileErrorMessage = guid;
                }
            }

            return model;
        }
    }
}
