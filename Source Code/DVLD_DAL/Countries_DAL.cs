using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DAL
{
    public class clsCountries_DAL
    {

        public static DataTable GetAllCountries()
        {
            DataTable dtCountries = new DataTable();

            string query = @"Select * from Countries Order by Countries.CountryName asc";


            using (SqlConnection connection = new SqlConnection(clsSettings_DAL.ConnectionString))

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())

                        if (reader.HasRows)
                        {
                            dtCountries.Load(reader);
                        }

                }
                catch (Exception)
                {

                }

            }
            return dtCountries;
        }


        public static int GetCountryIDByName(string CountryName)
        {
            string query = @"Select Countries.CountryID from Countries 
                            Where Countries.CountryName=@CountryName";

            int CountryID = -1;
            using (SqlConnection connection = new SqlConnection(clsSettings_DAL.ConnectionString))

            using (SqlCommand command = new SqlCommand(query, connection))
            {

                command.Parameters.AddWithValue("@CountryName", CountryName);
                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();

                    if(result != null && int.TryParse(result.ToString(),out int ID))
                    {
                        CountryID = ID;
                    }

                }
                catch (Exception)
                {

                }
                return CountryID;
            }
        }
    }
}
