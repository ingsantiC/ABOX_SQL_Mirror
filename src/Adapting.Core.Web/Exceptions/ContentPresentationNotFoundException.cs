namespace Adapting.Core.Web.Exceptions
{
    using System;
    using Common;
    using Core.Contents;

    [Serializable]
    public class ContentPresentationNotFoundException : CommonException
    {
        public ContentPresentationNotFoundException(StaticContent content):base(string.Format("No se encontro una clase encargada de representar el contenido {0}",content.Name))
        {
                
        }
    }
}
