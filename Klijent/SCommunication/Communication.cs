using System.Net.Sockets;
using Domen;
using Common.Communication;
using Common.Domen;
using System.Diagnostics;

namespace KorisnickiInterfejs.SCommunication
{
    public class Communication
    {
        private Socket socket;
        private static Communication instance;
        public static Communication Instance
        {
            get
            {
                if (instance == null) instance = new Communication();
                return instance;
            }
        }
        private Communication()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        private JsonNetworkSerializer serializer;
        public void Connect() {
            try
            {
                socket.Connect("127.0.0.1", 9999);
                serializer = new JsonNetworkSerializer(socket);
            }
            catch (SocketException ex)
            {
                throw;
            }
        }
        public Odgovor PosaljiZahtev<TZahtev, TOdgovor>(Operacija operacija, TZahtev podaci = default)
            where TOdgovor : class //ovo znaci da odgovor mora da bude referentni tip, klasa, interfejs, string, niz, lista itd
        {
            try
            {
                Zahtev zahtev = new Zahtev
                {
                    Operacija = operacija,
                    Podaci = podaci
                };

                serializer.Send(zahtev);

                Odgovor odgovor = serializer.Receive<Odgovor>(); //deserijalizacija celog paketa

                if (!odgovor.Signal)
                {
                    return odgovor;
                }

                if (typeof(TOdgovor) == typeof(VoidType))
                {
                    return new Odgovor { Signal = true };
                }

                var rezultat = serializer.ReadType<TOdgovor>(odgovor.Podaci); //deserijalizacija unutrasnjeg dela paketa, podataka koje koristim
                return new Odgovor { Signal = true, Podaci = rezultat };
            }
            catch (Exception ex)
            {
                return new Odgovor
                {
                    Signal = false,
                    Poruka = ex.Message
                };
            }
           
        }
        public class VoidType { }

        internal void Close()
        {
            if (socket != null)
            {
                if (socket.Connected)
                    socket.Shutdown(SocketShutdown.Both);
                socket.Close();
                socket = null;
            }
            if (serializer != null)
            {
                serializer.Close();
                serializer = null;
            }
        }

        public Odgovor PrijaviGsp(Gsp gsp) => PosaljiZahtev<Gsp, Gsp>(Operacija.PrijaviGsp, gsp);
        public Odgovor UbaciVozilo(Vozilo vozilo) => PosaljiZahtev<Vozilo, VoidType>(Operacija.UbaciVozilo, vozilo);
       
        internal Odgovor VratiListuSviVozilo() => PosaljiZahtev<object, List<Vozilo>>(Operacija.VratiListuSviVozilo);
        internal Odgovor VratiListuSviGsp() => PosaljiZahtev<object, List<Gsp>>(Operacija.VratiListuSviGsp);
        internal Odgovor VratiListuSviPoslovniPartner() => PosaljiZahtev<object, List<PoslovniPartner>>(Operacija.VratiListuSviPoslovniPartner);

        internal Odgovor KreirajPotvrda(Potvrda potvrda) => PosaljiZahtev<Potvrda, Potvrda>(Operacija.KreirajPotvrda, potvrda);

        internal Odgovor VratiListuSviPotvrda() => PosaljiZahtev<object, List<Potvrda>>(Operacija.VratiListuSviPotvrda);
        internal Odgovor PromeniPotvrda(Potvrda potvrda) => PosaljiZahtev<Potvrda, Potvrda>(Operacija.PromeniPotvrda, potvrda);
        internal Odgovor VratiListuPotvrda(Potvrda potvrda) => PosaljiZahtev<Potvrda, List<Potvrda>>(Operacija.VratiListuPotvrda, potvrda);
        internal Odgovor ObrisiPotvrda(Potvrda potvrda) => PosaljiZahtev<Potvrda, VoidType>(Operacija.ObrisiPotvrda, potvrda);
        internal Odgovor PretraziPotvrda(PotvrdaKriterijum entities) => PosaljiZahtev<PotvrdaKriterijum, List<Potvrda>>(Operacija.PretraziPotvrda, entities);

        internal Odgovor PretraziPoslovniPartner(String partner) => PosaljiZahtev<String, List<PoslovniPartner>>(Operacija.PretraziPoslovniPartner, partner);
        internal Odgovor VratiListuPoslovniPartner(PoslovniPartner kriterijum)=> PosaljiZahtev<PoslovniPartner, List<PoslovniPartner>>(Operacija.VratiListuPoslovniPartner, kriterijum);
        internal Odgovor PromeniPoslovniPartner(PoslovniPartner partner) => PosaljiZahtev<PoslovniPartner, VoidType>(Operacija.PromeniPoslovniPartner, partner);
        internal Odgovor PromeniFizickoLice(FizickoLice partner) => PosaljiZahtev<FizickoLice, VoidType>(Operacija.PromeniFizickoLice, partner);
        internal Odgovor PromeniPravnoLice(PravnoLice partner) => PosaljiZahtev<PravnoLice, VoidType>(Operacija.PromeniPravnoLice, partner);
        internal Odgovor ObrisiPoslovniPartner(PoslovniPartner partner) => PosaljiZahtev<PoslovniPartner, VoidType>(Operacija.ObrisiPoslovniPartner, partner);
        internal Odgovor KreirajPoslovniPartner(PoslovniPartner partner) => PosaljiZahtev<PoslovniPartner, PoslovniPartner>(Operacija.KreirajPoslovniPartner, partner);
        internal Odgovor KreirajPravnoLice(PravnoLice partner) => PosaljiZahtev<PravnoLice, PravnoLice>(Operacija.KreirajPravnoLice, partner);
        internal Odgovor KreirajFizickoLice(FizickoLice partner) => PosaljiZahtev<FizickoLice, FizickoLice>(Operacija.KreirajFizickoLice, partner);
        internal Odgovor VratiListuFizickoLice(PoslovniPartner partner) => PosaljiZahtev<PoslovniPartner, List<FizickoLice>>(Operacija.VratiListuFizickoLice, partner);
        internal Odgovor VratiListuPravnoLice(PoslovniPartner partner) => PosaljiZahtev<PoslovniPartner, List<PravnoLice>>(Operacija.VratiListuPravnoLice, partner);

    }
}
