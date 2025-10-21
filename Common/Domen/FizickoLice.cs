using Microsoft.Data.SqlClient;

namespace Domen
{
    public class FizickoLice : PoslovniPartner
    {
        public int Jmbg { get; set; }
        public int BrLicneKarte { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public override string TableName => "FizickoLice";

        public override string Values => $"{Jmbg}, {BrLicneKarte}, '{Ime}', '{Prezime}', {IdPoslovniPartner}";

        public override string IdColumn => "IdPoslovniPartner";

        public override string UpdateText => $"Jmbg = {Jmbg}, BrLicneKarte = {BrLicneKarte}, Ime = '{Ime}', Prezime = '{Prezime}', IdPoslovniPartner = {IdPoslovniPartner}";

        public override string WhereCondition => base.WhereCondition;

        public override string ColumnName => "Jmbg, BrLicneKarte, Ime, Prezime, IdPoslovniPartner";

        public override List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaFL = new List<IEntity>();
            while (reader.Read())
            {
                FizickoLice fl = new FizickoLice()
                {
                    IdPoslovniPartner = (int)reader["IdPoslovniPartner"],
                    Ime = (string)reader["Ime"],
                    Prezime = (string)reader["Prezime"],
                    Jmbg = (int)reader["Jmbg"],
                    BrLicneKarte = (int)reader["BrLicneKarte"],
                    Telefon = (string)reader["Telefon"],

                };
                listaFL.Add(fl);
            }
            return listaFL;
        }

        public override void SetId(int id)
        {
            base.SetId(id);
        }

        public override string? ToString()
        {
            return Ime +" " + Prezime;
        }
    }
}
