namespace Adapting.Core.Forms
{
    using System.IO;
    using System.Xml;
    using System.Xml.Serialization;
    using Actions;
    using Common.BaseResults;
    using Microsoft.Practices.ServiceLocation;
    using System;
    using System.Collections.Generic;

    public class XmlFormActionMachine
    {
        /// <summary>
        /// Obtiene o establece las acciones posibles a ejecutar al hacer submit del formulario
        /// </summary>
        /// <value>The workflow items.</value>
        public IList<FormAction> FormActions { get; private set; }

        ///<summary>
        ///</summary>
        ///<param name="formActionPath"></param>
        public XmlFormActionMachine(string formActionPath)
        {
            this.FormActions = new List<FormAction>();

            this.SetupFormActionMachine(formActionPath);
        }


        /// <summary>
        /// Inicializa la máquina y obtiene las acciones que tiene el formulario
        /// </summary>
        private void SetupFormActionMachine(string formActionPath)
        {
            XmlFormActionMachineConfiguration config;

            using (var stream = new FileStream(formActionPath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                var serializer = new XmlSerializer(typeof (XmlFormActionMachineConfiguration));
                var reader = XmlReader.Create(stream);

                try
                {
                    config = serializer.Deserialize(reader) as XmlFormActionMachineConfiguration;
                }
                catch (InvalidOperationException)
                {
                    // Worklflow inválido - seguramente por alguna etiqueta mal cerrada
                    return;
                }
            }

            if (config != null)
            {
                foreach (var action in config.Actions)
                {
                    this.FormActions.Add(action);
                }

            }
        }

        /// <summary>
        /// Método encargado de ejecutar la acción que corresponda
        /// </summary>
        /// <param name="formActionContext">El primer objeto de esta array es el Context, los demás contienen las posibles acciones del formulario</param>
        public BaseResult ExecuteAction(FormActionContextBase formActionContext)
        {
            var partialMessage = string.Empty;
            var actionToRedirect = string.Empty;

            if (this.FormActions != null)
            {
                foreach (var formAction in FormActions)
                {
                        var instanceMethod = ServiceLocator.Current.GetInstance<IFormAction>(formAction.Name + "Action");

                        var result = instanceMethod.Execute(formActionContext, formAction.FormActionParams);

                        actionToRedirect = result.ActionToRedirect;

                        // Concatenamos los mensajes de respuesta de todas las acciones que se ejecutan
                        if (!string.IsNullOrEmpty(result.Message))
                        {
                            partialMessage = !string.IsNullOrEmpty(partialMessage)
                                                 ? string.Format("{0}<br/>{1}", partialMessage, result.Message)
                                                 : result.Message;

                            result.Message = partialMessage;
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(partialMessage))
                            {
                                result.Message = partialMessage;
                            }
                        }
                }
            }

            return new BaseResult
                       {
                           Message = partialMessage,
                           IsExceptionThrown = false,
                           IsSuccess = true,
                           ActionToRedirect = actionToRedirect
                       };
        }



    }
}
