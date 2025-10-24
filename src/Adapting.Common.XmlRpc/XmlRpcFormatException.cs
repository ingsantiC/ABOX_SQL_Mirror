
//  Copyright (c) Microsoft Corporation.  All Rights Reserved.

using System;

namespace Adapting.Common.XmlRpc
{
    internal class XmlRpcFormatException : Exception
    {
        public XmlRpcFormatException() : base()
        {
        }

        public XmlRpcFormatException(string message) : base(message)
        {
        }
    }
}
