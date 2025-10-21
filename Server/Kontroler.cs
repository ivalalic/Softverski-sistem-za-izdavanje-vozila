using Common.Domen;
using DBBroker;
using Domen;
using Server.SystemOperations;
using Server.SystemOperations.Poslovni_partner;
using System.Diagnostics;
using SystemOperations;

namespace Server
{
    public class Kontroler
    {
        private BrokerBP broker;
        private static Kontroler instance;
        public static Kontroler Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Kontroler();
                }
                { return instance; }
            }
        }
        private Kontroler() { } 

        //Gsp
        public Gsp PrijaviGsp(Gsp g)
        {
            PrijaviGspSO so = new PrijaviGspSO(g); 
            so.ExecuteTemplate();
            return so.Result;
        }

        public List<Gsp> VratiListuSviGsp()
        {
            VratiListuSviGspSO so = new VratiListuSviGspSO();
            so.ExecuteTemplate();
            return so.Result;
        }
        //Poslovni partner
        public List<PoslovniPartner> VratiListuSviPoslovniPartner()
        {
            VratiListuSviPoslovniPartnerSO so = new VratiListuSviPoslovniPartnerSO();
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<PoslovniPartner> VratiListuPoslovniPartner(PoslovniPartner partner)
        {
            VratiListuPoslovniPartnerSO so = new VratiListuPoslovniPartnerSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        public PoslovniPartner KreirajFizickoLice(FizickoLice fl)
        {
            KreirajFizickoLiceSO so = new KreirajFizickoLiceSO(fl);
            so.ExecuteTemplate();
            return so.Result;
        }
        public PoslovniPartner KreirajPravnoLice(PravnoLice pl)
        {
            KreirajPravnoLiceSO so = new KreirajPravnoLiceSO(pl);
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<FizickoLice> VratiListuFizickoLice(PoslovniPartner partner)
        {
            VratiListuFizickoLiceSO so = new VratiListuFizickoLiceSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<PravnoLice> VratiListuPravnoLice(PoslovniPartner partner)
        {
            VratiListuPravnoLiceSO so = new VratiListuPravnoLiceSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        public PoslovniPartner KreirajPoslovniPartner(PoslovniPartner partner)
        {
            KreirajPoslovniPartnerSO so = new KreirajPoslovniPartnerSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        public void ObrisiPoslovniPartner(PoslovniPartner partner)
        {
            ObrisiPoslovniPartnerSO so = new ObrisiPoslovniPartnerSO(partner);
            so.ExecuteTemplate();
        }
        public PoslovniPartner PromeniPoslovniPartner(PoslovniPartner partner)
        {
            PromeniPoslovniPartnerSO so = new PromeniPoslovniPartnerSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        public FizickoLice PromeniFizickoLice(FizickoLice fl)
        {
            PromeniFizickoLiceSO so = new PromeniFizickoLiceSO(fl);
            so.ExecuteTemplate();
            return so.Result;
        }
        public PravnoLice PromeniPravnoLice(PravnoLice pl)
        {
            PromeniPravnoLiceSO so = new PromeniPravnoLiceSO(pl);
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<PoslovniPartner> PretraziPoslovniPartner(String partner)
        {
            PretraziPoslovniPartnerSO so = new PretraziPoslovniPartnerSO(partner);
            so.ExecuteTemplate();
            return so.Result;
        }
        //Vozilo
        public List<Vozilo> VratiListuSviVozilo()
        {
            VratiListuSviVoziloSO so = new VratiListuSviVoziloSO();
            so.ExecuteTemplate();
            return so.Result;
        }
        public void UbaciVozilo(Vozilo vozilo)
        {
            UbaciVoziloSO so = new UbaciVoziloSO(vozilo);
            so.ExecuteTemplate();
        }

        //Potvrda
        public Potvrda KreirajPotvrda(Potvrda potvrda)
        {
            KreirajPotvrdaSO so = new KreirajPotvrdaSO(potvrda);
            so.ExecuteTemplate();
            return so.Result;

        }
        public List<Potvrda> VratiListuSviPotvrda()
        {
            VratiListuSviPotvrdaSO so = new VratiListuSviPotvrdaSO();
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<Potvrda> VratiListuPotvrda(Potvrda potvrda)
        {
            VratiListuPotvrdaSO so = new VratiListuPotvrdaSO(potvrda);
            so.ExecuteTemplate();
            return so.Result;
        }
        public List<Potvrda> PretraziPotvrda(PotvrdaKriterijum kriterijum)
        {
            PretraziPotvrdaSO so = new PretraziPotvrdaSO(kriterijum);
            so.ExecuteTemplate();
            return so.Result;
        }
        public Potvrda PromeniPotvrda (Potvrda potvrda)
        {
            PromeniPotvrdaSO so = new PromeniPotvrdaSO(potvrda);
            so.ExecuteTemplate();
            return so.Result;
        }
        public void ObrisiPotvrda(Potvrda potvrda)
        {
            ObrisiPotvrdaSO so = new ObrisiPotvrdaSO(potvrda);
            so.ExecuteTemplate();
        }


    }
}
