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
    public class clsPersonData
    {

        public static bool GetPersonInfoByID(int PersonID, ref string NationalNumber, ref string FirstName, ref string SecondName, ref string ThirdName,
           ref string LastName, ref DateTime DateOfBirth, ref byte Gender, ref string Address, ref string Email, ref string Phone,
           ref string ImagePath, ref int NationaltyCountryID)
        {
            bool isFound = false;


            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {
                    string query = @"select * from People
                                 where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID); 

                        connection.Open();

                        using (SqlDataReader Reder = command.ExecuteReader())
                        {
                            if (Reder.Read())
                            {
                                isFound = true;

                                NationalNumber = (string)Reder["NationalNo"];
                                FirstName = (string)Reder["FirstName"];
                                SecondName = (string)Reder["SecondName"];
                                LastName = (string)Reder["LastName"];
                                DateOfBirth = (DateTime)Reder["DateOfBirth"];
                                Gender = (byte)Reder["Gendor"];
                                Address = (string)Reder["Address"];
                                Phone = (string)Reder["Phone"];
                                NationaltyCountryID = (int)Reder["NationalityCountryID"];

                                if (Reder["Email"] != DBNull.Value)
                                    Email = (string)Reder["Email"];
                                else
                                    Email = "";

                                if (Reder["ThirdName"] != DBNull.Value)
                                    ThirdName = (string)Reder["ThirdName"];
                                else
                                    ThirdName = "";

                                if (Reder["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)Reder["ImagePath"];
                                else
                                    ImagePath = "";



                            }
                            else
                            {
                                isFound = false;
                            }
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                //  Console.WriteLine("Error: " + ex.Message);
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                isFound = false;
            }
           

            return isFound;
        }
        public static bool GetPersonInfoByNationalNO(ref int PersonID,  string NationalNumber, ref string FirstName, ref string SecondName, ref string ThirdName,
            ref string LastName, ref DateTime DateOfBirth, ref byte Gender, ref string Address, ref string Email, ref string Phone,
            ref string ImagePath, ref int NationaltyCountryID)
        {
            bool isFound = false;

            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {
                    string query = @"select * from People
                               where NationalNo = @NationalNumber";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNumber", NationalNumber);



                        connection.Open();

                        using (SqlDataReader Reder = command.ExecuteReader())
                        {

                            if (Reder.Read())
                            {
                                isFound = true;

                                // NationalNumber = (string)Reder["NationalNumber"];
                                PersonID = (int)Reder["PersonID"];
                                FirstName = (string)Reder["FirstName"];
                                SecondName = (string)Reder["SecondName"];
                                LastName = (string)Reder["LastName"];
                                DateOfBirth = (DateTime)Reder["DateOfBirth"];
                                Gender = (byte)Reder["Gendor"];
                                Address = (string)Reder["Address"];
                                Phone = (string)Reder["Phone"];
                                NationaltyCountryID = (int)Reder["NationalityCountryID"];

                                if (Reder["Email"] != DBNull.Value)
                                    Email = (string)Reder["Email"];
                                else
                                    Email = "";

                                if (Reder["ThirdName"] != DBNull.Value)
                                    ThirdName = (string)Reder["ThirdName"];
                                else
                                    ThirdName = "";

                                if (Reder["ImagePath"] != DBNull.Value)
                                    ImagePath = (string)Reder["ImagePath"];
                                else
                                    ImagePath = "";
                            }
                            else
                            {
                                isFound = false;
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                isFound = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
           


            return isFound;
        }

        public static int AddNewPerson(string NationalNumber, string FirstName, string SecondName, string ThirdName,
           string LastName, DateTime DateOfBirth, byte Gender, string Address, string Email, string Phone,
           string ImagePath, int NationaltyCountryID)
        {
            int PersonID = -1;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {

                    string query = @"insert into People (FirstName, SecondName, ThirdName,LastName,NationalNo,
                                                   DateOfBirth,Gendor,Address,Phone, Email, NationalityCountryID,ImagePath)
                               values(@FirstName , @SecondName , @ThirdName , @LastName,@NationalNumber,@DateOfBirth , @Gender,@Address,@Phone,@Email
                                         ,@NationaltyCountryID ,@ImagePath);
                                           select SCOPE_IDENTITY();";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        if (ThirdName != "" && ThirdName != null)
                            command.Parameters.AddWithValue("@ThirdName", ThirdName);
                        else
                            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);

                        if (Email != "" && Email != null)
                            command.Parameters.AddWithValue("@Email", Email);
                        else
                            command.Parameters.AddWithValue("@Email", System.DBNull.Value);

                        if (ImagePath != "" && ImagePath != null)
                            command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        else
                            command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);

                        command.Parameters.AddWithValue("@FirstName", FirstName);
                        command.Parameters.AddWithValue("@SecondName", SecondName);
                        command.Parameters.AddWithValue("@LastName", LastName);
                        command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        command.Parameters.AddWithValue("@Gender", Gender);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@NationalNumber", NationalNumber);
                        command.Parameters.AddWithValue("@Phone", Phone);
                        command.Parameters.AddWithValue("@NationaltyCountryID", NationaltyCountryID);


                        connection.Open();

                        object Result = command.ExecuteScalar();

                        if (Result != null && int.TryParse(Result.ToString(), out int ID))
                        {
                            PersonID = ID;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Console.WriteLine("Error: " + ex.Message);
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }
            
            return PersonID;
        
        }

        public static bool UpdatePerson(int PersonID,string NationalNumber, string FirstName, string SecondName, string ThirdName,
             string LastName, DateTime DateOfBirth, byte Gendor, string Address, string Email, string Phone,
             string ImagePath, int NationalityCountryID)
        {
            int RowAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {

                    string query = @"Update  People  
                            set FirstName = @FirstName,
                                SecondName = @SecondName,
                                ThirdName = @ThirdName,
                                LastName = @LastName, 
                                NationalNo = @NationalNo,
                                DateOfBirth = @DateOfBirth,
                                Gendor=@Gendor,
                                Address = @Address,  
                                Phone = @Phone,
                                Email = @Email, 
                                NationalityCountryID = @NationalityCountryID,
                                ImagePath =@ImagePath
                                where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);
                        command.Parameters.AddWithValue("@FirstName", FirstName);
                        command.Parameters.AddWithValue("@SecondName", SecondName);

                        if (ThirdName != "" && ThirdName != null)
                            command.Parameters.AddWithValue("@ThirdName", ThirdName);
                        else
                            command.Parameters.AddWithValue("@ThirdName", System.DBNull.Value);


                        command.Parameters.AddWithValue("@LastName", LastName);
                        command.Parameters.AddWithValue("@NationalNo", NationalNumber);
                        command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                        command.Parameters.AddWithValue("@Gendor", Gendor);
                        command.Parameters.AddWithValue("@Address", Address);
                        command.Parameters.AddWithValue("@Phone", Phone);

                        if (Email != "" && Email != null)
                            command.Parameters.AddWithValue("@Email", Email);
                        else
                            command.Parameters.AddWithValue("@Email", System.DBNull.Value);

                        command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

                        if (ImagePath != "" && ImagePath != null)
                            command.Parameters.AddWithValue("@ImagePath", ImagePath);
                        else
                            command.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);



                        connection.Open();

                        RowAffected = command.ExecuteNonQuery();
                    }

                }

            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }
           
            return (RowAffected > 0);

        }

        public static bool DeletePerson(int PersonID)
        {
            int RowAffected = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {



                    string query = @"Delete from People
                             Where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);


                        connection.Open();

                        RowAffected = command.ExecuteNonQuery();
                    }
                }

            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
                return false;
            }
            return (RowAffected > 0);
        }
        
        public static DataTable GetAllPeople()
        {
            DataTable People = new DataTable();
            try
            {

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {

                    string query = @"SELECT People.PersonID, People.NationalNo,
              People.FirstName, People.SecondName, People.ThirdName, People.LastName,
			  People.DateOfBirth, People.Gendor,  
				  CASE
                  WHEN People.Gendor = 1 THEN 'Male'

                  ELSE 'Female'

                  END as GendorCaption ,
			  People.Address, People.Phone, People.Email, 
              People.NationalityCountryID, Countries.CountryName, People.ImagePath
              FROM            People INNER JOIN
                         Countries ON People.NationalityCountryID = Countries.CountryID
                ORDER BY People.FirstName";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {

                        connection.Open();

                        using (SqlDataReader result = command.ExecuteReader())
                        {
                            if (result.HasRows)
                            {
                                People.Load(result);
                                result.Close();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }

            return People;

        }

        public static bool IsPersonExist(int PersonID)
        {
            bool IsExist = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {

                    string query = @"select result = 'y' from People
                             where PersonID = @PersonID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PersonID", PersonID);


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
                }
            }
            catch (Exception ex)
            {
                IsExist = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }

            return IsExist;
        }

        public static bool IsPersonExist(string NationalNo)
        {
            bool IsExist = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.connectionStringContactsDB))
                {

                    string query = @"select result = 'y' from People
                             where NationalNo = @NationalNumber";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@NationalNumber", NationalNo);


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
                }
            }
            catch (Exception ex)
            {
                IsExist = false;
                clsEventViewer.LogExepction(ex.Message, EventLogEntryType.Error);
            }

            return IsExist;
        }

    }

}
