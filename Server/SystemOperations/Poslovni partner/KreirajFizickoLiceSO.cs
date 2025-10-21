using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations.Poslovni_partner
{
    internal class KreirajFizickoLiceSO : SystemOperationBase
    {
        private readonly FizickoLice fl;
        public FizickoLice Result { get; set; }
        public KreirajFizickoLiceSO(FizickoLice fl)
        {
            this.fl = fl;
        }

        protected override void ExecuteConcreteOperation()
        {
            Result = (FizickoLice)broker.AddNonIdentity(fl);
        }
    }
}
