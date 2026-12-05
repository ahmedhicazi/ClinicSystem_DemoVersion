using Clinic_Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Business_Layer
{
    public class clsAppointment
    {
        enSaveMode _Mode;
        public int AppointmentID { get; set; }

        public int PatientID { get; set; }

        public int DoctorID { get; set; }

        public DateTime AppointmentDateTime { get; set; }

        public byte AppointmentStatus { get; set; }

        public int? MedicalRecordID { get; set; }

        public int? PaymentID { get; set; }


        public clsAppointment()
        {
            _Mode = enSaveMode.AddNew;
            this.AppointmentID = 0;
            this.PatientID = 0;
            this.DoctorID = 0;
            this.AppointmentDateTime = DateTime.MinValue;
            this.AppointmentStatus = 1; // Pending
            this.MedicalRecordID = null;
            this.PaymentID = null;
        }

        private clsAppointment(int appointmentID, int patientID, int doctorID, DateTime appointmentDateTime, byte appointmentStatus, int? medicalRecordID, int? paymentID)
        {
            _Mode = enSaveMode.Update;
            AppointmentID = appointmentID;
            PatientID = patientID;
            DoctorID = doctorID;
            AppointmentDateTime = appointmentDateTime;
            AppointmentStatus = appointmentStatus;
            MedicalRecordID = medicalRecordID;
            PaymentID = paymentID;
        }

        public static bool IsExist(int appointmentID)
        {
            return clsAppointmentData.IsAppointmentExistByID(appointmentID);
        }

        public static clsAppointment Find(int appointmentID)
        {
            int patientID = 0;
            int doctorID = 0;
            DateTime appointmentDateTime = DateTime.MinValue;
            byte appointmentStatus = 1;
            int? medicalRecordID = null;
            int? paymentID = null;

            if(clsAppointmentData.FindAppointmentByID
                (appointmentID
                ,ref patientID
                ,ref doctorID
                ,ref appointmentDateTime
                ,ref appointmentStatus
                ,ref medicalRecordID
                ,ref paymentID))
            {
                return new clsAppointment
                    (appointmentID
                    ,patientID
                    ,doctorID
                    ,appointmentDateTime
                    ,appointmentStatus
                    ,medicalRecordID
                    ,paymentID);
            }
            return null;
        }


        public static DataTable AppointmentsList()
        {
            return clsAppointmentData.GetAllAppointments();
        }

     

        //we will check if medical and payment ids does exist later on
        private bool _AddNew()
        {
            if(!clsPatient.IsExist(this.PatientID)) return false;

            if(!clsDoctor.IsExist(this.DoctorID)) return false;
            this.AppointmentID = clsAppointmentData.AddNewAppointment
                (this.PatientID
                , this.DoctorID
                , this.AppointmentDateTime
                , this.AppointmentStatus
                , this.MedicalRecordID
                , this.PaymentID);

            return (this.AppointmentID != -1);
        }



        //we will check if medical and payment ids does exist later on

        private bool _Update()
        {

            if (!clsPatient.IsExist(this.PatientID)) return false;

            if (!clsDoctor.IsExist(this.DoctorID)) return false;

            return clsAppointmentData.UpdateAppointment
                (this.AppointmentID
                , this.PatientID
                , this.DoctorID
                , this.AppointmentDateTime
                , this.AppointmentStatus
                , this.MedicalRecordID
                , this.PaymentID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enSaveMode.AddNew:
                    if(_AddNew())
                    {
                        _Mode = enSaveMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                    case enSaveMode.Update:
                    return _Update();

            }
            return false;
        }







    }
}
