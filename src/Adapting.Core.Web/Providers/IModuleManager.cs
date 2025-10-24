namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;

    public interface IModuleManager
    {
        void LocateModules(string fileSpec);
        IEnumerable<Type> RegisterModules();
    }
}
