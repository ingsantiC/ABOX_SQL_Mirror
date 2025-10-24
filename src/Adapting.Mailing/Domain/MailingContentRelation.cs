namespace Adapting.Mailing.Domain
{
    using System;
    using Common;
    using Core.Contents;

    public class MailingContentRelation : ContentRelation
    {


        /// <summary>
        /// Obtiene o estable el area donde se dibuja el contenido en el mailing
        /// </summary>
        public virtual MailingArea Area { get; set; }

        public virtual object Clone()
        {
            var clone = new MailingContentRelation { Area = this.Area, Target = this.Target, Position = this.Position };

            return clone;
        }

    }
}
