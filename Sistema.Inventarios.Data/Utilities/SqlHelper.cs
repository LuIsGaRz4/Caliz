using System.Data;
using System.Reflection;
using System.Data.SqlClient;
using Sistema.Inventarios.Data.Utilities;

#nullable disable
namespace Sistema.Inventarios.Data
{
    public class SqlHelper
    {
        #region Contructors
        private readonly string _connectionString;
        private readonly int _commandTimeout;

        private readonly List<Tuple<string, object>> _commandParameters = new();

        public SqlHelper(string connectionString, int commandTimeout = 180)
        {
            _connectionString = connectionString;
            _commandTimeout = commandTimeout;
        }
        #endregion

        public void Clear()
        {
            _commandParameters.Clear();
        }

        public void Add(string name, object value)
        {
            _commandParameters.Add(new Tuple<string, object>(name, value));
        }

        public void AddClass<T>(T valueParameter) where T : class
        {
            Type type = valueParameter.GetType();
            IList<PropertyInfo> properties = typeof(T).GetProperties();

            foreach (var pro in properties)
            {
                PropertyInfo prop = type.GetProperty(pro.Name);
                object list = prop.GetValue(valueParameter);
                _commandParameters.Add(new Tuple<string, object>(pro.Name, list));
            }
        }

        public DataSet Execute(string storedProcedure)
        {
            return GetDataSet(storedProcedure);
        }

        public DataTable Execute(string storedProcedure, int index = 0)
        {
            var result = GetDataSet(storedProcedure);
            return result.Tables[index];
        }

        public List<T> Execute<T>(string storedProcedure) where T : new()
        {
            var result = GetDataSet(storedProcedure);
            List<T> list = result.Tables[0].ToList<T>();
            return list;
        }

        public IEnumerable<T> IExecute<T>(string storedProcedure)
        {
            return GetEnumerableAsync<T>(storedProcedure);
        }

        public IEnumerable<T> IExecute<T>(string storedProcedure, int index)
        {
            return GetEnumerableAsync<T>(storedProcedure, index);
        }

        #region Methods Private

        private DataSet GetDataSet(string storedProcedure)
        {
            DataSet ds;
            try
            {
                using var connection = new SqlConnection(_connectionString);
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using var command = new SqlCommand(storedProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = _commandTimeout;

                foreach (Tuple<string, object> parameters in _commandParameters)
                {
                    if (parameters.Item1.Contains("@"))
                        command.Parameters.Add(new SqlParameter(parameters.Item1, parameters.Item2));
                    else
                        command.Parameters.Add(new SqlParameter($"@{parameters.Item1}", parameters.Item2));
                }

                ds = new(Guid.NewGuid().ToString());
                using SqlDataAdapter da = new(command);
                da.Fill(ds);
            }
            catch (Exception)
            {
                throw;
            }
            return ds;
        }

        private IEnumerable<T> GetEnumerableAsync<T>(string storedProcedure, int index = 0)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                using var command = new SqlCommand(storedProcedure, connection);
                command.CommandType = CommandType.StoredProcedure;
                command.CommandTimeout = _commandTimeout;

                foreach (Tuple<string, object> parameters in _commandParameters)
                {
                    if (parameters.Item1.Contains("@"))
                        command.Parameters.Add(new SqlParameter(parameters.Item1, parameters.Item2));
                    else
                        command.Parameters.Add(new SqlParameter($"@{parameters.Item1}", parameters.Item2));
                }

                using var reader = command.ExecuteReader();
                var results = new List<T>();
                while (reader.Read())
                {
                    results.Add(reader.GetFieldValue<T>(index));
                }
                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }
        #endregion
    }
}