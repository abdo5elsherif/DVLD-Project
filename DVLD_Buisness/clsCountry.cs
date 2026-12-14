using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
    public class clsCountry
    {


        public enum enMode { AddNew = 0, Update = 1 };
        public enMode _Mode = enMode.Update;

        public int CountryID { get; set; }
        public string CountryName { get; set; }
      

        public clsCountry()
        {
            this.CountryID = -1;
            _Mode = enMode.AddNew;
        }

        private clsCountry(int CountryID, string CountryName)
        {
            this.CountryID = CountryID;
            this.CountryName = CountryName;

            _Mode = enMode.Update;
        }

        private bool _AddNewCountry()
        {
            this.CountryID = clsCountryData.AddNewCountry(this.CountryName);
            return (this.CountryID != -1);
        }

        private bool _UpdateCountry()
        {
            return clsCountryData.UpdateCountry(this.CountryID, this.CountryName);

        }

        public static clsCountry Find(int CountryID)
        {
            string CountryName = "";


            bool IsFound = clsCountryData.GetCountryInfoByID(CountryID, ref CountryName);

            if (IsFound)
            {
                return new clsCountry(CountryID, CountryName);
            }
            else
                return null;

        }

        public static clsCountry Find(string CountryName)
        {
            int CountryID = -1; 

            bool IsFound = clsCountryData.GetCountryInfoByCountryName(ref CountryID, CountryName);

            if (IsFound)
            {
                return new clsCountry(CountryID, CountryName);
            }
            else
                return null;

        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCountry())
                    {
                        _Mode = enMode.Update;
                        return true;

                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateCountry();
            }
            return false;
        }

        public static bool Delete(int CountryID)
        {
            return clsCountryData.DeleteCountry(CountryID);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountryData.GetAllCountries();
        }

        public static bool IsExist(int CountryID)
        {
            return clsCountryData.IsCountryExist(CountryID);
        }

        public static bool IsExist(string CountryName)
        {
            return clsCountryData.IsCountryExist(CountryName);
        }


    }
}

