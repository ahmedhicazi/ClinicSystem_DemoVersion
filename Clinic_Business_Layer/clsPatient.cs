using Clinic_Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Business_Layer
{
    public class clsPatient : clsPerson
    {
        enSaveMode _Mode;

        public int PatientID { get; set; }

        public clsPatient() 
        {
            this.PatientID = 0;
            _Mode = enSaveMode.AddNew;
        }

        private clsPatient(int patientID,int personID,string firstName,string lastName,
            char gender,DateTime dateOfBirth,string phone,string email,string address)
            : base (personID,firstName,lastName,gender,dateOfBirth,phone,email,address)
        {
            this.PatientID = patientID;
            _Mode = enSaveMode.Update;
        }

        public static bool IsExist(int patientID)
        {
            return clsPatientData.IsPatientExistByID(patientID);
        }

        public static clsPatient Find(int patientID)
        {
            int personID = 0;
            string firstName = string.Empty;
            string lastName = string.Empty;
            char gender = '\0';
            DateTime dateOfBirth = DateTime.MinValue;
            string phone = string.Empty;
            string email = string.Empty;
            string address = string.Empty;


            if (clsPatientData.FindPatientByID(patientID,ref personID, ref firstName, ref lastName
                , ref gender, ref dateOfBirth, ref phone, ref email, ref address))
            {
                return new clsPatient(patientID,personID,firstName,lastName,gender,dateOfBirth,phone,email,address);
            }
            return null;
        }

        public static bool Delete(int patientID)
        {
            int personID = clsPatientData.GetPersonIDByPatientID(patientID);

            if(personID == -1) return false;

            bool isPatientDeleted = clsPatientData.DeletePatient(patientID);

            if (!isPatientDeleted) return false;

            if(!clsPersonData.IsPersonExistInDoctorsByID(personID))
            {
                return clsPersonData.DeletePerson(personID);
            }
            return true;
        }

        public static DataTable PatientsList()
        {
            return clsPatientData.GetAllPatients();
        }

        private bool _AddNew()
        {
            bool isNewPerson = false; 

            if(!clsPersonData.IsPersonExistByID(this.PersonID))
            {
                this.PersonID = clsPersonData.AddNewPerson(this.FirstName,
                    this.LastName, this.Gender,
                this.DateOfBirth, this.Phone, this.Email, this.Address); 
                isNewPerson = true;
            }
            

            if (this.PersonID == -1) return false;

            if(!isNewPerson)
            {
                if(clsPersonData.IsPersonExistInPatients(this.PersonID))
                    return false;
            }

            this.PatientID = clsPatientData.AddNewPatient(this.PersonID);

            if(this.PatientID == -1)
            {
                if(isNewPerson)
                {
                   clsPersonData.DeletePerson(this.PersonID);
                }    
                return false;
            }
            return true;
            
        }

        private bool _Update()
        {
            bool personUpdated = clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.LastName, this.Gender, this.DateOfBirth,
                this.Phone, this.Email, this.Address);//not necessery to use update patient becuase in the table there is pk and fk

            if (!personUpdated) return false;

            return true;
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enSaveMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enSaveMode.Update;
                        return true;
                    }
                    else { return false; }

                    case enSaveMode.Update:
                    return _Update();

            }
            return false;
        }

        public static DataTable Search(string FullName)
        {
            return clsPatientData.PatientSearchByFullName(FullName);
        }













    }
}
