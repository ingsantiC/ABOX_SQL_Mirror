using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Utils
{
    public class GenericRequestResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public bool IsExecutionFinished { get; set; }
        public object AnotherObject { get; set; }

        public GenericRequestResponse(bool _IsSuccess, bool _IsExecutionFinished, string _Message = "", object _AnotherObject = null)
        {
            this.IsSuccess = _IsSuccess;
            this.IsExecutionFinished = _IsExecutionFinished;
            this.Message = _Message;
            this.AnotherObject = _AnotherObject;
        }

        public GenericRequestResponse(bool _IsSuccess, string _Message = "", bool _IsExecutionFinished = false, object _AnotherObject = null)
        {
            this.IsSuccess = _IsSuccess;
            this.IsExecutionFinished = _IsExecutionFinished;
            this.Message = _Message;
            this.AnotherObject = _AnotherObject;
        }

        public GenericRequestResponse(string _Message = "")
        {
            this.IsSuccess = true;
            this.IsExecutionFinished = false;
            this.Message = _Message;
            this.AnotherObject = null;
        }

    }
}
