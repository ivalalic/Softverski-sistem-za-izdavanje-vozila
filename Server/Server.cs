using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    public class Server
    {
        private Socket ServerskiSoket; //ako bi ovde inicijalizovala, posle close vise ne bi mogla start, jer bi objekat bio disposed
        private List<ClientHandler> clients = new List<ClientHandler>();

        public List<ClientHandler> Clients { get => clients; set => clients = value; }

        public Server() {
            ServerskiSoket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        public bool Start()
        {
            try
            {
                IPEndPoint EndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9999);
                ServerskiSoket.Bind(EndPoint);
                ServerskiSoket.Listen(5);
                return true;
            }
            catch (Exception ex) {
                Debug.WriteLine(ex.Message);
                return false;
            }
        }
        public void Listen()
        {
            try
            {
                while (true)
                {
                    Socket KlijentskiSoket = ServerskiSoket.Accept();
                    ClientHandler client = new ClientHandler(KlijentskiSoket,this);
                    Clients.Add(client);
                    Thread nitKlijenta = new Thread(client.HandleRequest);
                    nitKlijenta.IsBackground = true;
                    nitKlijenta.Start();
                    
                }
            }catch(SocketException ex)
            {
                Debug.WriteLine(ex.Message);
            }

        }
        public void Handler_OdjavljenKlijent(object sender,EventArgs e)
        {
            Clients.Remove((ClientHandler)sender);
        }
        public void Stop()
        {
            foreach(ClientHandler c in Clients)
            {
                c.CloseSocket();
            }
            Clients.Clear();
            ServerskiSoket?.Close();
        }

    }
}
