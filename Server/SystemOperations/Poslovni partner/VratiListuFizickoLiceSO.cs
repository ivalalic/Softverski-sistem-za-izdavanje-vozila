using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations.Poslovni_partner
{
    internal class VratiListuFizickoLiceSO : SystemOperationBase
    {
        private readonly PoslovniPartner partner;
        public List<FizickoLice> Result { get; set; }

        public VratiListuFizickoLiceSO(PoslovniPartner partner)
        {
            this.partner = partner;
        }
        protected override void ExecuteConcreteOperation()
        {
            FizickoLice flKriterijum = new FizickoLice { IdPoslovniPartner = partner.IdPoslovniPartner };
            string condition = $"f.IdPoslovniPartner = {partner.IdPoslovniPartner}";
            string join = "JOIN PoslovniPartner pp ON pp.IdPoslovniPartner = f.IdPoslovniPartner";
            List<FizickoLice> fizickaLica = broker.GetByConditionPP(flKriterijum, condition, join).Cast<FizickoLice>().ToList();

            Result = fizickaLica;

        }
    }
}
