using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace SystemOperations
{
    internal class ObrisiPotvrdaSO : SystemOperationBase
    {
        private readonly Potvrda p;

        public ObrisiPotvrdaSO(Potvrda p)
        {
            this.p = p;
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Delete(p);
        }
    }
}
