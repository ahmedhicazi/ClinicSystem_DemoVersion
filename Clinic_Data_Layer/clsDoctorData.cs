using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Data_Layer
{
    public static class clsDoctorData
    {
        public static bool IsDoctorExistByID(int doctorID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Doctors WHERE DoctorID = @doctorID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@doctorID", doctorID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null);

                }
                catch (Exception ex) { }
            }
            return false;
        }

        public static int GetPersonIDByDoctorID(int doctorID)
        {
            int id = -1;
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT PersonID FROM Doctors WHERE DoctorID = @doctorID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@doctorID", doctorID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    int.TryParse(result.ToString(), out id);
                }
                catch { }
            }
            return id;
        }

        public static bool FindDoctorByID(int doctorID,ref int personID,ref string firstName,ref string lastName,ref char gender,
            ref DateTime dateOfBirth,ref string phone,ref string email,ref string address,ref string specialization)
        {
            bool isFound = false;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwDoctors WHERE DoctorID = @doctorID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@doctorID",doctorID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if(reader.Read())
                    {
                        isFound = true;
                        personID = (int)reader["PersonID"];
                        firstName = (string)reader["FirstName"];
                        lastName = (string)reader["LastName"];
                        gender = Convert.ToChar(reader["Gender"]);
                        dateOfBirth = (DateTime)reader["DateOfBirth"];
                        specialization = (string)reader["Specialization"];

                        if (reader["Phone"] != System.DBNull.Value)
                            phone = (string)reader["Phone"];
                        else
                            phone = "";

                        if (reader["Email"] != System.DBNull.Value)
                            email = (string)reader["Email"];
                        else
                            email = "";

                        if (reader["Address"] != System.DBNull.Value)
                            address = (string)reader["Address"];
                        else
                            address = "";

                      
                       
                    }
                    reader.Close();
                }
                catch (Exception ex)
                { return isFound; }
            }
            return isFound;
        }

        public static int AddNewDoctor(int personID,string specialization)
        {

            int newID = -1;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"INSERT INTO Doctors (PersonID,Specialization) Values (@personID,@specialization)
                                 SELECT SCOPE_IDENTITY()";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID", personID);
                cmd.Parameters.AddWithValue("@specialization",specialization);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    newID = Convert.ToInt32(result);
                }
                catch (Exception ex) { }
            }
            return newID;
        }

        public static bool UpdateDoctor(int doctorID, string specialization)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"UPDATE [dbo].[Doctors]
                                SET [Specialization] = @specialization
                                  WHERE DoctorID = @doctorID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@doctorID", doctorID);
                cmd.Parameters.AddWithValue("@specialization", specialization);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { }
            }
            return (rowsAffected > 0);
        }

        public static bool DeleteDoctor(int doctorID)
        {
            int rowsAffected = 0;
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"DELETE FROM Doctors WHERE DoctorID = @doctorID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@doctorID", doctorID);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { }
            }
            return (rowsAffected > 0);
        }

        public static DataTable GetAllDoctors()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwDoctors";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
                catch (Exception ex) { }
            }
            return dt;
        }


        //Doctor Query for Appointment
        public static DataTable GetAllDoctorsIDandFullName()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwDoctorsIDandFullName";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
                catch (Exception ex) { }
            }
            return dt;
        }

        public static int GetDoctorIDByFullName(string fullName)
        {
            int doctorID = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT DoctorID FROM vwDoctorsIDandFullName WHERE FullName = @fullName";

                SqlCommand cmd = new SqlCommand(query,conn);

                cmd.Parameters.AddWithValue("@fullName", fullName);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();

                    doctorID = Convert.ToInt32(result);
                }
                catch
                { }
            }
            return doctorID;
        }



    }
}
