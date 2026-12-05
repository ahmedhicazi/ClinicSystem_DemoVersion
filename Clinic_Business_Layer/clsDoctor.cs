using Clinic_Data_Layer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic_Business_Layer
{
    public class clsDoctor : clsPerson
    {
        enSaveMode _Mode;
        public int DoctorID { get; set; }

        public string Specialization {  get; set; }


        public clsDoctor() 
        {
            this.DoctorID = 0;
            this.Specialization = string.Empty;
            _Mode = enSaveMode.AddNew;
        }

        private clsDoctor(int doctorID, int personID, string firstName, string lastName,
            char gender, DateTime dateOfBirth, string phone, string email, string address,string specialization)
            : base(personID, firstName, lastName, gender, dateOfBirth, phone, email, address)
        {
            this.DoctorID = doctorID;
            this.Specialization = specialization;
            _Mode = enSaveMode.Update;
        }

        private bool _AddNew()
        {
            bool isNewPerson = false;

            if (!clsPersonData.IsPersonExistByID(this.PersonID))
            { 
               this.PersonID = clsPersonData.AddNewPerson(this.FirstName, this.LastName,
                   this.Gender, this.DateOfBirth, this.Phone, this.Email, this.Address);
                isNewPerson = true;
            } 
                
            if (this.PersonID == -1) return false;

            if (!isNewPerson)
            {
                if (clsPersonData.IsPersonExistInDoctorsByID(this.PersonID))
                {
                    return false;
                }
            }

            this.DoctorID = clsDoctorData.AddNewDoctor(this.PersonID, this.Specialization);

            if(this.DoctorID == -1)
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
            bool isPersonUpdated = clsPersonData.UpdatePerson(this.PersonID, this.FirstName, this.LastName, this.Gender,
                this.DateOfBirth, this.Phone, this.Email, this.Address);

            if (!isPersonUpdated) return false;

            return clsDoctorData.UpdateDoctor(this.DoctorID, this.Specialization);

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
            
        public static bool IsExist(int doctorID)
        {
            return clsDoctorData.IsDoctorExistByID(doctorID);
        }
        
        public static clsDoctor Find(int doctorID)
        {
            int personID = 0;
            string firstName = string.Empty;
            string lastName = string.Empty;
            char gender = '\0';
            DateTime dateOfBirth = DateTime.MinValue;
            string phone = string.Empty;
            string email = string.Empty;
            string address = string.Empty;
            string specialization = string.Empty;

            if(clsDoctorData.FindDoctorByID(doctorID,ref  personID,ref firstName,ref lastName,
                ref gender,ref dateOfBirth,ref phone,ref email,ref address,ref specialization))
            {
                return new clsDoctor(doctorID,personID,firstName,lastName,
                    gender,dateOfBirth,phone,email,address,specialization);
            }
            return null;
        }

        public static DataTable DoctorsList()
        {
            return clsDoctorData.GetAllDoctors();
        }

        public static bool Delete(int doctorID)
        {
            int personID = clsDoctorData.GetPersonIDByDoctorID(doctorID);

            if (personID == -1) return false;

            bool isDoctorDeleted = clsDoctorData.DeleteDoctor(doctorID);

            if (!isDoctorDeleted) return false;

            if(!clsPersonData.IsPersonExistInPatients(personID)) 
            {
                return clsPersonData.DeletePerson(personID);
            }
            return true;
        }


        //for Appointment

        public static DataTable DoctorsIDandFullNameList()
        {
            return clsDoctorData.GetAllDoctorsIDandFullName();
        }

        public static int GetDoctorIDByFullName(string fullName)
        {
            return clsDoctorData.GetDoctorIDByFullName(fullName);
        }









    }


   









}
