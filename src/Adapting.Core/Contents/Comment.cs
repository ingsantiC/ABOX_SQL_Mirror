namespace Adapting.Core.Contents
{
    using Common;
    using System;

    public class Comment: PersistentObjectWithTypedId<Guid>
    {
        public virtual DateTime Date { get; set; }

        public virtual string Text { get; set; }

        /// <summary>
        /// Obtiene o establece el usuario autor del comentario
        /// </summary>
        public virtual string UserName { get; set; }

        /// <summary>
        /// Establece el contenido sobre el cual, se realiza el comentario
        /// </summary>
        public virtual StaticContent Content { get; set; }

        public virtual string Subject { get; set; }

        public virtual Guid IdAnnex { get; set; }

        public virtual File FileAnnex { get; set; }

        public virtual string Language { get; set; }

        public virtual bool IsReference { get; set; }

        public virtual Guid IdReferenced { get; set; }

        public virtual bool IsRemoved => Text.StartsWith("del_");

        public virtual string GetDeletedFullName()
        {
            if (!IsRemoved) return String.Empty;
            return Text.Split('_').Length > 1 ? Text.Split('_')[1] : String.Empty;
        }
        public virtual string GetDeletedUser()
        {
            if (!IsRemoved) return String.Empty;
            return Text.Split('_').Length > 2 ? Text.Split('_')[2] : String.Empty;
        }
        public virtual string GetDeletedDate()
        {
            if (!IsRemoved) return String.Empty;
            return Text.Split('_').Length > 3 ? Text.Split('_')[3] : String.Empty;
        }

    }
}
