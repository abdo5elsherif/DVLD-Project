using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
   public class clsUser
    {
        
    
        public enum enMode { AddNew = 0, Update = 1 };
        private enMode _Mode = enMode.Update;

        public string UserName { get; set; }
        public string Password { get; set; }
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public bool IsActive { get; set; }

        public clsPerson PersonInfo;
      
        public clsUser()
        {
            this.UserID = -1;
            _Mode = enMode.AddNew;
        }

        private clsUser(int UserID, string UserName, string Password, bool IsActive, int PersonID)
        {
            this.UserID = UserID;
            this.UserName = UserName;
            this.IsActive = IsActive;
            this.Password = Password;
            this.PersonID = PersonID;
            this.PersonInfo = clsPerson.Find(PersonID);
           
            _Mode = enMode.Update;
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUserData.AddNewUser(this.UserName, this.Password, this.IsActive, this.PersonID);
            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUserData.UpdateUser(this.UserID, this.UserName, this.Password, this.IsActive, this.PersonID);

        }

        public static clsUser Find(int UserID)
        {
            string UserName = ""; string Password = ""; bool IsActive = false; int PersonID = -1;
           

            bool IsFound = clsUserData.GetUserInfoByID(UserID, ref UserName, ref Password, ref IsActive, ref PersonID);

            if (IsFound)
            {
                return new clsUser(UserID, UserName, Password, IsActive, PersonID);
            }
            else
                return null;

        }
        public static clsUser Find(string UserName)
        {
            int UserID = -1;  string Password = ""; bool IsActive = false; int PersonID = -1;

            bool IsFound = clsUserData.GetUserInfoByUserName(ref UserID, UserName, ref Password, ref IsActive, ref PersonID);

            if (IsFound)
            {
                return new clsUser(UserID, UserName, Password, IsActive, PersonID);
            }
            else
                return null;

        }
        public static clsUser FindByPersonID(int PersonID)
        {
            int UserID = -1;
            string UserName = "", Password = "";
            bool IsActive = false;

            bool IsFound = clsUserData.GetUserInfoByPersonID
                                (PersonID, ref UserID, ref UserName, ref Password, ref IsActive);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, UserName,Password, IsActive, PersonID);
            else
                return null;
        }
        public static clsUser FindByUsernameAndPassword(string UserName, string Password)
        {
            int UserID = -1;
            int PersonID = -1;

            bool IsActive = false;

            bool IsFound = clsUserData.GetUserInfoByUsernameAndPassword
                                (UserName, Password, ref UserID, ref PersonID, ref IsActive);

            if (IsFound)
                //we return new object of that User with the right data
                return new clsUser(UserID, UserName, Password, IsActive, PersonID);
            else
                return null;
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        _Mode = enMode.Update;
                        return true;

                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateUser();
            }
            return false;
        }

        public static bool Delete(int UserID)
        {
            return clsUserData.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return clsUserData.GetAllUsers();
        }

        public static bool IsExist(int UserID)
        {
            return clsUserData.IsUserExist(UserID);
        }

        public static bool IsExist(string UserName)
        {
            return clsUserData.IsUserExist(UserName);
        }

        public static bool isUserExistForPersonID(int PersonID)
        {
            return clsUserData.IsUserExistForPersonID(PersonID);
        }

    }

}
