using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace SystemOperations
{
    internal class KreirajPotvrdaSO : SystemOperationBase
    {
        private readonly Potvrda p;
        public Potvrda Result { get; set; }

        public KreirajPotvrdaSO(Potvrda p)
        {
            this.p = p;
        }

        protected override void ExecuteConcreteOperation()
        {
            Result = (Potvrda)broker.Add(p);
        }
    }
}
