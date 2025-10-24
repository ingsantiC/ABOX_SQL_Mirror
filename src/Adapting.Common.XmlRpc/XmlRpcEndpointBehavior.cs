
//  Copyright (c) Microsoft Corporation.  All Rights Reserved.

using System.ServiceModel.Description;
using System.ServiceModel.Dispatcher;
using System.ServiceModel.Channels;

namespace Adapting.Common.XmlRpc
{
    /// <summary>
    /// 
    /// </summary>
    public class XmlRpcEndpointBehavior : IEndpointBehavior
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoint"></param>
        /// <param name="bindingParameters"></param>
        public void AddBindingParameters(ServiceEndpoint endpoint, BindingParameterCollection bindingParameters)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoint"></param>
        /// <param name="clientRuntime"></param>
        public void ApplyClientBehavior(ServiceEndpoint endpoint, ClientRuntime clientRuntime)
        {
            var binding = new CustomBinding(endpoint.Binding);
            var tbe = binding.Elements.Find<TransportBindingElement>();
            tbe.ManualAddressing = false;
            endpoint.Binding = binding;

            foreach (OperationDescription opDesc in endpoint.Contract.Operations)
            {
                ReplaceFormatterBehavior(opDesc, endpoint);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoint"></param>
        /// <param name="endpointDispatcher"></param>
        public void ApplyDispatchBehavior(ServiceEndpoint endpoint, EndpointDispatcher endpointDispatcher)
        {
            endpointDispatcher.ContractFilter = new MatchAllMessageFilter();
            endpointDispatcher.DispatchRuntime.OperationSelector = new XmlRpcOperationSelector(endpoint.Contract);
            

            foreach (OperationDescription opDesc in endpoint.Contract.Operations)
            {
                ReplaceFormatterBehavior(opDesc, endpoint);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="endpoint"></param>
        public void Validate(ServiceEndpoint endpoint)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="operationDescription"></param>
        /// <param name="endpoint"></param>
        private static void ReplaceFormatterBehavior(OperationDescription operationDescription, ServiceEndpoint endpoint)
        {
            if (operationDescription.Behaviors.Find<XmlRpcOperationFormatterBehavior>() == null)
            {
                var formatterBehavior = 
                    new XmlRpcOperationFormatterBehavior(
                      operationDescription.Behaviors.Find<DataContractSerializerOperationBehavior>(),
                      operationDescription.Behaviors.Find<XmlSerializerOperationBehavior>());
                operationDescription.Behaviors.Remove<DataContractSerializerOperationBehavior>();
                operationDescription.Behaviors.Remove<XmlSerializerOperationBehavior>();
                operationDescription.Behaviors.Add(formatterBehavior);
            }
        }
    }
}
