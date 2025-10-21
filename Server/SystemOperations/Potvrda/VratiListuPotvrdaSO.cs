using DBBroker;
using Domen;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemOperations
{
    internal class VratiListuPotvrdaSO : SystemOperationBase
    {
        private readonly Potvrda potvrda;
        public List<Potvrda> Result { get; set; }
        public VratiListuPotvrdaSO(Potvrda potvrda)
        {
            this.potvrda = potvrda;
        }
        protected override void ExecuteConcreteOperation()
        {
            List<Potvrda> potvrde = broker.Get(potvrda).Cast<Potvrda>().ToList(); // get ima where condition i onda je ta lista uvek sa tom nasom jednom potvrdom

            string condition = $"s.IdPotvrda = {potvrda.IdPotvrda}";
            List<StavkaPotvrde> stavke = broker.GetByCondition(new StavkaPotvrde(), condition, "JOIN Vozilo v ON s.IdVozilo = v.IdVozilo").Cast<StavkaPotvrde>().ToList();

            foreach (Potvrda p in potvrde)
            {
                p.StavkaPotvrde = stavke;
            }

            Result = potvrde;
            if (Result == null)
                throw new Exception("Ne postoje potvrde.");
        }
    }
}
