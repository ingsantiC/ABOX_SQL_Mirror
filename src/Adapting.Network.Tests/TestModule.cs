namespace Adapting.Network.Tests
{
    using Adapting.Core.Application;

    internal class TestModule : Module
    {
        private string name = "TestModule";

        public TestModule()
        {
        }

        public TestModule(string name)
        {
            this.name = name;
        }

        public override void Init()
        {
        }

        public override string Name
        {
            get { return name; }
        }

        public override string AssemblyName
        {
            get { return GetType().AssemblyQualifiedName; }
        }

        public void SetName(string newName)
        {
            this.name = newName;
        }
    }
}
