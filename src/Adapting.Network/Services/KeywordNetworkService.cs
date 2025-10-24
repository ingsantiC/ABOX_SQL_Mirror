using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Remoting.Messaging;
using Adapting.Core.Template;
using Org.BouncyCastle.Asn1.X509;
using iTextSharp.text.pdf;
using iTextSharp.text.pdf.security;
using JetBrains.Annotations;
using Newtonsoft.Json;
using NHibernate.Util;
using Org.BouncyCastle.Ocsp;
using Org.BouncyCastle.Tsp;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;
using System.Globalization;



namespace Adapting.Network.Services
{
    using System.Text.RegularExpressions;
    using Core.Web.Helpers;
    using Utils;
    using Network;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Security.Principal;
    using System.Text;
    using System.Threading;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;
    using Common.Messaging;
    using Common.NH;
    using Common.Util;
    using Core.Application;
    using CodeGenerators.Context;
    using Common.Culture;
    using Common.Data;
    using Common.Events;
    using Common.Exceptions;
    using Common.Interfaces;
    using Common.Providers;
    using Core.Contents;
    using Core.Data;
    using Core.Events;
    using Core.Membership;
    using Core.Metadata;
    using Core.Tasks;
    using Core.Web.Extensions;
    using Core.Web.Providers;
    using Core.Web.Settings;
    using Domain;
    using Microsoft.Practices.ServiceLocation;
    using Core.Workflow;
    using NHibernate;
    using NHibernate.Transform;
    using File = Core.Contents.File;
    using Core.Interfaces;
    using FluentNHibernate.Utils;
	using Network.Services;
    using System.Reflection;
    using Syncfusion.Pdf.Barcode;

    using System.Configuration;

    public class KeywordNetworkService : IKeywordNetworkService
    {
       
        private IUserService _userService;
        private IUserService UserService { get { return this._userService ?? (this._userService = ServiceLocator.Current.GetInstance<IUserService>()); } }
        
        public IContentRepository<StaticContent> StaticContentRepository { get; set; }

        private IRepository<StaticContentLog> StaticContentLogRepository { get; set; }

        public IRepository<ContentRelation> ContentRelationRepository { get; set; }

        private IRepository<IModule> ModuleRepository { get; set; }

        private IRepository<Field> FieldRepository { get; set; }

        private IRepository<FieldValue> FieldValueRepository { get; set; }

        public IRepositoryService RepositoryService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        public IRepository<WorkflowLog> WorkflowLogRepository { get; set; }

        public IRepository<KeywordNetwork> KeywordRepository { get; set; }

        public IRepository<File> FileRepository { get; set; }

        public CodeGenerationProvider CodeGenerationProvider { get; set; }

        public StaticContentCodeGenerator ContentCodeGenerator { get; set; }

        public IRepository<Role> RoleRepository { get; set; }

        public IRepository<User> UserRepository { get; set; }

        public IRepository<ContentPermission> ContentPermissionRepository { get; set; }

        public IRepository<EventLog> EventLogRepository { get; set; }

        public IRepository<Task> TaskRepository { get; set; }

        public IRepository<ConfigurationEntry> ConfigurationEntryRepository { get; set; }

        public IAuthorizationService AuthorizationService { get; set; }

        public IContentService ContentService { get; set; }

        public IAuditService AuditService { get; set; }

        public ITaskService TaskService { get; set; }

        public ContentPresentationProvider PresentationProvider { get; set; }
        
        public ICustomFieldService CustomFieldService { get; set; }
        public IRepository<Class> ClassRepository { get; set; }

        public IFileService FileService { get; set; }
        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public KeywordNetwork GetKeyword(Guid id)
        {
            return KeywordRepository.Get(id);
        }

        public KeywordNetwork GetKeyword(string code)
        {
            return KeywordRepository.FindOne(x => x.Code == code);
        }

        public KeywordNetwork SaveKeyword(KeywordNetwork keyword)
        {
            return KeywordRepository.SaveOrUpdate(keyword);
        }

        public KeywordNetwork UpdateKeyword(KeywordNetwork keyword)
        {
            return KeywordRepository.SaveOrUpdate(keyword);
        }

        public bool DeleteKeyword(KeywordNetwork keyword)
        {
            var e = new DeleteEventArgs();

            OnDeletingKeywordValidation(keyword, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            OnBeforeDeletingKeyword(keyword, e);

            if (e.Cancel)
            {
                throw new OperationNotPossibleException(e.Message);
            }

            KeywordRepository.Delete(keyword);
            return true;
        }

        public bool DeleteKeyword(Guid id)
        {
            return this.DeleteKeyword(KeywordRepository.Get(id));
        }

        public IList<KeywordNetwork> FindAllKeywords()
        {
            return KeywordRepository.FindAll().ToList();
        }

        public IQueryable<KeywordNetwork> FindAllKeywordsQueryable()
        {
            return KeywordRepository.FindAll();
        }

        public static event EventHandler<DeleteEventArgs> DeletingKeywordValidation;
        public void OnDeletingKeywordValidation(KeywordNetwork keyword, DeleteEventArgs e)
        {
            if (DeletingKeywordValidation != null)
            {
                DeletingKeywordValidation(keyword, e);
            }
        }

        public static event EventHandler<DeleteEventArgs> BeforeDeletingKeyword;
        public void OnBeforeDeletingKeyword(KeywordNetwork keyword, DeleteEventArgs e)
        {
            if (BeforeDeletingKeyword != null)
            {
                BeforeDeletingKeyword(keyword, e);
            }
        }
    }
}