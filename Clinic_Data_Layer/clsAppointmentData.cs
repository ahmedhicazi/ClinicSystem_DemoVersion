using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Data_Layer
{
    public static class clsAppointmentData
    {
        public static bool IsAppointmentExistByID(int appointmentID)
        {

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT 1 FROM Appointments WHERE AppointmentID = @appointmentID";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@appointmentID", appointmentID);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return (result != null);
                }
                catch (Exception ex) { return false; }
            }
        }


        public static bool FindAppointmentByID(
             int appointmentID
            ,ref int patientID
            ,ref int doctorID
            ,ref DateTime appointmentDateTime
            ,ref byte appointmentStatus
            ,ref int? medicalRecordID
            ,ref int? paymentID)
        {
            bool isFound = false;
            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT
                                             [PatientID]
                                            ,[DoctorID]
                                            ,[AppointmentDateTime]
                                            ,[AppointmentStatus]
                                            ,[MedicalRecordID]
                                            ,[PaymentID]
                                        FROM [dbo].[Appointments]
                                        WHERE AppointmentID = @appointmentID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@appointmentID",appointmentID);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        isFound = true;
                        patientID = (int)reader["PatientID"];
                        doctorID = (int)reader["DoctorID"];
                        appointmentDateTime = (DateTime)reader["AppointmentDateTime"];
                        appointmentStatus = Convert.ToByte(reader["AppointmentStatus"]);

                        if (reader["MedicalRecordID"] != System.DBNull.Value)
                            medicalRecordID = (int)reader["MedicalRecordID"];
                        else
                            medicalRecordID = null;

                        if (reader["PaymentID"] != System.DBNull.Value)
                            paymentID = (int)reader["PaymentID"];
                        else
                            paymentID = null;
                    }
                    reader.Close();
                }
                catch { isFound = false; }
            }
            return isFound;

        }


        public static int AddNewAppointment
            ( int patientID
            , int doctorID
            , DateTime appointmentDateTime
            , byte appointmentStatus
            , int? medicalRecordID
            , int? paymentID)
        {

            int newID = -1;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                   string query = @"INSERT INTO [dbo].[Appointments]
                                       ([PatientID]
                                       ,[DoctorID]
                                       ,[AppointmentDateTime]
                                       ,[AppointmentStatus]
                                       ,[MedicalRecordID]
                                       ,[PaymentID])
                                    VALUES
                                        (@patientID
                                        ,@doctorID
                                        ,@appointmentDateTime
                                        ,@appointmentStatus
                                        ,@medicalRecordID
                                        ,@paymentID)
                            SELECT SCOPE_IDENTITY()";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@patientID",patientID);
                cmd.Parameters.AddWithValue("@doctorID",doctorID);
                cmd.Parameters.AddWithValue("@appointmentDateTime",appointmentDateTime);
                cmd.Parameters.AddWithValue("@appointmentStatus",appointmentStatus);

                if(medicalRecordID.HasValue)
                cmd.Parameters.AddWithValue("@medicalRecordID",medicalRecordID);
                else
                    cmd.Parameters.AddWithValue("@medicalRecordID", System.DBNull.Value);

                if(paymentID.HasValue)
                    cmd.Parameters.AddWithValue("@paymentID",paymentID);
                else
                    cmd.Parameters.AddWithValue("@paymentID",System.DBNull.Value);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    newID = Convert.ToInt32(result);

                }
                catch (Exception ex) { return newID; }
            }
            return newID;
        }

        
        public static bool UpdateAppointment
            ( int appointmentID
            , int patientID
            , int doctorID
            , DateTime appointmentDateTime
            , byte appointmentStatus
            , int? medicalRecordID
            , int? paymentID)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"
                                 UPDATE [dbo].[Appointments]
                                   SET [PatientID] = @patientID
                                      ,[DoctorID] = @doctorID
                                      ,[AppointmentDateTime] = @appointmentDateTime
                                      ,[AppointmentStatus] = @appointmentStatus
                                      ,[MedicalRecordID] = @medicalRecordID
                                      ,[PaymentID] = @paymentID
                                  WHERE AppointmentID = @appointmentID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@appointmentID",appointmentID);
                cmd.Parameters.AddWithValue("@patientID", patientID);
                cmd.Parameters.AddWithValue("@doctorID", doctorID);
                cmd.Parameters.AddWithValue("@appointmentDateTime", appointmentDateTime);
                cmd.Parameters.AddWithValue("@appointmentStatus", appointmentStatus);

                if (medicalRecordID.HasValue)
                    cmd.Parameters.AddWithValue("@medicalRecordID", medicalRecordID);
                else
                    cmd.Parameters.AddWithValue("@medicalRecordID", System.DBNull.Value);

                if (paymentID.HasValue)
                    cmd.Parameters.AddWithValue("@paymentID", paymentID);
                else
                    cmd.Parameters.AddWithValue("@paymentID", System.DBNull.Value);

                try
                {
                    conn.Open();
                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch { return (rowsAffected > 0); }

            }
            return (rowsAffected > 0);
        }


        //we won't delete appointment we only want to cancel it the funcation won't use
        public static bool DeleteAppointmentByID(int appointmentID)
        {
            int rowsAffected = 0;

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"DELETE FROM [dbo].[Appointments]
                                WHERE AppointmentID = @appointmentID";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@appointmentID", appointmentID);

                try
                {
                    conn.Open();

                    rowsAffected = cmd.ExecuteNonQuery();
                }
                catch { return (rowsAffected > 0); };

            }
            return ( rowsAffected > 0);
        }


        public static DataTable GetAllAppointments()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(clsClinicDataSettings.connetionString))
            {
                string query = @"SELECT * FROM vwAppointments";

                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.HasRows)
                    {
                        dt.Load(reader);
                    }
                    reader.Close();
                }
                catch { return dt; }
            }
            return dt;
        }


        //we will create cancel completed methods later on


    }
}
