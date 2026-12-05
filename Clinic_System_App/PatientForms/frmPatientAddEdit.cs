using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Business_Layer;
namespace Clinic_System_App.PatientForms
{
    public partial class frmPatientAddEdit : Form
    {
        private int _PatientID = 0;

        private clsPatient _clsPatient;

        private enSaveMode _Mode;

        private void _SelectMode(int patientID)
        {
            if (patientID == -1)
            {
                _Mode = enSaveMode.AddNew;
            }
            else
            {
                _PatientID = patientID;
                _Mode = enSaveMode.Update;
            }
        }

        private void _PrepareData()
        {
            txtPatientID.IsReadOnly = true;

            if ( _Mode == enSaveMode.AddNew )
            {
                _clsPatient = new clsPatient();

                txtPatientID.Text = "ID ??";
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                txtPhone.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtAddress.Text = string.Empty;

                cbGender.SelectedIndex = 0;
                dtpDateOfBirth.Value = DateTime.Now;

                lblMode.Text = "Add New Patient";
            }

            if(_Mode == enSaveMode.Update)
            {
                _clsPatient = clsPatient.Find(_PatientID);

                if(_clsPatient != null)
                {
                    txtPatientID.Text = _clsPatient.PatientID.ToString();
                    txtFirstName.Text = _clsPatient.FirstName;
                    txtLastName.Text = _clsPatient.LastName;
                    txtPhone.Text = _clsPatient.Phone;
                    txtEmail.Text = _clsPatient.Email;
                    txtAddress.Text = _clsPatient.Address;

                    string gender = _clsPatient.Gender == 'M' ? "Male" : "Female";
                    cbGender.SelectedIndex = cbGender.FindString(gender);
                    dtpDateOfBirth.Value = DateTime.Now;

                    lblMode.Text = "Edit Patient ID = "+_PatientID;
                }
                else
                {
                    MessageBox.Show($"Patient Not Found with ID {_PatientID}",
                        "Error Message",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }

            }
        }

        private void _Save()
        {

            _clsPatient.FirstName = txtFirstName.Text;
            _clsPatient.LastName = txtLastName.Text;
            _clsPatient.Gender = (cbGender.Text == "Male") ? 'M' : 'F';
            _clsPatient.DateOfBirth = (DateTime)(dtpDateOfBirth.Value);
            _clsPatient.Phone = txtPhone.Text;
            _clsPatient.Email = txtEmail.Text;
            _clsPatient.Address = txtAddress.Text;

            if(_clsPatient.Save())
            {
                MessageBox.Show($"Patient Saved Succefully","Success Message");
            }
            else
            {
                MessageBox.Show($"Patient Saved Failed",
                    "Failed Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                this.Close();
            }

            lblMode.Text = "Edit Patient ID = " + _clsPatient.PatientID;
            txtPatientID.Text = "ID " + _clsPatient.PatientID;

        }
        public frmPatientAddEdit(int patientID)
        {
            InitializeComponent();

            _SelectMode(patientID);
        }

        private void frmPatientAddEdit_Load(object sender, EventArgs e)
        {
            _PrepareData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Save();
        }
    }
}
