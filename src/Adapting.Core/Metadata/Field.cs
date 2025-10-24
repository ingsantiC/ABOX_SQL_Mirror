// <copyright file="Field.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-01</date>
// <summary>Custom field.</summary>

namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Web.Mvc;
    using System.Web.Mvc.Html;
    using Common;
    using Common.Attributes;
    using Common.Culture;
    using Common.Interfaces;
    using Common.Validation;
    using Contents;
    using NHibernate.Search.Attributes;
    using NHibernate.Validator.Constraints;
    using Search;

    /// <summary>
    /// Custom field implementation.
    /// 
    /// Los valores internos se deben almacenar siempre en un formato intermedio, es decir, usando InvariantCulture.
    /// Los métodos de ViewXXX se encargan de convertir los datos internos al formato del usuario actual.
    /// </summary>
    [RegistryEntity(IsImportable = true, IsAjaxImportable = true)]
    public abstract class Field : PersistentObject, IEntity, ICloneable, IProperty, ISortable, IAuditable
    {
        // Almacenan el valor introducido por el usuario
        private string defaultValue;
        private string minValue;
        private string maxValue;

        // Almacenan el valor en formato Invariant cuando es necesario
        // Su valor se establece automáticamente establecer el valor de la propiedad del usuario.
        public virtual string RawDefaultValue { get; set; }
        public virtual string RawMinValue { get; set; }
        public virtual string RawMaxValue { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Field"/> class.
        /// </summary>
        protected Field()
        {
            this.EditRoles = new List<IEntity<Guid>>();
            this.ViewRoles = new List<IEntity<Guid>>();
            this.FieldValues = new List<FieldValue>();
            this.ListElements = new List<ListElement>();
        }

        /// <summary>
        /// Gets or sets the code of the field
        /// </summary>
        [DomainSignature]
        [NotNullNotEmpty]
        [Length(100)]
        [ValidCode]
        public virtual string Code { get; set; }

        /// <summary>
        /// Gets or sets the name of the field.
        /// </summary>
        /// <value>The name of the field.</value>
        [NotEmptyCultureString]
        public virtual CultureString Name { get; set; }

        public virtual CultureString Description { get; set; }

        public virtual string Label
        {
            get
            {
                if (this.Schema != null)
                {
                    return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", this.Schema.Code, this.Code);
                }

                return this.Code;
            }
        }

        /// <summary>
        /// Gets or sets the type of the field from <see cref="FieldType"/>
        /// </summary>
        /// <value>The type of the field.</value>
        [NotNull]
        public virtual string Type { get; set; }
        public virtual string LevelConfidentiality { get; set; }
        public virtual string GetFieldType(string value, StaticContent content)
        {
            return Type;
        }

        public virtual string GetFieldRawValue(string value, StaticContent content)
        {
            return value;
        }

        /// <summary>
        /// Gets or sets the default value que introduce el usuario sin modificar.
        /// </summary>
        /// <value>The default value.</value>
        public virtual string DefaultValue
        {
            get
            {
                if (string.IsNullOrEmpty(defaultValue))
                {
                    defaultValue = FormatValue(null, RawDefaultValue);
                }

                return defaultValue;
            }
            set
            {
                defaultValue = value;
                this.RawDefaultValue = StoreValue(value);
            }
        }

        /// <summary>
        /// Gets or sets the minimum value. Can be the length for string fields, or the value for
        /// numeric fields.
        /// </summary>
        /// <value>The minimum value.</value>
        public virtual string MinValue
        {
            get
            {
                if (string.IsNullOrEmpty(minValue))
                {
                    minValue = FormatValue(null, RawMinValue);
                }

                return minValue;
            }
            set
            {
                minValue = value;
                this.RawMinValue = StoreValue(value);
            }
        }

        /// <summary>
        /// Gets or sets the maximum value. Can be the length for string fields, or the value for
        /// numeric fields.
        /// </summary>
        /// <value>The maximum value.</value>
        public virtual string MaxValue
        {
            get
            {
                if (string.IsNullOrEmpty(maxValue))
                {
                    maxValue = FormatValue(null, RawMaxValue);
                }

                return maxValue;
            }
            set
            {
                maxValue = value;
                this.RawMaxValue = StoreValue(value);
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Field"/> is compulsory.
        /// </summary>
        /// <value><c>true</c> if compulsory; otherwise, <c>false</c>.</value>
        public virtual bool Compulsory { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Field"/> is searchable.
        /// </summary>
        /// <value><c>true</c> if searchable; otherwise, <c>false</c>.</value>
        public virtual bool Searchable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Field"/> is feature.
        /// </summary>
        /// <value><c>true</c> if feature; otherwise, <c>false</c>.</value>
        public virtual bool Featured { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this <see cref="Field"/> is compressible.
        /// </summary>
        /// <value><c>true</c> if compressible; otherwise, <c>false</c>.</value>
        public virtual bool Compressible { get; set; }

        /// <summary>
        /// Gets or sets the position of the field in a field list.
        /// </summary>
        /// <value>The position.</value>
        public virtual int Position { get; set; }

        public virtual bool IsFirst(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Min(x => x.Position);
        }

        public virtual bool IsLast(IEnumerable<ISortable> elements)
        {
            return this.Position == elements.Max(x => x.Position);
        }

        /// <summary>
        /// Gets or sets the schema to where this field belongs.
        /// </summary>
        /// <value>The schemas.</value>
        public virtual Schema Schema { get; set; }

        /// <summary>
        /// Gets the roles that have permission to see the field
        /// </summary>
        public virtual IList<IEntity<Guid>> ViewRoles { get; private set; }

        /// <summary>
        /// Gets the roles that have permission to edit the field
        /// </summary>
        public virtual IList<IEntity<Guid>> EditRoles { get; private set; }

        /// <summary>
        /// Gets the field values of this field
        /// </summary>
        public virtual IList<FieldValue> FieldValues { get; private set; }

        public virtual bool ShowChildLists { get; set; }

        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateCreated { get; set; }

        [Field(Index.UnTokenized, Store = Store.No)]
        public virtual DateTime DateModified { get; set; }

        string IEntity<int>.Name { get { return this.Name.SingleString; } }

        /// <summary>
        /// Gets or sets the master list for a field of type masterList.
        /// </summary>
        /// <value>The list elements.</value>
        public virtual MasterList MasterList { get; set; }

        /// <summary>
        /// Gets the list of possible values for a field of type list.
        /// </summary>
        /// <value>The list elements.</value>
        public virtual IList<ListElement> ListElements { get; private set; }
        public virtual string Reason { get; set; }

        /// <summary>
        /// Valida los valores del campo en la ficha de alta/edición del mismo
        /// </summary>
        /// <returns>Un diccionario con los pares campo y mensaje de la validación.</returns>
        public abstract IDictionary<string, string> ValidateDefinition();

        /// <summary>
        /// Valida el valor del campo en cualquier entidad contra las reglas de negocio del tipo.
        /// </summary>
        /// <param name="attemptedValue">El valor que se quiere dar al campo tal como lo introduce el usuario.</param>
        /// <returns>El mensaje a mostrar. Si está vacío es que no hay errores.</returns>
        [Obsolete("Este método debe ser reemplazado por ValidateValue(string attemptedValue, StaticContent content)")]
        public abstract string ValidateValue(string attemptedValue);

        /// <summary>
        /// Valida el valor del campo en cualquier entidad contra las reglas de negocio del tipo.
        /// </summary>
        /// <param name="attemptedValue">El valor que se quiere dar al campo tal como lo introduce el usuario.</param>
        /// <param name="content">Contenido actual</param>
        /// <returns>El mensaje a mostrar. Si está vacío es que no hay errores.</returns>
        public virtual string ValidateValue(string attemptedValue, StaticContent content)
        {
            return ValidateValue(attemptedValue);
        }


        /// <summary>
        /// Valida que el campo que se intenta introducir cumple con los requisitos del fichero.
        /// </summary>
        /// <param name="attemptedValue">El valor que se quiere dar al campo.</param>
        /// <param name="extensions">Las extensions de archivo permitidas.</param>
        /// <returns>El mensaje a mostrar. Si está vacío es que no hay errores.</returns>
        public virtual string ValidateFile(string attemptedValue, IEnumerable<string> extensions)
        {
            if (!string.IsNullOrEmpty(attemptedValue) && !ValidationHelpers.IsSupportedExtension(attemptedValue, extensions))
            {
                return "Tipo de archivo de no soportado";
            }

            return string.Empty;
        }

        /// <summary>
        /// Creates a new object that is a copy of the current instance.
        /// </summary>
        /// <returns>
        /// A new object that is a copy of this instance.
        /// </returns>
        public abstract object Clone();

        protected Field CloneValues(Field copy)
        {
            copy.Name = this.Name;
            copy.Code = this.Code;
            copy.Compulsory = this.Compulsory;
            copy.DefaultValue = this.DefaultValue;
            copy.Description = this.Description;
            copy.Featured = this.Featured;
            copy.MasterList = this.MasterList;
            copy.MaxValue = this.MaxValue;
            copy.MinValue = this.MinValue;
            copy.ShowChildLists = this.ShowChildLists;
            copy.Searchable = this.Searchable;
            copy.Schema = this.Schema;

            return copy;
        }

        public virtual bool IsNotNullSchema()
        {
            return this.Schema != null;
        }

        /// <summary>
        /// Esta función reliza la conversión inversa del valor que introduce el usuario con su Culture actual a 
        /// un valor intermedio para ser almacenado en la base de datos independientemente del idioma del usuario.
        /// Es la operación inversa a FormatValue.
        /// </summary>
        /// <param name="userValue">Valor del campo en formato del usuario. Puede ser nulo.</param>
        /// <returns>Valor del campo en formato intermedio.</returns>
        public virtual string StoreValue(string userValue)
        {
            return string.IsNullOrEmpty(userValue) ? string.Empty : userValue;
        }

        /// <summary>
        /// Esta función realiza la conversión del valor del metadato a un valor intermedio para ser almacenado en el índice.Esta función realiza la conversión 
        /// del valor del metadato a un valor intermedio para ser almacenado en el índice.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public virtual string IndexedValue(string value)
        {
            return string.IsNullOrEmpty(value) ? string.Empty : value;
        }

        /// <summary>
        /// Convierte el valor interno de un formato común al formato de la cultura del usuario.
        /// Es la operación inversa a StoreValue.
        /// </summary>
        /// <param name="helper">The helper.</param>
        /// <param name="value">El valor. Este valor puede ser nulo, se recomienda protegerlo.</param>
        /// <returns></returns>
        public virtual string FormatValue(HtmlHelper helper, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                return value;
            }

            return string.Empty;
        }

        /// <summary>
        /// Obtiene el html para pintar el campo
        /// </summary>        
        public abstract MvcHtmlString DrawHtml(HtmlHelper helper, Field field, FieldValue fieldValue, StaticContent content);

        /// <summary>
        /// Obtiene el html para pintar el campo en el buscador avanzado.
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="field"></param>
        /// <param name="criteria"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual MvcHtmlString DrawSearchHtml(HtmlHelper helper, Field field, MetadataCriteriaPair criteria, string name)
        {
            var sb = new StringBuilder();

            sb.Append(helper.TextBox("value_" + criteria.Order + "_" + name));

            return MvcHtmlString.Create(sb.ToString());
        }

        /// <summary>
        /// Hace que un metadato que no se pueda editar y tenga valor por defecto, tenga valor
        /// </summary>
        /// <param name="helper"></param>
        /// <param name="field">El metadato</param>
        /// <returns></returns>
        public virtual MvcHtmlString SetDefaultValue(HtmlHelper helper, Field field)
        {
            var sb = new StringBuilder();

            var fieldName = string.Format("field{0}_{1}", field.Id, field.Schema.Id);

            if (!string.IsNullOrEmpty(field.DefaultValue))
            {
                sb.Append(helper.Hidden(fieldName, field.DefaultValue));
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        /// <summary>
        /// En la ficha de ver de un metadato, pinta el valor máximo y mínimo
        /// </summary>        
        public virtual MvcHtmlString ViewMinMaxValues(HtmlHelper helper, Field field)
        {
            // TODO :: falta traducir textos
            var sb = new StringBuilder();

            if (!string.IsNullOrEmpty(this.MinValue) && !string.IsNullOrEmpty(this.MaxValue))
            {
                if (field.Type == "AnnexesInServer") 
                {
                    sb.AppendFormat("{0}", ViewValue(helper, this.MinValue, null));
                }
                else
                {
                    sb.AppendFormat(" entre {0} y {1}", ViewValue(helper, this.MinValue, null), ViewValue(helper, this.MaxValue, null));
                }
                
            }
            else
            {
                if (!string.IsNullOrEmpty(this.MinValue))
                {
                    sb.AppendFormat(" mayor que {0}", ViewValue(helper, this.MinValue,null));
                }
                else
                {
                    sb.AppendFormat(" menor que {0}", ViewValue(helper, this.MaxValue,null));
                }
            }

            return MvcHtmlString.Create(sb.ToString());
        }

        /// <summary>
        /// En la ficha de ver de un metadato, pinta el valor por defecto
        /// </summary>        
        public virtual MvcHtmlString ViewDefaultValue(HtmlHelper helper, Field field)
        {
            return ViewValue(helper, field.DefaultValue,null);
        }

        /// <summary>
        /// Esta función es la usada al mostrar el valor del campo en una vista que no es de edición,
        /// aquí se puede poner formateado especial para el campo, como un enlace html o similar.
        /// </summary>
        /// <param name="helper">El helper actual.</param>
        /// <param name="value">Valor del parámetro a mostrar.</param>
        /// <returns>Una cadena no vacía que puede contener HTML.</returns>
        [Obsolete("Este método debe ser reemplazado por ViewValue(HtmlHelper helper, string value, StaticContent content)")]
        public virtual MvcHtmlString ViewValue(HtmlHelper helper, string value)
        {
            return MvcHtmlString.Create(value);
        }

        /// <summary>
        /// Esta función es la usada al mostrar el valor del campo en una vista que no es de edición,
        /// aquí se puede poner formateado especial para el campo, como un enlace html o similar.
        /// </summary>
        /// <param name="helper">El helper actual.</param>
        /// <param name="value">Valor del parámetro a mostrar.</param>
        /// <returns>Una cadena no vacía que puede contener HTML.</returns>
        public virtual MvcHtmlString ViewValue(HtmlHelper helper, string value, StaticContent content)
        {
            return ViewValue(helper, value);            
        }

        /// <summary>
        /// Esta función es la usada al mostrar el valor del campo como string, No HTML
        /// </summary>
        /// <param name="helper">El helper actual.</param>
        /// <param name="value">Valor del parámetro a mostrar.</param>
        /// <returns>Una cadena no vacía que puede contener HTML.</returns>
        public virtual string StringValue(HtmlHelper helper, string value, StaticContent content)
        {
            return ViewValue(helper, value, content).ToHtmlString();
        }

        /// <summary>
        /// Obtiene el valor por defecto del campo. 
        /// Simplemente es para poder sobreescribirla en el tipo que queramos por si queremos forzar otro valor por defecto
        /// </summary>        
        public virtual string GetDefaultValue()
        {
            return this.DefaultValue;
        }

    }
}