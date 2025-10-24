namespace Adapting.News.Tests.Web.Binding
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Web.Mvc;
    using Binders;
    using Castle.MicroKernel.Registration;
    using Common.Culture;
    using Core.TestHelpers.Web;
    using Core.Workflow;
    using Domain;
    using Models;
    using NUnit.Framework;
    using Rhino.Mocks;
    using Services;

    public class WebPageFormViewModelBinderFixture : ViewModelBinderFixtureBase<WebPageFormViewModel>
    {
        public IWebManagerService WebManagerService { get; set; }

        public IWorkflowService WorkflowService { get; set; }
        
       
        public override void Init()
        {
            this.context.ModelName = "NewsItem";

            controller.ValueProvider = new TestValueProvider();
            
            this.WebManagerService = this.Mocks.DynamicMock<IWebManagerService>();

            Container.Kernel.Register(Component.For<IWebManagerService>().Instance(WebManagerService));

            this.WorkflowService = this.Mocks.DynamicMock<IWorkflowService>();

            Container.Kernel.Register(Component.For<IWorkflowService>().Instance(WorkflowService));

            binder = new WebPageFormViewModelBinder { WebManagerService = this.WebManagerService, WorkflowService = WorkflowService };
        }

        [Test]
        public void CanBindNewsItem()
        {
            controller.ControllerContext.RouteData.Values.Add("Id", Guid.NewGuid());

            valueProvider.Add("Code", new ValueProviderResult("code", "code", CultureInfo.CurrentCulture));
            valueProvider.Add("es-ES-Body", new ValueProviderResult("body", "body", CultureInfo.CurrentCulture));
            valueProvider.Add("es-ES-Title", new ValueProviderResult(new CultureString("es-ES","title"), "title", CultureInfo.CurrentCulture));
            valueProvider.Add("PublishDate", new ValueProviderResult(DateTime.Now, "publishDate", CultureInfo.CurrentCulture));


            using (Mocks.Record())
            {
                Expect.Call(this.WebManagerService.SetDefaultWebPageType()).Return(new WebPageType());                
            }

            using (Mocks.Playback())
            {
                var model = (WebPageFormViewModel)binder.BindModel(controller.ControllerContext, context);

                Assert.IsNotNull(model);
                Assert.IsNotNull(model.Item);

                Assert.AreEqual("body", model.Item.Body.SingleString);
                Assert.AreEqual("title", model.Item.Title.SingleString);
            }
        }
    }
}
