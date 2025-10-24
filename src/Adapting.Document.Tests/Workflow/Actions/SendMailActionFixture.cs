namespace Adapting.Document.Tests.Workflow.Actions
{
    using Core.Contents;
    using Core.Portal;
    using Core.Web.Helpers;
    using Core.Web.Messaging;
    using Castle.MicroKernel.Registration;
    using Castle.Windsor;
    using Castle.Windsor.Configuration.Interpreters;
    using Common.Messaging;
    using Common.Windsor;
    using Core.Template;
    using Core.Web.Settings;
    using Core.Workflow;
    using Core.Workflow.Actions;
    using Document.Workflow.Actions;
    using Microsoft.Practices.ServiceLocation;
    using Network.Domain.Messaging;
    using NUnit.Framework;
    using System.Collections.Generic;
    using Rhino.Mocks;

    [TestFixture]
    public class SendMailActionFixture
    {
        private IWindsorContainer Container;

        protected MockRepository Mocks { get; private set; }

        private IMailSettings MailSettings { get; set; }

        private IGlobalSettings GlobalSettings { get; set; }

        private IMessagingService MessagingService { get; set; }

        private ITemplateService TemplateService { get; set; }

        private IRepositoryService RepositoryService { get; set; }

        public IWorkflowService WorkflowService { get; set; }

        private ISiteService SiteService { get; set; }

        [SetUp]
        public void Init()
        {
            // Al ser una clase estatica puede que ya este mockeada en algún otro test, por eso la inicializamos a null
            MailNotificationFactory.TemplateService = null;

            Container = new WindsorContainer(new XmlInterpreter());

            Mocks = new MockRepository();

            MailSettings = Mocks.StrictMock<IMailSettings>();
            Container.Kernel.Register(Component.For<IMailSettings>().Instance(this.MailSettings));

            GlobalSettings = Mocks.StrictMock<IGlobalSettings>();
            Container.Kernel.Register(Component.For<IGlobalSettings>().Instance(this.GlobalSettings));
            
            MessagingService = Mocks.StrictMock<IMessagingService>();
            Container.Kernel.Register(Component.For<IMessagingService>().Instance(this.MessagingService));

            TemplateService = Mocks.DynamicMock<ITemplateService>();
            Container.Kernel.Register(Component.For<ITemplateService>().Instance(this.TemplateService));

            RepositoryService = Mocks.DynamicMock<IRepositoryService>();
            Container.Kernel.Register(Component.For<IRepositoryService>().Instance(this.RepositoryService));

            WorkflowService = Mocks.StrictMock<IWorkflowService>();
            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(this.WorkflowService));          
            SiteService = Mocks.DynamicMock<ISiteService>();
            Container.Kernel.Register(Component.For<ISiteService>().Instance(this.SiteService));


            // Registramos en el contenedor todos los métodos que implementen IWorkflowAction           
            Container.Register(Component.For(typeof (IWorkflowAction)).ImplementedBy(typeof (SendMailAction)).Named("SendMailAction"));

            var locator = new WindsorServiceLocator(Container);

            ServiceLocator.SetLocatorProvider(() => locator);
        }

        [Test]
        public void Validate_BasicSendMail_NoErrors()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "dev@adapting.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "c.millan@adapting.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject, body }
            };


            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsTrue(result.IsSuccess);
                Assert.IsNullOrEmpty(result.Message);
            }
           
        }

        [Test]
        public void Validate_MissingToParam_False()
        {
            var action = new SendMailAction();

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "test2@abox.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailFrom, subject, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);
                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_MissingFromParam_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "test2@abox.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, subject, body }
            };

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
            using (Mocks.Playback())
            {
                var result = action.Validate(workflowAction);

                Assert.IsFalse(result.IsSuccess);
                Assert.IsNotNullOrEmpty(result.Message);
            }
        }

        [Test]
        public void Validate_MissingFromEmail_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "test2@abox.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = string.Empty
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);
                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_MissingSubjectParam_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "test2@abox.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "test3@abox.com"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);

                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_MissingBodyParam_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "test2@abox.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "test3@abox.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Asunto del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);

                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_MissingToEmail_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = string.Empty
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "test2@abox.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false);
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);
                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_InvalidToEmail_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "estoNoEsUnMailValido.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "test2@abox.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false);
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);
                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Validate_InvalidFromEmail_False()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "test@abox.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "estoNoEsUnMailValido.com"
            };

            var subject = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Subject,
                Value = "Test de la acción SendMail desde abox"
            };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };

            var workflowAction = new WorkflowAction
            {
                Name = "SendMail",
                WorkflowParams = new List<WorkflowActionParam> { emailTo, emailFrom, subject, body }
            };

             using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Any();
            }
             using (Mocks.Playback())
             {
                 var result = action.Validate(workflowAction);

                 Assert.IsFalse(result.IsSuccess);
                 Assert.IsNotNullOrEmpty(result.Message);
             }
        }

        [Test]
        public void Execute_SendTestMail_SendMail()
        {
            var action = new SendMailAction();

            var emailTo = new WorkflowActionParam
            {
                Name = SendMailActionArguments.To,
                Value = "abox_reports@adapting.com"
            };

            var emailFrom = new WorkflowActionParam
            {
                Name = SendMailActionArguments.From,
                Value = "abox_reports@adapting.com"
            };

            var subject = new WorkflowActionParam
                              {
                                  Name = "subject",
                                  Value = "Test de la acción SendMail desde abox"
                              };

            var body = new WorkflowActionParam
            {
                Name = SendMailActionArguments.Body,
                Value = "Cuerpo del mensaje"
            };            

            var context = new WorkflowContextBase("state","transiction");

            var message = new MailMessageData(subject.Value, body.Value);

            var mailRecipient = new MailAddress(string.Empty, emailTo.Value);
            var mailSender = new MailAddress(string.Empty, emailFrom.Value);              

            using (Mocks.Record())
            {
                Expect.Call(WorkflowService.IsWorkflowKeyword("den")).IgnoreArguments().Return(false).Repeat.Times(4);
                Expect.Call(MailSettings.UserName).IgnoreArguments().Return(string.Empty).Repeat.Any();
                Expect.Call(GlobalSettings.Client).IgnoreArguments().Return("adapting");
                
                SetupResult.For(TemplateService.GetDefaultTemplateByEntity(TemplateEntity.Notify)).IgnoreArguments().Return(new Template{TemplateFiles = new List<File>()});
                SetupResult.For(SiteViewHelpers.GetDefaultSiteView()).IgnoreArguments().Return(new SiteView
                                                                                               {
                                                                                                   DefaultLanguage =
                                                                                                       "es-ES"
                                                                                               });
                SetupResult.For(GlobalSettings.AvailableCultures).IgnoreArguments().Return(new [] {"es-ES"});
                SetupResult.For(MailSettings.ContactMail).IgnoreArguments().Return("c.millan@adapting.com");

                Expect.Call(MessagingService.Send(mailSender, mailRecipient, message)).IgnoreArguments().Return(true);                    
            }

            using (Mocks.Playback())
            {
                action.Execute(context, new List<WorkflowActionParam>{emailFrom, emailTo, subject, body});
            }
        }

    }
}
