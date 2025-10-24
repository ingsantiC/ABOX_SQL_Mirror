namespace Adapting.Common.Windsor
{
    using System.Reflection;
    using Castle.Windsor;

    internal static class WindsorServiceLocatorExtensions
    {
        internal static IWindsorContainer GetContainer(this WindsorServiceLocator locator)
        {
            var field = locator.GetType().GetProperty("Container", BindingFlags.Instance | BindingFlags.NonPublic);

            var container = field.GetValue(locator, null) as IWindsorContainer;

            return container;
        }
    }
}