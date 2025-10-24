namespace Adapting.Core.Contents
{
    using System;
    using Common.Interfaces;

    public class SelectedContent
    {
        public StaticContent StaticContent { get; set; }

        public ContentPermissionLevel Permission { get; set; }

        public IEntity<Guid> Entity { get; set; }
    }
}
