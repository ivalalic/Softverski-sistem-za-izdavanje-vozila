using Microsoft.Data.SqlClient;

namespace Domen
{
    public class Gsp : IEntity
    {
        public int IdGsp {  get; set; }
        public string Naziv { get; set; }
        public string Adresa { get; set; }
        public string KorisnickoIme { get; set; }
        public string Sifra {  get; set; }

        public string TableName => "Gsp";

        public string Values => $"'{Naziv}', '{Adresa}', '{KorisnickoIme}', '{Sifra}'";

        public string IdColumn => "IdGsp";

        public string UpdateText => $"Naziv = '{Naziv}', Adresa = '{Adresa}', KorisnickoIme = '{KorisnickoIme}', Sifra = '{Sifra}'";

        public string WhereCondition => $"IdGsp = {IdGsp}";

        public string ColumnName => "IdGsp, Naziv, Adresa, KorisnickoIme, Sifra";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaGsp = new List<IEntity>();
            while (reader.Read())
            {       
                    Gsp g = new Gsp();
                    g.IdGsp = (int)reader["IdGsp"];
                    g.Naziv = (string)reader["Naziv"];
                    g.KorisnickoIme = (string)reader["KorisnickoIme"];
                    g.Sifra = (string)reader["Sifra"];
                    g.Adresa = (string)reader["Adresa"];
                    listaGsp.Add(g);
            }
            return listaGsp;
        }

        public void SetId(int id)
        {
            IdGsp = id;
        }

        public override string ToString()
        {
            return Naziv;
        }

    }
}
