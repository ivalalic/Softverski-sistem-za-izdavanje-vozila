using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class KreirajPoslovniPartnerSO : SystemOperationBase
    {
        private readonly PoslovniPartner pp;
        public PoslovniPartner Result { get; set; }
        public KreirajPoslovniPartnerSO(PoslovniPartner pp)
        {
            this.pp = pp;
        }

        protected override void ExecuteConcreteOperation()
        {
            Result = (PoslovniPartner)broker.Add(pp);
        }
    }
}
