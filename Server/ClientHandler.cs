using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using Domen;
using System.Reflection.Metadata.Ecma335;
using Azure.Identity;
using Common.Communication;
using Azure.Core;
using Azure;
using System.Diagnostics;
using Common.Domen;

namespace Server
{
    public class ClientHandler
    {
        private Socket socket;
        private JsonNetworkSerializer serializer;
        private Server server;

        public ClientHandler(Socket socket, Server server) {
            this.socket = socket;
            this.server = server;
            serializer = new JsonNetworkSerializer(this.socket);
        }
       
        public void HandleRequest()
        {
            try
            {
                while (true)
                {
                    Zahtev zah = serializer.Receive<Zahtev>();
                    Debug.WriteLine($"Primljen zahtev: {zah.Operacija}, Podaci: {zah.Podaci}");
                    Odgovor odg = ProcessRequest(zah);
                    serializer.Send(odg);
                }
            }
            catch (SocketException)
            {
                Debug.WriteLine("Komunikacija sa klijentom je prekinuta");
            }
            catch (IOException)
            {
                Debug.WriteLine("Komunikacija sa klijentom je prekinuta");
            }
            finally
            {
                if (socket.Connected)
                {
                    socket.Close();
                }
                server.Clients.Remove(this);
            }
        }
        private object _lockobject = new object();
        public void CloseSocket()
        {
            lock (_lockobject)
            {
                if (socket != null)
                {
                    socket.Shutdown(SocketShutdown.Both);
                    socket.Close();
                    socket = null;
                }
            }
            
        }
        private Odgovor ProcessRequest(Zahtev zahtev)
        {
        Odgovor odgovor = new Odgovor();
        try
        {
            switch (zahtev.Operacija)
            {
                    // Poslovni partner
                    case Operacija.KreirajPoslovniPartner:
                        odgovor.Podaci = Kontroler.Instance.KreirajPoslovniPartner(serializer.ReadType<PoslovniPartner>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuPoslovniPartner:
                        odgovor.Podaci = Kontroler.Instance.VratiListuPoslovniPartner(serializer.ReadType<PoslovniPartner>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuSviPoslovniPartner:
                        odgovor.Podaci = Kontroler.Instance.VratiListuSviPoslovniPartner();
                        odgovor.Signal = true;
                        break;
                    case Operacija.PromeniPoslovniPartner:
                        odgovor.Podaci = Kontroler.Instance.PromeniPoslovniPartner(serializer.ReadType<PoslovniPartner>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.PromeniFizickoLice:
                        odgovor.Podaci = Kontroler.Instance.PromeniFizickoLice(serializer.ReadType<FizickoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.PromeniPravnoLice:
                        odgovor.Podaci = Kontroler.Instance.PromeniPravnoLice(serializer.ReadType<PravnoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.ObrisiPoslovniPartner:
                        Kontroler.Instance.ObrisiPoslovniPartner(serializer.ReadType<PoslovniPartner>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.PretraziPoslovniPartner:
                        odgovor.Podaci = Kontroler.Instance.PretraziPoslovniPartner(serializer.ReadType<String>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.KreirajFizickoLice:
                        odgovor.Podaci = Kontroler.Instance.KreirajFizickoLice(serializer.ReadType<FizickoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.KreirajPravnoLice:
                        odgovor.Podaci = Kontroler.Instance.KreirajPravnoLice(serializer.ReadType<PravnoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuFizickoLice:
                        odgovor.Podaci = Kontroler.Instance.VratiListuFizickoLice(serializer.ReadType<FizickoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuPravnoLice:
                        odgovor.Podaci = Kontroler.Instance.VratiListuPravnoLice(serializer.ReadType<PravnoLice>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    // Vozilo
                    case Operacija.UbaciVozilo:
                        Kontroler.Instance.UbaciVozilo(serializer.ReadType<Vozilo>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuSviVozilo:
                        odgovor.Podaci = Kontroler.Instance.VratiListuSviVozilo();
                        odgovor.Signal = true;
                        break;

                    // Gsp
                    case Operacija.PrijaviGsp:
                        odgovor.Podaci = Kontroler.Instance.PrijaviGsp(serializer.ReadType<Gsp>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuSviGsp:
                        odgovor.Podaci = Kontroler.Instance.VratiListuSviGsp();
                        odgovor.Signal = true;
                        break;

                    //  Potvrda
                    case Operacija.KreirajPotvrda:
                        odgovor.Podaci = Kontroler.Instance.KreirajPotvrda(serializer.ReadType<Potvrda>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuPotvrda:
                        odgovor.Podaci = Kontroler.Instance.VratiListuPotvrda(serializer.ReadType<Potvrda>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.VratiListuSviPotvrda:
                        odgovor.Podaci = Kontroler.Instance.VratiListuSviPotvrda();
                        odgovor.Signal = true;
                        break;
                    case Operacija.PromeniPotvrda:
                        odgovor.Podaci = Kontroler.Instance.PromeniPotvrda(serializer.ReadType<Potvrda>(zahtev.Podaci));
                        Debug.WriteLine($"DEBUG client handler posle read type, Gsp = {odgovor.Podaci}");
                        odgovor.Signal = true;
                        break;
                    case Operacija.ObrisiPotvrda:
                        Kontroler.Instance.ObrisiPotvrda(serializer.ReadType<Potvrda>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    case Operacija.PretraziPotvrda:
                        odgovor.Podaci = Kontroler.Instance.PretraziPotvrda(serializer.ReadType<PotvrdaKriterijum>(zahtev.Podaci));
                        odgovor.Signal = true;
                        break;
                    default:
                        throw new Exception("Nepoznat zahtev");
                    }
            }catch (Exception ex)
            {
            Debug.WriteLine($"Greska u ProcessRequest: {ex.Message}");
            odgovor.Signal = false;
            odgovor.Poruka = ex.Message;
            }
            return odgovor;
        }
    }
}
