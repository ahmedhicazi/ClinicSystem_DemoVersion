using Clinic_Business_Layer;
using System;
using System.Windows.Forms;

namespace Clinic_System_App.MedicalRecordForms
{
    public partial class frmMedicalRecord : Form
    {
        private enSaveMode _mode;

        private int _appointmentID = -1;
        private int _medicalRecordID = -1;

        private clsMedicalRecord _medicalRecord;
        private clsAppointment _appointment;

        public frmMedicalRecord(int medicalRecordID, int appointmentID = -1)
        {
            InitializeComponent();
            _SelectMode(medicalRecordID, appointmentID);
        }

        private void frmMedicalRecord_Load(object sender, EventArgs e)
        {
            _PrepareData();
        }

        private void _SelectMode(int medicalRecordID, int appointmentID)
        {
            if (medicalRecordID == -1)
            {
                _mode = enSaveMode.AddNew;
                _appointmentID = appointmentID;
            }
            else
            {
                _mode = enSaveMode.Update;
                _medicalRecordID = medicalRecordID;
                _appointmentID = appointmentID;
            }
        }

        private void _PrepareData()
        {
            if (_mode == enSaveMode.AddNew)
            {
                _medicalRecord = new clsMedicalRecord();
                _appointment = clsAppointment.Find(_appointmentID);

                if (_appointment == null)
                {
                    MessageBox.Show(
                        "Appointment not found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Close();
                    return;
                }

                _ClearFields();

                txtID.Text = "New";
                lblMode.Text = "Add New Medical Record";
            }
            else
            {
                _medicalRecord = clsMedicalRecord.Find(_medicalRecordID);

                if (_medicalRecord == null)
                {
                    MessageBox.Show(
                        "Medical Record not found.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    Close();
                    return;
                }

                txtID.Text = _medicalRecord.MedicalRecordID.ToString();
                txtDiagnosis.Text = _medicalRecord.Diagnosis;
                txtVisitDescription.Text = _medicalRecord.VisitDescription;
                txtNotes.Text = _medicalRecord.Notes;

                lblMode.Text = $"Edit Medical Record ID = {_medicalRecord.MedicalRecordID}";
            }
        }

        private void _ClearFields()
        {
            txtDiagnosis.Clear();
            txtVisitDescription.Clear();
            txtNotes.Clear();
        }

        private bool _ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtDiagnosis.Text))
            {
                MessageBox.Show(
                    "Diagnosis is required.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtDiagnosis.Focus();
                return false;
            }

            return true;
        }

        private void _FillObject()
        {
            _medicalRecord.Diagnosis = txtDiagnosis.Text.Trim();
            _medicalRecord.VisitDescription = txtVisitDescription.Text.Trim();
            _medicalRecord.Notes = txtNotes.Text.Trim();
        }

        private void _Save()
        {
            if (!_ValidateData())
                return;

            _FillObject();

            if (!_medicalRecord.Save())
            {
                MessageBox.Show(
                    "Failed to save Medical Record.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (_mode == enSaveMode.AddNew)
            {
                _appointment.MedicalRecordID = _medicalRecord.MedicalRecordID;

                if (!_appointment.Save())
                {
                    MessageBox.Show(
                        "Medical Record was saved, but failed to update the Appointment.",
                        "Warning",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                _mode = enSaveMode.Update;
            }

            txtID.Text = _medicalRecord.MedicalRecordID.ToString();
            lblMode.Text = $"Edit Medical Record ID = {_medicalRecord.MedicalRecordID}";

            MessageBox.Show(
                "Medical Record saved successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _Save();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}