using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccess;

namespace DVLD_Buisness
{
    public class clsPerson
    {
        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.AddNew;

        public string NationalNumber { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public string FullName
        {
            get { return FirstName + " " + SecondName + " " + ThirdName + " " + LastName; }

        }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        //public int CountryID { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string ImagePath { get; set; }
        public byte Gender { get; set; }
        public int NationalityCountryID { get; set; }
        public int PersonID { get; set; }

        public clsCountry CountryInfo;

        public clsPerson()
        {
            this.PersonID = -1;
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";

            _Mode = enMode.AddNew;
        }

        private clsPerson(int PersonID, string NationalNumber, string FirstName, string SecondName, string ThirdName,
             string LastName, DateTime DateOfBirth, byte Gender, string Address, string Email, string Phone,
             string ImagePath, int NationaltyCountryID)
        {
            this.PersonID = PersonID;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.NationalNumber = NationalNumber;
            this.DateOfBirth = DateOfBirth;
            this.Gender = Gender;
            this.Address = Address;
            this.Email = Email;
            this.Phone = Phone;
            this.ImagePath = ImagePath;
            this.NationalityCountryID = NationaltyCountryID;
            this.CountryInfo = clsCountry.Find(NationaltyCountryID);
            _Mode = enMode.Update;
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPersonData.AddNewPerson(this.NationalNumber, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth, this.Gender,
                this.Address, this.Email, this.Phone, this.ImagePath, this.NationalityCountryID);
            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPersonData.UpdatePerson(this.PersonID, this.NationalNumber, this.FirstName, this.SecondName, this.ThirdName, this.LastName,
                this.DateOfBirth, this.Gender, this.Address, this.Email, this.Phone, this.ImagePath, this.NationalityCountryID);

        }

        public static clsPerson Find(int PersonID)
        {
            string NationalNumber = ""; string FirstName = ""; string SecondName = ""; string ThirdName = "";
            string LastName = ""; DateTime DateOfBirth = DateTime.Now; byte Gender = 0; string Address = ""; string Email = ""; string Phone = "";
            string ImagePath = ""; int NationaltyCountryID = -1;

            bool IsFound = clsPersonData.GetPersonInfoByID(PersonID, ref NationalNumber, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender
                , ref Address, ref Email, ref Phone, ref ImagePath, ref NationaltyCountryID);

            if (IsFound)
            {
                return new clsPerson(PersonID, NationalNumber, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Email,
                    Phone, ImagePath, NationaltyCountryID);
            }
            else
                return null;

        }

        public static clsPerson Find(string NationalNo)
        {
            int PersonID = -1; string FirstName = ""; string SecondName = ""; string ThirdName = "";
            string LastName = ""; DateTime DateOfBirth = DateTime.Now; byte Gender = 0; string Address = ""; string Email = ""; string Phone = "";
            string ImagePath = ""; int NationaltyCountryID = -1;

            bool IsFound = clsPersonData.GetPersonInfoByNationalNO(ref PersonID, NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth, ref Gender
                , ref Address, ref Email, ref Phone, ref ImagePath, ref NationaltyCountryID);

            if (IsFound)
            {
                return new clsPerson(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gender, Address, Email,
                    Phone, ImagePath, NationaltyCountryID);
            }
            else
                return null;

        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        _Mode = enMode.Update;
                        return true;

                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:

                    return _UpdatePerson();
            }
            return false;
        }

        public static bool Delete(int PersonID)
        {
            return clsPersonData.DeletePerson(PersonID);
        }

        public static DataTable GetAllPeople()
        {
            return clsPersonData.GetAllPeople();
        }

        public static bool IsExist(int PersonID)
        {
            return clsPersonData.IsPersonExist(PersonID);
        }

        public static bool IsExist(string NationalNo)
        {
            return clsPersonData.IsPersonExist(NationalNo);
        }


    }
}
