using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class VratiListuSviGspSO : SystemOperationBase
    {
        public List<Gsp> Result { get; set; }

        protected override void ExecuteConcreteOperation()
        {
            List<IEntity> lista = broker.GetAll(new Gsp());

            Result = lista.Cast<Gsp>().ToList();

            if (Result == null)
                throw new Exception("Ne postoje gsp.");
        }
    }
}
