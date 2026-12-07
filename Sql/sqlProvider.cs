using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Data.SqlClient;
using Oracle.ManagedDataAccess.Client;
using System.Windows.Forms;

namespace AutoWH.Sql
{
   
    public class sqlserver
    {
        //ChoseEveroimentcs everoimentcs = new ChoseEveroimentcs();.

        public string ConnectATWH = ChoseEveroimentcs.ConnectSql;
        string db_name;

        //public sqlserver(string ip, string db_user, string db_pass, string db_name)
        //{
        //    connectionSTR = $"Server={ip};Database={db_name};User Id={db_user}; Password ={db_pass}; Connection Timeout=3";
        //    this.db_name = db_name;
        //}
        public int CheckTableIsExsit(string table_name, string database_name)
        {
            string result = ExecuteScalar(ConnectATWH,$"IF EXISTS (SELECT * FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = N'{table_name}') BEGIN select 1 as dem END else begin select 0 as dem end").ToString();
            return int.Parse(result);
        }

        public int ExecuteNonQuery(string connectionSTR, string query, object[] parameter = null)
        {
            int data = 0;

            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteNonQuery();

                connection.Close();
            }

            return data;
        }

        public DataTable ExecuteQuery(string connectionSTR, string query, object[] parameter = null)
        {
            DataTable data = new DataTable();


            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                adapter.Fill(data);

                connection.Close();
            }

            return data;
        }
        public string ExecuteReader(string connectionSTR, string query)
        {
            DataTable data = new DataTable();

            string _value = "";
            // try
            // {
            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);


                SqlDataReader MyReader = command.ExecuteReader();



                while (MyReader.Read())
                {

                    _value = String.Format("{0}", MyReader[0]);
                }


                connection.Close();
            }
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message, "Lỗi ExecuteQuery");
            //}
            return _value;
        }

        public DataSet ExecuteQuery_Dataset(string connectionSTR,string query, object[] parameter = null)
        {
            DataSet data = new DataSet();

            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                adapter.Fill(data);

                connection.Close();
            }

            return data;
        }

        public object ExecuteScalar(string connectionSTR,string query, object[] parameter = null)
        {
            object data = 0;

            using (SqlConnection connection = new SqlConnection(connectionSTR))
            {
                connection.Open();

                SqlCommand command = new SqlCommand(query, connection);

                if (parameter != null)
                {
                    string[] listPara = query.Split(' ');
                    int i = 0;
                    foreach (string item in listPara)
                    {
                        if (item.Contains('@'))
                        {
                            command.Parameters.AddWithValue(item, parameter[i]);
                            i++;
                        }
                    }
                }

                data = command.ExecuteScalar();

                connection.Close();
            }

            return data;
        }

        public DataTable GetAllColumnInTable(string connectionSTR,string table_name, string database_name)
        {
            DataTable table = ExecuteQuery(ConnectATWH,$"SELECT column_name as name FROM {database_name}.INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'{table_name}'");
            return table;
        }

        public string GetDatabaseProvider()
        {
            return "sqlserver";
        }

        public string GetNameDatabase()
        {
            return db_name;
        }

        public void ImportDataExcel(DataTable datatable)
        {
            throw new NotImplementedException();
        }

        public bool IsServerConnected()
        {
            using (var l_oConnection = new SqlConnection(ConnectATWH))
            {

                try
                {
                    l_oConnection.Open();
                    return true;
                }
                catch (SqlException ex)
                {
                    return false;
                }
            }
        }

        public void SaveDataSQLClient(DataTable data_csv, string ipaddress, string nameftp)
        {

            //for (int col = data_csv.Columns.Count - 1; col >= 0; col--)
            //{

            //    if (string.IsNullOrEmpty(data_csv.Columns[col].ColumnName) || data_csv.Columns[col].ColumnName.Contains("\r"))
            //        data_csv.Columns.RemoveAt(col);
            //}

            string sql = "INSERT INTO tbl_data([Địa chỉ ip], [Tên trạm], [Thời gian tải], ";
            //foreach (DataColumn column in data_csv.Columns)
            //{
            //    if (!string.IsNullOrEmpty(column.ColumnName))
            //    {
            //        sql += "[" + column.ColumnName + "],";
            //    }

            //}

            DataTable dt_column = ExecuteQuery(ConnectATWH,"select name, name_alias from tbl_column order by position");

            string ngay = (from r in dt_column.AsEnumerable()
                           where r.Field<string>("name_alias").ToLower().Equals("ngày")
                           select r.Field<string>("name")).First<string>();

            string thoigian = (from r in dt_column.AsEnumerable()
                               where r.Field<string>("name_alias").ToLower().Equals("thời gian")
                               select r.Field<string>("name")).First<string>();



            foreach (DataRow dr in dt_column.Rows)
            {
                sql += $"[{dr["name"]}],";
            }

            sql = sql.Substring(0, sql.Length - 1) + ") ";
            using (var conn = new SqlConnection(ConnectATWH))
            {

                conn.Open();
                using (var cmd = new SqlCommand())
                {
                    using (var transaction = conn.BeginTransaction())
                    {
                        foreach (DataRow dr in data_csv.Rows)
                        {
                            string temp = sql;
                            string value = $"SELECT * FROM (SELECT N'{ipaddress}' as [Địa chỉ ip], N'{nameftp}' as [Tên trạm], N'{DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")}' as [Thời gian tải], ";
                            foreach (DataColumn column in data_csv.Columns)
                            {
                                if (!string.IsNullOrEmpty(column.ColumnName))
                                {
                                    value += "N'" + dr[column.ColumnName].ToString().Trim() + $"' as [{column.ColumnName}],";
                                }
                            }
                            value = value.Substring(0, value.Length - 1);

                            temp = temp + value + $") a WHERE NOT EXISTS(select 0 from tbl_data where {ngay}=N'{dr["Ngày"] as string}' and {thoigian}=N'{dr["Thời gian"] as string}' and [Địa chỉ ip]=N'{ipaddress}')";
                            cmd.Connection = conn;
                            cmd.CommandText = temp;
                            cmd.Transaction = transaction;
                            cmd.ExecuteNonQuery();


                        }

                        transaction.Commit();
                    }
                }
                conn.Close();
            }
        }

        public void SaveDataFromFTP(DataTable data_csv, string ipaddress, string nameftp)
        {
            throw new NotImplementedException();
        }

        public void SaveLogFTPDownload(string ipaddress, string nameftp, string status, string description)
        {
            using (var conn = new SqlConnection(ConnectATWH))
            {
                // Be sure you already created the Person Table!

                conn.Open();
                using (var cmd = new SqlCommand())
                {
                    using (var transaction = conn.BeginTransaction())
                    {
                        string date = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
                        string sql = $"INSERT INTO tbl_log(ipaddress, nameftp, status, description, date) VALUES(N'{ipaddress}', N'{nameftp}', N'{status}', N'{description}', N'{date}')";
                        cmd.CommandText = sql;
                        cmd.Connection = conn;
                        cmd.Transaction = transaction;

                        cmd.ExecuteNonQuery();
                        transaction.Commit();
                    }
                }
                conn.Close();
            }
        }
    }
    class WMSPROVIDER
    {

        static string host = "192.168.2.10";
        static int port = 8088;
        static string sid = "ORCL";
        //static string sid = "FCCSTG"; // Tét 
        static string user = "wms";
        static string password = "wms";
        //static string password = "IFSAPP";

        private string connectionSTR = @"Data Source=(DESCRIPTION =(ADDRESS = (PROTOCOL = TCP)(HOST = "
                 + host + ")(PORT = " + port + "))(CONNECT_DATA = (SERVER = DEDICATED)(SERVICE_NAME = "
                 + sid + ")));Password=" + password + ";User ID=" + user;

        public DataTable WMSExecuteQuery(string query, object[] parameter = null)
        {
            DataTable data = new DataTable();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionSTR))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(query, connection);

                    if (parameter != null)
                    {
                        string[] listPara = query.Split(' ');
                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.Contains('@'))
                            {
                                command.Parameters.Add(item, parameter[i]);

                                i++;
                            }
                        }
                    }

                    OracleDataAdapter adapter = new OracleDataAdapter(command);

                    adapter.Fill(data);

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi ExecuteQuery IFS");
            }
            return data;
        }

        public DataSet WMSExecuteQuery_Dataset(string query, object[] parameter = null)
        {
            DataSet data = new DataSet();
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionSTR))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(query, connection);

                    if (parameter != null)
                    {
                        string[] listPara = query.Split(' ');
                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.Contains('@'))
                            {
                                command.Parameters.Add(item, parameter[i]);
                                i++;
                            }
                        }
                    }

                    OracleDataAdapter adapter = new OracleDataAdapter(command);

                    adapter.Fill(data);

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi ExecuteQuery_Dataset IFS");
            }
            return data;
        }

        public int WMSExecuteNonQuery(string query, object[] parameter = null)
        {
            int data = 0;
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionSTR))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(query, connection);

                    if (parameter != null)
                    {
                        string[] listPara = query.Split(' ');
                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.Contains('@'))
                            {
                                command.Parameters.Add(item, parameter[i]);
                                i++;
                            }
                        }
                    }

                    data = command.ExecuteNonQuery();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi ExecuteNonQuery IFS");
            }
            return data;
        }

        public object WMSExecuteScalar(string query, object[] parameter = null)
        {
            object data = 0;
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionSTR))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(query, connection);

                    if (parameter != null)
                    {
                        string[] listPara = query.Split(' ');
                        int i = 0;
                        foreach (string item in listPara)
                        {
                            if (item.Contains('@'))
                            {
                                command.Parameters.Add(item, parameter[i]);
                                i++;
                            }
                        }
                    }

                    data = command.ExecuteScalar();

                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi ExecuteScalar IFS");
            }
            return data;
        }

        public string WMSExecuteReader(string query)
        {
            DataTable data = new DataTable();

            string _value = "";
            try
            {
                using (OracleConnection connection = new OracleConnection(connectionSTR))
                {
                    connection.Open();

                    OracleCommand command = new OracleCommand(query, connection);


                    OracleDataReader MyReader = command.ExecuteReader();



                    while (MyReader.Read())
                    {

                        _value = String.Format("{0}", MyReader[0]);
                    }


                    connection.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi ExecuteQuery");
            }
            return _value;
        }


        // kết nối SQL và WMS where house 4W

    }

}
