using Clinic_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_System_App.DoctorForms
{
    public partial class frmDoctorAddEdit : Form
    {
        int _DoctorID = 0;

        clsDoctor _clsDoctor;

        enSaveMode _Mode;

        private void _SelectMode(int doctorID)
        {
            if (doctorID == -1)
            {
                _Mode = enSaveMode.AddNew;
            }
            else
            {
                _DoctorID = doctorID;
                _Mode = enSaveMode.Update;
            }
        }

        private void _PrepareData()
        {
            txtID.IsReadOnly = true;

            if (_Mode == enSaveMode.AddNew)
            {
                _clsDoctor = new clsDoctor();

                txtID.Text = "ID ??";
                txtFirstName.Text = string.Empty;
                txtLastName.Text = string.Empty;
                txtPhone.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtAddress.Text = string.Empty;
                txtSpecialization.Text = string.Empty;

                cbGender.SelectedIndex = 0;
                dtpDateOfBirth.Value = DateTime.Now;

                lblMode.Text = "Add New Doctor";
            }

            if (_Mode == enSaveMode.Update)
            {
                _clsDoctor = clsDoctor.Find(_DoctorID);

                if (_clsDoctor != null)
                {
                    txtID.Text = _clsDoctor.DoctorID.ToString();
                    txtFirstName.Text = _clsDoctor.FirstName;
                    txtLastName.Text = _clsDoctor.LastName;
                    txtPhone.Text = _clsDoctor.Phone;
                    txtEmail.Text = _clsDoctor.Email;
                    txtAddress.Text = _clsDoctor.Address;
                    txtSpecialization.Text = _clsDoctor.Specialization;

                    string gender = _clsDoctor.Gender == 'M' ? "Male" : "Female";
                    cbGender.SelectedIndex = cbGender.FindString(gender);
                    dtpDateOfBirth.Value = DateTime.Now;

                    lblMode.Text = "Edit Doctor ID = " + _DoctorID;
                }
                else
                {
                    MessageBox.Show($"Doctor Not Found with ID {_DoctorID}",
                        "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void _Save()
        {
            _clsDoctor.FirstName = txtFirstName.Text;
            _clsDoctor.LastName = txtLastName.Text;
            _clsDoctor.Gender = (cbGender.Text == "Male") ? 'M' : 'F';
            _clsDoctor.DateOfBirth = (DateTime)(dtpDateOfBirth.Value);
            _clsDoctor.Phone = txtPhone.Text;
            _clsDoctor.Email = txtEmail.Text;
            _clsDoctor.Address = txtAddress.Text;
            _clsDoctor.Specialization = txtSpecialization.Text;

            if (_clsDoctor.Save())
            {
                MessageBox.Show($"Doctor Saved Succefully", "Success Message");
            }
            else
            {
                MessageBox.Show($"Doctor Saved Failed",
                    "Failed Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                this.Close();
            }

            lblMode.Text = "Edit Patient ID = " + _clsDoctor.DoctorID;
            txtID.Text = "ID " + _clsDoctor.DoctorID;

        }


        public frmDoctorAddEdit(int doctorID)
        {
            InitializeComponent();
            _SelectMode(doctorID);
        }

        private void frmDoctorAddEdit_Load(object sender, EventArgs e)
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
