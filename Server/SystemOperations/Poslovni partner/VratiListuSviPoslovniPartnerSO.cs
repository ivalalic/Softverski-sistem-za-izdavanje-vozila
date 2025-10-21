using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class VratiListuSviPoslovniPartnerSO : SystemOperationBase
    {   
        public List<PoslovniPartner> Result { get; set; }

        protected override void ExecuteConcreteOperation()
        {
            List<IEntity> lista = broker.GetAll(new PoslovniPartner());

            Result = lista.Cast<PoslovniPartner>().ToList();

            if (Result == null)
                throw new Exception("Ne postoje poslovni partneri.");
        }
    }
}
