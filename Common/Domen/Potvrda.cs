using Microsoft.Data.SqlClient;
using System.Diagnostics;
using System.Text.Json.Serialization;

namespace Domen
{
    public class Potvrda : IEntity
    {
        public int IdPotvrda { get; set; }
        public double UkupanIznos { get; set; }
        public DateTime DatumIzdavanja { get; set; }
        public Gsp Gsp { get; set; }
        public PoslovniPartner PoslovniPartner { get; set; }
        public List<StavkaPotvrde> StavkaPotvrde { get; set; }
        public List<StavkaPotvrde> StavkeZaBrisanje { get; set; }

        public string TableName => "Potvrda";
        public string Values =>
         $"{UkupanIznos}, " +
         $"'{DatumIzdavanja:yyyy-MM-dd}', " +
         $"{Gsp?.IdGsp ?? 1}, " +                     
         $"{PoslovniPartner?.IdPoslovniPartner ?? 1}"; 

        public string IdColumn => "IdPotvrda";

        [JsonIgnore]
        public string UpdateText =>
                $"UkupanIznos = {UkupanIznos}, " +
                $"DatumIzdavanja = '{DatumIzdavanja:yyyy-MM-dd}', " +
                $"IdPoslovniPartner = {PoslovniPartner.IdPoslovniPartner} , " +
                $"IdGsp = {Gsp.IdGsp}";

        public string WhereCondition => $"IdPotvrda={IdPotvrda}";

        public string ColumnName => "IdPotvrda, UkupanIznos, DatumIzdavanja, IdGsp, IdPoslovniPartner";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaPotvrda = new List<IEntity>();
            while (reader.Read())
            {
                Potvrda p = new Potvrda()
                {
                    IdPotvrda = (int)reader["IdPotvrda"],
                    UkupanIznos = (double)reader["UkupanIznos"],
                    DatumIzdavanja = (DateTime)reader["DatumIzdavanja"],
                    Gsp = new Gsp { IdGsp = (int)reader["IdGsp"] },
                    PoslovniPartner = new PoslovniPartner { IdPoslovniPartner = (int)reader["IdPoslovniPartner"] }
                };
                listaPotvrda.Add(p);
            }
            return listaPotvrda;

        }

        public void SetId(int id)
        {
            IdPotvrda = id;
        }
    }
}
