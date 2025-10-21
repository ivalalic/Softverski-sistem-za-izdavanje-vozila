using Common.Domen;
using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace SystemOperations
{
    internal class PretraziPotvrdaSO : SystemOperationBase
    {
        public List<Potvrda> Result { get; set; }
        public PotvrdaKriterijum kriterijumi;

        public PretraziPotvrdaSO(PotvrdaKriterijum kriterijumi)
        {
            this.kriterijumi = kriterijumi;
        }

        protected override void ExecuteConcreteOperation()
        {
            List<string> conditions = new List<string>();
            string join = "";
            if (kriterijumi.gsp != null)
            {
                conditions.Add($"p.IdGsp = {kriterijumi.gsp.IdGsp}");
            }
            if (kriterijumi.poslovniPartner != null)
            {
                conditions.Add($"p.IdPoslovniPartner = {kriterijumi.poslovniPartner.IdPoslovniPartner}");
            }
            if (kriterijumi.vozilo != null)
            {
                join = $" JOIN StavkaPotvrde sp ON sp.IdPotvrda = p.IdPotvrda"; //vozilo uzimamo iz stavke
                conditions.Add($"sp.IdVozilo = {kriterijumi.vozilo.IdVozilo}");
            }
            if (kriterijumi.potvrda != null)
            {
                conditions.Add($"p.DatumIzdavanja =  '{kriterijumi.potvrda.DatumIzdavanja:yyyy-MM-dd}'");
            }

            string condition = "";
            if (conditions.Count > 0)
                condition = string.Join(" AND ", conditions);
            else
                condition = "1=1";

            List<IEntity> lista = broker.GetByCondition(new Potvrda(), condition, join);

            Result = lista.Cast<Potvrda>().ToList();
            if (Result.Count == 0)
                throw new Exception("Ne postoje potvrde.");

        }
    }
}
