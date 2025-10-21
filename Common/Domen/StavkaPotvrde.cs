using Microsoft.Data.SqlClient;
using System.Diagnostics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Domen
{
    public class StavkaPotvrde : IEntity
    {
        public int Rb { get; set; }
        public double CenaPoDanu { get; set; }
        public DateTime DatumPreuzimanja { get; set; }
        public DateTime DatumVracanja { get; set; }
        public double Iznos { get; set; }
        public Vozilo Vozilo { get; set; }
        public Potvrda Potvrda { get; set; }

        public string TableName => "StavkaPotvrde";
        //OBAVEZNO POSTUJ REDOSLEDDDDD
        public string Values => $"{Potvrda.IdPotvrda},{CenaPoDanu}, '{DatumPreuzimanja:yyyy-MM-dd}', '{DatumVracanja:yyyy-MM-dd}',{Iznos},{Vozilo.IdVozilo}";
        public string IdColumn => "Rb";

        public string UpdateText => $"IdPotvrda = {Potvrda.IdPotvrda}, CenaPoDanu = {CenaPoDanu}, DatumPreuzimanja = '{DatumPreuzimanja:yyyy-MM-dd}', DatumVracanja= '{DatumVracanja:yyyy-MM-dd}', Iznos = {Iznos}, IdVozilo={Vozilo.IdVozilo}";

        public string WhereCondition => $"Rb = {Rb}";

        public string ColumnName => "Rb, IdPotvrda, CenaPoDanu, DatumPreuzimanja, DatumVracanja, Iznos, IdVozilo";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> stavke = new List<IEntity>();
            while (reader.Read())
            {
                Debug.WriteLine($"IdPotvrda: {reader["IdPotvrda"]}, Rb: {reader["Rb"]}, datum: {reader["DatumPreuzimanja"]}, trajanje: {reader["DatumVracanja"]}, vozilo: {reader["IdVozilo"]}, cena = {reader["CenaPoDanu"]}, iznos = {reader["Iznos"]}");

                StavkaPotvrde stavka = new StavkaPotvrde
                {
                    Iznos = (double)reader["Iznos"],
                    CenaPoDanu = (double)reader["CenaPoDanu"],
                    Rb = (int)reader["Rb"],
                    DatumPreuzimanja = (DateTime)reader["DatumPreuzimanja"],
                    DatumVracanja = (DateTime)reader["DatumVracanja"],
                    Potvrda = new Potvrda { IdPotvrda = (int)reader["IdPotvrda"] },
                    Vozilo = new Vozilo { IdVozilo = (int)reader["IdVozilo"] }
                };
                stavke.Add(stavka);
            }
            return stavke;
        }

        public void SetId(int id)
        {
            Rb = id;
        }
    }
}
