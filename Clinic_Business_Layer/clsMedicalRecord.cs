using Clinic_Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Business_Layer
{
    public class clsMedicalRecord
    {

        enSaveMode _Mode;
        public int MedicalRecordID { get; set; }

        public string VisitDescription { get; set; }

        public string Diagnosis { get; set; }

        public string Notes { get; set; }

        public clsMedicalRecord()
        {
            _Mode = enSaveMode.AddNew;

            this.MedicalRecordID = 0;
            this.VisitDescription = string.Empty;
            this.Diagnosis = string.Empty;
            this.Notes = string.Empty;
        }

        private clsMedicalRecord(int medicalRecordID, string visitDescription, string diagnosis, string notes)
        {
            _Mode = enSaveMode.Update;
            MedicalRecordID = medicalRecordID;
            VisitDescription = visitDescription;
            Diagnosis = diagnosis;
            Notes = notes;
        }

        public static bool IsExist(int medicalRecordID)
        {
            return clsMedicalRecordData.IsMedicalRecordExist(medicalRecordID);
        }


        public static clsMedicalRecord Find(int medicalRecordID)
        {
            string visitDescription = string.Empty;
            string diagnosis = string.Empty;
            string notes = string.Empty;

            if (clsMedicalRecordData.FindMedicalRecordByID(medicalRecordID, ref visitDescription, ref diagnosis, ref notes))
            {
                return new clsMedicalRecord(medicalRecordID, visitDescription, diagnosis, notes);
            }
            return null;
        }


        public static bool Delete(int medicalRecordID)
        {
            return clsMedicalRecordData.DeleteMedicalRecordByID(medicalRecordID);
        }

        public static DataTable MedicalRecordsList()
        {
            return clsMedicalRecordData.GetAllMedicalRecords();
        }


        private bool _AddNew()
        {
            this.MedicalRecordID = clsMedicalRecordData.AddNewMedicalRecord(this.VisitDescription, this.Diagnosis, this.Notes);

            return (this.MedicalRecordID != -1);
        }

        private bool _Update()
        {
            return clsMedicalRecordData.UpdateMedicalRecord(this.MedicalRecordID,this.VisitDescription, this.Diagnosis,this.Notes);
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

