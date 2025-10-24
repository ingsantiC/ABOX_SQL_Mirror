namespace Adapting.Core.Web.Registrars
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.Composition;
    using System.Linq;
    using System.Reflection;
    using Application;
    using Castle.Windsor;
    using Common.Attributes;
    using Common.Configuration;
    using Common.Interfaces;
    using Common.Providers;
    using Membership;

    [Registrar(Priority = 10)]
    public class AutoKnownTypeRegistrar : IRegistrar
    {
        [ImportMany]
        public IEnumerable<Lazy<IModule, IModuleMetadata>> Modules { get; set; }

        [Import]
        public IWindsorContainer Container { get; set; }

        private IConfigurationService configurationService;

        public void Register()
        {
            configurationService = Container.Resolve<IConfigurationService>();

            new NHibernate.Burrow.BurrowFramework().InitWorkSpace();

            
            foreach (var module in Modules)
            {
                RegisterAssemblyTypes(module.Value.GetType().Assembly, module.Metadata.Name);
                RegisterWorkflableEntities(module.Value.GetType().Assembly, module.Metadata.Name);
                RegisterLabelablesEntities(module.Value.GetType().Assembly, module.Metadata.Name);
                RegisterEntityTypablesEntities(module.Value.GetType().Assembly, module.Metadata.Name);
                RegisterAuditableEntities(module.Value.GetType().Assembly, module.Metadata.Name);
            }

            // TODO :: Esto se podrá quitar cuando se junte Network con Core
            RegisterAssemblyTypes(typeof(User).Assembly, "Core");
            RegisterAuditableEntities(typeof(User).Assembly, "Core");

            new NHibernate.Burrow.BurrowFramework().CloseWorkSpace();
        }

        private void RegisterAssemblyTypes(Assembly assembly, string key)
        {
            EntityRegistry.AddDictionary(KnowTypes.KnownTypes.ToString());
            EntityRegistry.AddDictionary(KnowTypes.ImportableTypes.ToString());
            EntityRegistry.AddDictionary(KnowTypes.ImportableAjaxTypes.ToString());
            EntityRegistry.AddDictionary(KnowTypes.ExportableTypes.ToString());

            var registryEntities = from t in assembly.GetTypes()
                                  where t.IsDefined(typeof(RegistryEntityAttribute), false)
                                  select t;

            foreach (var type in registryEntities)
            {
                var attr = (RegistryEntityAttribute)(from a in type.GetCustomAttributes(typeof(RegistryEntityAttribute), false) select a).First();

                if (attr.IsSearchable)
                {
                    if (!string.IsNullOrEmpty(attr.SearchableCondition))
                    {
                        var condition = configurationService.GetBoolValue(key, attr.SearchableCondition);

                        if (condition)
                        {
                            EntityRegistry.AddType(type.Name, key, type);
                        }
                    }
                    else
                    {
                        EntityRegistry.AddType(type.Name, key, type);    
                    }
                }

                if (attr.IsExportable)
                {
                    EntityRegistry.AddType(KnowTypes.ExportableTypes, type.Name, key, type);
                }

                if (attr.IsImportable)
                {
                    EntityRegistry.AddType(KnowTypes.ImportableTypes, type.Name, key, type);
                    if(attr.IsAjaxImportable)
                    {
                        EntityRegistry.AddType(KnowTypes.ImportableAjaxTypes, type.Name, key, type);
                    }
                }
            }
        }

        private void RegisterAuditableEntities(Assembly assembly, string key)
        {
            EntityRegistry.AddDictionary(KnowTypes.AuditableTypes.ToString());

            var auditableEntities = from t in assembly.GetTypes()
                                      where t.GetInterfaces().Contains(typeof(IAuditable))
                                      select t;


            foreach (var entity in auditableEntities)
            {

                EntityRegistry.AddType(KnowTypes.AuditableTypes, entity.Name, key, entity);
            }

        }


        private void RegisterWorkflableEntities(Assembly assembly, string key)
        {
            EntityRegistry.AddDictionary(KnowTypes.WorkflowTypes.ToString());

            var workflablesEntities = from t in assembly.GetTypes()
                                      where t.GetInterfaces().Contains(typeof(IHasWorkflow))
                                  select t;

            foreach (var entity in workflablesEntities)
            {
                if (entity.Name == "ItemWorkflable") continue;

                var attr =
                    (RegistryEntityAttribute)
                    (from a in entity.GetCustomAttributes(typeof(RegistryEntityAttribute), false) select a).First();
                

                if (!string.IsNullOrEmpty(attr.HasWorkflowCondition))
                {
                    var condition = configurationService.GetBoolValue(key, attr.SearchableCondition);

                    if (!condition)
                    {
                        continue;
                    }
                }

                EntityRegistry.AddType(KnowTypes.WorkflowTypes, entity.Name, key, entity);
            }
        }

        private void RegisterLabelablesEntities(Assembly assembly, string key)
        {
            EntityRegistry.AddDictionary(KnowTypes.LabeledTypes.ToString());

            var labelablesEntities = from t in assembly.GetTypes()
                                  where t.GetInterfaces().Contains(typeof(ILabeled))
                                  select t;

            foreach (var entity in labelablesEntities)
            {
                var attr =
                    (RegistryEntityAttribute)
                    (from a in entity.GetCustomAttributes(typeof(RegistryEntityAttribute), false) select a).First();

                if (!string.IsNullOrEmpty(attr.LabeledCondition))
                {
                    var condition = configurationService.GetBoolValue(key, attr.LabeledCondition);

                    if (!condition)
                    {
                        continue;
                    }
                }

                EntityRegistry.AddType(KnowTypes.LabeledTypes, entity.Name, key, entity);
            }
        }

        private void RegisterEntityTypablesEntities(Assembly assembly, string key)
        {
            EntityRegistry.AddDictionary(KnowTypes.EntityTypesType.ToString());

            var typableEntities = from t in assembly.GetTypes()
                                     where t.GetInterfaces().Contains(typeof(IEntityTypeBase))
                                     select t;

            foreach (var entity in typableEntities)
            {                
                EntityRegistry.AddType(KnowTypes.EntityTypesType, entity.Name, key, entity);
            }
        }       
    }
}
