using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Services
{
    using Adapting.Core.ImporterLog;
    using Common.Data;

    public class RegisterTransitionMassiveService : IRegisterTransitionMassiveService
    {


        public IRepository<RegisterTransitionMassive> RegisterTransitionMassiveRepository { get; set; }


        public void Initialize()
        {

        }

        public RegisterTransitionMassive SaveRegisterTransitionMassive(RegisterTransitionMassive import)
        {
            RegisterTransitionMassiveRepository.SaveOrUpdate(import);
            return import;

        }

        public RegisterTransitionMassive UpdateRegisterTransitionMassive(RegisterTransitionMassive import)
        {
            return RegisterTransitionMassiveRepository.SaveOrUpdate(import);
        }

        public IList<RegisterTransitionMassive> FindAllRegisterTransitionMassive()
        {
            return RegisterTransitionMassiveRepository.FindAllQueryOver().List();
        }

        public RegisterTransitionMassive GetRegisterTransitionMassiveByCodeDocument(string codeDocument)
        {
            return RegisterTransitionMassiveRepository.FindAll().FirstOrDefault(x => x.Code.Contains(codeDocument));
        }

        public void DeleteRegisterTransitionMassive(RegisterTransitionMassive import)
        {
            RegisterTransitionMassiveRepository.Delete(import);
        }

    }
}
