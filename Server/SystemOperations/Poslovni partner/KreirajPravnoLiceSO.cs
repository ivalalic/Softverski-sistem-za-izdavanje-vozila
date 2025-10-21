using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations.Poslovni_partner
{
    internal class KreirajPravnoLiceSO : SystemOperationBase
    {
        private readonly PravnoLice pl;
        public PravnoLice Result { get; set; }
        public KreirajPravnoLiceSO(PravnoLice pl)
        {
            this.pl = pl;
        }

        protected override void ExecuteConcreteOperation()
        {
            Result = (PravnoLice)broker.AddNonIdentity(pl);
        }
    }
}
