using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Data_Layer
{
    public class clsPatientData
    {

        public static int GetPersonIDByPatientID(int patientID)
        {
            int id = -1;
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT PersonID FROM Patients WHERE PatientID = @patientID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@patientID", patientID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    id = Convert.ToInt32(result);
                }
                catch { }
            }
            return id;
        }

        public static bool IsPatientExistByID(int patientID)
        {
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Patients WHERE PatientID = @patientID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@patientID", patientID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null);
                }
                catch (Exception ex) { return false; }
            }
        }

        public static bool FindPatientByID(int patientID,ref int personID,ref string firstName,ref string lastName,ref char gender,
          ref  DateTime dateOfBirth,ref string phone,ref string email,ref string address)
        {
            bool isFound = false;

            using(SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwPatients WHERE PatientID = @patientID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@patientID",patientID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;
                        personID = (int)reader["PersonID"];
                        firstName = (string)reader["FirstName"];
                        lastName = (string)reader["LastName"];
                        gender = Convert.ToChar(reader["Gender"]);
                        dateOfBirth = (DateTime)reader["DateOfBirth"];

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
                catch (Exception ex) { }
            }
            return isFound;
        }

        public static int AddNewPatient(int personID)
        {
           
            int newID = -1;

            using(SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"INSERT INTO Patients (PersonID) Values (@personID)
                                 SELECT SCOPE_IDENTITY()";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@personID", personID);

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

        public static bool DeletePatient(int patientID)
        {
            int rowsAffected = 0;
            using(SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"DELETE FROM Patients WHERE PatientID = @patientID";

                SqlCommand cmd = new SqlCommand(query,conn);

                cmd.Parameters.AddWithValue("@patientID",patientID);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch (Exception ex) { }
            }
            return (rowsAffected > 0);
        }

        //not necessery to write update funcation we use person update 

        public static DataTable GetAllPatients()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwPatients";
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

        public static DataTable PatientSearchByFullName(string search)
        {

            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT TOP 1
                      P.PatientID,
                      Pe.FirstName + ' ' + Pe.LastName AS FullName
                   FROM Patients P
                   INNER JOIN Persons Pe
                   ON P.PersonID = Pe.PersonID
                   WHERE Pe.FirstName + ' ' + Pe.LastName LIKE @search + '%'";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@search", search);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
                catch
                { return null; }
            }
            return dt;
        }    











    }
}
