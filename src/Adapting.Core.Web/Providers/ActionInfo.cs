namespace Adapting.Core.Web.Providers
{
    using System.Web.Mvc;

    public class ActionInfo
    {
        public ActionInfo(ActionDescriptor descriptor, bool isVisible)
        {
            this.Descriptor = descriptor;
            this.IsVisible = isVisible;
            this.Parameters = descriptor.GetParameters();
        }

        public ActionDescriptor Descriptor { get; private set; }

        public bool IsVisible { get; private set; }

        public bool Primary { get; private set; }

        public string Name
        {
            get { return this.Descriptor.ActionName; }
        }

        public ParameterDescriptor[] Parameters { get; private set; }
    }
}