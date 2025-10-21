using Microsoft.Data.SqlClient;

namespace Domen
{
    public class PravnoLice : PoslovniPartner
    {
        public int Pib { get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }

        public override string TableName => "PravnoLice";

        public override string Values => $"{Pib}, '{Naziv}', '{Adresa}', {IdPoslovniPartner}";

        public override string IdColumn => base.IdColumn;

        public override string UpdateText => $"Pib = {Pib},  Naziv = '{Naziv}', Adresa = '{Adresa}', IdPoslovniPartner = {IdPoslovniPartner}";

        public override string WhereCondition => base.WhereCondition;

        public override string ColumnName => "Pib, Naziv, Adresa, IdPoslovniPartner";

        public override List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listapL = new List<IEntity>();
            while (reader.Read())
            {
                PravnoLice Pl = new PravnoLice()
                {
                    IdPoslovniPartner = (int)reader["IdPoslovniPartner"],
                    Telefon = (string)reader["Telefon"],
                    Pib = (int)reader["Pib"],
                    Naziv = (string)reader["Naziv"],
                    Adresa = (string)reader["Adresa"],
                };
                listapL.Add(Pl);
            }
            return listapL;
        }

        public override void SetId(int id)
        {
            base.SetId(id);
        }

        public override string? ToString()
        {
            return Naziv;
        }
    }
}
