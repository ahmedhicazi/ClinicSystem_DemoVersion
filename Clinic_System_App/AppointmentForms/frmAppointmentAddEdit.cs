using Clinic_Business_Layer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic_System_App.AppointmentForms
{
    public partial class frmAppointmentAddEdit : Form
    {

        int _AppointmentID = 0;

        clsAppointment _clsAppointment;

        enSaveMode _Mode;

        private void _SelectMode(int appointmentID)
        {
            if (appointmentID == -1)
            {
                _Mode = enSaveMode.AddNew;
            }
            else
            {
                _AppointmentID = appointmentID;
                _Mode = enSaveMode.Update;
            }
        }

        public frmAppointmentAddEdit(int appointmentID)
        {
            InitializeComponent();
            _SelectMode(appointmentID);
        }

        private void _FillDoctorsFullNameInComboBox()
        {
            DataTable dt = clsDoctor.DoctorsIDandFullNameList();

            foreach(DataRow row in dt.Rows)
            {
                cbDoctor.Items.Add(row["FullName"]);
            }
        }

        private string _ChooseAppointmentStatus(int status)
        {
            switch(status)
            {
                case 1:
                    return "Pending";

                    case 2:
                    return "Completed";

                    case 3:
                    return "Cancelled";
            }
            return "Pending";

        }

        private byte _ChooseAppointmentStatus(string status)
        {
            switch(status)
            {
                case "Pending":
                    return 1;

                case "Completed":
                    return 2;

                case "Cancelled":
                    return 3;
            }
            return 1;
        }
        private void _PrepareData()
        {
            txtID.IsReadOnly = true;
            _FillDoctorsFullNameInComboBox();

            if (_Mode == enSaveMode.AddNew)
            {
                _clsAppointment = new clsAppointment();

                txtID.Text = "ID ??";
                txtPatientID.Text = string.Empty;
                txtPatientFullName.Text = string.Empty;
                cbDoctor.SelectedIndex = 0;
                cbAppointmentStatus.SelectedIndex = 0;
                
                dtpAppointmentDateTime.Value = DateTime.Now;
                lblMode.Text = "Add New Appointment";
            }

            if (_Mode == enSaveMode.Update)
            {
                _clsAppointment = clsAppointment.Find(_AppointmentID);

                if (_clsAppointment != null)
                {
                    txtID.Text = _clsAppointment.AppointmentID.ToString();
                    txtPatientID.Text = _clsAppointment.PatientID.ToString();

                    clsPatient patient = clsPatient.Find(_clsAppointment.PatientID);
                    txtPatientFullName.Text = patient.FirstName + ' ' + patient.LastName;

                    clsDoctor doctor = clsDoctor.Find(_clsAppointment.DoctorID);
                    cbDoctor.SelectedIndex = cbDoctor.FindString(doctor.FirstName + ' ' + doctor.LastName);

                    string status = _ChooseAppointmentStatus(_clsAppointment.AppointmentStatus);
                    cbAppointmentStatus.SelectedIndex = cbAppointmentStatus.FindString(status);

                    dtpAppointmentDateTime.Value = _clsAppointment.AppointmentDateTime;
                    

                    lblMode.Text = "Edit Appointment ID = " + _AppointmentID;
                }
                else
                {
                    MessageBox.Show($"Appointment Not Found with ID {_AppointmentID}",
                        "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void _Save()
        {

            _clsAppointment.DoctorID = clsDoctor.GetDoctorIDByFullName(cbDoctor.Text);
            _clsAppointment.PatientID = Convert.ToInt32(txtPatientID.Text);
            _clsAppointment.AppointmentStatus = _ChooseAppointmentStatus(cbAppointmentStatus.Text);
            _clsAppointment.AppointmentDateTime = (DateTime)dtpAppointmentDateTime.Value;


            if (_clsAppointment.Save())
            {
                MessageBox.Show($"Appointment Saved Succefully", "Success Message");
            }
            else
            {
                MessageBox.Show($"Appointment Saved Failed",
                    "Failed Message", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                this.Close();
            }

            lblMode.Text = "Edit Appointment ID = " + _clsAppointment.DoctorID;
            txtID.Text = "ID " + _clsAppointment.DoctorID;

        }



        private void frmAppointmentAddEdit_Load(object sender, EventArgs e)
        {
            
            _PrepareData();
        }

        CancellationTokenSource cts = new CancellationTokenSource();

        private async void PatientSearch()
        {
            if (string.IsNullOrEmpty(txtPatientSearch.Text))
            {
                searchResultUC1.Visible = false;
                return;
            }

            cts.Cancel();
            cts = new CancellationTokenSource();
            var token = cts.Token;

            try
            {
                await Task.Delay(500, token);


                if (string.IsNullOrWhiteSpace(txtPatientSearch.Text))
                {
                    searchResultUC1.Visible = false;
                    return;
                }

                DataTable dt = clsPatient.Search(txtPatientSearch.Text);

                if (token.IsCancellationRequested)
                    return;

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow dr = dt.Rows[0];

                    searchResultUC1.lblID.Text = dr["PatientID"].ToString();
                    searchResultUC1.lblName.Text = dr["FullName"].ToString();

                    searchResultUC1.Visible = true;
                    searchResultUC1.BringToFront();
                }
                else
                {
                    searchResultUC1.Visible = false;
                }
            }
            catch
            {
                // ignore cancellation
            }

        }

        private void searchResultUC1_Click(object sender, EventArgs e)
        {
            if (searchResultUC1.Visible == false)
                return;

            int patientID = Convert.ToInt32(searchResultUC1.lblID.Text);

            txtPatientID.Text = patientID.ToString();
            txtPatientFullName.Text = searchResultUC1.lblName.Text;

            searchResultUC1.Visible = false;
            txtPatientSearch.Text = string.Empty;
        }

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            PatientSearch();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Save();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
