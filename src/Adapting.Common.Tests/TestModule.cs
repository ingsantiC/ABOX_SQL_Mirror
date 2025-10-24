namespace Adapting.Common.Tests
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using Attributes;
    using Interfaces;

    [Module("Test")]
    public class TestModule : IModule
    {
        public string Name
        {
            get { return "TestModule"; }
        }

        public string AssemblyName
        {
            get { throw new NotImplementedException(); }
        }

        public void Init()
        {
        }

        public IDictionary<Type, Type> RegisterServices()
        {
            return new Dictionary<Type, Type>();
        }

        public IEnumerable<Type> RegisterBinders()
        {
            return new List<Type>();
        }

        public IDictionary<Type, Type> RegisterSettings()
        {
            return new Dictionary<Type, Type>();
        }

        public IDictionary<string, Type> RegisterWorkflowActions()
        {
            throw new NotImplementedException();
        }

        public IDictionary<string, Type> RegisterWorkflowGuards()
        {
            throw new NotImplementedException();
        }

        public ReadOnlyCollection<string> CreationScripts
        {
            get { throw new NotImplementedException(); }
        }

        public ReadOnlyCollection<string> DeletionScripts
        {
            get { throw new NotImplementedException(); }
        }

        public bool CanDelete(IEntityBase entity)
        {
            return true;
        }

        public IDictionary<string, Type> KnownTypes()
        {
            return new Dictionary<string, Type>();
        }

        public void UpdateSettings()
        {
            
        }

        public IDictionary<string, string> RegisterRepositories(string rootPath)
        {
            return new Dictionary<string, string>();
        }

        public void OnLogin(string username)
        {
            
        }
    }
}
