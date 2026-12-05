using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Clinic_Business_Layer;
using Clinic_System_App.AppointmentForms;
using Clinic_System_App.DoctorForms;
using Clinic_System_App.MedicalRecordForms;
using Clinic_System_App.PatientForms;
namespace Clinic_System_App
{
    public partial class Form1 : Form
    {
        //initalize control
        private void _StyleDataGridView(DataGridView Sender)
        {
            Sender.BorderStyle = BorderStyle.None;
            Sender.BackgroundColor = Color.FromArgb(17, 27, 45);
            Sender.GridColor = Color.FromArgb(45, 55, 72);

            Sender.EnableHeadersVisualStyles = false;

            // Header
            Sender.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            Sender.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(9, 18, 33);
            Sender.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            Sender.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 11, FontStyle.Bold);
            Sender.ColumnHeadersHeight = 60;

            // Rows
            Sender.DefaultCellStyle.BackColor = Color.FromArgb(17, 27, 45);
            Sender.DefaultCellStyle.ForeColor = Color.White;
            Sender.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 120, 246);
            Sender.DefaultCellStyle.SelectionForeColor = Color.White;

            // Alternating rows
            Sender.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(22, 34, 55);

            // Row Header
            Sender.RowHeadersVisible = false;

            // General
            Sender.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            Sender.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            Sender.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            Sender.MultiSelect = false;
            Sender.ReadOnly = true;
            Sender.AllowUserToAddRows = false;
            Sender.AllowUserToDeleteRows = false;
            Sender.AllowUserToResizeRows = false;

            Sender.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void EnableDoubleBuffering(Control control)
        {
            // استخدام Reflection للوصول للخاصية المخفية وتفعيلها
            PropertyInfo property = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance);
            property.SetValue(control, true, null);

            // تطبيقها على الأدوات الداخلية أيضاً
            foreach (Control child in control.Controls)
            {
                EnableDoubleBuffering(child);
            }
        }


        // Patient Functions
        private void _LoadPatientData()
        {
            dgvPatientsList.DataSource = clsPatient.PatientsList();
        }

        private void _AddPateint()
        {
            frmPatientAddEdit frm = new frmPatientAddEdit(-1);
            frm.ShowDialog();
            _LoadPatientData();
        }

        private void _EditPatient()
        {
            int currentPatientID = 0;
            int.TryParse(dgvPatientsList.CurrentRow.Cells["PatientID"].Value.ToString(), out currentPatientID);
            if (currentPatientID != 0)
            {
                frmPatientAddEdit frm = new frmPatientAddEdit(currentPatientID);
                frm.ShowDialog();
                _LoadPatientData();
            }
            else
            {
                MessageBox.Show(
                                   "Please select a patient first.",
                                   "No Patient Selected",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
            }

        }

        private void _DeletePatient()
        {
            int currentPatientID = 0;
            int.TryParse(dgvPatientsList.CurrentRow.Cells["PatientID"].Value.ToString(), out currentPatientID);
            string FirstName = dgvPatientsList.CurrentRow.Cells["FirstName"].Value.ToString();
            string LastName = dgvPatientsList.CurrentRow.Cells["LastName"].Value.ToString();
            if (currentPatientID == 0)
            {
                MessageBox.Show(
                    "Please select a patient first.",
                    "No Patient Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete patient [{FirstName} {LastName}]",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (clsPatient.Delete(currentPatientID))
            {
                MessageBox.Show(
                    "Patient deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _LoadPatientData();
            }
            else
            {
                MessageBox.Show(
                    "Unable to delete the patient.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

        }


        //Doctor

        private void _LoadDoctorData()
        {
            dgvDoctorsList.DataSource = clsDoctor.DoctorsList();
        }

        private void _AddDoctor()
        {
            frmDoctorAddEdit frm = new frmDoctorAddEdit(-1);
            frm.ShowDialog();
            _LoadDoctorData();
        }

        private void _EditDoctor()
        {
            int currentDoctorID = 0;
            int.TryParse(dgvDoctorsList.CurrentRow.Cells["DoctorID"].Value.ToString(), out currentDoctorID);
            if (currentDoctorID != 0)
            {
                frmDoctorAddEdit frm = new frmDoctorAddEdit(currentDoctorID);
                frm.ShowDialog();
                _LoadDoctorData();
            }
            else
            {
                MessageBox.Show(
                                   "Please select a doctor first.",
                                   "No doctor Selected",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
            }
        }

        private void _DeleteDoctor()
        {
            int currentDoctorID = 0;
            int.TryParse(dgvDoctorsList.CurrentRow.Cells["DoctorID"].Value.ToString(), out currentDoctorID);
            string FirstName = dgvDoctorsList.CurrentRow.Cells["FirstName"].Value.ToString();
            string LastName = dgvDoctorsList.CurrentRow.Cells["LastName"].Value.ToString();

            if (currentDoctorID == 0)
            {
                MessageBox.Show(
                    "Please select a doctor first.",
                    "No doctor Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete doctor [{FirstName} {LastName}]",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            if (clsDoctor.Delete(currentDoctorID))
            {
                MessageBox.Show(
                    "Doctor deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                _LoadDoctorData();
            }
            else
            {
                MessageBox.Show(
                    "Unable to delete the doctor.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Appointment

        private void _LoadAppointmentData()
        {
            dgvAppointmentsList.DataSource = clsAppointment.AppointmentsList();
        }

        private void _AddAppointment()
        {
            frmAppointmentAddEdit frm = new frmAppointmentAddEdit(-1);
            frm.ShowDialog();
            _LoadAppointmentData();
        }

        private void _EditAppointment()
        {
            int currentAppointmentID = 0;
            int.TryParse(dgvAppointmentsList.CurrentRow.Cells["AppointmentID"].Value.ToString(), out currentAppointmentID);
            if (currentAppointmentID != 0)
            {
                frmAppointmentAddEdit frm = new frmAppointmentAddEdit(currentAppointmentID);
                frm.ShowDialog();
                _LoadAppointmentData();
            }
            else
            {
                MessageBox.Show(
                                   "Please select a appointment first.",
                                   "No appointment Selected",
                                   MessageBoxButtons.OK,
                                   MessageBoxIcon.Warning);
            }
        }

        //Medical Record

        private void _LoadMedicalReocrdData()
        {
            dgvMedicalRecordsList.DataSource = clsMedicalRecord.MedicalRecordsList();
        }



        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _StyleDataGridView(dgvPatientsList);
            _StyleDataGridView(dgvDoctorsList);
            _StyleDataGridView(dgvAppointmentsList);
            _StyleDataGridView(dgvMedicalRecordsList);
            EnableDoubleBuffering(this);
            _LoadPatientData();
            _LoadDoctorData();
            _LoadAppointmentData();
            _LoadMedicalReocrdData();
        }



        //Patient Controls
        private void btnPatientAdd_Click(object sender, EventArgs e)
        {
            _AddPateint();
        }
    
        private void btnPatientEdit_Click(object sender, EventArgs e)
        {
           _EditPatient();
        }

        private void btnPatientDelete_Click(object sender, EventArgs e)
        {
            _DeletePatient();
        }



        //Doctor Controls
        private void btnDoctorAdd_Click(object sender, EventArgs e)
        {
            _AddDoctor();
        }

        private void btnDoctorEdit_Click(object sender, EventArgs e)
        {
            _EditDoctor();
        }

        private void btnDoctorDelete_Click(object sender, EventArgs e)
        {
            _DeleteDoctor();
        }

  

        //Patient Search
        
       CancellationTokenSource cts = new CancellationTokenSource();

        private async void PatientSearch()
        {
            if (string.IsNullOrWhiteSpace(txtPatientSearch.Text))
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

        private void txtPatientSearch_TextChanged(object sender, EventArgs e)
        {
            PatientSearch();
        }

        private void SelectPatientInGrid(int patientID)
        {
            dgvPatientsList.ClearSelection();

            foreach (DataGridViewRow row in dgvPatientsList.Rows)
            {
                if (row.Cells["PatientID"].Value != null &&
                    Convert.ToInt32(row.Cells["PatientID"].Value) == patientID)
                {
                    row.Selected = true;
                    dgvPatientsList.CurrentCell = row.Cells[0];

                    break;
                }
            }
        }

        private void searchResultUC1_Click(object sender, EventArgs e)
        {
            if (searchResultUC1.Visible == false)
                return;

            int patientID = Convert.ToInt32(searchResultUC1.lblID.Text);

            SelectPatientInGrid(patientID);

            searchResultUC1.Visible = false;
            txtPatientSearch.Text = string.Empty;
        }

      
        private void btnAppointmentAdd_Click(object sender, EventArgs e)
        {
            _AddAppointment();
        }

        private void btnAppointmentEdit_Click(object sender, EventArgs e)
        {
            _EditAppointment();
        }

        private void btnAddMedicalRecord_Click(object sender, EventArgs e)
        {
            int appointmentID = Convert.ToInt32(dgvAppointmentsList.CurrentRow.Cells[0].Value);
            if (appointmentID == 0)
            {
                MessageBox.Show("Appointment row no select","Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            frmMedicalRecord frm = new frmMedicalRecord(-1,appointmentID);
            frm.ShowDialog();
            _LoadAppointmentData();
            _LoadMedicalReocrdData();
        }
    }
}
