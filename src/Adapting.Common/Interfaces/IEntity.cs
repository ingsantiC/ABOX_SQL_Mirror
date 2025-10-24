// <copyright file="IEntity.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-10-28</date>
// <summary>Basic entity.</summary>

namespace Adapting.Common.Interfaces
{
    using System;
    using Culture;

    /// <summary>
    /// Interfaz para la entidad base, solamente con fechas de alta y modificación.
    /// </summary>
    public interface IEntityBase
    {
        /// <summary>
        /// Gets or sets the date when the entity was created. Should not be modified within the 
        /// life of the entity.
        /// </summary>
        /// <value>The date created.</value>
        DateTime DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the date when the entity was modified. Should be update every time a change is
        /// performed to the entity.
        /// </summary>
        /// <value>The date modified.</value>
        DateTime DateModified { get; set; }      
        
    }

    public interface IEntityBaseProperties
    {
        
        /// <summary>
        /// Gets or sets the date when the entity was officially
        /// created.        
        /// </summary>
        /// <value>The official date.</value>
        DateTime? OfficialDate { get; set; }

    }

    /// <summary>
    /// This is the basic entity that the Models can see and must contain.
    /// </summary>
    [Obsolete("Utilizar IEntity<Guid>")]
    public interface IEntity : IEntity<int>
    {
    }

    /// <summary>
    /// This is the basic entity that the Models can see and must contain.
    /// </summary>
    public interface IEntity<T> : IEntityBase
    {
        /// <summary>
        /// Gets the id of the entity. Commonly implemented by <see cref="PersistentObject"/>
        /// </summary>
        /// <value>The id of the entity.</value>
        T Id { get; }

        /// <summary>
        /// Gets a representative name of the entity.
        /// </summary>
        /// <value>The name of the entity</value>
        string Name { get; }
    }

    /// <summary>
    /// This is the basic translatable entity that the Models can see and must contain.
    /// </summary>
    public interface ICultureStringEntity<T> : IEntity<T>
    {
        /// <summary>
        /// Gets a representative name of the entity.
        /// </summary>
        /// <value>The name of the entity</value>
        new CultureString Name { get; }
    }

    /// <summary>
    /// Representa una tipo de entidad básico 
    /// </summary>
    public interface IEntityTypeBase
    {
        /// <summary>
        /// Nombre de la entidad que representa
        /// </summary>
        string Entity { get; }
    }
}