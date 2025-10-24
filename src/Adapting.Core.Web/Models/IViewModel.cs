// <copyright file="IViewModel.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-10-24</date>
// <summary>IViewModel interface.</summary>

namespace Adapting.Network.Web.Models
{
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Core.Web.Models;
    using NHibernate.Validator.Engine;

    /// <summary>
    /// All ViewModels must implement this interface. ViewModels are used in the web controllers
    /// to hold the current entitiy and other relevant data.
    /// </summary>
    public interface IViewModel
    {
        PageInfo PageInfo { get; set; }

        ListInfo ListInfo { get; set; }

        IList<RelatedActionsGroup> RelatedActions { get; set; }

        IList<ListAction> ButtonActions { get; set; }

        IList<ListAction> DropDownActions { get; set; }

        ListAction CancelAction { get; set; }

        string FormAction { get; set; }

        string[] Cultures { get; set; }


        /// <summary>
        /// Gets the files in a multi-part form scenarios
        /// </summary>
        IDictionary<string, HttpPostedFileBase> Files { get; }

        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        InvalidValue[] Validate();

        void Validate(Controller controller);
    }

    /// <summary>
    /// Generic ViewModel interface, to hold an item.
    /// </summary>
    /// <typeparam name="T">The type of the held item.</typeparam>
    public interface IViewModelOf<T> : IViewModel
    {
        /// <summary>
        /// Gets or sets the item.
        /// </summary>
        /// <value>The item ot hold.</value>
        T Item { get; set; }

        /// <summary>
        /// Gets or sets the held item collection.
        /// </summary>
        /// <value>The held items.</value>
        IEnumerable<T> Items { get; set; }
    }

    /// <summary>
    /// Typed view model interface for view models that hold persistent objects.
    /// </summary>
    /// <typeparam name="TId">The type of the id.</typeparam>
    public interface IViewModel<TId> : IViewModel
    {
        /// <summary>
        /// Gets the id.
        /// </summary>
        /// <value>The id of the persistent object.</value>
        TId Id { get; }
    }
}
