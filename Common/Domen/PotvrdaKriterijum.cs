using Domen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Domen
{
    public class PotvrdaKriterijum
    {
        public Vozilo vozilo { get; set; }
        public PoslovniPartner poslovniPartner { get; set; }
        public Gsp gsp { get; set; }
        public Potvrda potvrda { get; set; }
    }
}
