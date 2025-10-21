using Domen;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemOperations;

namespace SystemOperations
{
    internal class PromeniPotvrdaSO : SystemOperationBase
    {
        private readonly Potvrda potvrda;
        public Potvrda Result { get; set; }

        public PromeniPotvrdaSO(Potvrda p)
        {
            this.potvrda = p;
        }

        protected override void ExecuteConcreteOperation()
        {
            Debug.WriteLine($"DEBUG: Slanje potvrde, UkupanIznos = {potvrda.UkupanIznos}, Gsp = {potvrda.Gsp?.Naziv}, PP = {potvrda.PoslovniPartner?.Telefon}");

            if (potvrda.StavkeZaBrisanje != null && potvrda.StavkeZaBrisanje.Count > 0)
            {
                foreach (StavkaPotvrde stavkaZaBrisanje in potvrda.StavkeZaBrisanje)
                {
                    if (stavkaZaBrisanje != null && stavkaZaBrisanje.Rb > 0)
                    {
                        broker.Delete(stavkaZaBrisanje);
                    }
                }
            }

            if (potvrda.StavkaPotvrde == null)
            {
                Debug.WriteLine("DEBUG: StavkaPotvrde je null, inicijalizujem praznu listu.");
                potvrda.StavkaPotvrde = new List<StavkaPotvrde>();
            }
            else
            {
                Debug.WriteLine($"DEBUG: StavkaPotvrde ima {potvrda.StavkaPotvrde.Count} stavki.");
                foreach (StavkaPotvrde stavka in potvrda.StavkaPotvrde)
                {
                    Debug.WriteLine($"DEBUG: Stavka - Rb = {stavka.Rb}, Iznos = {stavka.Iznos}, VoziloId = {stavka.Vozilo?.IdVozilo}");
                }
            }
            Debug.WriteLine($"DEBUG: Potvrda, Gsp = {potvrda.Gsp}, PP = {potvrda.PoslovniPartner}");
            foreach (StavkaPotvrde stavka in potvrda.StavkaPotvrde)
            {
                if (stavka.Potvrda == null || stavka.Potvrda.IdPotvrda == 0)
                {
                    stavka.Potvrda = new Potvrda { IdPotvrda = potvrda.IdPotvrda };
                }
                if (stavka.Rb == 0)
                {
                    broker.Add(stavka);
                }
                else
                {
                    broker.Update(stavka);
                }
            }
            Result = (Potvrda)broker.Update(potvrda);
        }
    }
}
