namespace Adapting.News.Domain
{
    using Adapting.Common;
    using System;
    using Adapting.Core.Contents;

    public class WebPageContentRelation : ContentRelation
    {

        /// <summary>
        /// Obtiene o estable el area donde se dibuja el contenido en la página web
        /// </summary>
        public virtual WebPageArea Area { get; set; }


        public virtual object Clone()
        {
            var clone = new WebPageContentRelation { Area = this.Area, Target = this.Target, Position = this.Position };

            return clone;
        }
    }
}
