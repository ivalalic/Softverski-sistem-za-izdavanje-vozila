using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace SystemOperations
{
    internal class VratiListuSviPotvrdaSO : SystemOperationBase
    {
        public List<Potvrda> Result { get; set; }

        protected override void ExecuteConcreteOperation()
        {
            List<IEntity> lista = broker.GetAll(new Potvrda());

            Result = lista.Cast<Potvrda>().ToList();

            if (Result == null)
                throw new Exception("Ne postoje potvrde.");
        }
    }
}
