using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations
{
    internal class VratiListuSviVoziloSO : SystemOperationBase
    {
        public List<Vozilo> Result { get; set; }

        protected override void ExecuteConcreteOperation()
        {
            List<IEntity> lista = broker.GetAll(new Vozilo());

            Result = lista.Cast<Vozilo>().ToList();

            if (Result == null)
                throw new Exception("Ne postoje vozila.");
        }
    }
}
