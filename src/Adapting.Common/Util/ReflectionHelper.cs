namespace Adapting.Common.Util
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Linq.Expressions;
    using System.Reflection;

    /// <summary>
    /// Esto lo he copiado del proyecto FluentNHibernate (ReflectionHelper.cs)
    /// 
    /// Permite obtener Propiedades y Miembros a partir de <see cref="Expression" /> de LINQ.
    /// </summary>
    public static class ReflectionHelper
    {
        /// <summary>
        /// Comprueba si es una expresión válida de una llamada a método
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a comprobar.</typeparam>
        /// <param name="expression">Expresión a comprobar.</param>
        /// <returns>Devuelve true si la expresión es de una llamada a método.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        public static bool IsMethodExpression<TModel>(Expression<Func<TModel, object>> expression)
        {
            return expression.Body is MethodCallExpression;
        }

        /// <summary>
        /// Comprueba si es una expresión válida de una propiedad
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a comprobar.</typeparam>
        /// <param name="expression">Expresión a comprobar.</param>
        /// <returns>Devuelve true si la expresión es de una propiedad.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static bool IsPropertyExpression<TModel>(Expression<Func<TModel, object>> expression)
        {
            return GetMemberExpression(expression, false) != null;
        }

        /// <summary>
        /// Obtiene el miembro como un <see cref="MemberInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a tratar.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del miembro del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MemberInfo GetMember<TModel>(Expression<Func<TModel, object>> expression)
        {
            MemberExpression memberExpression = GetMemberExpression(expression);
            return memberExpression.Member;
        }

        /// <summary>
        /// Obtiene un campo como un <see cref="FieldInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a tratar.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del campo del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static FieldInfo GetField<TModel>(Expression<Func<TModel, object>> expression)
        {
            return (FieldInfo)GetMember(expression);
        }

        /// <summary>
        /// Obtiene una propiedad como un <see cref="PropertyInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a tratar.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información de la propiedad del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static PropertyInfo GetProperty<TModel>(Expression<Func<TModel, object>> expression)
        {
            return (PropertyInfo)GetMember(expression);
        }

        /// <summary>
        /// Obtiene una propiedad como un <see cref="PropertyInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="TModel">Tipo modelo a tratar.</typeparam>
        /// <typeparam name="T">Tipo de la propiedad a obtener.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información de la propiedad del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static PropertyInfo GetProperty<TModel, T>(Expression<Func<TModel, T>> expression)
        {
            MemberExpression memberExpression = GetMemberExpression(expression);
            return (PropertyInfo)memberExpression.Member;
        }

        /// <summary>
        /// Obtiene una método como un <see cref="MethodInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="T">Tipo modelo a tratar.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del método del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        public static MethodInfo GetMethod<T>(Expression<Func<T, object>> expression)
        {
            MethodCallExpression methodCall = (MethodCallExpression)expression.Body;
            return methodCall.Method;
        }

        /// <summary>
        /// Obtiene una método como un <see cref="MethodInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="T1">Tipo modelo a tratar.</typeparam>
        /// <typeparam name="T2">Tipo del método a obtener.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del método del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
        public static MethodInfo GetMethod<T1, T2>(Expression<Func<T1, T2>> expression)
        {
            MethodCallExpression methodCall = (MethodCallExpression)expression.Body;
            return methodCall.Method;
        }

        /// <summary>
        /// Obtiene una método como un <see cref="MethodInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <typeparam name="T1">Tipo modelo a tratar.</typeparam>
        /// <typeparam name="T2">Tipo del método a obtener.</typeparam>
        /// <typeparam name="T3">Tipo del método a obtener.</typeparam>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del método del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly")]
        public static MethodInfo GetMethod<T1, T2, T3>(Expression<Func<T1, T2, T3>> expression)
        {
            MethodCallExpression methodCall = (MethodCallExpression)expression.Body;
            return methodCall.Method;
        }

        /// <summary>
        /// Obtiene una método como un <see cref="MethodInfo" /> a partir de un objeto y una expresión.
        /// </summary>
        /// <param name="expression">Expresión a evaluar.</param>
        /// <returns>La información del método del objeto indicado.</returns>
        [SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters")]
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static MethodInfo GetMethod(Expression<Func<object>> expression)
        {
            MethodCallExpression methodCall = (MethodCallExpression)expression.Body;
            return methodCall.Method;
        }

        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static MemberExpression GetMemberExpression<TModel, T>(Expression<Func<TModel, T>> expression)
        {
            return GetMemberExpression(expression, true);
        }

        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        private static MemberExpression GetMemberExpression<TModel, T>(Expression<Func<TModel, T>> expression, bool enforceCheck)
        {
            MemberExpression memberExpression = null;
            if (expression.Body.NodeType == ExpressionType.Convert)
            {
                var body = (UnaryExpression)expression.Body;
                memberExpression = body.Operand as MemberExpression;
            }
            else
            {
                if (expression.Body.NodeType == ExpressionType.MemberAccess)
                {
                    memberExpression = expression.Body as MemberExpression;
                }
            }

            if (enforceCheck && memberExpression == null)
            {
                throw new ArgumentException("Not a member access", nameof(expression));
            }

            return memberExpression;
        }
    }
}