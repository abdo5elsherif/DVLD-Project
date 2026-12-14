using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccess
{
    public class clsUserData
    {

        public static bool GetUserInfoByID(int UserID, ref string UserName, ref string Password, ref bool IsActive, ref int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from Users
                               where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                SqlDataReader Reder = command.ExecuteReader();

                if (Reder.Read())
                {
                    isFound = true;

                    UserName = (string)Reder["UserName"];
                    Password = (string)Reder["Password"];
                    IsActive = (bool)Reder["IsActive"];
                    PersonID = (int)Reder["PersonID"];


                }
                else
                {
                    isFound = false;
                }
                Reder.Close();
            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message,EventLogEntryType.Error);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }


            return isFound;
        }

        public static bool GetUserInfoByPersonID(int PersonID, ref int UserID, ref string UserName,
                                                  ref string Password, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = "SELECT * FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;

                    UserID = (int)reader["UserID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                isFound = false;
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetUserInfoByUsernameAndPassword(string UserName, string Password,
                                            ref int UserID, ref int PersonID, ref bool IsActive)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = "SELECT * FROM Users WHERE Username = @Username and Password=@Password;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", UserName);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // The record was found
                    isFound = true;
                    UserID = (int)reader["UserID"];
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    IsActive = (bool)reader["IsActive"];


                }
                else
                {
                    // The record was not found
                    isFound = false;
                }

                reader.Close();


            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);

                isFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool GetUserInfoByUserName(ref int UserID, string UserName, ref string Password, ref bool IsActive, ref int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select * from Users
                               where UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserName", UserName);

            try
            {
                connection.Open();

                SqlDataReader Reder = command.ExecuteReader();

                if (Reder.Read())
                {
                    isFound = true;


                    UserID = (int)Reder["UserID"];
                    Password = (string)Reder["Password"];
                    IsActive = (bool)Reder["IsActive"];
                    PersonID = (int)Reder["PersonID"];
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

        public static int AddNewUser(string UserName, string Password, bool IsActive, int PersonID)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"insert into Users
                               values(@PersonID,@UserName,@Password ,  @IsActive )
                                           select SCOPE_IDENTITY()";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            string HashPassword = clsEventViewer.ComputeHash(Password);
            command.Parameters.AddWithValue("@Password", HashPassword);
            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                object Result = command.ExecuteScalar();

                if (Result != null && int.TryParse(Result.ToString(), out int ID))
                {
                    UserID = ID;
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
            return UserID;

        }

        public static bool UpdateUser(int UserID, string UserName, string Password, bool IsActive, int PersonID)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @" UPDATE Users
                                SET Password = @Password
                                   ,UserName =  @UserName 
                                   ,IsActive = @IsActive 
                                   ,PersonID = @PersonID  
                              WHERE UserID =  @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            string HashPassword = clsEventViewer.ComputeHash(Password);
            command.Parameters.AddWithValue("@Password", HashPassword);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (RowAffected > 0);

        }

        public static bool DeleteUser(int UserID)
        {
            int RowAffected = 0;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"Delete from Users
                             Where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                RowAffected = command.ExecuteNonQuery();



            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (RowAffected > 0);
        }

        public static DataTable GetAllUsers()
        {
            DataTable Users = new DataTable();
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"SELECT  Users.UserID, Users.PersonID,
                            FullName = People.FirstName + ' ' + People.SecondName + ' ' + ISNULL( People.ThirdName,'') +' ' + People.LastName,
                             Users.UserName, Users.IsActive
                             FROM  Users INNER JOIN
                                    People ON Users.PersonID = People.PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                SqlDataReader result = command.ExecuteReader();

                if (result.HasRows)
                {
                    Users.Load(result);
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
            return Users;

        }

        public static bool IsUserExist(int UserID)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select result = 'y' from Users
                             where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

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

        public static bool IsUserExist(string UserName)
        {
            bool IsExist = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"select result = 'y' from Users
                             where UserName = @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);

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

        public static bool IsUserExistForPersonID(int PersonID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = "SELECT Found=1 FROM Users WHERE PersonID = @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                isFound = reader.HasRows;

                reader.Close();
            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                isFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                connection.Close();
            }

            return isFound;
        }

        public static bool ChangePassword(int UserID, string NewPassword)
        {

            int rowsAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB);

            string query = @"Update  Users  
                            set Password = @Password
                            where UserID = @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            command.Parameters.AddWithValue("@Password", NewPassword);

            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {
                //Console.WriteLine("Error: " + ex.Message);
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }

            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

    }

}
