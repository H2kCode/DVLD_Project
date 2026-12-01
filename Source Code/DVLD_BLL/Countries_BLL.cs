using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DVLD_DAL;
namespace DVLD_BLL
{
    public class clsCountries_BLL
    {
        public static DataTable GetAllCountries()
        {
            return clsCountries_DAL.GetAllCountries();
        }

    }
}
