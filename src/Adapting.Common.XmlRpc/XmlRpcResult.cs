using System;

namespace Adapting.Common.XmlRpc
{
    using System.Runtime.Serialization;

    /// <summary>
    /// Estructura para representar los valores de retorno
    /// </summary>
    /// <typeparam name="T"></typeparam>
    [DataContract]
    [System.Diagnostics.DebuggerDisplay("Value = {exitvalue}, Message = {errormsg}, Guid = {guidvalue}")]
    public struct XmlRpcResult<T>
    {
        /// <summary>
        /// Contiene el valor devuelto
        /// </summary>
        [DataMember]
        public T exitvalue;

        /// <summary>
        /// En caso de error contendrá un mensaje informativo
        /// </summary>
        [DataMember]
        public string errormsg;

        /// <summary>
        /// Contiene el guid devuelto
        /// </summary>
        [DataMember]
        public Guid guidvalue;
    }
}
