using System;
using System.Collections.Generic;

namespace Adapting.Document.Helpers
{
    public static class StateSignPdf
    {
        private static Dictionary<string, DateTime> _state;
        public static Dictionary<string, DateTime> State { get { return _state ?? (_state = new Dictionary<string, DateTime>()); } }
    }
}
