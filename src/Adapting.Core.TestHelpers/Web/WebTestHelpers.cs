namespace Adapting.Core.TestHelpers.Web
{
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Rhino.Mocks;

    public static class WebTestHelpers
    {
        public static HtmlHelper CreateHtmlHelper(ViewDataDictionary viewData)
        {
            var mocks = new MockRepository();

            var httpContext = mocks.DynamicMock<HttpContextBase>();

            SetupResult.For(httpContext.Request).Return(mocks.DynamicMock<HttpRequestBase>());
            SetupResult.For(httpContext.Session).Return(mocks.DynamicMock<HttpSessionStateBase>());

            var cc = mocks.DynamicMock<ControllerContext>(
                httpContext,
                new RouteData(),
                mocks.DynamicMock<ControllerBase>());

            var mockViewContext = mocks.DynamicMock<ViewContext>(
                cc,
                mocks.DynamicMock<IView>(),
                viewData,
                new TempDataDictionary(),
                TextWriter.Null);

            var mockViewDataContainer = mocks.DynamicMock<IViewDataContainer>();

            SetupResult.For(mockViewContext.HttpContext).Return(httpContext);
            SetupResult.For(mockViewContext.ViewData).Return(viewData);
            SetupResult.For(mockViewDataContainer.ViewData).Return(viewData);

            mocks.ReplayAll();

            return new HtmlHelper(mockViewContext, mockViewDataContainer);
        }

        public static UrlHelper CreateUrlHelper(ViewDataDictionary viewData)
        {
            var mocks = new MockRepository();

            var mockRequestContext = mocks.DynamicMock<RequestContext>(
                mocks.DynamicMock<HttpContextBase>(),
                new RouteData()
                );

            mocks.ReplayAll();

            return new UrlHelper(mockRequestContext);
        }

        public static HtmlHelper<T> CreateHtmlHelper<T>(ViewDataDictionary viewData) where T : class
        {
            var mocks = new MockRepository();

            var httpContext = mocks.DynamicMock<HttpContextBase>();

            SetupResult.For(httpContext.Request).Return(mocks.DynamicMock<HttpRequestBase>());
            SetupResult.For(httpContext.Session).Return(mocks.DynamicMock<HttpSessionStateBase>());


            var cc = mocks.DynamicMock<ControllerContext>(
                httpContext,
                new RouteData(),
                mocks.DynamicMock<ControllerBase>());
            
            var mockViewContext = mocks.DynamicMock<ViewContext>(
                cc,
                mocks.DynamicMock<IView>(),
                viewData,
                new TempDataDictionary(),
                TextWriter.Null);
            
            var mockViewDataContainer = mocks.DynamicMock<IViewDataContainer>();

            SetupResult.For(mockViewContext.HttpContext).Return(httpContext);
            SetupResult.For(mockViewContext.ViewData).Return(viewData);
            SetupResult.For(mockViewDataContainer.ViewData).Return(viewData);

            mocks.ReplayAll();

            return new HtmlHelper<T>(mockViewContext, mockViewDataContainer);
        }
    }
}