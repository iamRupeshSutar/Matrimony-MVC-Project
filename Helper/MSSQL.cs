using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Web;

namespace GSTSMSHelper
{
    public class MSSQL
    {
        static string connectionString = ConfigurationManager.ConnectionStrings["Ansh"].ConnectionString;

        //***************************************************************************************
        // EXECUTE STORED PROCEDURE AND GET RESULT IN DATA SET
        // SPName - STORED PROCEDURE NAME
        // DICTIONARY FIRST PARAMERET IS FILED NAME IN DATABASE AND ANOTHER PARAMETER IS VALUE
        //****************************************************************************************

        public async Task<DataSet> ExecuteStoreProcedureReturnDS( Dictionary<string, object> InPara)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand();
                cmd.Parameters.Clear();
                cmd.CommandText = "AnshVivahUser";
                cmd.Connection = con;
                cmd.CommandTimeout = 60;
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (KeyValuePair<string, object> para in InPara)
                {
                    cmd.Parameters.AddWithValue(para.Key, para.Value);
                }
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd;
                await Task.Run(() => da.Fill(ds));
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return ds;
        }

        //****************************************************************************************
        // EXECUTE STORED PROCEDURE AND RETURN dr
        //****************************************************************************************

        public async Task<SqlDataReader> ExecuteStoreProcedureReturnDataReader( Dictionary<string, object> InPara)
        {
            SqlDataReader dr = null;
            try
            {
                SqlConnection con = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand();
                cmd.Parameters.Clear();
                cmd.CommandText = "AnshVivahUser";
                cmd.Connection = con;
                cmd.CommandTimeout = 60;
                cmd.CommandType = System.Data.CommandType.StoredProcedure;

                foreach (KeyValuePair<string, object> para in InPara)
                {
                    cmd.Parameters.AddWithValue(para.Key, para.Value);
                }

                await con.OpenAsync();
                dr = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return dr;
        }


        //****************************************************************************************
        // EXECUTE STORED PROCEDURE AND RETURN OBJECT
        //****************************************************************************************
        public async Task<Object> ExecuteStoreProcedureReturnObj( Dictionary<string, object> InPara)
        {
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand();
            cmd.Parameters.Clear();
            cmd.CommandText = "AnshVivahUser";
            cmd.Connection = con;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;

            foreach (KeyValuePair<string, object> para in InPara)
            {
                cmd.Parameters.AddWithValue(para.Key, para.Value);
            }

            Object Obj = new Object();
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            Obj = await cmd.ExecuteScalarAsync();
            con.Close();
            return Obj;
        }

        //****************************************************************************************
        // EXECUTE STORED PROCEDURE AND RETURN NOTHING
        //****************************************************************************************
   
        public DataSet ExecuteQueryReturnDs(string sqlQuery, Dictionary<string, object> parameters)
        {
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                using (SqlCommand cmd = new SqlCommand(sqlQuery, con))
                {
                    cmd.CommandTimeout = 60;
                    cmd.CommandType = CommandType.Text;

                    foreach (KeyValuePair<string, object> para in parameters)
                    {
                        // Assuming that parameters are in the format "@ParameterName"
                        cmd.Parameters.AddWithValue(para.Key, para.Value);
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(ds);
                    }
                }
            }

            return ds;
        }
        public async Task ExecuteNonQuery( Dictionary<string, object> InPara)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Parameters.Clear();
                        cmd.CommandText = "AnshVivahUser";
                        cmd.Connection = con;
                        cmd.CommandTimeout = 60;
                        cmd.CommandType = CommandType.StoredProcedure;

                        foreach (KeyValuePair<string, object> para in InPara)
                        {
                            cmd.Parameters.AddWithValue(para.Key, para.Value);
                        }

                        await con.OpenAsync(); // Open connection asynchronously
                        await cmd.ExecuteNonQueryAsync(); // Execute the stored procedure asynchronously
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex; // You may log the exception instead of rethrowing it
            }
        }

        




    }
}