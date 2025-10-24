namespace Adapting.Document.Controllers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common.Attributes;
    using Core.Web.ActionFilters;
    using Core.Web.Controllers;
    using Core.Web.Models;
    using Domain;
    using NHibernate.Burrow;
    using NHibernate.Search;
    using Network.Models;
    using Network.Services;
    using Services;

    [ManagesEntity("Tools")]
    [IsProtected]
    public class DocumentToolsController : BaseController<ToolsViewModel>
    {
        public ISearchService SearchService { get; set; }
        public IDocumentService DocumentService { get; set; }

        private IFullTextSession session;

        private IFullTextSession Session
        {
            get
            {
                if (session == null || !session.IsConnected || !session.IsOpen)
                {
                    session = NHibernate.Search.Search.CreateFullTextSession(new BurrowFramework().GetSession());
                }

                return session;
            }
        }

        [IsVisible]
        [RequiresPermission("View")]
        public ActionResult RebuildIndexesForSpecialEntityTypes()
        {
            //Tengo que reconstruir el indice de los documentos que tienen un código que contenga "-" en el código #
            var result = new Dictionary<Type, int>();
            var now = DateTime.Now;

            var doctypes = DocumentService.FindAllDocumentTypes().Where(x => x.Code.Contains("-"));

            var countdocs = 0;
            foreach (var documentType in doctypes)
            {
                var docs = DocumentService.FindAllDocuments().Where(x => x.EntityType == documentType);

                foreach (var document in docs)
                {
                    this.Session.Index(document);
                    countdocs++;
                }
            }

            result.Add(typeof(Document),countdocs);


            var casefolderTypes = DocumentService.FindAllCaseFolderTypes().Where(x => x.Code.Contains("-"));

            var countcasefolders = 0;

            foreach (var casefolderType in casefolderTypes)
            {
                var casefolders = DocumentService.FindAllCaseFolders().Where(x => x.EntityType == casefolderType);

                foreach (var caseFolder in casefolders)
                {
                    this.Session.Index(caseFolder);

                    countcasefolders++;
                }

            }

            result.Add(typeof(CaseFolder), countcasefolders);

            ViewData["result"] = result;
            ViewData["totalTime"] = DateTime.Now.Subtract(now).TotalSeconds;


            return View("RebuildIndexes", new BaseViewModel());
        }

    }
}
