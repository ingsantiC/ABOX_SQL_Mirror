// <copyright file="FieldValue.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-01</date>
// <summary>Field Value entity</summary>


using Adapting.Core.Contents;

namespace Adapting.Core.Metadata
{
    using System;
    using Common;
    using Web.Contents;
    using Common.Interfaces;
    using Adapting.Core.Membership;
    using Microsoft.Practices.ServiceLocation;

    /// <summary>
    /// Representa el valor de un campo variable
    /// </summary>
    public class FieldValue : PersistentObject, IPropertyValue, ICloneable, IReferenceAuditable
    {
        public virtual string RawValue { get; set; }

        private string value;

        /// <summary>
        /// Gets or sets the value of the field.
        /// </summary>
        /// <value>The value.</value>
        public virtual string Value
        {
            get
            {
                if (this.Field != null && !string.IsNullOrEmpty(this.RawValue))
                {
                    return this.Field.FormatValue(null, this.RawValue);
                }

                return value;
            }
            set
            {
                this.value = value;

                if (this.Field != null)
                {
                    this.RawValue = this.Field.StoreValue(value);

                    if (this.RawValue == null)
                    {
                        throw new InvalidOperationException("RawValue no puede ser nulo en este punto.");
                    }
                }
            }
        }

        /// <summary>
        /// Gets or sets the field associated with the Value.
        /// </summary>
        /// <value>The field.</value>
        public virtual Field Field { get; set; }

        public virtual object Clone()
        {
            var cloned = new FieldValue
                             {
                                 Field = this.Field,
                                 RawValue = this.RawValue
                             };

            return cloned;
        }

        #region Campos para auditoría
        public virtual void AuditWithReference(StaticContent sc, string reason)
        {
            
            var type = sc.GetTypeUnproxied();
            if (type == null || sc.Id == Guid.Empty) return;

            switch (type.Name)
            {
                case "OrganizationContent":

                    var org = sc as OrganizationContent;
                    if (org == null) return;
                    if (!(org.Organization is IAuditable)) return;

                    TargetIdReference = org.Organization.Id;
                    TargetNameReference = org.Organization.Name != null ? org.Organization.Name : "Vacio";
                    TargetTypeReference = org.Organization.GetTypeUnproxied();
                    AuditParamName = Field != null ? Field.Name.SingleString : "Metadata";
                    Reason = reason;
                    break;

                case "UserContent":
                   
                    var userService = ServiceLocator.Current.GetInstance<IUserService>();
                    var user = userService.GetUserContent(sc.Id);
                    if (user == null) return;
                    if (!(user.User is IAuditable)) return;

                    TargetIdReference = user.User.Id;
                    TargetNameReference = user.User.FirstName != null ? user.User.Name : "Vacio";
                    TargetTypeReference = user.User.GetTypeUnproxied();
                    AuditParamName = Field != null ? Field.Name.SingleString : "Metadata";
                    Reason = reason;
                    break;
                default:

                    if (!(sc is IAuditable)) return;

                    TargetIdReference = sc.Id;
                    TargetNameReference = sc.Name != null ? sc.Name : "Vacio";
                    TargetTypeReference = sc.GetTypeUnproxied();
                    AuditParamName = Field != null ? Field.Name.SingleString : "Metadata";
                    Reason = reason;
                    break;
            }
            
        }

        public virtual Guid TargetIdReference { get; set; }

        public virtual string TargetNameReference { get; set; }

        public virtual string AuditParamName { get; set; }

        public virtual Type TargetTypeReference { get; set; }

        public virtual string Reason { get; set; }

        #endregion
    }
}