using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clinic_Data_Layer;
namespace Clinic_Business_Layer
{
    public class clsPerson
    {
        public int PersonID { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public char Gender { get; set; }

        public DateTime DateOfBirth { get; set; }

        public string Phone {  get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public clsPerson()
        {
            this.PersonID = 0;
            this.FirstName = string.Empty;
            this.LastName = string.Empty;
            this.Gender = '\0';
            this.DateOfBirth = DateTime.MinValue;
            this.Phone = string.Empty;
            this.Email = string.Empty;
            this.Address = string.Empty;
        }

        protected clsPerson(int personID, string firstName, string lastName, char gender, DateTime dateOfBirth, string phone, string email, string address)
        {
            PersonID = personID;
            FirstName = firstName;
            LastName = lastName;
            Gender = gender;
            DateOfBirth = dateOfBirth;
            Phone = phone;
            Email = email;
            Address = address;
        }

    }
}
