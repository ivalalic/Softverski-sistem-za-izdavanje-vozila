using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations.Poslovni_partner
{
    internal class VratiListuPravnoLiceSO : SystemOperationBase
    {
        private readonly PoslovniPartner partner;
        public List<PravnoLice> Result { get; set; }

        public VratiListuPravnoLiceSO(PoslovniPartner partner)
        {
            this.partner = partner;
        }

        protected override void ExecuteConcreteOperation()
        {
            PravnoLice plKriterijum = new PravnoLice { IdPoslovniPartner = partner.IdPoslovniPartner };

            string condition = $"p.IdPoslovniPartner = {partner.IdPoslovniPartner}";
            string join = "JOIN PoslovniPartner pp ON pp.IdPoslovniPartner = p.IdPoslovniPartner";
            List<PravnoLice> pravnaLica = broker.GetByConditionPP(plKriterijum, condition, join).Cast<PravnoLice>().ToList();

            Result = pravnaLica;

        }
    }
}
