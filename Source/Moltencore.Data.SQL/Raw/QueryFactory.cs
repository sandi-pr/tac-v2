
using MoltenCore.Data;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Text;

namespace MoltenCore.Data.SQL.Raw
{
    public class QueryFactory
    {
        public static List<Dictionary<string,object>> GetResult(string query, string connection)
        {
            var productsAdapter = new QueryFetcher<Dictionary<string,object>>("Products: ", connection, query);
            if (Settings.Current().Platform.DatabaseType == MoltenCore.Constants.Enums.DatabaseType.MSSQL)
            {
                productsAdapter.ExecuteMSSql((reader) => {
                    var newOb = new Dictionary<string, object>();
                    foreach (var x in Names(reader))
                    {
                        newOb[x] = reader[x];
                    }
                    productsAdapter.Results.Add(newOb);
                });
            }
            else
            {
                productsAdapter.ExecuteMysql((reader) => {
                    var newOb = new Dictionary<string, object>();
                    foreach (var x in Names(reader))
                    {
                        newOb[x] = reader[x];
                    }
                    productsAdapter.Results.Add(newOb);
                });
            }

            return productsAdapter.Results;
        }

        private static List<string> Names(MySqlDataReader reader)
        {
            var ret = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                ret.Add(reader.GetName(i));
            }
            return ret;
        }

        private static List<string> Names(SqlDataReader reader)
        {
            var ret = new List<string>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                ret.Add(reader.GetName(i));
            }
            return ret;
        }

        public class QueryFetcher<T>
        {
            public List<T> Results = new List<T>();
            string Connection { get; set; }
            string Query { get; set; }
            DbCommand Command { get; set; }
            string Name { get; set; }
            public QueryFetcher(string name, string connection, string query)
            {
                Name = name;
                Connection = connection;
                Query = query;
            }

            public QueryFetcher(string name, string connection, MySqlCommand command)
            {
                Name = name;
                Connection = connection;
                Command = command;
            }

            public static int GetCount(string connectionString, string query)
            {
                if(Settings.Current().Platform.DatabaseType == MoltenCore.Constants.Enums.DatabaseType.MSSQL)
                {
                    return GetCount(connectionString, new SqlCommand(query));
                }
                else
                {
                    return GetCount(connectionString, new MySqlCommand(query));
                }
            }
            public static int GetCount(string connectionString, MySqlCommand command)
            {

                var ret = 0;
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    command.Connection = connection;
                    connection.Open();

                    MySqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        int i = 0;
                        while (reader.Read())
                        {
                            i++;
                            ret = (int)reader[0];
                        }
                    }
                    finally
                    {
                        reader.Close();
                        connection.Close();
                    }
                }
                return ret;
            }

            public static int GetCount(string connectionString, SqlCommand command)
            {

                var ret = 0;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    command.Connection = connection;
                    connection.Open();

                    SqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        int i = 0;
                        while (reader.Read())
                        {
                            i++;
                            ret = (int)reader[0];
                        }
                    }
                    finally
                    {
                        reader.Close();
                        connection.Close();
                    }
                }
                return ret;
            }

            public void ExecuteMysql(Action<MySqlDataReader> row)
            {

                using (MySqlConnection connection = new MySqlConnection(Connection))
                {
                    MySqlCommand command = null;
                    if (Query != null)
                    {
                        command = new MySqlCommand(Query, connection);
                    }
                    else
                    {
                        command = Command as MySqlCommand;
                        command.Connection = connection;
                    }

                    connection.Open();
                    MySqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        int i = 0;
                        while (reader.Read())
                        {
                            i++;

                            row(reader);
                        }
                    }
                    finally
                    {
                        reader.Close();
                        connection.Close();
                    }
                }

            }


            public void ExecuteMSSql(Action<SqlDataReader> row)
            {

                using (SqlConnection connection = new SqlConnection(Connection))
                {
                    SqlCommand command = null;
                    if (Query != null)
                    {
                        command = new SqlCommand(Query, connection) { CommandTimeout = 180 };
                    }
                    else
                    {
                        command = Command as SqlCommand;
                        command.Connection = connection;
                        command.CommandTimeout = 180;
                    }

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        int i = 0;
                        while (reader.Read())
                        {
                            i++;

                            row(reader);
                        }
                    }
                    finally
                    {
                        reader.Close();
                        connection.Close();
                    }
                }

            }

            public static List<string> Names(MySqlDataReader reader)
            {
                var ret = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    ret.Add(reader.GetName(i));
                }
                return ret;
            }

            public static List<object> Values(MySqlDataReader reader)
            {
                var ret = new List<object>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    ret.Add(reader.GetValue(i));
                }
                return ret;
            }

            public static List<KeyValuePair<string, object>> GetData(MySqlDataReader reader)
            {
                var ret = new List<KeyValuePair<string, object>>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    ret.Add(new KeyValuePair<string, object>(reader.GetName(i), reader.GetValue(i)));
                }
                return ret;
            }
        }
    }
}
