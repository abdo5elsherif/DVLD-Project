using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
   public class clsApplicationTypesData
    {
        public static bool GetApplicationTypeInfoByID(int ApplicationTypeID,
           ref string ApplicationTypeTitle, ref float ApplicationFees)
        {
            bool IsFound = false;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from ApplicationTypes WHERE ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();
                if(reader.Read())
                {
                    IsFound = true;

                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    ApplicationFees = Convert.ToSingle(reader["ApplicationFees"]);
                }
                else
                    IsFound = false;

                reader.Close();
            }
            catch(Exception ex)
            {
                IsFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                Connection.Close();
            }
            return IsFound;

        }

        public static DataTable GetAllApplicationTypes()
        {
            DataTable dt_AllApplicationTypes = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from ApplicationTypes order by ApplicationTypeTitle";

            SqlCommand Command = new SqlCommand(query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader result = Command.ExecuteReader();

                if (result.HasRows)
                {
                    dt_AllApplicationTypes.Load(result);
                    result.Close();
                }
            }
            catch(Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                Connection.Close();
            }
            return dt_AllApplicationTypes;
        }

        public static bool UpdateApplicationType(int ApplicationTypeID, string Title, float Fees)
        {
            int rowsAffected = 0;
            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"update ApplicationTypes 
                          set ApplicationTypeTitle = @Title,
                                ApplicationFees = @Fees
                            where ApplicationTypeID = @ApplicationTypeID";

            SqlCommand Command = new SqlCommand(query, Connection);

            Command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            Command.Parameters.AddWithValue("@Fees", Fees);
            Command.Parameters.AddWithValue("@Title", Title);

            try
            {
                Connection.Open();
                rowsAffected  = Command.ExecuteNonQuery();
               
            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }
            finally
            {
                Connection.Close();
            }
            return (rowsAffected > 0);
        }

    }
}
