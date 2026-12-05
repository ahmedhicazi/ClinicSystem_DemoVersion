using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Data_Layer
{
    public class clsPersonData
    {

        public static bool IsPersonExistByID(int personID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Persons WHERE PersonID = @personID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID",personID);

                try
                {
                    conn.Open();

                    object Result = cmd.ExecuteScalar();

                    return (Result != null);
                }
                catch { }
            }
               return false;
        }

        public static bool FindPersonByID(int personID,ref string firstName,ref string lastName,
            ref char gender,ref DateTime dateOfBirth,ref string phone,ref string email,ref string address)
        {
            bool isFound = false;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM Persons WHERE PersonID = @personID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@personID", personID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;
                        firstName = (string)reader["FirstName"];
                        lastName = (string)reader["LastName"];
                        gender = Convert.ToChar(reader["Gender"]);
                        dateOfBirth = (DateTime)reader["DateOfBirth"];

                        if (reader["Phone"] != System.DBNull.Value)
                        phone = (string)reader["Phone"];
                        else
                            phone = string.Empty;

                        if (reader["Email"] != System.DBNull.Value)
                        email = (string)reader["Email"];
                        else
                            email = string.Empty;

                        if (reader["Address"] != System.DBNull.Value)
                            address = (string)reader["Address"];
                        else
                            address = string.Empty;
                    }

                    reader.Close();
                }
                catch(Exception ex) { return isFound; }
            }
            return isFound;
        }

        public static int AddNewPerson(string firstName,string lastName,
            char gender,DateTime dateOfBirth,
            string phone, string email, string address)
        {
            int id = -1;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"INSERT INTO [dbo].[Persons]
           ([FirstName]
           ,[LastName]
           ,[Gender]
           ,[DateOfBirth]
           ,[Phone]
           ,[Email]
           ,[Address])
     VALUES
           (@firstName
           ,@lastName
           ,@gender
           ,@dateOfBirth
           ,@phone
           ,@email
           ,@address)
		   SELECT SCOPE_IDENTITY()";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@firstName",firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);

                if(phone != string.Empty)
                cmd.Parameters.AddWithValue("@phone",phone);
                else
                    cmd.Parameters.AddWithValue("@phone", System.DBNull.Value);

                if (email != string.Empty)
                    cmd.Parameters.AddWithValue("@email", email);
                else
                    cmd.Parameters.AddWithValue("@email", System.DBNull.Value);

                if (address != string.Empty)
                    cmd.Parameters.AddWithValue("@address", address);
                else
                    cmd.Parameters.AddWithValue("@address", System.DBNull.Value);

                try
                {
                    conn.Open();

                    object Result = cmd.ExecuteScalar();

                    if (int.TryParse(Result.ToString(), out int insertedID))
                    {
                        id = insertedID;
                    }
                }
                catch (Exception ex) { }
            }
            return id;
        }



        public static bool UpdatePerson(int personID,string firstName, string lastName,
           char gender, DateTime dateOfBirth,
           string phone, string email, string address)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"UPDATE [dbo].[Persons]
   SET [FirstName] = @firstName
      ,[LastName] = @lastName
      ,[Gender] = @gender
      ,[DateOfBirth] = @dateOfBirth
      ,[Phone] = @phone
      ,[Email] = @email
      ,[Address] = @address
 WHERE PersonID = @personID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID", personID);
                cmd.Parameters.AddWithValue("@firstName", firstName);
                cmd.Parameters.AddWithValue("@lastName", lastName);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@dateOfBirth", dateOfBirth);

                if (!string.IsNullOrWhiteSpace(phone))
                    cmd.Parameters.AddWithValue("@phone", phone);
                else
                    cmd.Parameters.AddWithValue("@phone", System.DBNull.Value);

                if (!string.IsNullOrWhiteSpace(email))
                    cmd.Parameters.AddWithValue("@email", email);
                else
                    cmd.Parameters.AddWithValue("@email", System.DBNull.Value);

                if (!string.IsNullOrWhiteSpace(address))
                    cmd.Parameters.AddWithValue("@address", address);
                else
                    cmd.Parameters.AddWithValue("@address", System.DBNull.Value);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                    
                }
                catch (Exception ex) { }
            }
            return (rowsAffected > 0);
        }

        
        public static bool DeletePerson(int personID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"DELETE FROM Persons WHERE PersonID = @personID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID",personID);

                try
                {
                    conn.Open();
                    return (cmd.ExecuteNonQuery() > 0);
                }
                catch (Exception ex) { }
            }
            return false;
        }

        public static bool IsPersonExistInPatients(int personID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Patients WHERE PersonID = @personID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID", personID);

                try
                {
                    conn.Open();

                    object Result = cmd.ExecuteScalar();

                    return (Result != null);
                }
                catch { }
            }
            return false;
        }


        public static bool IsPersonExistInDoctorsByID(int personID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Doctors WHERE PersonID = @personID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID", personID);

                try
                {
                    conn.Open();

                    object Result = cmd.ExecuteScalar();

                    return (Result != null);
                }
                catch { }
            }
            return false;
        }










    }
}
