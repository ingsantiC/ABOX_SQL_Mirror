namespace Adapting.Core.Web.Binding
{
    using System;
    using System.Web.Mvc;

    public interface IFilteredModelBinder : IModelBinder
    {
        bool IsMatch(Type modelType);
    }
}