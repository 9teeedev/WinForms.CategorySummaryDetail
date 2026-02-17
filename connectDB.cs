using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;
namespace WinForms.CategorySummaryDetail
{
    internal class connectDB
    {
        public static SqlConnection ConnectNorthwind()
        {
            string serverName = @".\SQLEXPRESS";
            string databaseName = "Northwind";

            string connectionString
                = string.Format("data source={0};initial catalog={1};"
                + "integrated security=True;Encrypt=False"
                , serverName, databaseName);
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
