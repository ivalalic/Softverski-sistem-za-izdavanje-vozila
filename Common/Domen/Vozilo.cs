using Microsoft.Data.SqlClient;

namespace Domen
{
    public class Vozilo : IEntity
    {
        public int IdVozilo {  get; set; }
        public string TipVozila { get; set; }
        public double CenaPoDanu { get; set; }

        public string TableName => "Vozilo";

        public string Values => $"'{TipVozila}',{CenaPoDanu}";

        public string IdColumn => $"IdVozilo";

        public string UpdateText => $"TipVozilo = '{TipVozila}', CenaPoDanu = {CenaPoDanu}'";

        public string WhereCondition => $"IdVozilo = {IdVozilo}";

        public string ColumnName => "IdVozilo, TipVozila, CenaPoDanu";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaVozilo = new List<IEntity>();
            while (reader.Read())
            {
                Vozilo v = new Vozilo()
                {
                    IdVozilo = reader.GetInt32(0),
                    TipVozila = reader.GetString(1),
                    CenaPoDanu = reader.GetDouble(2),
                };
                listaVozilo.Add(v);
            }
            return listaVozilo;
        }

        public void SetId(int id)
        {
            IdVozilo = id;
        }

        public override string ToString()
        {
            return TipVozila;
        }
    }
}
