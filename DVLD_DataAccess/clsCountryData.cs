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
    public class clsCountryData
    {

        public static bool GetCountryInfoByID(int CountryID, ref string CountryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from Countries
                               where CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                SqlDataReader Reder = command.ExecuteReader();

                if (Reder.Read())
                {
                    isFound = true;

                    CountryName = (string)Reder["CountryName"];

                }
                else
                {
                    isFound = false;
                }
                Reder.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }


            return isFound;
        }

        public static bool GetCountryInfoByCountryName(ref int CountryID, string CountryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from Countries
                               where CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                SqlDataReader Reder = command.ExecuteReader();

                if (Reder.Read())
                {
                    isFound = true;


                    CountryID = (int)Reder["CountryID"];

                }
                else
                {
                    isFound = false;
                }
                Reder.Close();
            }
            catch (Exception ex)
            {
                isFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }


            return isFound;
        }

        public static int AddNewCountry(string CountryName)
        {
            int CountryID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"insert into Countries
                               values(@CountryName )
                                           select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);


            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    CountryID = ID;
                }

            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }
            return CountryID;

        }

        public static bool UpdateCountry(int CountryID, string CountryName)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @" UPDATE Countries
                                SET 
                                   CountryName =  @CountryName 
                              WHERE CountryID =  @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);
            command.Parameters.AddWithValue("@CountryName", CountryName);


            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (RowAffected > 0);

        }

        public static bool DeleteCountry(int CountryID)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"Delete from Countries
                             Where CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (RowAffected > 0);
        }

        public static DataTable GetAllCountries()
        {
            DataTable Countrys = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from Countries";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader result = command.ExecuteReader();

                if (result.HasRows)
                {
                    Countrys.Load(result);
                    result.Close();
                }

            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }
            return Countrys;

        }

        public static bool IsCountryExist(int CountryID)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select result = 'y' from Countries
                             where CountryID = @CountryID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryID", CountryID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsExist = true;
                }
                else
                {
                    IsExist = false;
                }
            }
            catch (Exception ex)
            {
                IsExist = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }


            return IsExist;
        }

        public static bool IsCountryExist(string CountryName)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select result = 'y' from Countries
                             where CountryName = @CountryName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    IsExist = true;
                }
                else
                {
                    IsExist = false;
                }
            }
            catch (Exception ex)
            {
                IsExist = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }


            return IsExist;
        }

    }
}

