namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Linq.Expressions;
    using System.Web.Mvc;
    using Common.Util;
    using Inputs;

    public static class InputExtensions
    {
        public static MvcHtmlString InputFor<T>(this HtmlHelper<T> helper, Expression<Func<T, object>> property) where T : class
        {
            var info = ReflectionHelper.GetProperty(property);

            return MvcHtmlString.Create(new InputGenerator(helper, info).RenderInput());
        }
    }
}