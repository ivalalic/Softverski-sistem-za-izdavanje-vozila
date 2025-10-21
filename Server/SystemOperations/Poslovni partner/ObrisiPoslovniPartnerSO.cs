using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class ObrisiPoslovniPartnerSO : SystemOperationBase
    {
        private readonly PoslovniPartner pp;

        public ObrisiPoslovniPartnerSO(PoslovniPartner partner)
        {
            pp = partner;
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Delete(pp);
        }
    }
}
