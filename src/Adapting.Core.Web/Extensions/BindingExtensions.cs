namespace Adapting.Core.Web.Extensions
{
    using System;
    using System.Collections.Generic;
    using System.Web.Mvc;

    public static class BindingExtensions
    {
        public static void BindCheckBoxList<T>(this ICollection<T> collection, string key, FormCollection form, Func<Guid, T> getEntity, Controller controller)
        {
            collection.BindCheckBoxList(key, form.ToValueProvider(), getEntity, controller);
        }

        public static void BindCheckBoxList<T>(this ICollection<T> collection, string key, FormCollection form, Func<int, T> getEntity, Controller controller)
        {
            collection.BindCheckBoxList(key, form.ToValueProvider(), getEntity, controller);
        }

        public static void BindCheckBoxList<T>(this ICollection<T> collection, string key, IValueProvider values, Func<int, T> getEntity, Controller controller)
        {
            collection.Clear();

            var value = values.GetValue(key);

            if (value != null)
            {
                var v = value.AttemptedValue.Split(',');

                foreach (var s in v)
                {
                    if (!string.IsNullOrEmpty(s))
                    {
                        int id;

                        if (int.TryParse(s, out id))
                        {
                            collection.Add(getEntity(id));
                        }
                    }
                }
            }
        }

        public static void BindCheckBoxList<T>(this ICollection<T> collection, string key, IValueProvider values, Func<Guid, T> getEntity, Controller controller)
        {
            collection.Clear();

            var value = values.GetValue(key);

            if (value != null)
            {
                var v = (string[])value.RawValue;

                foreach (var s in v)
                {
                    if (!string.IsNullOrEmpty(s))
                    {
                        var id = new Guid(s);

                        collection.Add(getEntity(id));
                    }
                }
            }
        }

        public static void BindCollection<T>(this ICollection<T> collection, string commaSeparatedValues, Func<int, T> GetEntity)
        {
            collection.Clear();

            if (string.IsNullOrEmpty(commaSeparatedValues)) return;

            var values = commaSeparatedValues.Split(',');            

            foreach (var s in values)
            {
                if (!string.IsNullOrEmpty(s))
                {
                    collection.Add(GetEntity(int.Parse(s)));
                }
            }
        }

        public static void BindCollection<T>(this ICollection<T> collection, string commaSeparatedValues, Func<Guid, T> GetEntity)
        {
            collection.Clear();

            if (string.IsNullOrEmpty(commaSeparatedValues)) return;

            var values = commaSeparatedValues.Split(',');

            foreach (var s in values)
            {
                if (!string.IsNullOrEmpty(s))
                {
                    collection.Add(GetEntity(new Guid(s)));
                }
            }
        }
    }
}