using Domen;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

namespace DBBroker
{
    //sve metode mora da budu genericke ne sme da postoji jedna posebna, mozda ti je za neke SO join dva join-a itd
    public class BrokerBP
    {
        private DBConnection connection;
        public BrokerBP()
        {
            connection = new DBConnection();
        }
        public void CloseConnection()
        {
            connection.CloseConnection();
        }
        public void OpenConnection()
        {
            connection.OpenConnection();
        }
        public void Rollback()
        {
            connection.Rollback();
        }

        public void Commit()
        {
            connection.Commit();
        }

        public void BeginTransaction()
        {
            connection.BeginTransaction();
        }
       
        public IEntity AddNonIdentity(IEntity obj)
        {
            try
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"insert into {obj.TableName} ({obj.ColumnName}) values ({obj.Values})";
                    cmd.ExecuteNonQuery();
                    return obj;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL ERROR: {ex.Message}");
                Debug.WriteLine($"SQL greška AddNonIdentity: {ex.Message}");
                throw new Exception($"Greška u bazi pri dodavanju", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška AddNonIdentity: {ex.Message}");
                throw new Exception(ex.Message);
            }
        }
        public IEntity Add(IEntity obj)
        {
            try
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"insert into {obj.TableName} output inserted.{obj.IdColumn} values ({obj.Values})";
                    object result = cmd.ExecuteScalar();

                    if (result == DBNull.Value || result == null)
                    {
                        throw new Exception("Nije moguće dobiti ID nakon ubacivanja.");
                    }
                    obj.SetId(Convert.ToInt32(result));
                    return obj;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška add");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška add");
                throw new Exception(ex.Message);
            }
        }
        public void Delete(IEntity obj)
        {
            try
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"delete from {obj.TableName} where {obj.WhereCondition}";
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška");
                throw new Exception(ex.Message);
            }
        }
        public List<IEntity> GetAll(IEntity obj)
        {
            try
            {
                using (SqlCommand command = connection.CreateCommand())
                {
                    command.CommandText = $"select * from {obj.TableName}";
                    using SqlDataReader reader = command.ExecuteReader();
                    List<IEntity> list = obj.GetReaderList(reader);
                    return list;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška");
                throw new Exception(ex.Message);
            }

        }
        public List<IEntity> GetByConditionPP(IEntity obj, string condition, string join = "")
        {
            try
            {
                using (SqlCommand command = connection.CreateCommand())
                {
                    string alias = obj.TableName[0].ToString().ToLower();
                    string selectColumns;

                    if (!string.IsNullOrEmpty(join))
                    {
                        selectColumns = $"{alias}.*, pp.*";
                    }
                    else
                    {
                        selectColumns = obj.ColumnName;
                    }
                    command.CommandText = $"SELECT DISTINCT {selectColumns} FROM {obj.TableName} {obj.TableName[0].ToString().ToLower()} {join} WHERE {condition}";
                    using SqlDataReader reader = command.ExecuteReader();
                    List<IEntity> list = obj.GetReaderList(reader);
                    return list;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška");
                throw new Exception(ex.Message);
            }
        }
        public List<IEntity> GetByCondition(IEntity obj, string condition, string join = "")
        {
            try
            {
                using (SqlCommand command = connection.CreateCommand())
                {
                    string alias = obj.TableName[0].ToString().ToLower();
                    string selectColumns;

                    if (!string.IsNullOrEmpty(join))
                    {
                        selectColumns = $"{alias}.*";
                    }
                    else
                    {
                        selectColumns = obj.ColumnName;
                    }
                    command.CommandText = $"SELECT DISTINCT {selectColumns} FROM {obj.TableName} {obj.TableName[0].ToString().ToLower()} {join} WHERE {condition}";
                    using SqlDataReader reader = command.ExecuteReader();
                    List<IEntity> list = obj.GetReaderList(reader);
                    return list;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška");
                throw new Exception(ex.Message);
            }
        }
        public List<IEntity> Get(IEntity entity)
        {
            try
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"SELECT * FROM {entity.TableName} WHERE {entity.WhereCondition}";
                    using SqlDataReader reader = cmd.ExecuteReader();
                    List<IEntity> list = entity.GetReaderList(reader);
                    cmd.Dispose();
                    return list;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška");
                throw new Exception(ex.Message);
            }
        }
        public IEntity Update(IEntity obj)
        {
            try
            {
                using (SqlCommand cmd = connection.CreateCommand())
                {
                    cmd.CommandText = $"UPDATE {obj.TableName} SET {obj.UpdateText} WHERE {obj.WhereCondition}";
                    int affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows == 0)
                        throw new InvalidOperationException($"Update error - no rows updated in '{obj.TableName}'.");
                    cmd.Dispose();
                    return obj;
                }
            }
            catch (SqlException ex)
            {
                Debug.WriteLine($"SQL greška update");
                throw new Exception($"Greška u bazi", ex);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Greška update");
                throw new Exception(ex.Message);
            }
        }

    }
}
