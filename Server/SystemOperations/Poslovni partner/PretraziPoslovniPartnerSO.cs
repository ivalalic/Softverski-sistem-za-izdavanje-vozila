using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace Server.SystemOperations
{
    internal class PretraziPoslovniPartnerSO : SystemOperationBase
    {
        private readonly String vrsta;
        public List<PoslovniPartner> Result { get; set; }

        public PretraziPoslovniPartnerSO(String vrsta)
        {
            this.vrsta = vrsta;
        }

        protected override void ExecuteConcreteOperation()
        {
            string join = "";
            if(vrsta == "Fizicko lice")
            {
                join = "JOIN FizickoLice f ON f.IdPoslovniPartner = p.IdPoslovniPartner";
                Result = broker.GetByCondition(new PoslovniPartner() ,"1=1", join).Cast<PoslovniPartner>().ToList();

            }else if (vrsta == "Pravno lice")
            {
                join = "JOIN Pravnolice pl ON pl.IdPoslovniPartner = p.IdPoslovniPartner";
                Result = broker.GetByCondition(new PoslovniPartner(), "1=1", join).Cast<PoslovniPartner>().ToList();
            }
        }
    }
}
