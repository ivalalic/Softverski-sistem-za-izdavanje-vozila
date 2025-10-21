using Microsoft.Data.SqlClient;

namespace Domen
{
    public class PoslovniPartner :IEntity
    {
        public int IdPoslovniPartner {  get; set; }
        public string Telefon { get; set; }

        public virtual string TableName => "PoslovniPartner";

        public virtual string Values => $"'{Telefon}'";

        public virtual string IdColumn => $"IdPoslovniPartner";

        public virtual string UpdateText => $"Telefon = '{Telefon}'";

        public virtual string WhereCondition => $"IdPoslovniPartner={IdPoslovniPartner}";

        public virtual string ColumnName => "IdPoslovniPartner, Telefon";

        public override string? ToString()
        {
            return Telefon;
        }

        public virtual List<IEntity> GetReaderList(SqlDataReader reader)
        {
            List<IEntity> listaPP = new List<IEntity>();
            while (reader.Read())
            {
                PoslovniPartner pp = new PoslovniPartner()
                {
                    IdPoslovniPartner = (int)reader["IdPoslovniPartner"],
                    Telefon = (string)reader["Telefon"]
                };
                listaPP.Add(pp);
            }
            return listaPP;
        }

        public virtual void SetId(int id)
        {
            IdPoslovniPartner=id;
        }
    }
}
