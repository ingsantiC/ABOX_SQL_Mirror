namespace Adapting.Common.Serializers
{
    using System;
    using System.CodeDom;
    using System.Collections.ObjectModel;
    using System.Reflection;
    using System.Runtime.Serialization;
    using NHibernate.Collection;
    using NHibernate.Proxy;

    /// <summary>
    /// Ver: http://www.timvasil.com/blog14/post/2008/02/WCF-serialization-with-NHibernate.aspx
    /// </summary>
    public class HibernateDataContractSurrogate : IDataContractSurrogate
    {
    
        /// <summary>
        /// 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public Type GetDataContractType(Type type)
        {
            // Serialize proxies as the base type
            if (typeof(INHibernateProxy).IsAssignableFrom(type))
            {
                type = type.BaseType;
            }

            // Serialize persistent collections as the collection interface type
            if (typeof(IPersistentCollection).IsAssignableFrom(type))
            {
                foreach (Type collInterface in type.GetInterfaces())
                {
                    if (collInterface.IsGenericType)
                    {
                        type = collInterface;
                        break;
                    }
                    else
                    {
                        if (!collInterface.Equals(typeof(IPersistentCollection)))
                        {
                            type = collInterface;
                        }
                    }
                }
            }
            return type;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public object GetObjectToSerialize(object obj, Type targetType)
        {
            // Getting the implementation of the proxy forces an initialization of the proxied object (if not yet initialized)
            INHibernateProxy proxy = obj as INHibernateProxy;
            // Serialize proxies as the base type
            if (proxy != null)
            {
                obj = proxy.HibernateLazyInitializer.GetImplementation();
            }

            IPersistentCollection persistentCollection = obj as IPersistentCollection;

            // Serialize persistent collections as the collection interface type
            if (persistentCollection != null)
            {
                persistentCollection.ForceInitialization();

                obj = persistentCollection.GetValue();
            }
            return obj;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="targetType"></param>
        /// <returns></returns>
        public object GetDeserializedObject(object obj, Type targetType)
        {
            return obj;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="memberInfo"></param>
        /// <param name="dataContractType"></param>
        /// <returns></returns>
        public object GetCustomDataToExport(MemberInfo memberInfo, Type dataContractType)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="clrType"></param>
        /// <param name="dataContractType"></param>
        /// <returns></returns>
        public object GetCustomDataToExport(Type clrType, Type dataContractType)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="customDataTypes"></param>
        public void GetKnownCustomDataTypes(Collection<Type> customDataTypes)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeName"></param>
        /// <param name="typeNamespace"></param>
        /// <param name="customData"></param>
        /// <returns></returns>
        public Type GetReferencedTypeOnImport(string typeName, string typeNamespace, object customData)
        {
            return null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="typeDeclaration"></param>
        /// <param name="compileUnit"></param>
        /// <returns></returns>
        public CodeTypeDeclaration ProcessImportedType(CodeTypeDeclaration typeDeclaration, CodeCompileUnit compileUnit)
        {
            return typeDeclaration;
        }
    }
}
