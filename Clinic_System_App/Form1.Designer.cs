using SiticoneNetFrameworkUI;

namespace Clinic_System_App
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.plTopPanel = new System.Windows.Forms.Panel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.siticoneTabControl1 = new SiticoneNetFrameworkUI.SiticoneTabControl();
            this.tpHome = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.tpPatient = new System.Windows.Forms.TabPage();
            this.searchResultUC1 = new Clinic_System_App.SearchResultUC();
            this.dgvPatientsList = new System.Windows.Forms.DataGridView();
            this.plPatient = new System.Windows.Forms.Panel();
            this.btnPatientDelete = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnPatientEdit = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnPatientAdd = new SiticoneNetFrameworkUI.SiticoneButton();
            this.txtPatientSearch = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.tpDoctor = new System.Windows.Forms.TabPage();
            this.dgvDoctorsList = new System.Windows.Forms.DataGridView();
            this.plDoctor = new System.Windows.Forms.Panel();
            this.btnDoctorDelete = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnDoctorEdit = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnDoctorAdd = new SiticoneNetFrameworkUI.SiticoneButton();
            this.tpAppointment = new System.Windows.Forms.TabPage();
            this.dgvAppointmentsList = new System.Windows.Forms.DataGridView();
            this.plAppointment = new System.Windows.Forms.Panel();
            this.btnAddMedicalRecord = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnAppointmentDelete = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnAppointmentEdit = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnAppointmentAdd = new SiticoneNetFrameworkUI.SiticoneButton();
            this.tpMedicalRecord = new System.Windows.Forms.TabPage();
            this.dgvMedicalRecordsList = new System.Windows.Forms.DataGridView();
            this.plMedicalReocrd = new System.Windows.Forms.Panel();
            this.btnEditMedicalRecord = new SiticoneNetFrameworkUI.SiticoneButton();
            this.tpPayment = new System.Windows.Forms.TabPage();
            this.dgvPaymentsLIst = new SiticoneNetFrameworkUI.SiticoneDataGridView();
            this.plPayment = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.siticoneTabControl1.SuspendLayout();
            this.tpHome.SuspendLayout();
            this.tpPatient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientsList)).BeginInit();
            this.plPatient.SuspendLayout();
            this.tpDoctor.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctorsList)).BeginInit();
            this.plDoctor.SuspendLayout();
            this.tpAppointment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentsList)).BeginInit();
            this.plAppointment.SuspendLayout();
            this.tpMedicalRecord.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicalRecordsList)).BeginInit();
            this.plMedicalReocrd.SuspendLayout();
            this.tpPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentsLIst)).BeginInit();
            this.plPayment.SuspendLayout();
            this.SuspendLayout();
            // 
            // plTopPanel
            // 
            this.plTopPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(140)))), ((int)(((byte)(195)))));
            this.plTopPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.plTopPanel.Location = new System.Drawing.Point(0, 0);
            this.plTopPanel.Name = "plTopPanel";
            this.plTopPanel.Size = new System.Drawing.Size(1408, 45);
            this.plTopPanel.TabIndex = 1;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // siticoneTabControl1
            // 
            this.siticoneTabControl1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.siticoneTabControl1.BorderWidth = 1;
            this.siticoneTabControl1.CloseButtonColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.siticoneTabControl1.CloseButtonHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.siticoneTabControl1.CloseButtonSymbolPadding = 0.25F;
            this.siticoneTabControl1.CloseButtonThickness = 1.8F;
            this.siticoneTabControl1.ContextMenuFont = new System.Drawing.Font("Segoe UI", 10F);
            this.siticoneTabControl1.Controls.Add(this.tpHome);
            this.siticoneTabControl1.Controls.Add(this.tpPatient);
            this.siticoneTabControl1.Controls.Add(this.tpDoctor);
            this.siticoneTabControl1.Controls.Add(this.tpAppointment);
            this.siticoneTabControl1.Controls.Add(this.tpMedicalRecord);
            this.siticoneTabControl1.Controls.Add(this.tpPayment);
            this.siticoneTabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.siticoneTabControl1.DragIndicatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.siticoneTabControl1.DrawMode = System.Windows.Forms.TabDrawMode.OwnerDrawFixed;
            this.siticoneTabControl1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.siticoneTabControl1.GhostBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.siticoneTabControl1.GhostForeColor = System.Drawing.Color.White;
            this.siticoneTabControl1.ItemSize = new System.Drawing.Size(160, 40);
            this.siticoneTabControl1.Location = new System.Drawing.Point(0, 45);
            this.siticoneTabControl1.Name = "siticoneTabControl1";
            this.siticoneTabControl1.PinIconHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(128)))), ((int)(((byte)(185)))));
            this.siticoneTabControl1.PinnedIconColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(152)))), ((int)(((byte)(219)))));
            this.siticoneTabControl1.RippleColor = System.Drawing.Color.DarkGray;
            this.siticoneTabControl1.SelectedIndex = 0;
            this.siticoneTabControl1.SelectedTabBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(162)))), ((int)(((byte)(230)))));
            this.siticoneTabControl1.SelectedTabFont = new System.Drawing.Font("Segoe UI", 10F);
            this.siticoneTabControl1.SelectedTabIndicatorColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(30)))), ((int)(((byte)(65)))));
            this.siticoneTabControl1.SelectedTabIndicatorHeight = 2;
            this.siticoneTabControl1.SelectedTextColor = System.Drawing.Color.White;
            this.siticoneTabControl1.SeparatorLineColor = System.Drawing.Color.White;
            this.siticoneTabControl1.SeparatorLineOpacity = 0.3F;
            this.siticoneTabControl1.ShowSeparatorLine = true;
            this.siticoneTabControl1.Size = new System.Drawing.Size(1408, 679);
            this.siticoneTabControl1.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.siticoneTabControl1.TabCornerRadiusBottomLeft = 1;
            this.siticoneTabControl1.TabCornerRadiusBottomRight = 1;
            this.siticoneTabControl1.TabCornerRadiusTopLeft = 1;
            this.siticoneTabControl1.TabCornerRadiusTopRight = 1;
            this.siticoneTabControl1.TabImageSize = 22;
            this.siticoneTabControl1.TabImageTextGap = 6;
            this.siticoneTabControl1.TabIndex = 2;
            this.siticoneTabControl1.UnpinnedIconColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(160)))));
            this.siticoneTabControl1.UnselectedTabColor = System.Drawing.Color.FromArgb(((int)(((byte)(140)))), ((int)(((byte)(200)))), ((int)(((byte)(210)))));
            this.siticoneTabControl1.UnselectedTextColor = System.Drawing.Color.White;
            // 
            // tpHome
            // 
            this.tpHome.BackColor = System.Drawing.Color.Gray;
            this.tpHome.Controls.Add(this.label1);
            this.tpHome.Location = new System.Drawing.Point(4, 44);
            this.tpHome.Name = "tpHome";
            this.tpHome.Padding = new System.Windows.Forms.Padding(3);
            this.tpHome.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpHome, null);
            this.tpHome.TabIndex = 0;
            this.tpHome.Text = "Home";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Red;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(347, 217);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(822, 45);
            this.label1.TabIndex = 0;
            this.label1.Text = "It\'s Clinic System Demo Version Under development";
            // 
            // tpPatient
            // 
            this.tpPatient.Controls.Add(this.searchResultUC1);
            this.tpPatient.Controls.Add(this.dgvPatientsList);
            this.tpPatient.Controls.Add(this.plPatient);
            this.tpPatient.Location = new System.Drawing.Point(4, 44);
            this.tpPatient.Name = "tpPatient";
            this.tpPatient.Padding = new System.Windows.Forms.Padding(3);
            this.tpPatient.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpPatient, null);
            this.tpPatient.TabIndex = 1;
            this.tpPatient.Text = "Patients";
            this.tpPatient.UseVisualStyleBackColor = true;
            // 
            // searchResultUC1
            // 
            this.searchResultUC1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchResultUC1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchResultUC1.Location = new System.Drawing.Point(53, 65);
            this.searchResultUC1.Name = "searchResultUC1";
            this.searchResultUC1.Size = new System.Drawing.Size(360, 72);
            this.searchResultUC1.TabIndex = 4;
            this.searchResultUC1.Visible = false;
            this.searchResultUC1.Click += new System.EventHandler(this.searchResultUC1_Click);
            // 
            // dgvPatientsList
            // 
            this.dgvPatientsList.AllowDrop = true;
            this.dgvPatientsList.AllowUserToAddRows = false;
            this.dgvPatientsList.AllowUserToDeleteRows = false;
            this.dgvPatientsList.AllowUserToOrderColumns = true;
            this.dgvPatientsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatientsList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvPatientsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPatientsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPatientsList.Location = new System.Drawing.Point(3, 93);
            this.dgvPatientsList.MultiSelect = false;
            this.dgvPatientsList.Name = "dgvPatientsList";
            this.dgvPatientsList.ReadOnly = true;
            this.dgvPatientsList.RowHeadersWidth = 51;
            this.dgvPatientsList.RowTemplate.Height = 26;
            this.dgvPatientsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatientsList.Size = new System.Drawing.Size(1394, 535);
            this.dgvPatientsList.TabIndex = 5;
            // 
            // plPatient
            // 
            this.plPatient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.plPatient.Controls.Add(this.btnPatientDelete);
            this.plPatient.Controls.Add(this.btnPatientEdit);
            this.plPatient.Controls.Add(this.btnPatientAdd);
            this.plPatient.Controls.Add(this.txtPatientSearch);
            this.plPatient.Dock = System.Windows.Forms.DockStyle.Top;
            this.plPatient.Location = new System.Drawing.Point(3, 3);
            this.plPatient.Name = "plPatient";
            this.plPatient.Size = new System.Drawing.Size(1394, 90);
            this.plPatient.TabIndex = 3;
            // 
            // btnPatientDelete
            // 
            this.btnPatientDelete.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnPatientDelete.AccessibleName = "Delete";
            this.btnPatientDelete.AutoSizeBasedOnText = false;
            this.btnPatientDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnPatientDelete.BadgeBackColor = System.Drawing.Color.Black;
            this.btnPatientDelete.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPatientDelete.BadgeValue = 0;
            this.btnPatientDelete.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnPatientDelete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnPatientDelete.BorderWidth = 1;
            this.btnPatientDelete.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(63)))), ((int)(((byte)(94)))));
            this.btnPatientDelete.ButtonImage = null;
            this.btnPatientDelete.ButtonTextLeftPadding = 0;
            this.btnPatientDelete.CanBeep = true;
            this.btnPatientDelete.CanGlow = false;
            this.btnPatientDelete.CanShake = true;
            this.btnPatientDelete.ContextMenuStripEx = null;
            this.btnPatientDelete.CornerRadiusBottomLeft = 6;
            this.btnPatientDelete.CornerRadiusBottomRight = 6;
            this.btnPatientDelete.CornerRadiusTopLeft = 6;
            this.btnPatientDelete.CornerRadiusTopRight = 6;
            this.btnPatientDelete.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnPatientDelete.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnPatientDelete.EnableLongPress = false;
            this.btnPatientDelete.EnableRippleEffect = true;
            this.btnPatientDelete.EnableShadow = false;
            this.btnPatientDelete.EnableTextWrapping = false;
            this.btnPatientDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnPatientDelete.ForeColor = System.Drawing.Color.White;
            this.btnPatientDelete.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPatientDelete.GlowIntensity = 100;
            this.btnPatientDelete.GlowRadius = 20F;
            this.btnPatientDelete.GradientBackground = false;
            this.btnPatientDelete.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnPatientDelete.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnPatientDelete.HintText = null;
            this.btnPatientDelete.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnPatientDelete.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientDelete.HoverTextColor = System.Drawing.Color.Snow;
            this.btnPatientDelete.HoverTransitionDuration = 140;
            this.btnPatientDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPatientDelete.ImagePadding = 5;
            this.btnPatientDelete.ImageSize = new System.Drawing.Size(16, 16);
            this.btnPatientDelete.IsRadial = false;
            this.btnPatientDelete.IsReadOnly = false;
            this.btnPatientDelete.IsToggleButton = false;
            this.btnPatientDelete.IsToggled = false;
            this.btnPatientDelete.Location = new System.Drawing.Point(891, 16);
            this.btnPatientDelete.LongPressDurationMS = 1000;
            this.btnPatientDelete.Name = "btnPatientDelete";
            this.btnPatientDelete.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientDelete.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnPatientDelete.ParticleCount = 15;
            this.btnPatientDelete.PressAnimationScale = 0.97F;
            this.btnPatientDelete.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(18)))), ((int)(((byte)(60)))));
            this.btnPatientDelete.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientDelete.PressTransitionDuration = 90;
            this.btnPatientDelete.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnPatientDelete.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientDelete.RippleRadiusMultiplier = 0.6F;
            this.btnPatientDelete.ShadowBlur = 5;
            this.btnPatientDelete.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientDelete.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnPatientDelete.ShakeDuration = 500;
            this.btnPatientDelete.ShakeIntensity = 5;
            this.btnPatientDelete.Size = new System.Drawing.Size(115, 40);
            this.btnPatientDelete.TabIndex = 3;
            this.btnPatientDelete.Text = "Delete";
            this.btnPatientDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPatientDelete.TextColor = System.Drawing.Color.Snow;
            this.btnPatientDelete.TooltipText = null;
            this.btnPatientDelete.UseAdvancedRendering = true;
            this.btnPatientDelete.UseParticles = false;
            this.btnPatientDelete.Click += new System.EventHandler(this.btnPatientDelete_Click);
            // 
            // btnPatientEdit
            // 
            this.btnPatientEdit.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnPatientEdit.AccessibleName = "Edit";
            this.btnPatientEdit.AutoSizeBasedOnText = false;
            this.btnPatientEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnPatientEdit.BadgeBackColor = System.Drawing.Color.Black;
            this.btnPatientEdit.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPatientEdit.BadgeValue = 0;
            this.btnPatientEdit.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnPatientEdit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnPatientEdit.BorderWidth = 1;
            this.btnPatientEdit.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.btnPatientEdit.ButtonImage = null;
            this.btnPatientEdit.ButtonTextLeftPadding = 0;
            this.btnPatientEdit.CanBeep = true;
            this.btnPatientEdit.CanGlow = false;
            this.btnPatientEdit.CanShake = true;
            this.btnPatientEdit.ContextMenuStripEx = null;
            this.btnPatientEdit.CornerRadiusBottomLeft = 6;
            this.btnPatientEdit.CornerRadiusBottomRight = 6;
            this.btnPatientEdit.CornerRadiusTopLeft = 6;
            this.btnPatientEdit.CornerRadiusTopRight = 6;
            this.btnPatientEdit.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnPatientEdit.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnPatientEdit.EnableLongPress = false;
            this.btnPatientEdit.EnableRippleEffect = true;
            this.btnPatientEdit.EnableShadow = false;
            this.btnPatientEdit.EnableTextWrapping = false;
            this.btnPatientEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnPatientEdit.ForeColor = System.Drawing.Color.White;
            this.btnPatientEdit.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPatientEdit.GlowIntensity = 100;
            this.btnPatientEdit.GlowRadius = 20F;
            this.btnPatientEdit.GradientBackground = false;
            this.btnPatientEdit.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnPatientEdit.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnPatientEdit.HintText = null;
            this.btnPatientEdit.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnPatientEdit.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientEdit.HoverTextColor = System.Drawing.Color.Snow;
            this.btnPatientEdit.HoverTransitionDuration = 140;
            this.btnPatientEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPatientEdit.ImagePadding = 5;
            this.btnPatientEdit.ImageSize = new System.Drawing.Size(16, 16);
            this.btnPatientEdit.IsRadial = false;
            this.btnPatientEdit.IsReadOnly = false;
            this.btnPatientEdit.IsToggleButton = false;
            this.btnPatientEdit.IsToggled = false;
            this.btnPatientEdit.Location = new System.Drawing.Point(751, 16);
            this.btnPatientEdit.LongPressDurationMS = 1000;
            this.btnPatientEdit.Name = "btnPatientEdit";
            this.btnPatientEdit.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientEdit.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnPatientEdit.ParticleCount = 15;
            this.btnPatientEdit.PressAnimationScale = 0.97F;
            this.btnPatientEdit.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPatientEdit.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientEdit.PressTransitionDuration = 90;
            this.btnPatientEdit.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnPatientEdit.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientEdit.RippleRadiusMultiplier = 0.6F;
            this.btnPatientEdit.ShadowBlur = 5;
            this.btnPatientEdit.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientEdit.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnPatientEdit.ShakeDuration = 500;
            this.btnPatientEdit.ShakeIntensity = 5;
            this.btnPatientEdit.Size = new System.Drawing.Size(115, 40);
            this.btnPatientEdit.TabIndex = 2;
            this.btnPatientEdit.Text = "Edit";
            this.btnPatientEdit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPatientEdit.TextColor = System.Drawing.Color.Snow;
            this.btnPatientEdit.TooltipText = null;
            this.btnPatientEdit.UseAdvancedRendering = true;
            this.btnPatientEdit.UseParticles = false;
            this.btnPatientEdit.Click += new System.EventHandler(this.btnPatientEdit_Click);
            // 
            // btnPatientAdd
            // 
            this.btnPatientAdd.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnPatientAdd.AccessibleName = "Add";
            this.btnPatientAdd.AutoSizeBasedOnText = false;
            this.btnPatientAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnPatientAdd.BadgeBackColor = System.Drawing.Color.Black;
            this.btnPatientAdd.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPatientAdd.BadgeValue = 0;
            this.btnPatientAdd.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnPatientAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnPatientAdd.BorderWidth = 1;
            this.btnPatientAdd.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnPatientAdd.ButtonImage = null;
            this.btnPatientAdd.ButtonTextLeftPadding = 0;
            this.btnPatientAdd.CanBeep = true;
            this.btnPatientAdd.CanGlow = false;
            this.btnPatientAdd.CanShake = true;
            this.btnPatientAdd.ContextMenuStripEx = null;
            this.btnPatientAdd.CornerRadiusBottomLeft = 6;
            this.btnPatientAdd.CornerRadiusBottomRight = 6;
            this.btnPatientAdd.CornerRadiusTopLeft = 6;
            this.btnPatientAdd.CornerRadiusTopRight = 6;
            this.btnPatientAdd.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnPatientAdd.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnPatientAdd.EnableLongPress = false;
            this.btnPatientAdd.EnableRippleEffect = true;
            this.btnPatientAdd.EnableShadow = false;
            this.btnPatientAdd.EnableTextWrapping = false;
            this.btnPatientAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnPatientAdd.ForeColor = System.Drawing.Color.White;
            this.btnPatientAdd.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnPatientAdd.GlowIntensity = 100;
            this.btnPatientAdd.GlowRadius = 20F;
            this.btnPatientAdd.GradientBackground = false;
            this.btnPatientAdd.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnPatientAdd.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnPatientAdd.HintText = null;
            this.btnPatientAdd.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnPatientAdd.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientAdd.HoverTextColor = System.Drawing.Color.Snow;
            this.btnPatientAdd.HoverTransitionDuration = 140;
            this.btnPatientAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPatientAdd.ImagePadding = 5;
            this.btnPatientAdd.ImageSize = new System.Drawing.Size(16, 16);
            this.btnPatientAdd.IsRadial = false;
            this.btnPatientAdd.IsReadOnly = false;
            this.btnPatientAdd.IsToggleButton = false;
            this.btnPatientAdd.IsToggled = false;
            this.btnPatientAdd.Location = new System.Drawing.Point(601, 16);
            this.btnPatientAdd.LongPressDurationMS = 1000;
            this.btnPatientAdd.Name = "btnPatientAdd";
            this.btnPatientAdd.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientAdd.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnPatientAdd.ParticleCount = 15;
            this.btnPatientAdd.PressAnimationScale = 0.97F;
            this.btnPatientAdd.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnPatientAdd.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnPatientAdd.PressTransitionDuration = 90;
            this.btnPatientAdd.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnPatientAdd.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientAdd.RippleRadiusMultiplier = 0.6F;
            this.btnPatientAdd.ShadowBlur = 5;
            this.btnPatientAdd.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnPatientAdd.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnPatientAdd.ShakeDuration = 500;
            this.btnPatientAdd.ShakeIntensity = 5;
            this.btnPatientAdd.Size = new System.Drawing.Size(115, 40);
            this.btnPatientAdd.TabIndex = 1;
            this.btnPatientAdd.Text = "Add";
            this.btnPatientAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnPatientAdd.TextColor = System.Drawing.Color.Snow;
            this.btnPatientAdd.TooltipText = null;
            this.btnPatientAdd.UseAdvancedRendering = true;
            this.btnPatientAdd.UseParticles = false;
            this.btnPatientAdd.Click += new System.EventHandler(this.btnPatientAdd_Click);
            // 
            // txtPatientSearch
            // 
            this.txtPatientSearch.AccessibleDescription = "A customizable text input field.";
            this.txtPatientSearch.AccessibleName = "Text Box";
            this.txtPatientSearch.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPatientSearch.BackColor = System.Drawing.Color.Transparent;
            this.txtPatientSearch.BlinkCount = 3;
            this.txtPatientSearch.BlinkShadow = false;
            this.txtPatientSearch.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtPatientSearch.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtPatientSearch.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientSearch.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientSearch.CanShake = true;
            this.txtPatientSearch.ContinuousBlink = false;
            this.txtPatientSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPatientSearch.CursorBlinkRate = 500;
            this.txtPatientSearch.CursorColor = System.Drawing.Color.Black;
            this.txtPatientSearch.CursorHeight = 26;
            this.txtPatientSearch.CursorOffset = 0;
            this.txtPatientSearch.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPatientSearch.CursorWidth = 1;
            this.txtPatientSearch.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPatientSearch.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPatientSearch.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPatientSearch.EnableDropShadow = false;
            this.txtPatientSearch.FillColor1 = System.Drawing.Color.White;
            this.txtPatientSearch.FillColor2 = System.Drawing.Color.White;
            this.txtPatientSearch.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtPatientSearch.ForeColor = System.Drawing.Color.DimGray;
            this.txtPatientSearch.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPatientSearch.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPatientSearch.IsEnabled = true;
            this.txtPatientSearch.Location = new System.Drawing.Point(50, 25);
            this.txtPatientSearch.Name = "txtPatientSearch";
            this.txtPatientSearch.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtPatientSearch.PlaceholderText = "Search Patient";
            this.txtPatientSearch.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPatientSearch.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPatientSearch.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPatientSearch.ReadOnlyFillColor2 = System.Drawing.Color.WhiteSmoke;
            this.txtPatientSearch.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPatientSearch.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientSearch.ShadowAnimationDuration = 1;
            this.txtPatientSearch.ShadowBlur = 10;
            this.txtPatientSearch.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPatientSearch.Size = new System.Drawing.Size(360, 40);
            this.txtPatientSearch.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.txtPatientSearch.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientSearch.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPatientSearch.SolidFillColor = System.Drawing.Color.White;
            this.txtPatientSearch.TabIndex = 0;
            this.txtPatientSearch.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPatientSearch.ValidationErrorMessage = "Invalid input.";
            this.txtPatientSearch.ValidationFunction = null;
            this.txtPatientSearch.TextChanged += new System.EventHandler(this.txtPatientSearch_TextChanged);
            // 
            // tpDoctor
            // 
            this.tpDoctor.Controls.Add(this.dgvDoctorsList);
            this.tpDoctor.Controls.Add(this.plDoctor);
            this.tpDoctor.Location = new System.Drawing.Point(4, 44);
            this.tpDoctor.Name = "tpDoctor";
            this.tpDoctor.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpDoctor, null);
            this.tpDoctor.TabIndex = 2;
            this.tpDoctor.Text = "Doctors";
            this.tpDoctor.UseVisualStyleBackColor = true;
            // 
            // dgvDoctorsList
            // 
            this.dgvDoctorsList.AllowDrop = true;
            this.dgvDoctorsList.AllowUserToAddRows = false;
            this.dgvDoctorsList.AllowUserToDeleteRows = false;
            this.dgvDoctorsList.AllowUserToOrderColumns = true;
            this.dgvDoctorsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoctorsList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvDoctorsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDoctorsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDoctorsList.Location = new System.Drawing.Point(0, 90);
            this.dgvDoctorsList.MultiSelect = false;
            this.dgvDoctorsList.Name = "dgvDoctorsList";
            this.dgvDoctorsList.ReadOnly = true;
            this.dgvDoctorsList.RowHeadersWidth = 51;
            this.dgvDoctorsList.RowTemplate.Height = 26;
            this.dgvDoctorsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoctorsList.Size = new System.Drawing.Size(1400, 541);
            this.dgvDoctorsList.TabIndex = 6;
            // 
            // plDoctor
            // 
            this.plDoctor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.plDoctor.Controls.Add(this.btnDoctorDelete);
            this.plDoctor.Controls.Add(this.btnDoctorEdit);
            this.plDoctor.Controls.Add(this.btnDoctorAdd);
            this.plDoctor.Dock = System.Windows.Forms.DockStyle.Top;
            this.plDoctor.Location = new System.Drawing.Point(0, 0);
            this.plDoctor.Name = "plDoctor";
            this.plDoctor.Size = new System.Drawing.Size(1400, 90);
            this.plDoctor.TabIndex = 7;
            // 
            // btnDoctorDelete
            // 
            this.btnDoctorDelete.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnDoctorDelete.AccessibleName = "Delete";
            this.btnDoctorDelete.AutoSizeBasedOnText = false;
            this.btnDoctorDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnDoctorDelete.BadgeBackColor = System.Drawing.Color.Black;
            this.btnDoctorDelete.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDoctorDelete.BadgeValue = 0;
            this.btnDoctorDelete.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnDoctorDelete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnDoctorDelete.BorderWidth = 1;
            this.btnDoctorDelete.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(63)))), ((int)(((byte)(94)))));
            this.btnDoctorDelete.ButtonImage = null;
            this.btnDoctorDelete.ButtonTextLeftPadding = 0;
            this.btnDoctorDelete.CanBeep = true;
            this.btnDoctorDelete.CanGlow = false;
            this.btnDoctorDelete.CanShake = true;
            this.btnDoctorDelete.ContextMenuStripEx = null;
            this.btnDoctorDelete.CornerRadiusBottomLeft = 6;
            this.btnDoctorDelete.CornerRadiusBottomRight = 6;
            this.btnDoctorDelete.CornerRadiusTopLeft = 6;
            this.btnDoctorDelete.CornerRadiusTopRight = 6;
            this.btnDoctorDelete.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnDoctorDelete.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnDoctorDelete.EnableLongPress = false;
            this.btnDoctorDelete.EnableRippleEffect = true;
            this.btnDoctorDelete.EnableShadow = false;
            this.btnDoctorDelete.EnableTextWrapping = false;
            this.btnDoctorDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnDoctorDelete.ForeColor = System.Drawing.Color.White;
            this.btnDoctorDelete.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDoctorDelete.GlowIntensity = 100;
            this.btnDoctorDelete.GlowRadius = 20F;
            this.btnDoctorDelete.GradientBackground = false;
            this.btnDoctorDelete.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnDoctorDelete.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnDoctorDelete.HintText = null;
            this.btnDoctorDelete.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnDoctorDelete.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorDelete.HoverTextColor = System.Drawing.Color.Snow;
            this.btnDoctorDelete.HoverTransitionDuration = 140;
            this.btnDoctorDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctorDelete.ImagePadding = 5;
            this.btnDoctorDelete.ImageSize = new System.Drawing.Size(16, 16);
            this.btnDoctorDelete.IsRadial = false;
            this.btnDoctorDelete.IsReadOnly = false;
            this.btnDoctorDelete.IsToggleButton = false;
            this.btnDoctorDelete.IsToggled = false;
            this.btnDoctorDelete.Location = new System.Drawing.Point(891, 16);
            this.btnDoctorDelete.LongPressDurationMS = 1000;
            this.btnDoctorDelete.Name = "btnDoctorDelete";
            this.btnDoctorDelete.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorDelete.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnDoctorDelete.ParticleCount = 15;
            this.btnDoctorDelete.PressAnimationScale = 0.97F;
            this.btnDoctorDelete.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(18)))), ((int)(((byte)(60)))));
            this.btnDoctorDelete.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorDelete.PressTransitionDuration = 90;
            this.btnDoctorDelete.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnDoctorDelete.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorDelete.RippleRadiusMultiplier = 0.6F;
            this.btnDoctorDelete.ShadowBlur = 5;
            this.btnDoctorDelete.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorDelete.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnDoctorDelete.ShakeDuration = 500;
            this.btnDoctorDelete.ShakeIntensity = 5;
            this.btnDoctorDelete.Size = new System.Drawing.Size(115, 40);
            this.btnDoctorDelete.TabIndex = 3;
            this.btnDoctorDelete.Text = "Delete";
            this.btnDoctorDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDoctorDelete.TextColor = System.Drawing.Color.Snow;
            this.btnDoctorDelete.TooltipText = null;
            this.btnDoctorDelete.UseAdvancedRendering = true;
            this.btnDoctorDelete.UseParticles = false;
            this.btnDoctorDelete.Click += new System.EventHandler(this.btnDoctorDelete_Click);
            // 
            // btnDoctorEdit
            // 
            this.btnDoctorEdit.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnDoctorEdit.AccessibleName = "Edit";
            this.btnDoctorEdit.AutoSizeBasedOnText = false;
            this.btnDoctorEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnDoctorEdit.BadgeBackColor = System.Drawing.Color.Black;
            this.btnDoctorEdit.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDoctorEdit.BadgeValue = 0;
            this.btnDoctorEdit.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnDoctorEdit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnDoctorEdit.BorderWidth = 1;
            this.btnDoctorEdit.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.btnDoctorEdit.ButtonImage = null;
            this.btnDoctorEdit.ButtonTextLeftPadding = 0;
            this.btnDoctorEdit.CanBeep = true;
            this.btnDoctorEdit.CanGlow = false;
            this.btnDoctorEdit.CanShake = true;
            this.btnDoctorEdit.ContextMenuStripEx = null;
            this.btnDoctorEdit.CornerRadiusBottomLeft = 6;
            this.btnDoctorEdit.CornerRadiusBottomRight = 6;
            this.btnDoctorEdit.CornerRadiusTopLeft = 6;
            this.btnDoctorEdit.CornerRadiusTopRight = 6;
            this.btnDoctorEdit.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnDoctorEdit.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnDoctorEdit.EnableLongPress = false;
            this.btnDoctorEdit.EnableRippleEffect = true;
            this.btnDoctorEdit.EnableShadow = false;
            this.btnDoctorEdit.EnableTextWrapping = false;
            this.btnDoctorEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnDoctorEdit.ForeColor = System.Drawing.Color.White;
            this.btnDoctorEdit.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDoctorEdit.GlowIntensity = 100;
            this.btnDoctorEdit.GlowRadius = 20F;
            this.btnDoctorEdit.GradientBackground = false;
            this.btnDoctorEdit.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnDoctorEdit.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnDoctorEdit.HintText = null;
            this.btnDoctorEdit.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnDoctorEdit.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorEdit.HoverTextColor = System.Drawing.Color.Snow;
            this.btnDoctorEdit.HoverTransitionDuration = 140;
            this.btnDoctorEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctorEdit.ImagePadding = 5;
            this.btnDoctorEdit.ImageSize = new System.Drawing.Size(16, 16);
            this.btnDoctorEdit.IsRadial = false;
            this.btnDoctorEdit.IsReadOnly = false;
            this.btnDoctorEdit.IsToggleButton = false;
            this.btnDoctorEdit.IsToggled = false;
            this.btnDoctorEdit.Location = new System.Drawing.Point(751, 16);
            this.btnDoctorEdit.LongPressDurationMS = 1000;
            this.btnDoctorEdit.Name = "btnDoctorEdit";
            this.btnDoctorEdit.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorEdit.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnDoctorEdit.ParticleCount = 15;
            this.btnDoctorEdit.PressAnimationScale = 0.97F;
            this.btnDoctorEdit.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnDoctorEdit.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorEdit.PressTransitionDuration = 90;
            this.btnDoctorEdit.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnDoctorEdit.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorEdit.RippleRadiusMultiplier = 0.6F;
            this.btnDoctorEdit.ShadowBlur = 5;
            this.btnDoctorEdit.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorEdit.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnDoctorEdit.ShakeDuration = 500;
            this.btnDoctorEdit.ShakeIntensity = 5;
            this.btnDoctorEdit.Size = new System.Drawing.Size(115, 40);
            this.btnDoctorEdit.TabIndex = 2;
            this.btnDoctorEdit.Text = "Edit";
            this.btnDoctorEdit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDoctorEdit.TextColor = System.Drawing.Color.Snow;
            this.btnDoctorEdit.TooltipText = null;
            this.btnDoctorEdit.UseAdvancedRendering = true;
            this.btnDoctorEdit.UseParticles = false;
            this.btnDoctorEdit.Click += new System.EventHandler(this.btnDoctorEdit_Click);
            // 
            // btnDoctorAdd
            // 
            this.btnDoctorAdd.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnDoctorAdd.AccessibleName = "Add";
            this.btnDoctorAdd.AutoSizeBasedOnText = false;
            this.btnDoctorAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnDoctorAdd.BadgeBackColor = System.Drawing.Color.Black;
            this.btnDoctorAdd.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnDoctorAdd.BadgeValue = 0;
            this.btnDoctorAdd.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnDoctorAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnDoctorAdd.BorderWidth = 1;
            this.btnDoctorAdd.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnDoctorAdd.ButtonImage = null;
            this.btnDoctorAdd.ButtonTextLeftPadding = 0;
            this.btnDoctorAdd.CanBeep = true;
            this.btnDoctorAdd.CanGlow = false;
            this.btnDoctorAdd.CanShake = true;
            this.btnDoctorAdd.ContextMenuStripEx = null;
            this.btnDoctorAdd.CornerRadiusBottomLeft = 6;
            this.btnDoctorAdd.CornerRadiusBottomRight = 6;
            this.btnDoctorAdd.CornerRadiusTopLeft = 6;
            this.btnDoctorAdd.CornerRadiusTopRight = 6;
            this.btnDoctorAdd.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnDoctorAdd.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnDoctorAdd.EnableLongPress = false;
            this.btnDoctorAdd.EnableRippleEffect = true;
            this.btnDoctorAdd.EnableShadow = false;
            this.btnDoctorAdd.EnableTextWrapping = false;
            this.btnDoctorAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnDoctorAdd.ForeColor = System.Drawing.Color.White;
            this.btnDoctorAdd.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnDoctorAdd.GlowIntensity = 100;
            this.btnDoctorAdd.GlowRadius = 20F;
            this.btnDoctorAdd.GradientBackground = false;
            this.btnDoctorAdd.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnDoctorAdd.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnDoctorAdd.HintText = null;
            this.btnDoctorAdd.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnDoctorAdd.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorAdd.HoverTextColor = System.Drawing.Color.Snow;
            this.btnDoctorAdd.HoverTransitionDuration = 140;
            this.btnDoctorAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDoctorAdd.ImagePadding = 5;
            this.btnDoctorAdd.ImageSize = new System.Drawing.Size(16, 16);
            this.btnDoctorAdd.IsRadial = false;
            this.btnDoctorAdd.IsReadOnly = false;
            this.btnDoctorAdd.IsToggleButton = false;
            this.btnDoctorAdd.IsToggled = false;
            this.btnDoctorAdd.Location = new System.Drawing.Point(601, 16);
            this.btnDoctorAdd.LongPressDurationMS = 1000;
            this.btnDoctorAdd.Name = "btnDoctorAdd";
            this.btnDoctorAdd.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorAdd.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnDoctorAdd.ParticleCount = 15;
            this.btnDoctorAdd.PressAnimationScale = 0.97F;
            this.btnDoctorAdd.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnDoctorAdd.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnDoctorAdd.PressTransitionDuration = 90;
            this.btnDoctorAdd.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnDoctorAdd.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorAdd.RippleRadiusMultiplier = 0.6F;
            this.btnDoctorAdd.ShadowBlur = 5;
            this.btnDoctorAdd.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnDoctorAdd.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnDoctorAdd.ShakeDuration = 500;
            this.btnDoctorAdd.ShakeIntensity = 5;
            this.btnDoctorAdd.Size = new System.Drawing.Size(115, 40);
            this.btnDoctorAdd.TabIndex = 1;
            this.btnDoctorAdd.Text = "Add";
            this.btnDoctorAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnDoctorAdd.TextColor = System.Drawing.Color.Snow;
            this.btnDoctorAdd.TooltipText = null;
            this.btnDoctorAdd.UseAdvancedRendering = true;
            this.btnDoctorAdd.UseParticles = false;
            this.btnDoctorAdd.Click += new System.EventHandler(this.btnDoctorAdd_Click);
            // 
            // tpAppointment
            // 
            this.tpAppointment.Controls.Add(this.dgvAppointmentsList);
            this.tpAppointment.Controls.Add(this.plAppointment);
            this.tpAppointment.Location = new System.Drawing.Point(4, 44);
            this.tpAppointment.Name = "tpAppointment";
            this.tpAppointment.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpAppointment, null);
            this.tpAppointment.TabIndex = 3;
            this.tpAppointment.Text = "Appointments";
            this.tpAppointment.UseVisualStyleBackColor = true;
            // 
            // dgvAppointmentsList
            // 
            this.dgvAppointmentsList.AllowDrop = true;
            this.dgvAppointmentsList.AllowUserToAddRows = false;
            this.dgvAppointmentsList.AllowUserToDeleteRows = false;
            this.dgvAppointmentsList.AllowUserToOrderColumns = true;
            this.dgvAppointmentsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointmentsList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvAppointmentsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAppointmentsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAppointmentsList.Location = new System.Drawing.Point(0, 90);
            this.dgvAppointmentsList.MultiSelect = false;
            this.dgvAppointmentsList.Name = "dgvAppointmentsList";
            this.dgvAppointmentsList.ReadOnly = true;
            this.dgvAppointmentsList.RowHeadersWidth = 51;
            this.dgvAppointmentsList.RowTemplate.Height = 26;
            this.dgvAppointmentsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointmentsList.Size = new System.Drawing.Size(1400, 541);
            this.dgvAppointmentsList.TabIndex = 8;
            // 
            // plAppointment
            // 
            this.plAppointment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.plAppointment.Controls.Add(this.btnAddMedicalRecord);
            this.plAppointment.Controls.Add(this.btnAppointmentDelete);
            this.plAppointment.Controls.Add(this.btnAppointmentEdit);
            this.plAppointment.Controls.Add(this.btnAppointmentAdd);
            this.plAppointment.Dock = System.Windows.Forms.DockStyle.Top;
            this.plAppointment.Location = new System.Drawing.Point(0, 0);
            this.plAppointment.Name = "plAppointment";
            this.plAppointment.Size = new System.Drawing.Size(1400, 90);
            this.plAppointment.TabIndex = 9;
            // 
            // btnAddMedicalRecord
            // 
            this.btnAddMedicalRecord.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnAddMedicalRecord.AccessibleName = "Add Medical Record";
            this.btnAddMedicalRecord.AutoSizeBasedOnText = false;
            this.btnAddMedicalRecord.BackColor = System.Drawing.Color.Transparent;
            this.btnAddMedicalRecord.BadgeBackColor = System.Drawing.Color.Black;
            this.btnAddMedicalRecord.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnAddMedicalRecord.BadgeValue = 0;
            this.btnAddMedicalRecord.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnAddMedicalRecord.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnAddMedicalRecord.BorderWidth = 1;
            this.btnAddMedicalRecord.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(160)))), ((int)(((byte)(180)))));
            this.btnAddMedicalRecord.ButtonImage = null;
            this.btnAddMedicalRecord.ButtonTextLeftPadding = 0;
            this.btnAddMedicalRecord.CanBeep = true;
            this.btnAddMedicalRecord.CanGlow = false;
            this.btnAddMedicalRecord.CanShake = true;
            this.btnAddMedicalRecord.ContextMenuStripEx = null;
            this.btnAddMedicalRecord.CornerRadiusBottomLeft = 6;
            this.btnAddMedicalRecord.CornerRadiusBottomRight = 6;
            this.btnAddMedicalRecord.CornerRadiusTopLeft = 6;
            this.btnAddMedicalRecord.CornerRadiusTopRight = 6;
            this.btnAddMedicalRecord.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnAddMedicalRecord.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnAddMedicalRecord.EnableLongPress = false;
            this.btnAddMedicalRecord.EnableRippleEffect = true;
            this.btnAddMedicalRecord.EnableShadow = false;
            this.btnAddMedicalRecord.EnableTextWrapping = false;
            this.btnAddMedicalRecord.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnAddMedicalRecord.ForeColor = System.Drawing.Color.White;
            this.btnAddMedicalRecord.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddMedicalRecord.GlowIntensity = 100;
            this.btnAddMedicalRecord.GlowRadius = 20F;
            this.btnAddMedicalRecord.GradientBackground = false;
            this.btnAddMedicalRecord.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnAddMedicalRecord.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAddMedicalRecord.HintText = null;
            this.btnAddMedicalRecord.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAddMedicalRecord.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAddMedicalRecord.HoverTextColor = System.Drawing.Color.Snow;
            this.btnAddMedicalRecord.HoverTransitionDuration = 140;
            this.btnAddMedicalRecord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddMedicalRecord.ImagePadding = 5;
            this.btnAddMedicalRecord.ImageSize = new System.Drawing.Size(16, 16);
            this.btnAddMedicalRecord.IsRadial = false;
            this.btnAddMedicalRecord.IsReadOnly = false;
            this.btnAddMedicalRecord.IsToggleButton = false;
            this.btnAddMedicalRecord.IsToggled = false;
            this.btnAddMedicalRecord.Location = new System.Drawing.Point(1126, 16);
            this.btnAddMedicalRecord.LongPressDurationMS = 1000;
            this.btnAddMedicalRecord.Name = "btnAddMedicalRecord";
            this.btnAddMedicalRecord.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAddMedicalRecord.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnAddMedicalRecord.ParticleCount = 15;
            this.btnAddMedicalRecord.PressAnimationScale = 0.97F;
            this.btnAddMedicalRecord.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAddMedicalRecord.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAddMedicalRecord.PressTransitionDuration = 90;
            this.btnAddMedicalRecord.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnAddMedicalRecord.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAddMedicalRecord.RippleRadiusMultiplier = 0.6F;
            this.btnAddMedicalRecord.ShadowBlur = 5;
            this.btnAddMedicalRecord.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAddMedicalRecord.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnAddMedicalRecord.ShakeDuration = 500;
            this.btnAddMedicalRecord.ShakeIntensity = 5;
            this.btnAddMedicalRecord.Size = new System.Drawing.Size(235, 40);
            this.btnAddMedicalRecord.TabIndex = 4;
            this.btnAddMedicalRecord.Text = "Add Medical Record";
            this.btnAddMedicalRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAddMedicalRecord.TextColor = System.Drawing.Color.Snow;
            this.btnAddMedicalRecord.TooltipText = null;
            this.btnAddMedicalRecord.UseAdvancedRendering = true;
            this.btnAddMedicalRecord.UseParticles = false;
            this.btnAddMedicalRecord.Click += new System.EventHandler(this.btnAddMedicalRecord_Click);
            // 
            // btnAppointmentDelete
            // 
            this.btnAppointmentDelete.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnAppointmentDelete.AccessibleName = "Delete";
            this.btnAppointmentDelete.AutoSizeBasedOnText = false;
            this.btnAppointmentDelete.BackColor = System.Drawing.Color.Transparent;
            this.btnAppointmentDelete.BadgeBackColor = System.Drawing.Color.Black;
            this.btnAppointmentDelete.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnAppointmentDelete.BadgeValue = 0;
            this.btnAppointmentDelete.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnAppointmentDelete.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnAppointmentDelete.BorderWidth = 1;
            this.btnAppointmentDelete.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(63)))), ((int)(((byte)(94)))));
            this.btnAppointmentDelete.ButtonImage = null;
            this.btnAppointmentDelete.ButtonTextLeftPadding = 0;
            this.btnAppointmentDelete.CanBeep = true;
            this.btnAppointmentDelete.CanGlow = false;
            this.btnAppointmentDelete.CanShake = true;
            this.btnAppointmentDelete.ContextMenuStripEx = null;
            this.btnAppointmentDelete.CornerRadiusBottomLeft = 6;
            this.btnAppointmentDelete.CornerRadiusBottomRight = 6;
            this.btnAppointmentDelete.CornerRadiusTopLeft = 6;
            this.btnAppointmentDelete.CornerRadiusTopRight = 6;
            this.btnAppointmentDelete.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnAppointmentDelete.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnAppointmentDelete.EnableLongPress = false;
            this.btnAppointmentDelete.EnableRippleEffect = true;
            this.btnAppointmentDelete.EnableShadow = false;
            this.btnAppointmentDelete.EnableTextWrapping = false;
            this.btnAppointmentDelete.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnAppointmentDelete.ForeColor = System.Drawing.Color.White;
            this.btnAppointmentDelete.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAppointmentDelete.GlowIntensity = 100;
            this.btnAppointmentDelete.GlowRadius = 20F;
            this.btnAppointmentDelete.GradientBackground = false;
            this.btnAppointmentDelete.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnAppointmentDelete.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAppointmentDelete.HintText = null;
            this.btnAppointmentDelete.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(29)))), ((int)(((byte)(72)))));
            this.btnAppointmentDelete.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentDelete.HoverTextColor = System.Drawing.Color.Snow;
            this.btnAppointmentDelete.HoverTransitionDuration = 140;
            this.btnAppointmentDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointmentDelete.ImagePadding = 5;
            this.btnAppointmentDelete.ImageSize = new System.Drawing.Size(16, 16);
            this.btnAppointmentDelete.IsRadial = false;
            this.btnAppointmentDelete.IsReadOnly = false;
            this.btnAppointmentDelete.IsToggleButton = false;
            this.btnAppointmentDelete.IsToggled = false;
            this.btnAppointmentDelete.Location = new System.Drawing.Point(891, 16);
            this.btnAppointmentDelete.LongPressDurationMS = 1000;
            this.btnAppointmentDelete.Name = "btnAppointmentDelete";
            this.btnAppointmentDelete.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentDelete.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnAppointmentDelete.ParticleCount = 15;
            this.btnAppointmentDelete.PressAnimationScale = 0.97F;
            this.btnAppointmentDelete.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(18)))), ((int)(((byte)(60)))));
            this.btnAppointmentDelete.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentDelete.PressTransitionDuration = 90;
            this.btnAppointmentDelete.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnAppointmentDelete.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentDelete.RippleRadiusMultiplier = 0.6F;
            this.btnAppointmentDelete.ShadowBlur = 5;
            this.btnAppointmentDelete.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentDelete.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnAppointmentDelete.ShakeDuration = 500;
            this.btnAppointmentDelete.ShakeIntensity = 5;
            this.btnAppointmentDelete.Size = new System.Drawing.Size(115, 40);
            this.btnAppointmentDelete.TabIndex = 3;
            this.btnAppointmentDelete.Text = "Delete";
            this.btnAppointmentDelete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAppointmentDelete.TextColor = System.Drawing.Color.Snow;
            this.btnAppointmentDelete.TooltipText = null;
            this.btnAppointmentDelete.UseAdvancedRendering = true;
            this.btnAppointmentDelete.UseParticles = false;
            // 
            // btnAppointmentEdit
            // 
            this.btnAppointmentEdit.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnAppointmentEdit.AccessibleName = "Edit";
            this.btnAppointmentEdit.AutoSizeBasedOnText = false;
            this.btnAppointmentEdit.BackColor = System.Drawing.Color.Transparent;
            this.btnAppointmentEdit.BadgeBackColor = System.Drawing.Color.Black;
            this.btnAppointmentEdit.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnAppointmentEdit.BadgeValue = 0;
            this.btnAppointmentEdit.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnAppointmentEdit.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnAppointmentEdit.BorderWidth = 1;
            this.btnAppointmentEdit.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.btnAppointmentEdit.ButtonImage = null;
            this.btnAppointmentEdit.ButtonTextLeftPadding = 0;
            this.btnAppointmentEdit.CanBeep = true;
            this.btnAppointmentEdit.CanGlow = false;
            this.btnAppointmentEdit.CanShake = true;
            this.btnAppointmentEdit.ContextMenuStripEx = null;
            this.btnAppointmentEdit.CornerRadiusBottomLeft = 6;
            this.btnAppointmentEdit.CornerRadiusBottomRight = 6;
            this.btnAppointmentEdit.CornerRadiusTopLeft = 6;
            this.btnAppointmentEdit.CornerRadiusTopRight = 6;
            this.btnAppointmentEdit.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnAppointmentEdit.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnAppointmentEdit.EnableLongPress = false;
            this.btnAppointmentEdit.EnableRippleEffect = true;
            this.btnAppointmentEdit.EnableShadow = false;
            this.btnAppointmentEdit.EnableTextWrapping = false;
            this.btnAppointmentEdit.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnAppointmentEdit.ForeColor = System.Drawing.Color.White;
            this.btnAppointmentEdit.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAppointmentEdit.GlowIntensity = 100;
            this.btnAppointmentEdit.GlowRadius = 20F;
            this.btnAppointmentEdit.GradientBackground = false;
            this.btnAppointmentEdit.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnAppointmentEdit.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAppointmentEdit.HintText = null;
            this.btnAppointmentEdit.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnAppointmentEdit.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentEdit.HoverTextColor = System.Drawing.Color.Snow;
            this.btnAppointmentEdit.HoverTransitionDuration = 140;
            this.btnAppointmentEdit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointmentEdit.ImagePadding = 5;
            this.btnAppointmentEdit.ImageSize = new System.Drawing.Size(16, 16);
            this.btnAppointmentEdit.IsRadial = false;
            this.btnAppointmentEdit.IsReadOnly = false;
            this.btnAppointmentEdit.IsToggleButton = false;
            this.btnAppointmentEdit.IsToggled = false;
            this.btnAppointmentEdit.Location = new System.Drawing.Point(751, 16);
            this.btnAppointmentEdit.LongPressDurationMS = 1000;
            this.btnAppointmentEdit.Name = "btnAppointmentEdit";
            this.btnAppointmentEdit.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentEdit.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnAppointmentEdit.ParticleCount = 15;
            this.btnAppointmentEdit.PressAnimationScale = 0.97F;
            this.btnAppointmentEdit.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAppointmentEdit.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentEdit.PressTransitionDuration = 90;
            this.btnAppointmentEdit.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnAppointmentEdit.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentEdit.RippleRadiusMultiplier = 0.6F;
            this.btnAppointmentEdit.ShadowBlur = 5;
            this.btnAppointmentEdit.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentEdit.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnAppointmentEdit.ShakeDuration = 500;
            this.btnAppointmentEdit.ShakeIntensity = 5;
            this.btnAppointmentEdit.Size = new System.Drawing.Size(115, 40);
            this.btnAppointmentEdit.TabIndex = 2;
            this.btnAppointmentEdit.Text = "Edit";
            this.btnAppointmentEdit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAppointmentEdit.TextColor = System.Drawing.Color.Snow;
            this.btnAppointmentEdit.TooltipText = null;
            this.btnAppointmentEdit.UseAdvancedRendering = true;
            this.btnAppointmentEdit.UseParticles = false;
            this.btnAppointmentEdit.Click += new System.EventHandler(this.btnAppointmentEdit_Click);
            // 
            // btnAppointmentAdd
            // 
            this.btnAppointmentAdd.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnAppointmentAdd.AccessibleName = "Add";
            this.btnAppointmentAdd.AutoSizeBasedOnText = false;
            this.btnAppointmentAdd.BackColor = System.Drawing.Color.Transparent;
            this.btnAppointmentAdd.BadgeBackColor = System.Drawing.Color.Black;
            this.btnAppointmentAdd.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnAppointmentAdd.BadgeValue = 0;
            this.btnAppointmentAdd.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnAppointmentAdd.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnAppointmentAdd.BorderWidth = 1;
            this.btnAppointmentAdd.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnAppointmentAdd.ButtonImage = null;
            this.btnAppointmentAdd.ButtonTextLeftPadding = 0;
            this.btnAppointmentAdd.CanBeep = true;
            this.btnAppointmentAdd.CanGlow = false;
            this.btnAppointmentAdd.CanShake = true;
            this.btnAppointmentAdd.ContextMenuStripEx = null;
            this.btnAppointmentAdd.CornerRadiusBottomLeft = 6;
            this.btnAppointmentAdd.CornerRadiusBottomRight = 6;
            this.btnAppointmentAdd.CornerRadiusTopLeft = 6;
            this.btnAppointmentAdd.CornerRadiusTopRight = 6;
            this.btnAppointmentAdd.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnAppointmentAdd.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnAppointmentAdd.EnableLongPress = false;
            this.btnAppointmentAdd.EnableRippleEffect = true;
            this.btnAppointmentAdd.EnableShadow = false;
            this.btnAppointmentAdd.EnableTextWrapping = false;
            this.btnAppointmentAdd.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnAppointmentAdd.ForeColor = System.Drawing.Color.White;
            this.btnAppointmentAdd.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAppointmentAdd.GlowIntensity = 100;
            this.btnAppointmentAdd.GlowRadius = 20F;
            this.btnAppointmentAdd.GradientBackground = false;
            this.btnAppointmentAdd.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnAppointmentAdd.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnAppointmentAdd.HintText = null;
            this.btnAppointmentAdd.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnAppointmentAdd.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentAdd.HoverTextColor = System.Drawing.Color.Snow;
            this.btnAppointmentAdd.HoverTransitionDuration = 140;
            this.btnAppointmentAdd.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAppointmentAdd.ImagePadding = 5;
            this.btnAppointmentAdd.ImageSize = new System.Drawing.Size(16, 16);
            this.btnAppointmentAdd.IsRadial = false;
            this.btnAppointmentAdd.IsReadOnly = false;
            this.btnAppointmentAdd.IsToggleButton = false;
            this.btnAppointmentAdd.IsToggled = false;
            this.btnAppointmentAdd.Location = new System.Drawing.Point(601, 16);
            this.btnAppointmentAdd.LongPressDurationMS = 1000;
            this.btnAppointmentAdd.Name = "btnAppointmentAdd";
            this.btnAppointmentAdd.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentAdd.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnAppointmentAdd.ParticleCount = 15;
            this.btnAppointmentAdd.PressAnimationScale = 0.97F;
            this.btnAppointmentAdd.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAppointmentAdd.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnAppointmentAdd.PressTransitionDuration = 90;
            this.btnAppointmentAdd.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnAppointmentAdd.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentAdd.RippleRadiusMultiplier = 0.6F;
            this.btnAppointmentAdd.ShadowBlur = 5;
            this.btnAppointmentAdd.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnAppointmentAdd.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnAppointmentAdd.ShakeDuration = 500;
            this.btnAppointmentAdd.ShakeIntensity = 5;
            this.btnAppointmentAdd.Size = new System.Drawing.Size(115, 40);
            this.btnAppointmentAdd.TabIndex = 1;
            this.btnAppointmentAdd.Text = "Add";
            this.btnAppointmentAdd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnAppointmentAdd.TextColor = System.Drawing.Color.Snow;
            this.btnAppointmentAdd.TooltipText = null;
            this.btnAppointmentAdd.UseAdvancedRendering = true;
            this.btnAppointmentAdd.UseParticles = false;
            this.btnAppointmentAdd.Click += new System.EventHandler(this.btnAppointmentAdd_Click);
            // 
            // tpMedicalRecord
            // 
            this.tpMedicalRecord.Controls.Add(this.dgvMedicalRecordsList);
            this.tpMedicalRecord.Controls.Add(this.plMedicalReocrd);
            this.tpMedicalRecord.Location = new System.Drawing.Point(4, 44);
            this.tpMedicalRecord.Name = "tpMedicalRecord";
            this.tpMedicalRecord.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpMedicalRecord, null);
            this.tpMedicalRecord.TabIndex = 4;
            this.tpMedicalRecord.Text = "Medical Record";
            this.tpMedicalRecord.UseVisualStyleBackColor = true;
            // 
            // dgvMedicalRecordsList
            // 
            this.dgvMedicalRecordsList.AllowDrop = true;
            this.dgvMedicalRecordsList.AllowUserToAddRows = false;
            this.dgvMedicalRecordsList.AllowUserToDeleteRows = false;
            this.dgvMedicalRecordsList.AllowUserToOrderColumns = true;
            this.dgvMedicalRecordsList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedicalRecordsList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvMedicalRecordsList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMedicalRecordsList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMedicalRecordsList.Location = new System.Drawing.Point(0, 90);
            this.dgvMedicalRecordsList.MultiSelect = false;
            this.dgvMedicalRecordsList.Name = "dgvMedicalRecordsList";
            this.dgvMedicalRecordsList.ReadOnly = true;
            this.dgvMedicalRecordsList.RowHeadersWidth = 51;
            this.dgvMedicalRecordsList.RowTemplate.Height = 26;
            this.dgvMedicalRecordsList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMedicalRecordsList.Size = new System.Drawing.Size(1400, 541);
            this.dgvMedicalRecordsList.TabIndex = 10;
            // 
            // plMedicalReocrd
            // 
            this.plMedicalReocrd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.plMedicalReocrd.Controls.Add(this.btnEditMedicalRecord);
            this.plMedicalReocrd.Dock = System.Windows.Forms.DockStyle.Top;
            this.plMedicalReocrd.Location = new System.Drawing.Point(0, 0);
            this.plMedicalReocrd.Name = "plMedicalReocrd";
            this.plMedicalReocrd.Size = new System.Drawing.Size(1400, 90);
            this.plMedicalReocrd.TabIndex = 11;
            // 
            // btnEditMedicalRecord
            // 
            this.btnEditMedicalRecord.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnEditMedicalRecord.AccessibleName = "Edit";
            this.btnEditMedicalRecord.AutoSizeBasedOnText = false;
            this.btnEditMedicalRecord.BackColor = System.Drawing.Color.Transparent;
            this.btnEditMedicalRecord.BadgeBackColor = System.Drawing.Color.Black;
            this.btnEditMedicalRecord.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnEditMedicalRecord.BadgeValue = 0;
            this.btnEditMedicalRecord.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnEditMedicalRecord.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(216)))), ((int)(((byte)(220)))));
            this.btnEditMedicalRecord.BorderWidth = 1;
            this.btnEditMedicalRecord.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(165)))), ((int)(((byte)(250)))));
            this.btnEditMedicalRecord.ButtonImage = null;
            this.btnEditMedicalRecord.ButtonTextLeftPadding = 0;
            this.btnEditMedicalRecord.CanBeep = true;
            this.btnEditMedicalRecord.CanGlow = false;
            this.btnEditMedicalRecord.CanShake = true;
            this.btnEditMedicalRecord.ContextMenuStripEx = null;
            this.btnEditMedicalRecord.CornerRadiusBottomLeft = 6;
            this.btnEditMedicalRecord.CornerRadiusBottomRight = 6;
            this.btnEditMedicalRecord.CornerRadiusTopLeft = 6;
            this.btnEditMedicalRecord.CornerRadiusTopRight = 6;
            this.btnEditMedicalRecord.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnEditMedicalRecord.DisabledTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(150)))), ((int)(((byte)(150)))));
            this.btnEditMedicalRecord.EnableLongPress = false;
            this.btnEditMedicalRecord.EnableRippleEffect = true;
            this.btnEditMedicalRecord.EnableShadow = false;
            this.btnEditMedicalRecord.EnableTextWrapping = false;
            this.btnEditMedicalRecord.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnEditMedicalRecord.ForeColor = System.Drawing.Color.White;
            this.btnEditMedicalRecord.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnEditMedicalRecord.GlowIntensity = 100;
            this.btnEditMedicalRecord.GlowRadius = 20F;
            this.btnEditMedicalRecord.GradientBackground = false;
            this.btnEditMedicalRecord.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnEditMedicalRecord.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnEditMedicalRecord.HintText = null;
            this.btnEditMedicalRecord.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(130)))), ((int)(((byte)(246)))));
            this.btnEditMedicalRecord.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnEditMedicalRecord.HoverTextColor = System.Drawing.Color.Snow;
            this.btnEditMedicalRecord.HoverTransitionDuration = 140;
            this.btnEditMedicalRecord.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEditMedicalRecord.ImagePadding = 5;
            this.btnEditMedicalRecord.ImageSize = new System.Drawing.Size(16, 16);
            this.btnEditMedicalRecord.IsRadial = false;
            this.btnEditMedicalRecord.IsReadOnly = false;
            this.btnEditMedicalRecord.IsToggleButton = false;
            this.btnEditMedicalRecord.IsToggled = false;
            this.btnEditMedicalRecord.Location = new System.Drawing.Point(8, 22);
            this.btnEditMedicalRecord.LongPressDurationMS = 1000;
            this.btnEditMedicalRecord.Name = "btnEditMedicalRecord";
            this.btnEditMedicalRecord.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnEditMedicalRecord.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnEditMedicalRecord.ParticleCount = 15;
            this.btnEditMedicalRecord.PressAnimationScale = 0.97F;
            this.btnEditMedicalRecord.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnEditMedicalRecord.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnEditMedicalRecord.PressTransitionDuration = 90;
            this.btnEditMedicalRecord.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnEditMedicalRecord.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEditMedicalRecord.RippleRadiusMultiplier = 0.6F;
            this.btnEditMedicalRecord.ShadowBlur = 5;
            this.btnEditMedicalRecord.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnEditMedicalRecord.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnEditMedicalRecord.ShakeDuration = 500;
            this.btnEditMedicalRecord.ShakeIntensity = 5;
            this.btnEditMedicalRecord.Size = new System.Drawing.Size(231, 40);
            this.btnEditMedicalRecord.TabIndex = 2;
            this.btnEditMedicalRecord.Text = "Edit";
            this.btnEditMedicalRecord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnEditMedicalRecord.TextColor = System.Drawing.Color.Snow;
            this.btnEditMedicalRecord.TooltipText = null;
            this.btnEditMedicalRecord.UseAdvancedRendering = true;
            this.btnEditMedicalRecord.UseParticles = false;
            // 
            // tpPayment
            // 
            this.tpPayment.Controls.Add(this.dgvPaymentsLIst);
            this.tpPayment.Controls.Add(this.plPayment);
            this.tpPayment.Location = new System.Drawing.Point(4, 44);
            this.tpPayment.Name = "tpPayment";
            this.tpPayment.Size = new System.Drawing.Size(1400, 631);
            this.siticoneTabControl1.SetTabImage(this.tpPayment, null);
            this.tpPayment.TabIndex = 5;
            this.tpPayment.Text = "Payments";
            this.tpPayment.UseVisualStyleBackColor = true;
            // 
            // dgvPaymentsLIst
            // 
            this.dgvPaymentsLIst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvPaymentsLIst.CellFont = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dgvPaymentsLIst.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPaymentsLIst.HeaderFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dgvPaymentsLIst.Location = new System.Drawing.Point(0, 77);
            this.dgvPaymentsLIst.Name = "dgvPaymentsLIst";
            this.dgvPaymentsLIst.ShowSampleData = true;
            this.dgvPaymentsLIst.SiticoneAlternatingRowBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(34)))), ((int)(((byte)(56)))));
            this.dgvPaymentsLIst.SiticoneBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvPaymentsLIst.SiticoneCellBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(58)))), ((int)(((byte)(86)))));
            this.dgvPaymentsLIst.SiticoneDragDropTargetFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneDragGhostAccentColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneDragGhostBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.dgvPaymentsLIst.SiticoneDragGhostBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneDragGhostForeColor = System.Drawing.Color.White;
            this.dgvPaymentsLIst.SiticoneDragGhostSecondaryForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dgvPaymentsLIst.SiticoneEmptyStateFont = new System.Drawing.Font("Segoe UI", 10F);
            this.dgvPaymentsLIst.SiticoneEmptyStateForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(193)))), ((int)(((byte)(216)))));
            this.dgvPaymentsLIst.SiticoneGridColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(58)))), ((int)(((byte)(86)))));
            this.dgvPaymentsLIst.SiticoneHeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(18)))), ((int)(((byte)(33)))));
            this.dgvPaymentsLIst.SiticoneHeaderBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneHeaderBottomBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneHeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(244)))), ((int)(((byte)(255)))));
            this.dgvPaymentsLIst.SiticoneOuterBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(57)))), ((int)(((byte)(111)))), ((int)(((byte)(201)))));
            this.dgvPaymentsLIst.SiticoneRowBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dgvPaymentsLIst.SiticoneRowForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(234)))), ((int)(((byte)(247)))));
            this.dgvPaymentsLIst.SiticoneRowHeaderBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(58)))), ((int)(((byte)(86)))));
            this.dgvPaymentsLIst.SiticoneRowHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(45)))), ((int)(((byte)(73)))));
            this.dgvPaymentsLIst.SiticoneRowSeparatorLineColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(58)))), ((int)(((byte)(86)))));
            this.dgvPaymentsLIst.SiticoneSelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.dgvPaymentsLIst.SiticoneSelectionForeColor = System.Drawing.Color.White;
            this.dgvPaymentsLIst.SiticoneStatusBadgeActiveBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(122)))), ((int)(((byte)(88)))));
            this.dgvPaymentsLIst.SiticoneStatusBadgeErrorBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(171)))), ((int)(((byte)(52)))), ((int)(((byte)(67)))));
            this.dgvPaymentsLIst.SiticoneStatusBadgeFont = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.dgvPaymentsLIst.SiticoneStatusBadgeForeColor = System.Drawing.Color.White;
            this.dgvPaymentsLIst.SiticoneStatusBadgeNeutralBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(86)))), ((int)(((byte)(117)))));
            this.dgvPaymentsLIst.SiticoneStatusBadgePendingBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(189)))), ((int)(((byte)(125)))), ((int)(((byte)(0)))));
            this.dgvPaymentsLIst.SiticoneStatusBadgeWarningBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(102)))), ((int)(((byte)(0)))));
            this.dgvPaymentsLIst.SiticoneSummaryBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(12)))), ((int)(((byte)(21)))), ((int)(((byte)(39)))));
            this.dgvPaymentsLIst.SiticoneSummaryFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvPaymentsLIst.SiticoneSummaryForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(231)))), ((int)(((byte)(247)))));
            this.dgvPaymentsLIst.SiticoneThemeEmptyStateForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(193)))), ((int)(((byte)(216)))));
            this.dgvPaymentsLIst.Size = new System.Drawing.Size(1400, 554);
            this.dgvPaymentsLIst.TabIndex = 2;
            // 
            // plPayment
            // 
            this.plPayment.BackColor = System.Drawing.Color.Gray;
            this.plPayment.Controls.Add(this.label2);
            this.plPayment.Dock = System.Windows.Forms.DockStyle.Top;
            this.plPayment.Location = new System.Drawing.Point(0, 0);
            this.plPayment.Name = "plPayment";
            this.plPayment.Size = new System.Drawing.Size(1400, 77);
            this.plPayment.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Red;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(277, 15);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(822, 45);
            this.label2.TabIndex = 1;
            this.label2.Text = "It\'s Clinic System Demo Version Under development";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(1408, 724);
            this.Controls.Add(this.siticoneTabControl1);
            this.Controls.Add(this.plTopPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Clinic System (Demo)";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.siticoneTabControl1.ResumeLayout(false);
            this.tpHome.ResumeLayout(false);
            this.tpHome.PerformLayout();
            this.tpPatient.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatientsList)).EndInit();
            this.plPatient.ResumeLayout(false);
            this.tpDoctor.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctorsList)).EndInit();
            this.plDoctor.ResumeLayout(false);
            this.tpAppointment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointmentsList)).EndInit();
            this.plAppointment.ResumeLayout(false);
            this.tpMedicalRecord.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedicalRecordsList)).EndInit();
            this.plMedicalReocrd.ResumeLayout(false);
            this.tpPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPaymentsLIst)).EndInit();
            this.plPayment.ResumeLayout(false);
            this.plPayment.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel plTopPanel;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private SiticoneTabControl siticoneTabControl1;
        private System.Windows.Forms.TabPage tpHome;
        private System.Windows.Forms.TabPage tpPatient;
        private SearchResultUC searchResultUC1;
        private System.Windows.Forms.DataGridView dgvPatientsList;
        private System.Windows.Forms.Panel plPatient;
        private SiticoneButton btnPatientDelete;
        private SiticoneButton btnPatientEdit;
        private SiticoneButton btnPatientAdd;
        private SiticoneTextBox txtPatientSearch;
        private System.Windows.Forms.TabPage tpDoctor;
        private System.Windows.Forms.DataGridView dgvDoctorsList;
        private System.Windows.Forms.Panel plDoctor;
        private SiticoneButton btnDoctorDelete;
        private SiticoneButton btnDoctorEdit;
        private SiticoneButton btnDoctorAdd;
        private System.Windows.Forms.TabPage tpAppointment;
        private System.Windows.Forms.DataGridView dgvAppointmentsList;
        private System.Windows.Forms.Panel plAppointment;
        private SiticoneButton btnAppointmentDelete;
        private SiticoneButton btnAppointmentEdit;
        private SiticoneButton btnAppointmentAdd;
        private System.Windows.Forms.TabPage tpMedicalRecord;
        private System.Windows.Forms.TabPage tpPayment;
        private SiticoneDataGridView dgvPaymentsLIst;
        private System.Windows.Forms.Panel plPayment;
        private System.Windows.Forms.DataGridView dgvMedicalRecordsList;
        private System.Windows.Forms.Panel plMedicalReocrd;
        private SiticoneButton btnEditMedicalRecord;
        private SiticoneButton btnAddMedicalRecord;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

