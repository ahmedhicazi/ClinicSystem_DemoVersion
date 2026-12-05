using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Data_Layer
{
    public static class clsMedicalRecordData
    {
        public static bool IsMedicalRecordExist(int medicalReocrdID)
        {

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {

                string query = @"SELECT 1 FROM MedicalRecords WHERE MedicalRecordID = @medicalRecordID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@medicalRecordID", medicalReocrdID);

                try
                {
                    object result = cmd.ExecuteScalar();
                    return (result != null);
                }
                catch {  }
            }
            return false;
        }

        public static bool FindMedicalRecordByID
            (int medicalReocrdID
            ,ref string visitDescription
            ,ref string diagnosis
            ,ref string notes)
        {
            bool isFound = false;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM MedicalRecords WHERE MedicalRecordID = @medicalRecordID";

                SqlCommand cmd = new SqlCommand(query , conn);

                cmd.Parameters.AddWithValue("@medicalRecordID", medicalReocrdID);

                try
                {
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();

                    if(reader.Read())
                    {
                        isFound = true;

                        if (reader["VisitDescription"] != System.DBNull.Value)
                            visitDescription = (string)reader["VisitDescription"];
                        else
                            visitDescription = string.Empty;

                        if (reader["Diagnosis"] != System.DBNull.Value)
                            diagnosis = (string)reader["Diagnosis"];
                        else
                            diagnosis = string.Empty;

                        if (reader["Notes"] != System.DBNull.Value)
                            notes = (string)reader["Notes"];
                        else
                            notes = string.Empty;
                    }
                }
                catch
                {}

            }
            return isFound;

        }


        public static int AddNewMedicalRecord(
            string visitDescription
            ,string diagnosis
            ,string notes)
        {
            int newID = -1;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"INSERT INTO [dbo].[MedicalRecords]
                                 ([VisitDescription]
                                 ,[Diagnosis]
                                 ,[Notes])
                             VALUES
                                 (@visitDescription
                                 ,@diagnosis
                                 ,@notes)
                                SELECT SCOPE_IDENTITY()";

                SqlCommand cmd = new SqlCommand (query , conn);

                if(visitDescription != string.Empty)
                    cmd.Parameters.AddWithValue("@visitDescription",visitDescription);
                else
                    cmd.Parameters.AddWithValue("@visitDescription",System.DBNull.Value);

                if (diagnosis != string.Empty)
                    cmd.Parameters.AddWithValue("@diagnosis", diagnosis);
                else
                    cmd.Parameters.AddWithValue("@diagnosis", System.DBNull.Value);

                if (notes != string.Empty)
                    cmd.Parameters.AddWithValue("@notes", notes);
                else
                    cmd.Parameters.AddWithValue("@notes", System.DBNull.Value);

                try
                {
                    conn.Open();

                    object reslut = cmd.ExecuteScalar();

                    int.TryParse(reslut.ToString(), out int InsertedID);
                    newID = InsertedID;
                }
                catch { }
            }
            return newID;
        }


        public static bool UpdateMedicalRecord(int medicalRecordID
            ,string visitDescription
            ,string diagnosis
            ,string notes)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"UPDATE [dbo].[MedicalRecords]
                              SET 
                                  [VisitDescription] = @visitDescription
                                 ,[Diagnosis] = @diagnosis
                                 ,[Notes] = @notes
                            WHERE WHERE MedicalRecordID = @medicalRecordID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@medicalRecordID", medicalRecordID);

                if (visitDescription != string.Empty)
                    cmd.Parameters.AddWithValue("@visitDescription", visitDescription);
                else
                    cmd.Parameters.AddWithValue("@visitDescription", System.DBNull.Value);

                if (diagnosis != string.Empty)
                    cmd.Parameters.AddWithValue("@diagnosis", diagnosis);
                else
                    cmd.Parameters.AddWithValue("@diagnosis", System.DBNull.Value);

                if (notes != string.Empty)
                    cmd.Parameters.AddWithValue("@notes", notes);
                else
                    cmd.Parameters.AddWithValue("@notes", System.DBNull.Value);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch { }
            }
            return (rowsAffected > 0);
        }


        public static bool DeleteMedicalRecordByID(int medicalRecordID)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"DELETE FROM MedicalRecords WHERE MedicalRecordID = @medicalRecordID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@medicalRecordID", medicalRecordID);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch { }
            }
            return (rowsAffected > 0);
        }


        public static DataTable GetAllMedicalRecords()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM MedicalRecords";

                SqlCommand cmd = new SqlCommand(query,conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if(reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                }
                catch
                {
                    return null;
                }
            }
            return dt;
        }



    }
}
