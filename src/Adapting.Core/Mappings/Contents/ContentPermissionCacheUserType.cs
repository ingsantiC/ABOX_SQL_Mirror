namespace Adapting.Core.Mappings.Contents
{
    using System;
    using System.Data;
    using Core.Contents;
    using NHibernate;
    using NHibernate.SqlTypes;

    public class ContentPermissionCacheUserType : NHibernate.UserTypes.IUserType
    {
        #region Implementation of IUserType

        public bool Equals(object x, object y)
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

        public int GetHashCode(object x)
        {
            return x.GetHashCode();
        }

        public object NullSafeGet(IDataReader rs, string[] names, object owner)
        {
            if (rs == null)
            {
                return null;
            }

            var value = (string) NHibernateUtil.String.NullSafeGet(rs, names);

            return new ContentPermissionCache(value);
        }

        public void NullSafeSet(IDbCommand cmd, object value, int index)
        {
            if (value == null)
            {
                return;
            }

            var v = ((ContentPermissionCache)value).SerializeToString();

            NHibernateUtil.String.NullSafeSet(cmd, v, index);
        }

        public object DeepCopy(object value)
        {
            var cache = value as ContentPermissionCache;

            if (cache != null)
            {
                return cache.Clone();
            }

            return null;
        }

        public object Replace(object original, object target, object owner)
        {
            return this.DeepCopy(original);
        }

        public object Assemble(object cached, object owner)
        {
            return this.DeepCopy(cached);
        }

        public object Disassemble(object value)
        {
            return this.DeepCopy(value);
        }

        public SqlType[] SqlTypes
        {
            get { return new[] {new StringSqlType(int.MaxValue)}; }
        }

        public Type ReturnedType
        {
            get { return typeof (ContentPermissionCache); }
        }

        public bool IsMutable
        {
            get { return false; }
        }

        #endregion
    }
}
