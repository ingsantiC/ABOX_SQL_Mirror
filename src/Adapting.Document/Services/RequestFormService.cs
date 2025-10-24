using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Web;
using System.Web.Mvc;
using Adapting.Common.Data;
using Adapting.Core.Template;
using Adapting.Core.Web.Providers;
using Adapting.Document.Domain;
using NHibernate;

namespace Adapting.Document.Services
{
    public class RequestFormService : IRequestFormService
    {
        private IRepository<RequestForm> RequestFormRepository { get; set; }
        private IRepository<RequestFormField> RequestFormFieldRepository { get; set; }
        public ContentPresentationProvider PresentationProvider { get; set; }

        public RequestFormService(IRepository<RequestForm> requestFormRepository, IRepository<RequestFormField> requestFormFieldRepository)
        {
            RequestFormRepository = requestFormRepository;
            RequestFormFieldRepository = requestFormFieldRepository;
        }

        public void Initialize()
        {
            throw new NotImplementedException();
        }


        public IList<RequestForm> FindAllRequestForms()
        {
            return RequestFormRepository.FindAll().ToList();
        }

        public bool ExistsRequestForm(string code)
        {
            return this.FindAllRequestForms().Count(x => x.Code.ToLower() == code.ToLower()) > 0;
        }

        public IQueryOver<RequestForm, RequestForm> FindAllRequestForm()
        {
            return RequestFormRepository.FindAllQueryOver();
        }

        public RequestForm GetRequestForm(Guid id)
        {
            return RequestFormRepository.Get(id);
        }

        public RequestForm GetRequestForm(string code)
        {
            return this.FindAllRequestForms().FirstOrDefault(x => x.Code.ToLower() == code.ToLower());
        }

        public RequestForm SaveRequestForm(RequestForm requestForm)
        {
            return RequestFormRepository.SaveOrUpdate(requestForm);
        }

        public void DeleteRequestForm(RequestForm requestForm)
        {
            RequestFormRepository.Delete(requestForm);
        }

        public RequestFormField SaveRequestFormField(RequestFormField requestFormField)
        {
            return RequestFormFieldRepository.SaveOrUpdate(requestFormField);
        }

        public RequestFormField GetRequestFormField(int id)
        {
            return RequestFormFieldRepository.Get(id);
        }

        public MvcHtmlString RenderRequestForm(RequestForm requestForm, string baseUrl, Controller controller)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation("requestformpresentation");

            if (contentPresentation != null)
            {
                var template = requestForm.Template;
                sb.Append(contentPresentation.GetPresentation(controller, requestForm.Id.ToString(), baseUrl, template));
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }

        public MvcHtmlString RenderSearchRequestForm(Template template, string baseUrl, Controller controller)
        {
            var sb = new StringBuilder();

            var contentPresentation = this.PresentationProvider.GetContentPresentation("requestformpresentation");

            if (contentPresentation != null)
            {
                sb.Append(contentPresentation.GetPresentation(controller, string.Empty, baseUrl, template));
            }

            return new MvcHtmlString(HttpUtility.HtmlDecode(sb.ToString()));
        }
    }
}
