// <copyright file="CultureStringUserType.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-11-03</date>
// <summary>Culture String Nhibernate User Type</summary>

namespace Adapting.Common.Culture
{
    using System;
    using System.Data;
    using NHibernate;
    using NHibernate.Engine;
    using NHibernate.Type;
    using NHibernate.UserTypes;

    /// <summary>
    /// User type for NHibernate to persist <see cref="CultureString"/> object.
    /// </summary>
    public class CultureStringUserType : ICompositeUserType
    {
        /// <summary>
        /// Gets the "property names" that may be used in a query.
        /// </summary>
        /// <value>A collection of property names to persist.</value>
        public string[] PropertyNames
        {
            get { return new[] { "XmlString" }; }
        }

        /// <summary>
        /// Gets the corresponding "property types"
        /// </summary>
        /// <value>A collection of the property Nhibernate types.</value>
        public IType[] PropertyTypes
        {
            get { return new IType[] { NHibernateUtil.StringClob }; }
        }

        /// <summary>
        /// Gets the class returned by NullSafeGet().
        /// </summary>
        /// <value>The type returned.</value>
        public Type ReturnedClass
        {
            get { return typeof(CultureString); }
        }

        /// <summary>
        /// Gets a value indicating whether the objects of this type are mutable or not.
        /// </summary>
        /// <value><c>true</c> if the object is mutable, otherwise <c>false</c>.</value>
        public bool IsMutable
        {
            get { return false; }
        }

        /// <summary>
        /// Get the value of a property
        /// </summary>
        /// <param name="component">An instance of class mapped by this "type".</param>
        /// <param name="property">Index of the property.</param>
        /// <returns>The property value</returns>
        public object GetPropertyValue(object component, int property)
        {
            var cs = (CultureString)component;

            return cs.XmlString;
        }

        /// <summary>
        /// Set the value of a property
        /// </summary>
        /// <param name="component">An instance of class mapped by this "type".</param>
        /// <param name="property">Index of the property.</param>
        /// <param name="value">The value to set.</param>
        public void SetPropertyValue(object component, int property, object value)
        {
            throw new InvalidOperationException("CultureString es inmutable.");
        }

        /// <summary>
        /// Compare two instances of the class mapped by this type for persistence
        /// "equality", ie. equality of persistent state.
        /// </summary>
        /// <param name="x">The first instance to compare.</param>
        /// <param name="y">The second instance to compare.</param>
        /// <returns><c>true</c> if determined equal, otherwise <c>false</c>.</returns>
        public new bool Equals(object x, object y)
        {
            if (x == y)
            {
                return true;
            }

            if (x == null || y == null)
            {
                return false;
            }

            return x.Equals(y);
        }

        /// <summary>
        /// Get a hashcode for the instance, consistent with persistence "equality".
        /// </summary>
        /// <param name="x">Instance to get the unique hash code.</param>
        /// <returns>An integer representation of the code.</returns>
        public int GetHashCode(object x)
        {
            return x.GetHashCode();
        }

        /// <summary>
        /// Retrieve an instance of the mapped class from a IDataReader. Implementors
        /// should handle possibility of null values.
        /// </summary>
        /// <param name="dr">IDataReader to read from.</param>
        /// <param name="names">The column names.</param>
        /// <param name="session">The current session.</param>
        /// <param name="owner">The containing entity.</param>
        /// <returns>The requested instance if exists.</returns>
        public object NullSafeGet(IDataReader dr, string[] names, ISessionImplementor session, object owner)
        {
            if (dr == null)
            {
                return null;
            }

            var valueColumn = names[0];
            var value = (string)NHibernateUtil.StringClob.NullSafeGet(dr, valueColumn, session, owner);

            return new CultureString(value);
        }

        /// <summary>
        /// Write an instance of the mapped class to a prepared statement.
        /// Implementors should handle possibility of null values.
        /// A multi-column type should be written to parameters starting from index.
        /// </summary>
        /// <param name="cmd">Database command.</param>
        /// <param name="value">Value of the object persisted.</param>
        /// <param name="index">Index of the column to persist.</param>
        /// <param name="session">Current session.</param>
        public void NullSafeSet(IDbCommand cmd, object value, int index, ISessionImplementor session)
        {
            if (value == null)
            {
                return;
            }

            var v = ((CultureString)value).ToXmlString();

            NHibernateUtil.StringClob.NullSafeSet(cmd, v, index, session);
        }

        /// <summary>
        /// Write an instance of the mapped class to a prepared statement.
        /// Implementors should handle possibility of null values.
        /// A multi-column type should be written to parameters starting from index.
        /// </summary>
        /// <param name="cmd">Database command.</param>
        /// <param name="value">Value of the object persisted.</param>
        /// <param name="index">Index of the column to persist.</param>
        /// <param name="settable">Indicates which columns are to be set.</param>
        /// <param name="session">Current session.</param>
        public void NullSafeSet(IDbCommand cmd, object value, int index, bool[] settable, ISessionImplementor session)
        {
            if (value == null)
            {
                return;
            }

            var v = ((CultureString)value).ToXmlString();

            NHibernateUtil.StringClob.NullSafeSet(cmd, v, index, settable, session);
        }

        /// <summary>
        /// Return a deep copy of the persistent state, stopping at entities and at collections.
        /// </summary>
        /// <param name="value">Generally a collection element or entity field.</param>
        /// <returns>A deep copy of the passed object.</returns>
        public object DeepCopy(object value)
        {
            var cs = value as CultureString;

            if (cs != null)
            {
                return cs.Clone();
            }

            return null;
        }

        /// <summary>
        /// Transform the object into its cacheable representation.
        /// At the very least this method should perform a deep copy.
        /// That may not be enough for some implementations, method should perform a deep copy. That may not be enough for some implementations, however; for example, associations must be cached as identifier values. (optional operation)
        /// </summary>
        /// <param name="value">The object to be cached.</param>
        /// <param name="session">Current session.</param>
        /// <returns>A cacheable representation of the object.</returns>
        public object Disassemble(object value, ISessionImplementor session)
        {
            return this.DeepCopy(value);
        }

        /// <summary>
        /// Reconstruct an object from the cacheable representation.
        /// At the very least this method should perform a deep copy. (optional operation)
        /// </summary>
        /// <param name="cached">The cached object.</param>
        /// <param name="session">The current session.</param>
        /// <param name="owner">The object owner.</param>
        /// <returns>An object reconstruction from the cached copy.</returns>
        public object Assemble(object cached, ISessionImplementor session, object owner)
        {
            return this.DeepCopy(cached);
        }

        /// <summary>
        /// During merge, replace the existing (target) value in the entity we are merging to
        /// with a new (original) value from the detached entity we are merging. For immutable
        /// objects, or null values, it is safe to simply return the first parameter. For
        /// mutable objects, it is safe to return a copy of the first parameter. However, since
        /// composite user types often define component values, it might make sense to recursively
        /// replace component values in the target object.
        /// </summary>
        /// <param name="original">The original object.</param>
        /// <param name="target">The target to merge to.</param>
        /// <param name="session">The current session.</param>
        /// <param name="owner">The object owner.</param>
        /// <returns>Generally, a copy of the original.</returns>
        public object Replace(object original, object target, ISessionImplementor session, object owner)
        {
            return this.DeepCopy(original);
        }
    }
}