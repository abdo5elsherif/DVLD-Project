using DVLD_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Buisness
{
   public class clsApplicationTypes
    {
        public int ID { set; get; }
        public string Title { set; get; }
        public float Fees { set; get; }

      

        public clsApplicationTypes(int ID, string ApplicationTypeTitel, float ApplicationTypeFees)

        {
            this.ID = ID;
            this.Title = ApplicationTypeTitel;
            this.Fees = ApplicationTypeFees;
          //  Mode = enMode.Update;
        }
        public static DataTable GetAllApplicationsType()
        {
            return clsApplicationTypesData.GetAllApplicationTypes();
        }

        private bool _UpdateApplicationType()
        {
            //call DataAccess Layer 

            return clsApplicationTypesData.UpdateApplicationType(this.ID, this.Title, this.Fees);
        }

        public static clsApplicationTypes Find(int ID)
        {
            string Title = ""; float Fees = 0;

            if (clsApplicationTypesData.GetApplicationTypeInfoByID((int)ID, ref Title, ref Fees))

                return new clsApplicationTypes(ID, Title, Fees);
            else
                return null;

        }

        public bool Save()
        {
            return _UpdateApplicationType();
        }

    }
}
