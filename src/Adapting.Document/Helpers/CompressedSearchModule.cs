using Adapting.Common;
using Adapting.Common.Exceptions;
using Adapting.Common.Providers;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Contents;
using Adapting.Core.Membership;
using Adapting.Core.Metadata;
using Adapting.Core.Web.Extensions;
using Adapting.Core.Web.Settings;
using Adapting.Document.Controllers;
using Adapting.Document.Domain;
using Adapting.Document.Domain.Compress;
using Adapting.Document.Models;
using Adapting.Document.Services;
using Adapting.Network.Services;
using Adapting.Network.Web.Models;
using Lucene.Net.Analysis.Standard;
using Lucene.Net.QueryParsers;
using Lucene.Net.Search;
using Microsoft.Practices.ServiceLocation;
using MvcContrib.Pagination;
using NHibernate;
using NHibernate.Criterion;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Web;


using System.Web.Mvc;
using static Adapting.Document.Controllers.CompressController;

namespace Adapting.Document.Helpers
{
    public static class CompressedSearchModule
    {
		private static IUserService _UserService;

		private static IUserService UserService
		{
			get { return _UserService ?? (_UserService = ServiceLocator.Current.GetInstance<IUserService>()); }
		}

		private static IRepositoryService _RepositoryService;

		private static IRepositoryService repositoryService
		{
			get { return _RepositoryService ?? (_RepositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>()); }
		}

		private static IDocumentService _DocumentService;

		private static IDocumentService DocumentService
		{
			get { return _DocumentService ?? (_DocumentService = ServiceLocator.Current.GetInstance<IDocumentService>()); }
		}

		private static ICustomFieldService _FieldService;

		private static ICustomFieldService FieldService
		{
			get { return _FieldService ?? (_FieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
		}

		private static ICompressService _CompressService;

		private static ICompressService CompressService
		{
			get { return _CompressService ?? (_CompressService = ServiceLocator.Current.GetInstance<ICompressService>()); }
		}

		private static IFolderService _FolderService;

		private static IFolderService FolderService
		{
			get { return _FolderService ?? (_FolderService = ServiceLocator.Current.GetInstance<IFolderService>()); }
		}

		private static IConfigurationService _ConfigurationService;
		private static IConfigurationService ConfigurationService
		{
			get { return _ConfigurationService ?? (_ConfigurationService = ServiceLocator.Current.GetInstance<IConfigurationService>()); }
		}

		private static ITrdVersionService _trdVersionService;

		private static ITrdVersionService TrdVersionService
		{
			get
			{
				return _trdVersionService ??
					(_trdVersionService = ServiceLocator.Current.GetInstance<ITrdVersionService>());
			}
		}

		private static ITrdService _trdService;

		private static ITrdService TrdService
		{
			get
			{
				return _trdService ??
					(_trdService = ServiceLocator.Current.GetInstance<ITrdService>());
			}
		}

		private static IAuthorizationService _authorizationService;

		private static IAuthorizationService AuthorizationService
		{
			get
			{
				return _authorizationService ??
					(_authorizationService = ServiceLocator.Current.GetInstance<IAuthorizationService>());
			}
		}

		private static IAuditService _auditService;
		private static IAuditService AuditService
		{
			get { return _auditService ?? (_auditService = ServiceLocator.Current.GetInstance<IAuditService>()); }
		}

		private static ICustomFieldService _customFieldService;
		private static ICustomFieldService CustomFieldService
		{
			get { return _customFieldService ?? (_customFieldService = ServiceLocator.Current.GetInstance<ICustomFieldService>()); }
		}
        public static CompressViewModel SearchDocumentsActiveAndInactiveByFolder(CompressSearchViewModel searchModel, HtmlHelper helper, UrlHelper url, IPrincipal user)
		{
            DateTime? minDate = null;
            DateTime? maxDate = null;
            var docTypeToSearch = "";
            bool haveDocs = false;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDate = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximunDate))
            {
                maxDate = maximunDate;
            }

           

            if (!searchModel.DocType.IsNullOrEmpty())
            {
                docTypeToSearch = searchModel.DocType;
            }

            var model = new CompressViewModel();

            model.Listado = new List<CompressViewerEntity>();

            var currentUser = UserService.GetUser(user.Identity.Name);

            if (currentUser != null)
            {
               int .TryParse ( ConfigurationService.GetConfigurationEntry("Network", "CaseFolderVolumeSize").Value,out int cfVolumeSize ) ;
                cfVolumeSize = cfVolumeSize * 4;
                model.cfVolumeSize = cfVolumeSize;
                // path base of documents
                var compressRootPath = CompressService.GetRootPath();
                var compressAnnexesPath = CompressService.GetAnnexesRootPath();
                var documentRootPath = repositoryService.GetRepository(DocumentModule.DocumentRepository).RootPath;
                var folder = DocumentService.GetFolder(searchModel.CFCode ?? string.Empty);
                IQueryOver<Domain.Document, Domain.Document> DocumentQuery = null;
                if (folder != null)
                {
                    if (!AuthorizationService.CheckStaticAccess(ContentPermissionType.View.ToString(), user, folder))
                    {
                        AuditService.RegisterAccessDenied(user, folder, helper.Resource("messages,UnauthorizedContentAudit", user.Identity.Name));
                        throw new UnauthorizedContentException(helper.Resource("Messages, UnauthorizedContent"));
                    }
                    LoadFolderInModel(model, folder);
                    var type = DocumentService.GetDocumentType(docTypeToSearch);
                    DocumentQuery = DocumentService.FindAllDocumentsQueryOver().Where(x => x.Parent == folder &&
                      (x.DateCreated >= minDate && x.DateCreated <= maxDate));   
                    //entity
                    if (type != null)
                    {
                        DocumentQuery = DocumentQuery.Where(x => x.EntityType == type);
                    }
                    //filter by Code
                    if (!string.IsNullOrEmpty(searchModel.DocCode))
                    {                   
                        DocumentQuery = DocumentQuery.WhereRestrictionOn(x => x.Code).IsLike("%" + searchModel.DocCode + "%");
                    }
                    // Filter by Author
                    if (!string.IsNullOrWhiteSpace(searchModel.Author))
                    {
                        DocumentQuery = DocumentQuery.WhereRestrictionOn(x => x.Author).IsLike("%" + searchModel.Author + "%");
                    }
                    //fiter by name
                    if (!string.IsNullOrEmpty(searchModel.Name))
                    {
                        DocumentQuery = DocumentQuery.WhereRestrictionOn(x => x.Name).IsLike("%" + searchModel.Name + "%");
                        
                    }
                }
                // Fill DocumentCompress  

                var folderCompress = CompressService.GetFolderCompressed(searchModel.CFCode ?? string.Empty);
                IQueryOver<DocumentCompressed, DocumentCompressed> DocumentCompressQuery = null;
                if (folderCompress == null && folder != null)
                {
                    folderCompress = CompressService.GetFolderCompressedByAboxId(folder.Id);
                }
                if (folderCompress != null)
                {
                    LoadFolderInModel(model, folderCompress);
                    DocumentCompressQuery = CompressService.FindAllDocumentsCompressedQueryOver().Where(x => x.FolderCompressed == folderCompress &&
                   (x.DateCreated >= minDate && x.DateCreated <= maxDate));
                    // Filter by Code
                    if (!string.IsNullOrEmpty(searchModel.DocCode))
                    {
                        DocumentCompressQuery = DocumentCompressQuery.WhereRestrictionOn(x => x.Code).IsLike("%" + searchModel.DocCode + "%");
                    }
                    // Filter by Author
                    if (!string.IsNullOrWhiteSpace(searchModel.Author))
                    {
                        DocumentCompressQuery = DocumentCompressQuery.WhereRestrictionOn(x => x.Author).IsLike("%" + searchModel.Author + "%");
                    }
                    // Filter by name
                    if (!string.IsNullOrEmpty(searchModel.Name))
                    {
                        DocumentCompressQuery = DocumentCompressQuery.WhereRestrictionOn(x => x.Name).IsLike("%" + searchModel.Name + "%");
                    }

                    if (!string.IsNullOrEmpty(docTypeToSearch))
                    {
                      var type=  CompressService.GetDocumentTypeCompressed(docTypeToSearch);
                        if (type != null)
                        {
                            DocumentCompressQuery = DocumentCompressQuery.Where(x => x.DocumentTypeCompressed == type );
                            
                        }
                        else
                        {

                            var trd = TrdService.GetTrd(docTypeToSearch );
                            DocumentCompressQuery = DocumentCompressQuery.Where(x => x.Trd==trd );
                        }
                    }
                }

                if (DocumentQuery != null)
                {
                     DocumentQuery = DocumentQuery.Where(x => !x.IsRemoved);
                }

                model.PageItemsDoc = DocumentQuery? .AsPagination(/*model.ListInfo.Page*/ 1, /*model.ListInfo.PageSize*/ DocumentQuery.TotalCount());
                model.Url = url;
                model .PageItemsCompres  =DocumentCompressQuery? .AsPagination(1, DocumentCompressQuery .TotalCount ());
                haveDocs = model.TotalIntems >0 ? true : false;
                if (model.TotalIntems >cfVolumeSize )
                {
                      searchModel.ResultMsgDocs = helper.Resource("Messages, UnspecificSearch");
                }
                else if (!haveDocs)
                {
                    searchModel.ResultMsgDocs = helper.Resource("Messages, NotFoundDocumentsInFolder");
                }
            }
            else
            {
                searchModel.ResultMsgDocs = helper.Resource("Messages, NotFoundTheFolder");
            }
            model.searchModel = searchModel;
            return model;
		}
       public static  IPagination GetDocumentsModel(int pageSize, bool docTypeSearch, string docTypeToSearch, string folderId, CompressSearchViewModel searchModel, bool typeStartsWith)
        {

            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");
            DateTime? minDateTime = null;
            DateTime? maxDateTime = null;

            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximunDate))
            {
                maxDateTime = maximunDate;
            }
            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);
            bool isValid = false;
            var docTypeQuery = "";
            var analyzer = new StandardAnalyzer(Lucene.Net.Util.Version.LUCENE_20);
            var parser = new QueryParser(Lucene.Net.Util.Version.LUCENE_20, "", analyzer);
            parser.SetAllowLeadingWildcard(true);

            Query docsQuery = null;
            var consulta = "";
            //code
            if (!string.IsNullOrWhiteSpace(searchModel.DocCode))
            {
                consulta = string.Format("+{0}*{1}*", "Code:", searchModel.DocCode);
                docsQuery = parser.Parse(consulta);
                consulta = "";
            }
            //folder
            if (!folderId.IsNullOrEmpty())
            {
                consulta = string.Format("{0}{1}", "Folder:", folderId);                
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0}{1}", docsQuery, consulta);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(consulta);
                }
                consulta = "";
            }
            //subject
            if (!string.IsNullOrWhiteSpace(searchModel.Name))
            {
                consulta = string.Format("+(+{0}{1})", "Title:", searchModel.Name);
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, consulta);
                    docsQuery = parser.Parse(fullQuery);

                }
                else
                {
                    docsQuery = parser.Parse(consulta);
                }
                consulta = "";
            }

            //autor
            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                consulta = string.Format("+(+{0}{1})", "Author:", searchModel.Author);
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, consulta);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(consulta);
                }
            }

            if (docTypeSearch && !docTypeToSearch.IsNullOrEmpty())
            {
                if (typeStartsWith)
                {
                    docTypeQuery = string.Format("+{0}{1}*", "EntityType:", docTypeToSearch);
                }
                else
                {
                    docTypeQuery = string.Format("+{0}{1}", "EntityType:", docTypeToSearch);
                }
                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} {1}", docsQuery, docTypeQuery);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(docTypeQuery);
                }
            }

            if (minDateTime.HasValue)
            {
                init = minDateTime.Value;
                isValid = true;
            }
            if (maxDateTime.HasValue)
            {
                end = maxDateTime.Value;
                isValid = true;
            }

            if (isValid)
            {
                var lowerTerm = init.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                var upperTerm = end.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
               
                var range = string.Format("DateCreated:{2}{0} TO {1}{3}", lowerTerm, upperTerm, "{", "}");

                if (docsQuery != null)
                {
                    var fullQuery = string.Format("{0} +{1}", docsQuery, range);
                    docsQuery = parser.Parse(fullQuery);
                }
                else
                {
                    docsQuery = parser.Parse(range);
                }
            }

            if (searchModel.MetadataCriterias.Any())
            {
                var fieldQuery = "";
                var criteriasHasValue = false;
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    if (!metadataCriteria.Value.IsNullOrEmpty())
                    {
                        criteriasHasValue = true;
                        var fieldCriteria = FieldService.GetField(metadataCriteria.Id);
                        if (fieldCriteria.Type == FieldType.Date)
                        {
                            DateTime? date = DateTime.Parse(metadataCriteria.Value);
                            if (date.HasValue)
                            {
                                init = date.Value;
                                var dateTerm = init.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                                var dateRange = string.Format("[{0} TO {0}]", dateTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, dateRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.AdvancedDate)
                        {
                            DateTime? advDate = DateTime.Parse(metadataCriteria.Value);
                            if (advDate.HasValue)
                            {
                                init = advDate.Value;
                                var advDateTerm = init.ToUniversalTime().ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                                var advDateRange = string.Format("[{0} TO {0}]", advDateTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, advDateRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.Int)
                        {
                          
                            if (int.TryParse(metadataCriteria.Value, out   int number))
                            {
                                string intTerm = string.Format(number < 0 ? "n{0}" : "p{0}",
                                    number < 0
                                        ? InvertNegativeString(number.ToString("0000000000"))
                                        : number.ToString("0000000000"));
                                var intRange = string.Format("[{0} TO {0}]", intTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, intRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.Currency || fieldCriteria.Type == FieldType.Decimal)
                        {
                           
                            if (decimal.TryParse(metadataCriteria.Value, out  decimal decNumber))
                            {
                                string decimalTerm = string.Format(decNumber < 0 ? "n{0}" : "p{0}",
                                    decNumber < 0
                                        ? InvertNegativeString(
                                            decNumber.ToString("00000000000000000000000000000.0000")).Replace(
                                            ",", "d")
                                        : decNumber.ToString("00000000000000000000000000000.0000").Replace(",",
                                            "d"));
                                var decimalRange = string.Format("[{0} TO {0}]", decimalTerm);
                                fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, decimalRange);
                            }
                        }
                        else if (fieldCriteria.Type == FieldType.String || fieldCriteria.Type == FieldType.Memo)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.Value);
                        }
                        else if (fieldCriteria.Type == FieldType.List || fieldCriteria.Type == FieldType.MasterList)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else if (fieldCriteria.Type.ToLower().Contains("organizationdatabaselink"))
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else if (fieldCriteria.Type == FieldType.Organization)
                        {
                            fieldQuery += string.Format("+({0}.{1}: *{2}*) ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.SelectedId);
                        }
                        else
                        {
                            fieldQuery += string.Format("+{0}.{1}: {2} ", fieldCriteria.Schema.Code, fieldCriteria.Code, metadataCriteria.Value);
                        }
                    }
                }
                if (docsQuery != null)
                {
                    if (!fieldQuery.IsNullOrEmpty())
                    {
                        var fullQuery = string.Format("{0} {1}", docsQuery, fieldQuery);
                        docsQuery = parser.Parse(fullQuery);
                    }
                }
                else
                {
                    if (criteriasHasValue && fieldQuery != "")
                    {
                        docsQuery = parser.Parse(fieldQuery);
                    }
                    else
                    {
                        return null;
                    }
                }
            }

            var results = GetResultModelCompress(type, docsQuery, pageSize);
            return results;
        }

        public static IPagination GetDocumentsModelTrd(int pageSize, bool docTypeSearch, string docTypeToSearch, string folderId, CompressSearchViewModel searchModel, TrdVersion trdVersion)
        {

            //Obtiene el método genérico de búsqueda para el tipo de dato indicado
            var type = EntityRegistry.GetType("document");

            DateTime? minDateTime = null; 
            DateTime? maxDateTime = null;


            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximunDate))
            {
                maxDateTime = maximunDate;
            }

            var init = new DateTime(1900, 1, 1);
            var end = new DateTime(2999, 1, 1);

            bool isValid = false;

            var trdSubQuery = QueryOver.Of<Trd>()
                            .Where(x => x.TrdVersionId == trdVersion.Id).Select(
                                Projections.SqlProjection("EntityRefId", new[] { "EntityRefId" },
                                new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                            );

            EntityTypeBase entityTypeBase = null;
            var documents = DocumentService.FindAllDocumentsQueryOver().Inner.JoinAlias(x => x.EntityType, () => entityTypeBase)
                .WithSubquery.WhereProperty(() => entityTypeBase.Id).In(trdSubQuery);

            if (!folderId.IsNullOrEmpty())
            {
                if (Guid.TryParse(folderId, out Guid _folderId))
                {
                    var folder = DocumentService.GetFolder(_folderId);
                    documents = documents.Where(x => x.Parent == folder);
                }
            }

            if (!string.IsNullOrWhiteSpace(searchModel.DocCode))
            {
                documents = documents.WhereRestrictionOn(x => x.Code).IsInsensitiveLike("%" + searchModel.DocCode + "%");
            }


            if (!string.IsNullOrWhiteSpace(searchModel.Author))
            {
                documents = documents.WhereRestrictionOn(x => x.Author).IsInsensitiveLike("%" + searchModel.Author + "%");
            }

            if (docTypeSearch && !docTypeToSearch.IsNullOrEmpty())
            {
                documents = documents.WhereRestrictionOn(() => entityTypeBase.Code).IsInsensitiveLike("%"+ docTypeToSearch + "%");
            }

            if (minDateTime.HasValue)
            {
                init = minDateTime.Value;
                isValid = true;
            }
            if (maxDateTime.HasValue)
            {
                end = maxDateTime.Value;
                isValid = true;
            }

            if (isValid)
            {
                var lowerTerm = init.ToUniversalTime();
                var upperTerm = end.ToUniversalTime();

                documents = documents.WhereRestrictionOn(x => x.DateCreated).IsBetween(lowerTerm).And(upperTerm);
            }

            if (searchModel.MetadataCriterias.Any())
            {
                foreach (var metadataCriteria in searchModel.MetadataCriterias)
                {
                    var field = CustomFieldService.GetField(metadataCriteria.Id);
                    if (field != null)
                    {
                        if (!metadataCriteria.Value.IsNullOrEmpty())
                        {
                            var topicSubQuery = QueryOver.Of<FieldValue>()
                                .Where(x => x.Field.Id == field.Id && x.RawValue == metadataCriteria.Value).Select(
                                    Projections.SqlProjection("contentId", new[] { "contentId" },
                                    new NHibernate.Type.IType[] { NHibernateUtil.Guid })
                                );

                            documents = documents.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);
                        }
                    }
                }

            }

            var results = GetResultModelCompress(type, documents, pageSize);
            return results;
        }

		public static IQueryable<DocumentCompressed> GetDocumentsCompressModelTrd(int cfVolumeSize, bool docTypeSearch, bool metadataSearch, CompressSearchViewModel searchModel, TrdVersion trdVersion)
		{
			//Obtiene el método genérico de búsqueda para el tipo de dato indicado
			var type = EntityRegistry.GetType("document");

            DateTime? minDateTime = null; 
            DateTime? maxDateTime = null; 


            if (!string.IsNullOrEmpty(searchModel.MinDate) && DateTime.TryParse(searchModel.MinDate, out var minimunDate))
            {
                minDateTime = minimunDate;
            }

            if (!string.IsNullOrEmpty(searchModel.MaxDate) && DateTime.TryParse(searchModel.MaxDate, out var maximunDate))
            {
                maxDateTime = maximunDate;
            }


            var trdSubQuery = QueryOver.Of<Trd>()
							.Where(x => x.TrdVersionId == trdVersion.Id).Select(
								Projections.SqlProjection("EntityCompressRefId", new[] { "EntityCompressRefId" },
								new NHibernate.Type.IType[] { NHibernateUtil.Guid })
							);

			DocumentTypeCompressed documentTypeCompressed = new DocumentTypeCompressed();
            documentTypeCompressed = null;
            var documentsCompress = CompressService.FindAllDocumentsCompressedQueryOver().Inner.JoinAlias(x => x.DocumentTypeCompressed, () => documentTypeCompressed)
				.WithSubquery.WhereProperty(() => documentTypeCompressed.Id).In(trdSubQuery);

			if (!string.IsNullOrEmpty(searchModel.CFCode))
			{
				var folder = CompressService.GetFolderCompressed(searchModel.CFCode);

				documentsCompress = documentsCompress.Where(x => x.FolderCompressed == folder);
			}

			var singleType = string.IsNullOrWhiteSpace(searchModel.Author) && string.IsNullOrWhiteSpace(searchModel.DocCode) && !metadataSearch && minDateTime == null && maxDateTime == null;
			var singleCode = !metadataSearch && minDateTime == null && maxDateTime == null && string.IsNullOrWhiteSpace(searchModel.Author);
			var singleAuthor = !metadataSearch && minDateTime == null && maxDateTime == null;

			if (docTypeSearch && !string.IsNullOrEmpty(searchModel.DocType))
			{
				documentsCompress = documentsCompress.Where(() => documentTypeCompressed.Code == searchModel.DocType);
			}

			if (!string.IsNullOrWhiteSpace(searchModel.DocCode))
			{
				documentsCompress = documentsCompress.WhereRestrictionOn(x => x.Code).IsInsensitiveLike("%" + searchModel.DocCode + "%");
			}

			if (!string.IsNullOrWhiteSpace(searchModel.Author))
			{
				documentsCompress = documentsCompress.WhereRestrictionOn(x => x.Author).IsInsensitiveLike("%" + searchModel.Author + "%");

			}

			if (minDateTime != null && maxDateTime != null)
			{
				documentsCompress = documentsCompress.WhereRestrictionOn(x => x.DateCreated).IsBetween(minDateTime).And(maxDateTime);
			}
			else
			{
				if (minDateTime != null)
				{
					documentsCompress = documentsCompress.Where(x => x.DateCreated >= minDateTime);
				}

				if (maxDateTime != null)
				{
					documentsCompress = documentsCompress.Where(x => x.DateCreated <= maxDateTime);
				}
			}

			if (searchModel.MetadataCriterias.Any())
			{
				foreach (var metadataCriteria in searchModel.MetadataCriterias)
				{
					var field = CompressService.GetDocumentFieldCompressed(metadataCriteria.SelectedCode);

					if (field != null)
					{
						if (!metadataCriteria.Value.IsNullOrEmpty())
						{
							var topicSubQuery = QueryOver.Of<DocumentFieldValueCompressed>()
								.Where(x => x.FieldCompressed == field && x.RawValue == metadataCriteria.Value).Select(
									Projections.SqlProjection("contentId", new[] { "contentId" },
									new NHibernate.Type.IType[] { NHibernateUtil.Guid })
								);

							documentsCompress = documentsCompress.WithSubquery.WhereProperty(x => x.Id).In(topicSubQuery);
						}
					}
				}

			}

			if (singleType || singleCode || singleAuthor || !metadataSearch || minDateTime != null || maxDateTime != null)
			{
				return documentsCompress.Take(cfVolumeSize).List().AsQueryable();
			}

			return documentsCompress.List().AsQueryable();
		}

		public static HtmlHelper GetHtmlHelper(Controller controller)
		{
			var viewContext = new ViewContext(controller.ControllerContext, new FakeView(), controller.ViewData, controller.TempData, TextWriter.Null);
			return new HtmlHelper(viewContext, new ViewPage());
		}

		public static TrdVersion GetTrdVersion(string trdVersionId)
		{
			if (Guid.TryParse(trdVersionId, out Guid versionId))
			{
				return TrdVersionService.GetTrdVersion(versionId);
			}

			return null;
		}

		public static void LoadFolderInModel(CompressViewModel model, Folder folder)
		{
			if (folder != null)
			{
				model.FolderCode = folder.Code;
				model.FolderType = folder.EntityType.Entity;
				model.TitleVisor = folder.Name;
			}
		}

        private static IPagination GetResultModelCompress(Type entity, Query query, int size)
        {
            var searchService = ServiceLocator.Current.GetInstance<ISearchService>();
            var model = CreateResultModel(entity);
            var timer = Stopwatch.StartNew();
            var searchMethod = searchService.GetType().GetMethod("SearchPaginated", new[] { typeof(Query), typeof(IPrincipal), typeof(int), typeof(int) }).MakeGenericMethod(entity);
            var results = searchMethod.Invoke(searchService, new object[] { query, HttpContext.Current.User, 1, size }) as IPagination;

            return results;
        }

        private static IPagination GetResultModelCompress(Type entity, IQueryOver<Adapting.Document.Domain.Document, Adapting.Document.Domain.Document> query, int size)
        {

            return new CustomPagination<Adapting.Document.Domain.Document>(query.Take(size).List(), 1, size, query.RowCount());
        }

        public static SearchResultsModel CreateResultModel(Type entity)
        {
            var constructor = entity.IsSubclassOf(typeof(PersistentObjectWithTypedId<Guid>))
                ? typeof(SearchResultsModel<,>).MakeGenericType(new[] { entity, typeof(Guid) }).
                    GetConstructor(new Type[] { })
                : typeof(SearchResultsModel<>).MakeGenericType(new[] { entity }).GetConstructor(
                    new Type[] { });

            var model = constructor.Invoke(new object[] { }) as SearchResultsModel;

            if (model == null)
            {
                throw new NullReferenceException("El SearchResultModel es nulo, revise el nombre de la entidad.");
            }

            return model;
        }

		public static void LoadFolderInModel(CompressViewModel model, FolderCompressed folder)
		{
			if (folder != null)
			{
				model.FolderCode = folder.Code;
				model.FolderType = folder.FolderTypeCompressed?.Entity;
				model.TitleVisor = folder.Name;

                model.FolderType = string.IsNullOrEmpty(model.FolderType) && folder.TrdId != Guid.Empty ?
                    folder.Trd.EntityTypeRef.Entity : 
                    string.IsNullOrEmpty(model.FolderType) ? "casefolder" : model.FolderType;
            }
		}

        public static string GetDownloadLinkAnnexes(DocumentCompressed documentCompress, UrlHelper url, string compressAnnexesPath)
        {
            if (documentCompress == null || url == null)
                return string.Empty;

            return !documentCompress.AnnexesFilePath.IsNullOrEmpty() ?
                            string.Join("|", documentCompress.AnnexesFilePath.Split('|').Where(f => !string.IsNullOrWhiteSpace(f))
                            .Select(f => url.Action("GetFileCompressed", "Compress", new { filePath = f, mimeType = "", repository = compressAnnexesPath }))).TrimEnd('|') : string.Empty;
        }

        public static string GetDownloadLink(DocumentCompressed documentCompress, UrlHelper url, string compressRootPath)
        {
            if (documentCompress == null || url == null)
                return string.Empty;

            return !documentCompress.DocumentFilePath.IsNullOrEmpty() ?
                            url.Action("GetFileCompressed", "Compress", new { filePath = documentCompress.DocumentFilePath, mimeType = documentCompress.MimeType, repository = compressRootPath }) : string.Empty;
        }
        public static string GetDownloadLinkAnnexes(string  code, UrlHelper url)
        {
            DocumentCompressed documentCompress = CompressService.GetDocumentCompressed(code);

            if (documentCompress == null || url == null)
                return string.Empty;
            string compressAnnexesPath = CompressService.GetAnnexesRootPath ();
            return !documentCompress.AnnexesFilePath.IsNullOrEmpty() ?
                            string.Join("|", documentCompress.AnnexesFilePath.Split('|').Where(f => !string.IsNullOrWhiteSpace(f))
                            .Select(f => url.Action("GetFileCompressed", "Compress", new { filePath = f, mimeType = "", repository = compressAnnexesPath }))).TrimEnd('|') : string.Empty;
        }
        public static string GetDownloadLink(string Code, UrlHelper url )
        {
            DocumentCompressed documentCompress = CompressService.GetDocumentCompressed(Code);
            string compressRootPath=            CompressService.GetRootPath();
            if (documentCompress == null || url == null)
                return string.Empty;

            return !documentCompress.DocumentFilePath.IsNullOrEmpty() ?
                            url.Action("GetFileCompressed", "Compress", new { filePath = documentCompress.DocumentFilePath, mimeType = documentCompress.MimeType, repository = compressRootPath }) : string.Empty;
        }
        

        public static string GetAnnexesFilePath(DocumentCompressed documentCompress, UrlHelper url, string compressAnnexesPath)
        {
            if (documentCompress == null || url == null)
                return string.Empty;

            return !documentCompress.AnnexesFilePath.IsNullOrEmpty() ?
                            string.Join("|", documentCompress.AnnexesFilePath.Split('|').Where(f => !string.IsNullOrWhiteSpace(f))
                            .Select(f => url.Action("GetViewCompress", "Compress", new { path = f, fileRootPath = compressAnnexesPath, descent = "abox-compressed" }))).TrimEnd('|') : string.Empty;
        }

        public static Trd GetTrd(Guid? trdid)
        {
            if (trdid != null && trdid != Guid.Empty)
            {
                return TrdService.GetTrd(trdid ?? Guid.Empty);
            }

            return null;
        }

        public static string GetTrdVersionByTrdOrDocumentType(DocumentCompressed documentCompress, bool getName, bool getVersionLabel)
        {
            TrdVersion version = null;

            if (documentCompress.DocumentTypeCompressed != null)
            {
                version = TrdVersionHelper.GetTrdVersionByType(documentCompress.DocumentTypeCompressed.Id, "compress");
            }
            else if (documentCompress.TrdId != Guid.Empty)
            {
                version = TrdVersionService.GetTrdVersion(documentCompress.Trd.TrdVersionId);
            }

            if (getName)
                return version != null ? version.Name : string.Empty;

            if (getVersionLabel)
                return version != null ? version.VersionLabel : "n/a";

            return string.Empty;
        }

        public static Guid GetTrdVersionIdByTrdOrDocumentType(DocumentCompressed documentCompress)
        {
            TrdVersion version = null;

            if (documentCompress.DocumentTypeCompressed != null)
            {
                version = TrdVersionHelper.GetTrdVersionByType(documentCompress.DocumentTypeCompressed.Id, "compress");
            }
            else if (documentCompress.TrdId != Guid.Empty)
            {
                version = TrdVersionService.GetTrdVersion(documentCompress.Trd.TrdVersionId);
            }

            return version != null ? version.Id : Guid.Empty;
        }

        private static HtmlHelper GetNewHtmlHelper(ControllerContext controllerContext)
        {
            TextWriter writer = new StringWriter();
            var helper =
                new HtmlHelper(
                    new ViewContext(controllerContext,
                                    new WebFormView(controllerContext, "View"),
                                    new ViewDataDictionary(), new TempDataDictionary(), writer), new ViewPage());

            return helper;
        }

        public static void AddPropertyValidationLog(this List<string> list, string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return;

            var controllerContext = new ControllerContext();
            var helper = GetNewHtmlHelper(controllerContext);

            list.Add($"Validando propiedad <b>{helper.Resource($"Document, {propertyName}")}</b>...");
        }
        public static void AddMessage(this List<string> list, string message)
        {
            if (string.IsNullOrEmpty(message))
                return;

            list.Add($"• {message}");
        }
    }
}
