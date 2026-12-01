using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DAL
{
    public class clsPeople_DAL
    {
        public static DataTable GetAllPeopleInfo()
        {
            string query = @"SELECT  People.PersonID, People.NationalNo, People.FirstName,
                 People.SecondName, People.ThirdName, People.LastName, People.DateOfBirth,
                 case when Gendor=0 then 'Male' else 'Female' End as Gendor
                 
                 , People.Address, People.Phone, People.Email, People.ImagePath,
                 Countries.CountryName as Nationality From
                 Countries INNER JOIN People ON Countries.CountryID = People.NationalityCountryID
                 Order by People.PersonID;";

            DataTable dtPeople = new DataTable();

            using (SqlConnection connection = new SqlConnection(clsSettings_DAL.ConnectionString)) 

            using (SqlCommand command = new SqlCommand(query, connection))
            {
                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader()) 

                    if (reader.HasRows)
                    {
                        dtPeople.Load(reader);
                    }
                    
                }
                catch(Exception)
                {
                   
                }
            
            }
            


            return dtPeople;
        }

        public static bool GetPersonInfoByID(int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName
            , ref string ThirdName, ref string LastName, ref DateTime DateOfBirth, ref bool Gendor, ref string Phone
            , ref string Email, ref string Address, ref string CountryName, ref string ImagePath)
        {
            bool isFound = false;

            string query = @"SELECT  People.PersonID, People.NationalNo, People.FirstName, 
                        People.SecondName, People.ThirdName, People.LastName, People.DateOfBirth,
                        People.Gendor, People.Address, People.Phone, People.Email, Countries.CountryName,
                        People.ImagePath
                        FROM People INNER JOIN
                        Countries ON People.NationalityCountryID = Countries.CountryID
                        Where People.PersonID=@PersonID;";


            using (SqlConnection connection = new SqlConnection(clsSettings_DAL.ConnectionString))
            using (SqlCommand command = new SqlCommand(query,connection))
            {
                command.Parameters.AddWithValue("@PersonID", PersonID);
                try
                {
                    connection.Open();

                    using(SqlDataReader reader = command.ExecuteReader())
                    {
                        
                        if (reader.Read())
                        {
                            isFound = true;


                            NationalNo = (string)reader["NationalNo"];
                            FirstName = (string)reader["FirstName"];
                            SecondName = (string)reader["SecondName"];
                           
                            if (reader["ThirdName"] != DBNull.Value)
                            { ThirdName = (string)reader["ThirdName"]; }
                            else
                            { ThirdName = String.Empty; }

                            LastName = (string)reader["LastName"];
                            DateOfBirth = (DateTime)reader["DateOfBirth"];
                            Gendor = (bool)reader["Gendor"];
                            Address = (string)reader["Address"];
                            Phone = (string)reader["Phone"];
                            CountryName = (string)reader["CountryName"];

                            if (reader["Email"] != DBNull.Value)
                                { Email = (string)reader["Email"]; }
                            else
                                { Email = String.Empty; }

                            if (reader["ImagePath"] != DBNull.Value)
                                { ImagePath = (string)reader["ImagePath"]; }
                            else
                                { ImagePath = String.Empty; }

                            
                        }
                    }

                }
                catch
                {
                    isFound = false;
                   
                }



            }

            return isFound;

        }

        public static int AddNewPerson(string NationalNo, string FirstName, string SecondName
            , string ThirdName, string LastName, DateTime DateOfBirth, bool Gendor, string Phone
            , string Email, string Address, string CountryName, string ImagePath)
        {
            int PersonID = -1;

            string query = @"INSERT INTO [dbo].[People]
           ([NationalNo]
           ,[FirstName]
           ,[SecondName]
           ,[ThirdName]
           ,[LastName]
           ,[DateOfBirth]
           ,[Gendor]
           ,[Address]
           ,[Phone]
           ,[Email]
           ,[NationalityCountryID]
           ,[ImagePath])
     VALUES
           (@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,
           @DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath)
            Select SCOPE_IDENTITY()";


            using (SqlConnection connection = new SqlConnection(clsSettings_DAL.ConnectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@NationalNo", NationalNo);
                command.Parameters.AddWithValue("@FirstName", FirstName);
                command.Parameters.AddWithValue("@SecondName", SecondName);
               
                if (!String.IsNullOrEmpty(ThirdName))
                { command.Parameters.AddWithValue("@ThirdName", ThirdName); }
                else
                { command.Parameters.AddWithValue("@ThirdName", DBNull.Value); }

                command.Parameters.AddWithValue("@LastName", LastName);
                command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
                command.Parameters.AddWithValue("@Gendor", Gendor);
                command.Parameters.AddWithValue("@Address", Address);
                command.Parameters.AddWithValue("@Phone", Phone);
                
                if (!String.IsNullOrEmpty(Email))
                { command.Parameters.AddWithValue("@Email", Email); }
                else
                { command.Parameters.AddWithValue("@Email", DBNull.Value); }

                command.Parameters.AddWithValue
                    ("@NationalityCountryID",clsCountries_DAL.GetCountryIDByName(CountryName));

                

                if (!String.IsNullOrEmpty(ImagePath))
                { command.Parameters.AddWithValue("@ImagePath", ImagePath); }
                else
                { command.Parameters.AddWithValue("@ImagePath", DBNull.Value); }



                try
                {
                    connection.Open();

                    object result = command.ExecuteScalar();


                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        PersonID = insertedID;
                    }

                }
                catch
                {
                 

                }

                return PersonID;

            }


        }
    }
}
