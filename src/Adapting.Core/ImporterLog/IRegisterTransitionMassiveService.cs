using System.Collections.Generic;

namespace Adapting.Core.ImporterLog
{
    using Adapting.Common.Interfaces;
    public interface IRegisterTransitionMassiveService : IService
    {

        RegisterTransitionMassive SaveRegisterTransitionMassive(RegisterTransitionMassive import);
        RegisterTransitionMassive UpdateRegisterTransitionMassive(RegisterTransitionMassive import);
        void DeleteRegisterTransitionMassive(RegisterTransitionMassive import);
        IList<RegisterTransitionMassive> FindAllRegisterTransitionMassive();
        RegisterTransitionMassive GetRegisterTransitionMassiveByCodeDocument(string codeDocument);
    }
}
