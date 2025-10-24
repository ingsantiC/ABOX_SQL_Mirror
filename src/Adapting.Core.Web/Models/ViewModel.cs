namespace Adapting.Core.Web.Models
{
    using System;
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common;
    using Common.Interfaces;
    using Helpers;
    using Microsoft.Practices.ServiceLocation;
    using Network.Web.Models;
    using NHibernate.Validator.Engine;

    public abstract class ViewModelBase<IdT> : BaseViewModel, IViewModel<IdT>
    {
        private IDictionary<Type, object> lists;

        protected ViewModelBase()
        {
            this.lists = new Dictionary<Type, object>();

            this.PageInfo = new PageInfo();
            this.ListInfo = new ListInfo();

            Files = new Dictionary<string, HttpPostedFileBase>();
        }

        public abstract IdT Id { get; }

        public ListInfo ListInfo { get; set; }

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        [Obsolete]
        public abstract InvalidValue[] Validate();

        public abstract void Validate(Controller controller);

        public void AddList<T>(IList<T> list)
        {
            this.lists.Add(typeof(T), list);
        }

        public IList<T> GetList<T>(Type listType)
        {
            return (IList<T>) this.lists[listType];
        }
    }

    public abstract class ViewModel : ViewModelBase<int>
    {
    }

    public abstract class ViewModel<T> : ViewModel<T, int> where T : PersistentObject
    {
    }

    [Obsolete("Usar FormViewModel y ListViewModel en su lugar.")]
    public abstract class ViewModel<T, IdT> : ViewModelBase<IdT>, IViewModelOf<T> where T : PersistentObjectWithTypedId<IdT>
    {
        public override IdT Id
        {
            get { return this.Item.Id; }
        }

        public T Item { get; set; }

        public IEnumerable<T> Items { get; set; }

        [Obsolete]
        public override InvalidValue[] Validate()
        {
            var ve = NHibernate.Validator.Cfg.Environment.SharedEngineProvider.GetEngine();

            return ve.Validate(this.Item);
        }


        public override void Validate(Controller controller)
        {
            var ve = ServiceLocator.Current.GetInstance<IEntityValidator>();

            var results = ve.Validate(Item);

            results.ToModelState(controller.ModelState);
        }
    }
}