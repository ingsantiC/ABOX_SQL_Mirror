namespace Adapting.Core.Tasks
{
    using System.Collections.Generic;
    using Common;
    using Common.Culture;
    using Common.Interfaces;
    using System;
    using NHibernate.Validator.Constraints;

    /// <summary>
    /// Representa una categoría de una tarea. Se utliza para clasificar las tareas.
    /// </summary>
    public class TaskCategory : PersistentObjectWithTypedId<Guid>, ICultureStringEntity<Guid>, IComparable
    {
        public TaskCategory()
        {
            this.Tasks = new List<Task>();
        }

        public virtual DateTime DateCreated { get; set; }

        public virtual DateTime DateModified { get; set; }

        [NotNullNotEmpty]
        public virtual CultureString Name { get; set; }

        public virtual CultureString Description { get; set; }

        public virtual IList<Task> Tasks { get; set; }

        [Length(Max = 50)]
        [NotNullNotEmpty]
        [DomainSignature]
        public virtual string Code { get; set; }

        string IEntity<Guid>.Name
        {
            get { return Name.SingleString; }
        }

        public virtual int CompareTo(object obj)
        {
            var other = obj as TaskCategory;

            if (other == null)
            {
                return 1;
            }

            return string.Compare(other.Code, this.Code, StringComparison.Ordinal);
        }
    }
}
