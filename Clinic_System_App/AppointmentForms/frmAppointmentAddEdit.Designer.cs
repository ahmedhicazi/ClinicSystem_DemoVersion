namespace Clinic_System_App.AppointmentForms
{
    partial class frmAppointmentAddEdit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppointmentAddEdit));
            this.lblMode = new System.Windows.Forms.Label();
            this.txtID = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.cbDoctor = new Guna.UI2.WinForms.Guna2ComboBox();
            this.dtpAppointmentDateTime = new SiticoneNetFrameworkUI.SiticoneDateTimePicker();
            this.btnClose = new SiticoneNetFrameworkUI.SiticoneButton();
            this.btnSave = new SiticoneNetFrameworkUI.SiticoneButton();
            this.txtPatientSearch = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.searchResultUC1 = new Clinic_System_App.SearchResultUC();
            this.cbAppointmentStatus = new Guna.UI2.WinForms.Guna2ComboBox();
            this.txtPatientID = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.txtPatientFullName = new SiticoneNetFrameworkUI.SiticoneTextBox();
            this.SuspendLayout();
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.Color.White;
            this.lblMode.Location = new System.Drawing.Point(161, 29);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(354, 45);
            this.lblMode.TabIndex = 18;
            this.lblMode.Text = "Add New Appointment";
            // 
            // txtID
            // 
            this.txtID.AccessibleDescription = "A customizable text input field.";
            this.txtID.AccessibleName = "Text Box";
            this.txtID.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtID.BackColor = System.Drawing.Color.Transparent;
            this.txtID.BlinkCount = 3;
            this.txtID.BlinkShadow = false;
            this.txtID.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtID.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtID.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtID.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtID.CanShake = true;
            this.txtID.ContinuousBlink = false;
            this.txtID.CornerRadiusBottomLeft = 8;
            this.txtID.CornerRadiusBottomRight = 8;
            this.txtID.CornerRadiusTopLeft = 8;
            this.txtID.CornerRadiusTopRight = 8;
            this.txtID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtID.CursorBlinkRate = 500;
            this.txtID.CursorColor = System.Drawing.Color.Black;
            this.txtID.CursorHeight = 26;
            this.txtID.CursorOffset = 0;
            this.txtID.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtID.CursorWidth = 1;
            this.txtID.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtID.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtID.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtID.EnableDropShadow = false;
            this.txtID.FillColor1 = System.Drawing.Color.White;
            this.txtID.FillColor2 = System.Drawing.Color.White;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtID.ForeColor = System.Drawing.Color.DimGray;
            this.txtID.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtID.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtID.IsEnabled = true;
            this.txtID.IsReadOnly = true;
            this.txtID.Location = new System.Drawing.Point(85, 236);
            this.txtID.Name = "txtID";
            this.txtID.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtID.PlaceholderText = "ID";
            this.txtID.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtID.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtID.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtID.ReadOnlyFillColor2 = System.Drawing.Color.White;
            this.txtID.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtID.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtID.ShadowAnimationDuration = 1;
            this.txtID.ShadowBlur = 10;
            this.txtID.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtID.Size = new System.Drawing.Size(510, 40);
            this.txtID.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.txtID.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtID.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtID.SolidFillColor = System.Drawing.Color.White;
            this.txtID.TabIndex = 19;
            this.txtID.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtID.ValidationErrorMessage = "Invalid input.";
            this.txtID.ValidationFunction = null;
            // 
            // cbDoctor
            // 
            this.cbDoctor.BackColor = System.Drawing.Color.Transparent;
            this.cbDoctor.BorderRadius = 8;
            this.cbDoctor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbDoctor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbDoctor.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDoctor.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbDoctor.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.cbDoctor.ForeColor = System.Drawing.Color.DimGray;
            this.cbDoctor.ItemHeight = 30;
            this.cbDoctor.Location = new System.Drawing.Point(49, 386);
            this.cbDoctor.Name = "cbDoctor";
            this.cbDoctor.Size = new System.Drawing.Size(271, 36);
            this.cbDoctor.TabIndex = 20;
            // 
            // dtpAppointmentDateTime
            // 
            this.dtpAppointmentDateTime.AutoScaleFonts = true;
            this.dtpAppointmentDateTime.BackColor = System.Drawing.Color.Transparent;
            this.dtpAppointmentDateTime.BaseCalendarFormSize = new System.Drawing.Size(535, 460);
            this.dtpAppointmentDateTime.BorderColor = System.Drawing.Color.Gray;
            this.dtpAppointmentDateTime.BorderWidth = 2;
            this.dtpAppointmentDateTime.BottomLeftBorderRadius = 8;
            this.dtpAppointmentDateTime.BottomRightBorderRadius = 8;
            this.dtpAppointmentDateTime.CalendarBackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(38)))), ((int)(((byte)(62)))));
            this.dtpAppointmentDateTime.CalendarChevronColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(190)))), ((int)(((byte)(210)))));
            this.dtpAppointmentDateTime.CalendarChevronHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.dtpAppointmentDateTime.CalendarDayButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(38)))), ((int)(((byte)(62)))));
            this.dtpAppointmentDateTime.CalendarDayButtonForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.dtpAppointmentDateTime.CalendarDayHeaderBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(47)))), ((int)(((byte)(75)))));
            this.dtpAppointmentDateTime.CalendarDayHeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(185)))), ((int)(((byte)(210)))));
            this.dtpAppointmentDateTime.CalendarDayLabelFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtpAppointmentDateTime.CalendarDisabledDateBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(45)))), ((int)(((byte)(65)))));
            this.dtpAppointmentDateTime.CalendarDisabledDateForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(100)))), ((int)(((byte)(120)))));
            this.dtpAppointmentDateTime.CalendarFormAnimationSpeed = 15;
            this.dtpAppointmentDateTime.CalendarFormAnimationStep = 0.08D;
            this.dtpAppointmentDateTime.CalendarFormBackColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.CalendarFormBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(220)))), ((int)(((byte)(220)))));
            this.dtpAppointmentDateTime.CalendarFormBorderWidth = 2;
            this.dtpAppointmentDateTime.CalendarFormCornerRadius = 8;
            this.dtpAppointmentDateTime.CalendarFormFadeOutStep = 0.1D;
            this.dtpAppointmentDateTime.CalendarFormHeight = 340;
            this.dtpAppointmentDateTime.CalendarFormShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dtpAppointmentDateTime.CalendarFormShadowDepth = 5;
            this.dtpAppointmentDateTime.CalendarFormWidth = 320;
            this.dtpAppointmentDateTime.CalendarGridMargin = new System.Windows.Forms.Padding(8);
            this.dtpAppointmentDateTime.CalendarGridPadding = new System.Windows.Forms.Padding(5);
            this.dtpAppointmentDateTime.CalendarLockedDateBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(55)))), ((int)(((byte)(75)))));
            this.dtpAppointmentDateTime.CalendarLockedDateForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(130)))), ((int)(((byte)(150)))));
            this.dtpAppointmentDateTime.CalendarLockedDates = ((System.Collections.Generic.List<System.DateTime>)(resources.GetObject("dtpAppointmentDateTime.CalendarLockedDates")));
            this.dtpAppointmentDateTime.CalendarMargin = 5;
            this.dtpAppointmentDateTime.CalendarMaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpAppointmentDateTime.CalendarMaxYear = 2126;
            this.dtpAppointmentDateTime.CalendarMinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpAppointmentDateTime.CalendarMinYear = 1926;
            this.dtpAppointmentDateTime.CalendarRangeDateBackColor = System.Drawing.Color.LightBlue;
            this.dtpAppointmentDateTime.CalendarRangeEndDateBackColor = System.Drawing.Color.DodgerBlue;
            this.dtpAppointmentDateTime.CalendarRangeSelectedForeColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.CalendarRangeStartDateBackColor = System.Drawing.Color.DodgerBlue;
            this.dtpAppointmentDateTime.CalendarSelectedDateBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.dtpAppointmentDateTime.CalendarSelectedDateForeColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.CalendarSelectionMode = SiticoneNetFrameworkUI.SelectionMode.Single;
            this.dtpAppointmentDateTime.CalendarTodayBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.dtpAppointmentDateTime.CalendarTodayForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.dtpAppointmentDateTime.CalendarYearPickerHeight = 10;
            this.dtpAppointmentDateTime.CanBeep = true;
            this.dtpAppointmentDateTime.CanShake = true;
            this.dtpAppointmentDateTime.ChevronColor = System.Drawing.Color.Gray;
            this.dtpAppointmentDateTime.ChevronHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(245)))));
            this.dtpAppointmentDateTime.ChevronHoverColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.ChevronPanelBorderRadius = 5;
            this.dtpAppointmentDateTime.ChevronPanelHeight = 32;
            this.dtpAppointmentDateTime.ChevronPenThickness = 1.8F;
            this.dtpAppointmentDateTime.ChevronRightMargin = 18;
            this.dtpAppointmentDateTime.ChevronSize = new System.Drawing.Size(9, 16);
            this.dtpAppointmentDateTime.ChevronStep = 15F;
            this.dtpAppointmentDateTime.ChevronTimerInterval = 15;
            this.dtpAppointmentDateTime.ClearIconColor = System.Drawing.Color.Gray;
            this.dtpAppointmentDateTime.ClearIconHoverColor = System.Drawing.Color.Red;
            this.dtpAppointmentDateTime.ClearIconRightMargin = 48;
            this.dtpAppointmentDateTime.ClearIconSize = 11;
            this.dtpAppointmentDateTime.ContainerPanelMargin = new System.Windows.Forms.Padding(5);
            this.dtpAppointmentDateTime.ContainerPanelPadding = new System.Windows.Forms.Padding(0);
            this.dtpAppointmentDateTime.CustomDateFormat = "d";
            this.dtpAppointmentDateTime.CustomDateFormatter = null;
            this.dtpAppointmentDateTime.DateFormat = SiticoneNetFrameworkUI.DateFormat.ShortDate;
            this.dtpAppointmentDateTime.DayButtonBorderRadius = 0;
            this.dtpAppointmentDateTime.DayButtonClickBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(230)))), ((int)(((byte)(250)))));
            this.dtpAppointmentDateTime.DayButtonFont = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpAppointmentDateTime.DayButtonHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(240)))), ((int)(((byte)(255)))));
            this.dtpAppointmentDateTime.DayButtonHoverForeColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.DayButtonMargin = new System.Windows.Forms.Padding(3);
            this.dtpAppointmentDateTime.DayButtonRowHeight = 16.66F;
            this.dtpAppointmentDateTime.DayHeaderFont = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpAppointmentDateTime.DayHeaderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.dtpAppointmentDateTime.DayHeaderMargin = new System.Windows.Forms.Padding(1, 1, 1, 8);
            this.dtpAppointmentDateTime.DayHeaderRowHeight = 30F;
            this.dtpAppointmentDateTime.DisabledDayFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.dtpAppointmentDateTime.DropdownBackColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.DropdownFont = new System.Drawing.Font("Segoe UI", 11F);
            this.dtpAppointmentDateTime.DropdownHeight = 250;
            this.dtpAppointmentDateTime.FillColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.FirstDayOfWeek = System.DayOfWeek.Sunday;
            this.dtpAppointmentDateTime.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpAppointmentDateTime.ForeColor = System.Drawing.Color.DimGray;
            this.dtpAppointmentDateTime.GradientEndColor = System.Drawing.Color.Gray;
            this.dtpAppointmentDateTime.GradientStartColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.HighlightWeekends = true;
            this.dtpAppointmentDateTime.IconSize = 16;
            this.dtpAppointmentDateTime.IsReadonly = false;
            this.dtpAppointmentDateTime.Location = new System.Drawing.Point(85, 462);
            this.dtpAppointmentDateTime.LockedDates = ((System.Collections.Generic.List<System.DateTime>)(resources.GetObject("dtpAppointmentDateTime.LockedDates")));
            this.dtpAppointmentDateTime.MakeRadial = false;
            this.dtpAppointmentDateTime.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtpAppointmentDateTime.MaxFontScale = 1.8F;
            this.dtpAppointmentDateTime.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtpAppointmentDateTime.MinFontScale = 0.4F;
            this.dtpAppointmentDateTime.MinimumFormSize = new System.Drawing.Size(400, 400);
            this.dtpAppointmentDateTime.MonthChevronPanelMargin = new System.Windows.Forms.Padding(4, 17, 4, 0);
            this.dtpAppointmentDateTime.MonthChevronSpacing = 5;
            this.dtpAppointmentDateTime.MonthComboBoxMargin = new System.Windows.Forms.Padding(0, 17, 5, 0);
            this.dtpAppointmentDateTime.MonthComboBoxSize = new System.Drawing.Size(130, 30);
            this.dtpAppointmentDateTime.Name = "dtpAppointmentDateTime";
            this.dtpAppointmentDateTime.NavigationFlowPadding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.dtpAppointmentDateTime.NavigationPanelBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.dtpAppointmentDateTime.NavigationPanelHeight = 50;
            this.dtpAppointmentDateTime.NextMonthPanelWidth = 34;
            this.dtpAppointmentDateTime.NextYearPanelWidth = 40;
            this.dtpAppointmentDateTime.PlaceholderText = "Select a date, dates or range...";
            this.dtpAppointmentDateTime.PrevMonthPanelWidth = 34;
            this.dtpAppointmentDateTime.PrevYearPanelWidth = 40;
            this.dtpAppointmentDateTime.RangeStartEndCornerRadius = 0;
            this.dtpAppointmentDateTime.ReadonlyBorderColor = System.Drawing.Color.Gray;
            this.dtpAppointmentDateTime.ReadonlyFillColor = System.Drawing.Color.LightGray;
            this.dtpAppointmentDateTime.ReadOnlyForeColor = System.Drawing.Color.DarkGray;
            this.dtpAppointmentDateTime.ReadonlyPlaceHolderColor = System.Drawing.Color.DarkGray;
            this.dtpAppointmentDateTime.SelectedDate = null;
            this.dtpAppointmentDateTime.SelectedDateBorderColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.SelectedDateBorderThickness = 1F;
            this.dtpAppointmentDateTime.SelectedDates = ((System.Collections.Generic.List<System.DateTime>)(resources.GetObject("dtpAppointmentDateTime.SelectedDates")));
            this.dtpAppointmentDateTime.SelectionMode = SiticoneNetFrameworkUI.SelectionMode.Single;
            this.dtpAppointmentDateTime.ShakeAmplitude = 4;
            this.dtpAppointmentDateTime.ShakeTimerInterval = 30;
            this.dtpAppointmentDateTime.ShakeTotalShakes = 8;
            this.dtpAppointmentDateTime.ShowClearButton = true;
            this.dtpAppointmentDateTime.ShowMonthYearNavigation = true;
            this.dtpAppointmentDateTime.ShowTodayButton = false;
            this.dtpAppointmentDateTime.Size = new System.Drawing.Size(510, 40);
            this.dtpAppointmentDateTime.TabIndex = 21;
            this.dtpAppointmentDateTime.Text = "siticoneDateTimePicker1";
            this.dtpAppointmentDateTime.TodayBorderColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.TodayBorderThickness = 2F;
            this.dtpAppointmentDateTime.TodayButtonBackColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.TodayButtonBorderRadius = 0;
            this.dtpAppointmentDateTime.TodayButtonClickBackColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.TodayButtonFont = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.dtpAppointmentDateTime.TodayButtonForeColor = System.Drawing.Color.White;
            this.dtpAppointmentDateTime.TodayButtonHoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.dtpAppointmentDateTime.TodayButtonMargin = new System.Windows.Forms.Padding(0, 17, 15, 0);
            this.dtpAppointmentDateTime.TodayButtonSize = new System.Drawing.Size(70, 35);
            this.dtpAppointmentDateTime.TodayButtonText = "Today";
            this.dtpAppointmentDateTime.TodayTextColor = System.Drawing.Color.Black;
            this.dtpAppointmentDateTime.TodayTextFont = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.dtpAppointmentDateTime.TopLeftBorderRadius = 8;
            this.dtpAppointmentDateTime.TopRightBorderRadius = 8;
            this.dtpAppointmentDateTime.UseCalendarFormAnimation = true;
            this.dtpAppointmentDateTime.UseCalendarFormShadow = true;
            this.dtpAppointmentDateTime.UseChevronAnimation = true;
            this.dtpAppointmentDateTime.UseGradientFill = false;
            this.dtpAppointmentDateTime.Value = null;
            this.dtpAppointmentDateTime.WeekendDayBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(47)))), ((int)(((byte)(75)))));
            this.dtpAppointmentDateTime.WeekendDayForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(120)))), ((int)(((byte)(120)))));
            this.dtpAppointmentDateTime.YearChevronPanelMargin = new System.Windows.Forms.Padding(4, 17, 4, 0);
            this.dtpAppointmentDateTime.YearChevronSpacing = 1;
            this.dtpAppointmentDateTime.YearComboBoxMargin = new System.Windows.Forms.Padding(5, 17, 0, 0);
            this.dtpAppointmentDateTime.YearComboBoxSize = new System.Drawing.Size(90, 30);
            // 
            // btnClose
            // 
            this.btnClose.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnClose.AccessibleName = "Close";
            this.btnClose.AutoSizeBasedOnText = false;
            this.btnClose.BackColor = System.Drawing.Color.Transparent;
            this.btnClose.BadgeBackColor = System.Drawing.Color.Black;
            this.btnClose.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnClose.BadgeValue = 0;
            this.btnClose.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnClose.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnClose.BorderWidth = 1;
            this.btnClose.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(68)))), ((int)(((byte)(68)))));
            this.btnClose.ButtonImage = null;
            this.btnClose.ButtonTextLeftPadding = 0;
            this.btnClose.CanBeep = true;
            this.btnClose.CanGlow = false;
            this.btnClose.CanShake = true;
            this.btnClose.ContextMenuStripEx = null;
            this.btnClose.CornerRadiusBottomLeft = 6;
            this.btnClose.CornerRadiusBottomRight = 6;
            this.btnClose.CornerRadiusTopLeft = 6;
            this.btnClose.CornerRadiusTopRight = 6;
            this.btnClose.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnClose.DisabledTextColor = System.Drawing.Color.White;
            this.btnClose.EnableLongPress = false;
            this.btnClose.EnableRippleEffect = true;
            this.btnClose.EnableShadow = false;
            this.btnClose.EnableTextWrapping = false;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClose.GlowIntensity = 100;
            this.btnClose.GlowRadius = 20F;
            this.btnClose.GradientBackground = false;
            this.btnClose.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnClose.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnClose.HintText = null;
            this.btnClose.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnClose.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnClose.HoverTextColor = System.Drawing.Color.White;
            this.btnClose.HoverTransitionDuration = 140;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.ImagePadding = 5;
            this.btnClose.ImageSize = new System.Drawing.Size(16, 16);
            this.btnClose.IsRadial = false;
            this.btnClose.IsReadOnly = false;
            this.btnClose.IsToggleButton = false;
            this.btnClose.IsToggled = false;
            this.btnClose.Location = new System.Drawing.Point(169, 547);
            this.btnClose.LongPressDurationMS = 1000;
            this.btnClose.Name = "btnClose";
            this.btnClose.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnClose.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnClose.ParticleCount = 15;
            this.btnClose.PressAnimationScale = 0.97F;
            this.btnClose.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.btnClose.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnClose.PressTransitionDuration = 90;
            this.btnClose.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnClose.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClose.RippleRadiusMultiplier = 0.6F;
            this.btnClose.ShadowBlur = 5;
            this.btnClose.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnClose.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnClose.ShakeDuration = 500;
            this.btnClose.ShakeIntensity = 5;
            this.btnClose.Size = new System.Drawing.Size(154, 50);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnClose.TextColor = System.Drawing.Color.White;
            this.btnClose.TooltipText = null;
            this.btnClose.UseAdvancedRendering = true;
            this.btnClose.UseParticles = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.AccessibleDescription = "The default button control that accept input though the mouse, touch and keyboard" +
    "";
            this.btnSave.AccessibleName = "Save";
            this.btnSave.AutoSizeBasedOnText = false;
            this.btnSave.BackColor = System.Drawing.Color.Transparent;
            this.btnSave.BadgeBackColor = System.Drawing.Color.Black;
            this.btnSave.BadgeFont = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSave.BadgeValue = 0;
            this.btnSave.BadgeValueForeColor = System.Drawing.Color.White;
            this.btnSave.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnSave.BorderWidth = 1;
            this.btnSave.ButtonBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.btnSave.ButtonImage = null;
            this.btnSave.ButtonTextLeftPadding = 0;
            this.btnSave.CanBeep = true;
            this.btnSave.CanGlow = false;
            this.btnSave.CanShake = true;
            this.btnSave.ContextMenuStripEx = null;
            this.btnSave.CornerRadiusBottomLeft = 6;
            this.btnSave.CornerRadiusBottomRight = 6;
            this.btnSave.CornerRadiusTopLeft = 6;
            this.btnSave.CornerRadiusTopRight = 6;
            this.btnSave.CustomCursor = System.Windows.Forms.Cursors.Default;
            this.btnSave.DisabledTextColor = System.Drawing.Color.White;
            this.btnSave.EnableLongPress = false;
            this.btnSave.EnableRippleEffect = true;
            this.btnSave.EnableShadow = false;
            this.btnSave.EnableTextWrapping = false;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10.2F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.GlowColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnSave.GlowIntensity = 100;
            this.btnSave.GlowRadius = 20F;
            this.btnSave.GradientBackground = false;
            this.btnSave.GradientColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(227)))), ((int)(((byte)(64)))));
            this.btnSave.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.btnSave.HintText = null;
            this.btnSave.HoverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSave.HoverFontStyle = System.Drawing.FontStyle.Regular;
            this.btnSave.HoverTextColor = System.Drawing.Color.White;
            this.btnSave.HoverTransitionDuration = 140;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.ImagePadding = 5;
            this.btnSave.ImageSize = new System.Drawing.Size(16, 16);
            this.btnSave.IsRadial = false;
            this.btnSave.IsReadOnly = false;
            this.btnSave.IsToggleButton = false;
            this.btnSave.IsToggled = false;
            this.btnSave.Location = new System.Drawing.Point(359, 547);
            this.btnSave.LongPressDurationMS = 1000;
            this.btnSave.Name = "btnSave";
            this.btnSave.NormalFontStyle = System.Drawing.FontStyle.Regular;
            this.btnSave.ParticleColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.btnSave.ParticleCount = 15;
            this.btnSave.PressAnimationScale = 0.97F;
            this.btnSave.PressedBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(128)))), ((int)(((byte)(61)))));
            this.btnSave.PressedFontStyle = System.Drawing.FontStyle.Regular;
            this.btnSave.PressTransitionDuration = 90;
            this.btnSave.ReadOnlyTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(100)))), ((int)(((byte)(100)))));
            this.btnSave.RippleColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSave.RippleRadiusMultiplier = 0.6F;
            this.btnSave.ShadowBlur = 5;
            this.btnSave.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnSave.ShadowOffset = new System.Drawing.Point(0, 2);
            this.btnSave.ShakeDuration = 500;
            this.btnSave.ShakeIntensity = 5;
            this.btnSave.Size = new System.Drawing.Size(154, 50);
            this.btnSave.TabIndex = 23;
            this.btnSave.Text = "Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnSave.TextColor = System.Drawing.Color.White;
            this.btnSave.TooltipText = null;
            this.btnSave.UseAdvancedRendering = true;
            this.btnSave.UseParticles = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.txtPatientSearch.Location = new System.Drawing.Point(566, 52);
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
            this.txtPatientSearch.Size = new System.Drawing.Size(306, 40);
            this.txtPatientSearch.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.txtPatientSearch.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientSearch.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPatientSearch.SolidFillColor = System.Drawing.Color.White;
            this.txtPatientSearch.TabIndex = 25;
            this.txtPatientSearch.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPatientSearch.ValidationErrorMessage = "Invalid input.";
            this.txtPatientSearch.ValidationFunction = null;
            this.txtPatientSearch.TextChanged += new System.EventHandler(this.txtPatientSearch_TextChanged);
            // 
            // searchResultUC1
            // 
            this.searchResultUC1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.searchResultUC1.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchResultUC1.Location = new System.Drawing.Point(566, 89);
            this.searchResultUC1.Name = "searchResultUC1";
            this.searchResultUC1.Size = new System.Drawing.Size(306, 73);
            this.searchResultUC1.TabIndex = 26;
            this.searchResultUC1.Visible = false;
            this.searchResultUC1.Click += new System.EventHandler(this.searchResultUC1_Click);
            // 
            // cbAppointmentStatus
            // 
            this.cbAppointmentStatus.BackColor = System.Drawing.Color.Transparent;
            this.cbAppointmentStatus.BorderRadius = 8;
            this.cbAppointmentStatus.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbAppointmentStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAppointmentStatus.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbAppointmentStatus.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbAppointmentStatus.Font = new System.Drawing.Font("Segoe UI", 10.8F);
            this.cbAppointmentStatus.ForeColor = System.Drawing.Color.DimGray;
            this.cbAppointmentStatus.ItemHeight = 30;
            this.cbAppointmentStatus.Items.AddRange(new object[] {
            "Pending",
            "Completed",
            "Cancelled"});
            this.cbAppointmentStatus.Location = new System.Drawing.Point(373, 386);
            this.cbAppointmentStatus.Name = "cbAppointmentStatus";
            this.cbAppointmentStatus.Size = new System.Drawing.Size(271, 36);
            this.cbAppointmentStatus.TabIndex = 27;
            // 
            // txtPatientID
            // 
            this.txtPatientID.AccessibleDescription = "A customizable text input field.";
            this.txtPatientID.AccessibleName = "Text Box";
            this.txtPatientID.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPatientID.BackColor = System.Drawing.Color.Transparent;
            this.txtPatientID.BlinkCount = 3;
            this.txtPatientID.BlinkShadow = false;
            this.txtPatientID.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtPatientID.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtPatientID.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientID.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientID.CanShake = true;
            this.txtPatientID.ContinuousBlink = false;
            this.txtPatientID.CornerRadiusBottomLeft = 8;
            this.txtPatientID.CornerRadiusBottomRight = 8;
            this.txtPatientID.CornerRadiusTopLeft = 8;
            this.txtPatientID.CornerRadiusTopRight = 8;
            this.txtPatientID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPatientID.CursorBlinkRate = 500;
            this.txtPatientID.CursorColor = System.Drawing.Color.Black;
            this.txtPatientID.CursorHeight = 26;
            this.txtPatientID.CursorOffset = 0;
            this.txtPatientID.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPatientID.CursorWidth = 1;
            this.txtPatientID.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPatientID.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPatientID.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPatientID.EnableDropShadow = false;
            this.txtPatientID.FillColor1 = System.Drawing.Color.White;
            this.txtPatientID.FillColor2 = System.Drawing.Color.White;
            this.txtPatientID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientID.ForeColor = System.Drawing.Color.Black;
            this.txtPatientID.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPatientID.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPatientID.IsEnabled = true;
            this.txtPatientID.IsReadOnly = true;
            this.txtPatientID.Location = new System.Drawing.Point(49, 308);
            this.txtPatientID.Name = "txtPatientID";
            this.txtPatientID.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtPatientID.PlaceholderText = "Patient ID ??";
            this.txtPatientID.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPatientID.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPatientID.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPatientID.ReadOnlyFillColor2 = System.Drawing.Color.White;
            this.txtPatientID.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPatientID.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientID.ShadowAnimationDuration = 1;
            this.txtPatientID.ShadowBlur = 10;
            this.txtPatientID.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPatientID.Size = new System.Drawing.Size(271, 40);
            this.txtPatientID.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.txtPatientID.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientID.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPatientID.SolidFillColor = System.Drawing.Color.White;
            this.txtPatientID.TabIndex = 28;
            this.txtPatientID.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPatientID.ValidationErrorMessage = "Invalid input.";
            this.txtPatientID.ValidationFunction = null;
            // 
            // txtPatientFullName
            // 
            this.txtPatientFullName.AccessibleDescription = "A customizable text input field.";
            this.txtPatientFullName.AccessibleName = "Text Box";
            this.txtPatientFullName.AccessibleRole = System.Windows.Forms.AccessibleRole.Text;
            this.txtPatientFullName.BackColor = System.Drawing.Color.Transparent;
            this.txtPatientFullName.BlinkCount = 3;
            this.txtPatientFullName.BlinkShadow = false;
            this.txtPatientFullName.BorderColor1 = System.Drawing.Color.LightSlateGray;
            this.txtPatientFullName.BorderColor2 = System.Drawing.Color.LightSlateGray;
            this.txtPatientFullName.BorderFocusColor1 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientFullName.BorderFocusColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientFullName.CanShake = true;
            this.txtPatientFullName.ContinuousBlink = false;
            this.txtPatientFullName.CornerRadiusBottomLeft = 8;
            this.txtPatientFullName.CornerRadiusBottomRight = 8;
            this.txtPatientFullName.CornerRadiusTopLeft = 8;
            this.txtPatientFullName.CornerRadiusTopRight = 8;
            this.txtPatientFullName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPatientFullName.CursorBlinkRate = 500;
            this.txtPatientFullName.CursorColor = System.Drawing.Color.Black;
            this.txtPatientFullName.CursorHeight = 26;
            this.txtPatientFullName.CursorOffset = 0;
            this.txtPatientFullName.CursorStyle = SiticoneNetFrameworkUI.Helpers.DrawingStyle.SiticoneDrawingStyle.Solid;
            this.txtPatientFullName.CursorWidth = 1;
            this.txtPatientFullName.DisabledBackColor = System.Drawing.Color.WhiteSmoke;
            this.txtPatientFullName.DisabledBorderColor = System.Drawing.Color.LightGray;
            this.txtPatientFullName.DisabledTextColor = System.Drawing.Color.Gray;
            this.txtPatientFullName.EnableDropShadow = false;
            this.txtPatientFullName.FillColor1 = System.Drawing.Color.White;
            this.txtPatientFullName.FillColor2 = System.Drawing.Color.White;
            this.txtPatientFullName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPatientFullName.ForeColor = System.Drawing.Color.Black;
            this.txtPatientFullName.HoverBorderColor1 = System.Drawing.Color.Gray;
            this.txtPatientFullName.HoverBorderColor2 = System.Drawing.Color.Gray;
            this.txtPatientFullName.IsEnabled = true;
            this.txtPatientFullName.IsReadOnly = true;
            this.txtPatientFullName.Location = new System.Drawing.Point(373, 308);
            this.txtPatientFullName.Name = "txtPatientFullName";
            this.txtPatientFullName.PlaceholderColor = System.Drawing.Color.Gray;
            this.txtPatientFullName.PlaceholderText = "Patient Full Name";
            this.txtPatientFullName.ReadOnlyBorderColor1 = System.Drawing.Color.LightGray;
            this.txtPatientFullName.ReadOnlyBorderColor2 = System.Drawing.Color.LightGray;
            this.txtPatientFullName.ReadOnlyFillColor1 = System.Drawing.Color.WhiteSmoke;
            this.txtPatientFullName.ReadOnlyFillColor2 = System.Drawing.Color.White;
            this.txtPatientFullName.ReadOnlyPlaceholderColor = System.Drawing.Color.DarkGray;
            this.txtPatientFullName.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientFullName.ShadowAnimationDuration = 1;
            this.txtPatientFullName.ShadowBlur = 10;
            this.txtPatientFullName.ShadowColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.txtPatientFullName.Size = new System.Drawing.Size(271, 40);
            this.txtPatientFullName.SolidBorderColor = System.Drawing.Color.LightSlateGray;
            this.txtPatientFullName.SolidBorderFocusColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(77)))), ((int)(((byte)(255)))));
            this.txtPatientFullName.SolidBorderHoverColor = System.Drawing.Color.Gray;
            this.txtPatientFullName.SolidFillColor = System.Drawing.Color.White;
            this.txtPatientFullName.TabIndex = 29;
            this.txtPatientFullName.TextPadding = new System.Windows.Forms.Padding(16, 0, 6, 0);
            this.txtPatientFullName.ValidationErrorMessage = "Invalid input.";
            this.txtPatientFullName.ValidationFunction = null;
            // 
            // frmAppointmentAddEdit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(27)))), ((int)(((byte)(45)))));
            this.ClientSize = new System.Drawing.Size(903, 644);
            this.Controls.Add(this.txtPatientFullName);
            this.Controls.Add(this.txtPatientID);
            this.Controls.Add(this.cbAppointmentStatus);
            this.Controls.Add(this.txtPatientSearch);
            this.Controls.Add(this.searchResultUC1);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.dtpAppointmentDateTime);
            this.Controls.Add(this.cbDoctor);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.lblMode);
            this.Name = "frmAppointmentAddEdit";
            this.Text = "frmAppointmentAddEdit";
            this.Load += new System.EventHandler(this.frmAppointmentAddEdit_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMode;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtID;
        private Guna.UI2.WinForms.Guna2ComboBox cbDoctor;
        private SiticoneNetFrameworkUI.SiticoneDateTimePicker dtpAppointmentDateTime;
        private SiticoneNetFrameworkUI.SiticoneButton btnClose;
        private SiticoneNetFrameworkUI.SiticoneButton btnSave;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPatientSearch;
        private SearchResultUC searchResultUC1;
        private Guna.UI2.WinForms.Guna2ComboBox cbAppointmentStatus;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPatientID;
        private SiticoneNetFrameworkUI.SiticoneTextBox txtPatientFullName;
    }
}