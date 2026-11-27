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
    public class clsApplicationTypeData
    {
        public static bool GetAllApplicationTypeInfoByID(int ApplicationTypeID, ref string ApplicationTypeTitle,ref float ApplicationFees)
        {
            bool isfound = false;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Select * From ApplicationTypes Where ApplicationTypeID = @ApplicationTypeID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if(reader.Read())
                {
                    isfound = true;

                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = Convert.ToSingle(reader["ApplicationFees"]);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
                isfound = false;
            }
            finally
            {
                connection.Close();
            }
            return isfound;
        }
        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt = new DataTable();
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Select * From ApplicationTypes;";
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
        public static int AddNewApplicationType(string ApplicationTypeTitle,float ApplicationFees)
        {
            int ApplicationTypeID = -1;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Insert Into ApplicationTypes(ApplicationTypetitle,ApplicationFees)
                                     Values (@ApplicationTypetitle,@ApplicationFees);
                                     Select SCOPE_IDENTITY();";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypetitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if(result!=null && int.TryParse(result.ToString(),out int InsertedID))
                {
                    ApplicationTypeID = InsertedID;
                }
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return ApplicationTypeID;
        }
        public static bool UpdateApplicationType(int ApplicationTypeID,string ApplicationTypeTitle,float ApplicationFees)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Update ApplicationTypes  
                            Set ApplicationTypeTitle = @ApplicationTypeTitle,
                                ApplicationFees = @ApplicationFees

                                Where ApplicationTypeID = @ApplicationTypeID";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            command.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            command.Parameters.AddWithValue("@ApplicationFees", ApplicationFees);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
        public static bool DeleteApplicationType(int ApplicationTypeID)
        {
            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Delete ApplicationTypes Where ApplicationTypeID = @ApplicationTypeID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
            }
            finally
            {
                connection.Close();
            }
            return (rowsAffected > 0);
        }
        public static bool IsApplicationTypeExist(int ApplicationTypeID)
        {
            bool isExist = false;
            SqlConnection connection = new SqlConnection(clsConnectionSettings.ConnectionString);
            string query = @"Select Found = 1 From ApplicationTypes Where ApplicationTypeID = @ApplicationTypeID;";
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                isExist = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                clsExceptionHandleErrors.HandlingTheException(ex);
                isExist = false;    
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }
    }
}
