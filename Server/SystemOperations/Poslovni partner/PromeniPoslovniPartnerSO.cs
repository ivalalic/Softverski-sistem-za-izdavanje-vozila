using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class PromeniPoslovniPartnerSO : SystemOperationBase
    {
        private readonly PoslovniPartner pp;
        public PoslovniPartner Result { get; set; }

        public PromeniPoslovniPartnerSO(PoslovniPartner pp)
        {
            this.pp = pp;
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Update(pp);

            Result = pp;
        }

    }
}
