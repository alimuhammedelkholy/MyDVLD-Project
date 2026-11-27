using Ali_DVLD_DataAccess;
using Ali_DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ali_DVLD_DataAccess
{
    public class clsCountryData
    {
        public static bool GetCountryInfoByID(int CountryID,ref string CountryName)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Select * From Countries Where CountryID = @CountryID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isfound = true;
                    CountryName = (string)reader["CountryName"];
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }
        public static bool GetCountryInfoByName(string CountryName, ref int CountryID)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = "SELECT * FROM Countries WHERE CountryName = @CountryName";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isfound = true;
                    CountryID = (int)reader["CountryID"];
                }
                reader.Close();
            }
            catch (SqlException ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }
        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Select * From Countries;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return dt;
        }
    }
}
