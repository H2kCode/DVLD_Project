using DVLD_DAL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BLL
{
    public class clsPeople_BLL
    {
        private readonly enMode mode;

        public enum enGendor:byte { Male=0,Female=1 }

        private enum enMode:byte { AddMode,UpdateMode}
        public int PersonID { get; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public enGendor Gendor { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string CountryName { get; set; }
        public string ImagePath { get; set; }

        private enMode _Mode { get;}
        public clsPeople_BLL()
        {
            PersonID = -1;
            NationalNo = String.Empty;
            FirstName = String.Empty;
            SecondName = String.Empty;
            ThirdName = String.Empty;
            LastName = String.Empty;
            DateOfBirth = DateTime.Now;
            Gendor = enGendor.Male;
            Phone = String.Empty;
            Email = String.Empty;
            Address = String.Empty;
            CountryName = String.Empty;
            ImagePath = String.Empty;
            _Mode = enMode.AddMode;
        }

        private clsPeople_BLL(int PersonID, string NationalNo, string FirstName, string SecondName
            , string ThirdName, string LastName, DateTime DateOfBirth, enGendor Gendor, string Phone
            , string Gmail, string Address, string CountryName, string ImagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Phone = Phone;
            this.Email = Gmail;
            this.Address = Address;
            this.CountryName = CountryName;
            this.ImagePath = ImagePath;
            this._Mode = enMode.AddMode;
        }


        public static DataTable GetAllPeopleInfo()
        {
            return clsPeople_DAL.GetAllPeopleInfo();
        }
    }
}
