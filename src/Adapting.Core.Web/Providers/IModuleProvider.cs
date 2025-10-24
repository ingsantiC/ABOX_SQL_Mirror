namespace Adapting.Core.Web.Providers
{
    using System.Collections.Generic;
    using System.Reflection;

    public interface IModuleProvider
    {        
        IList<ControllerInfo> Controllers { get; }

        IList<ControllerInfo> ManagementEntityControllers { get; }    
   
        void AddAssembly(Assembly assembly);

        IList<ControllerInfo> FindAllManagementEntityControllersByModule(string module);

        ControllerInfo GetController(string controllerName);

        ControllerInfo GetController(string controllerName, string moduleName);

        ControllerInfo GetControllerFromAllModules(string controllerName);
    
        IList<ControllerInfo> FindControllersByEntityName(string entityName);
    }
}