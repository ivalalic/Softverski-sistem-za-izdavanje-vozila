using Microsoft.Data.SqlClient;

namespace Domen
{
    public class GspLicenca : IEntity
    {
        public int IdGspLicenca { get; set; }
        public DateTime DatumIzdavanja { get; set; }
        public DateTime DatumIsteka { get; set; }
        public Gsp Gsp {  get; set; }
        public Licenca Licenca { get; set; }

        public string TableName => "GspLicenca";

        public string Values => $"{DatumIzdavanja}, {DatumIsteka}, {Gsp}, {Licenca}";

        public string IdColumn => $"IdGspLicenca";

        public string UpdateText => $"DatumIzdavanja = '{DatumIzdavanja:yyyy-MM-dd}',DatumIsteka = '{DatumIsteka:yyyy-MM-dd}', IdGsp = '{Gsp.IdGsp}', IdLicenca = '{Licenca.IdLicenca}' ";

        public string WhereCondition => $"IdGspLicena = '{IdGspLicenca}'";

        public string ColumnName => "IdGspLicenca, IdGsp, IdLicenca, DatumIzdavanja, DatumIsteka";

        public List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> gslic = new List<IEntity>();
            while (reader.Read())
            {
                GspLicenca licenca = new GspLicenca
                {
                    IdGspLicenca = (int)reader["IdGspLicenca"],
                    Gsp = new Gsp { IdGsp = (int)reader["IdGsp"] },
                    Licenca = new Licenca { IdLicenca = (int)reader["IdLicenca"] },
                    DatumIzdavanja = (DateTime)reader["DatumIzdavanja"],
                    DatumIsteka = (DateTime)reader["DatumIsteka"]
                };
                gslic.Add(licenca);
            }
            return gslic;
        }

        public void SetId(int id)
        {
            IdGspLicenca = id;
        }
    }
}
