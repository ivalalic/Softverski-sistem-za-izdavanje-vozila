using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class UbaciVoziloSO : SystemOperationBase
    {
        private readonly Vozilo v;

        public UbaciVoziloSO(Vozilo v)
        {
            this.v = v;
        }

        protected override void ExecuteConcreteOperation()
        {
            broker.Add(v);
        }
    }
}
