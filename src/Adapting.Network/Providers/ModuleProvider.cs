namespace Adapting.Network.Providers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;
    using System.Web.Mvc;
    using Common.Attributes;
    using Core.Web.Providers;
    using Services;
    using Module=Adapting.Core.Application.Module;

    public class ModuleProvider : IModuleProvider
    {
        private readonly IList<Assembly> loadedAssemblies = new List<Assembly>();
        private readonly IList<ControllerInfo> managementEntityControllers = new List<ControllerInfo>();

        private readonly IList<ControllerInfo> controllers = new List<ControllerInfo>();

        public ModuleProvider(IApplicationService applicationService)
        {
            foreach (var module in applicationService.GetModules())
            {
                this.AddAssembly(module.GetType().Assembly);
            }
        }

        // Obtiene todos los controladores
        public IList<ControllerInfo> Controllers
        {
            get
            {
                return (from c in this.controllers orderby c.Name select c).ToList();
            }
        }
        
        // Obtiene todos los controladores que gestionan alguna entidad
        public IList<ControllerInfo> ManagementEntityControllers
        {
            get
            {
                return (from c in this.managementEntityControllers orderby c.Name select c).ToList();
            }
        }

        public void AddAssembly(Assembly assembly)
        {
            if (!this.loadedAssemblies.Contains(assembly))
            {
                this.RegisterControllers(assembly);
            }
        }

        public IList<ControllerInfo> FindAllManagementEntityControllersByModule(string module)
        {
            return (from c in this.managementEntityControllers
                    where c.Module == module
                    select c).ToList();
        }

        public ControllerInfo GetController(string controllerName)
        {
            return GetController(controllerName, "Network");
        }

        public ControllerInfo GetController(string controllerName, string moduleName)
        {
            if (string.IsNullOrEmpty(moduleName))
            {
                throw new ArgumentNullException(nameof(moduleName));
            }

            return
                (from c in this.controllers where c.Name == controllerName && c.Module == moduleName select c).
                    SingleOrDefault();
        }

        public ControllerInfo GetControllerFromAllModules(string controllerName)
        {
            return (from c in this.controllers where c.Name == controllerName select c).SingleOrDefault();
        }

        public IList<ControllerInfo> FindControllersByEntityName(string entityName)
        {
            return (from c in this.controllers where c.EntityName.Equals(entityName) select c).ToList();
        }

        private string GetModuleName(Assembly assembly)
        {
            var modules =
                (from t in assembly.GetTypes()
                 where (t.IsSubclassOf(typeof(Module)) && !t.IsAbstract)
                 select t)
                    .ToList();

            foreach (var module in modules)
            {
                var name = module.Name;

                if (name.EndsWith("Module"))
                {
                    return name.Substring(0, name.IndexOf("Module")).TrimEnd();
                }
                
                return name;
            }

            return string.Empty;
        }

        private void RegisterControllers(Assembly assembly)
        {            
            var descriptors =
                (from t in assembly.GetTypes()
                 where (t.IsSubclassOf(typeof(Controller)) && !t.IsAbstract)
                 select new ReflectedControllerDescriptor(t))
                    .ToList();

            foreach (var descriptor in descriptors)
            {
                var controllerInfo = new ControllerInfo(descriptor) { Module = this.GetModuleName(assembly) };

                this.PopulateAttributes(controllerInfo);

                this.PopulateActions(controllerInfo);

                this.PopulatePermissions(controllerInfo);

                this.controllers.Add(controllerInfo);

                // Agregamos la entidad si posee el atributo ManagesEntityAttribute o no esta ya añadido                 
                if (descriptor.ControllerType.GetCustomAttributes(typeof(ManagesEntityAttribute), true).Count() > 0)
                {
                    // NOTA : dos controladoes pueden gestionar la misma entidad, ejem: DocumentController y DocumentVersionController
                    // Si ya tenemos un controlador que maneja esta entidad...
                    var originalControllerInfo = managementEntityControllers.Where(x => x.EntityName == controllerInfo.EntityName).FirstOrDefault();
                    if (originalControllerInfo != null)
                    {
                        // ... añadimos los permisos que no tenga
                        foreach (var permission in controllerInfo.Permissions)
                        {                            
                            if (!originalControllerInfo.Permissions.Contains(permission))
                            {
                                originalControllerInfo.Permissions.Add(permission);
                            }
                        }
                    }
                    else
                    {
                        this.managementEntityControllers.Add(controllerInfo);
                    }                    
                }                
            }
        }

        private void PopulateAttributes(ControllerInfo controllerInfo)
        {
            // Comprobamos si tiene la propiedad IsProtected
            if (controllerInfo.Descriptor.ControllerType.GetCustomAttributes(typeof(IsProtectedAttribute), true).Count() > 0)
            {
                controllerInfo.IsProtected = true;
            }
        }

        private void PopulatePermissions(ControllerInfo info)
        {
            info.GetPermissions();
        }

        private void PopulateActions(ControllerInfo info)
        {
            var actionDescriptors = info.Descriptor.GetCanonicalActions();

            foreach (var actionDescriptor in actionDescriptors)
            {
                if (actionDescriptor.GetCustomAttributes(typeof (NonActionAttribute), true).Any())
                {
                    break;
                }

                var attrs = actionDescriptor.GetCustomAttributes(typeof (IsVisibleAttribute), true);

                var descriptor = actionDescriptor;

                if (attrs.Any())
                {
                    if (!info.Actions.Any(a => a.Name == descriptor.ActionName))
                    {
                        info.Actions.Add(new ActionInfo(actionDescriptor, true));
                    }
                }
                else
                {
                    if (!info.Actions.Any(a => a.Name == descriptor.ActionName))
                    {
                        info.Actions.Add(new ActionInfo(actionDescriptor, false));
                    }
                }
            }
        }
    }
}