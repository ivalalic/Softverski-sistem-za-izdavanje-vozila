using Microsoft.Data.SqlClient;

namespace Domen
{
    public class Licenca : IEntity
    {
        public int IdLicenca {  get; set; }
        public string Naziv {  get; set; }

        public string TableName => "Licenca";

        public string Values => $"'{Naziv}";

        public string IdColumn => $"IdLicenca";

        public string UpdateText => $"Naziv = '{Naziv}'";

        public string WhereCondition => $"IdLicenca= {IdLicenca}";

        public string ColumnName => "IdLicenca, Naziv";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaLicenca = new List<IEntity>();
            while (reader.Read())
            {
                Licenca l = new Licenca();
                l.IdLicenca = reader.GetInt32(0);
                l.Naziv = reader.GetString(1);
                listaLicenca.Add(l);
            }
            return listaLicenca;
        }

        public void SetId(int id)
        {
            IdLicenca = id;
        }
    }
}
