using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations.Poslovni_partner
{
    internal class PromeniFizickoLiceSO : SystemOperationBase
    {
        private readonly FizickoLice fl;
        public FizickoLice Result { get; set; }
        public PromeniFizickoLiceSO(FizickoLice fl)
        {
            this.fl = fl;
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Update(fl);
        }
    }
}
