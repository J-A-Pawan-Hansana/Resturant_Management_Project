using System.Windows.Forms;
using System.Drawing;

namespace RestaurantManagement
{
    partial class StaffForm
    {
        private Button btnAddStaff;
        private DataGridView dgvStaff;

        private Label lblAttendanceDate;
        private DateTimePicker dtpAttendanceDate;
        private Label lblTimeIn;
        private DateTimePicker dtpTimeIn;
        private Label lblTimeOut;
        private DateTimePicker dtpTimeOut;
        private Button btnRecordTimeIn;
        private Button btnUpdateTimeOut;
        private DataGridView dgvAttendance;

        private void InitializeComponent()
        {
            this.btnAddStaff = new System.Windows.Forms.Button();
            this.dgvStaff = new System.Windows.Forms.DataGridView();
            this.lblAttendanceDate = new System.Windows.Forms.Label();
            this.dtpAttendanceDate = new System.Windows.Forms.DateTimePicker();
            this.lblTimeIn = new System.Windows.Forms.Label();
            this.dtpTimeIn = new System.Windows.Forms.DateTimePicker();
            this.lblTimeOut = new System.Windows.Forms.Label();
            this.dtpTimeOut = new System.Windows.Forms.DateTimePicker();
            this.btnRecordTimeIn = new System.Windows.Forms.Button();
            this.btnUpdateTimeOut = new System.Windows.Forms.Button();
            this.dgvAttendance = new System.Windows.Forms.DataGridView();
            this.vScrollBar1 = new System.Windows.Forms.VScrollBar();
            this.vScrollBar2 = new System.Windows.Forms.VScrollBar();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).BeginInit();
            this.SuspendLayout();
            // 
            // btnAddStaff
            // 
            this.btnAddStaff.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnAddStaff.Location = new System.Drawing.Point(20, 12);
            this.btnAddStaff.Name = "btnAddStaff";
            this.btnAddStaff.Size = new System.Drawing.Size(951, 33);
            this.btnAddStaff.TabIndex = 3;
            this.btnAddStaff.Text = "Add Staff";
            this.btnAddStaff.Click += new System.EventHandler(this.BtnAddStaff_Click);
            // 
            // dgvStaff
            // 
            this.dgvStaff.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStaff.ColumnHeadersHeight = 29;
            this.dgvStaff.Location = new System.Drawing.Point(20, 60);
            this.dgvStaff.MultiSelect = false;
            this.dgvStaff.Name = "dgvStaff";
            this.dgvStaff.RowHeadersWidth = 51;
            this.dgvStaff.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvStaff.Size = new System.Drawing.Size(951, 190);
            this.dgvStaff.TabIndex = 4;
            this.dgvStaff.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStaff_CellContentClick);
            // 
            // lblAttendanceDate
            // 
            this.lblAttendanceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblAttendanceDate.Location = new System.Drawing.Point(20, 297);
            this.lblAttendanceDate.Name = "lblAttendanceDate";
            this.lblAttendanceDate.Size = new System.Drawing.Size(100, 23);
            this.lblAttendanceDate.TabIndex = 5;
            this.lblAttendanceDate.Text = "Date:";
            this.lblAttendanceDate.Click += new System.EventHandler(this.lblAttendanceDate_Click);
            // 
            // dtpAttendanceDate
            // 
            this.dtpAttendanceDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtpAttendanceDate.Location = new System.Drawing.Point(124, 297);
            this.dtpAttendanceDate.Name = "dtpAttendanceDate";
            this.dtpAttendanceDate.Size = new System.Drawing.Size(253, 26);
            this.dtpAttendanceDate.TabIndex = 6;
            this.dtpAttendanceDate.ValueChanged += new System.EventHandler(this.dtpAttendanceDate_ValueChanged);
            // 
            // lblTimeIn
            // 
            this.lblTimeIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTimeIn.Location = new System.Drawing.Point(20, 337);
            this.lblTimeIn.Name = "lblTimeIn";
            this.lblTimeIn.Size = new System.Drawing.Size(100, 23);
            this.lblTimeIn.TabIndex = 7;
            this.lblTimeIn.Text = "Time In:";
            this.lblTimeIn.Click += new System.EventHandler(this.lblTimeIn_Click);
            // 
            // dtpTimeIn
            // 
            this.dtpTimeIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtpTimeIn.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTimeIn.Location = new System.Drawing.Point(126, 337);
            this.dtpTimeIn.Name = "dtpTimeIn";
            this.dtpTimeIn.ShowUpDown = true;
            this.dtpTimeIn.Size = new System.Drawing.Size(253, 26);
            this.dtpTimeIn.TabIndex = 8;
            this.dtpTimeIn.ValueChanged += new System.EventHandler(this.dtpTimeIn_ValueChanged);
            // 
            // lblTimeOut
            // 
            this.lblTimeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTimeOut.Location = new System.Drawing.Point(20, 377);
            this.lblTimeOut.Name = "lblTimeOut";
            this.lblTimeOut.Size = new System.Drawing.Size(100, 23);
            this.lblTimeOut.TabIndex = 9;
            this.lblTimeOut.Text = "Time Out:";
            this.lblTimeOut.Click += new System.EventHandler(this.lblTimeOut_Click);
            // 
            // dtpTimeOut
            // 
            this.dtpTimeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.dtpTimeOut.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTimeOut.Location = new System.Drawing.Point(125, 377);
            this.dtpTimeOut.Name = "dtpTimeOut";
            this.dtpTimeOut.ShowUpDown = true;
            this.dtpTimeOut.Size = new System.Drawing.Size(253, 26);
            this.dtpTimeOut.TabIndex = 10;
            this.dtpTimeOut.ValueChanged += new System.EventHandler(this.dtpTimeOut_ValueChanged);
            // 
            // btnRecordTimeIn
            // 
            this.btnRecordTimeIn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnRecordTimeIn.Location = new System.Drawing.Point(402, 297);
            this.btnRecordTimeIn.Name = "btnRecordTimeIn";
            this.btnRecordTimeIn.Size = new System.Drawing.Size(130, 45);
            this.btnRecordTimeIn.TabIndex = 11;
            this.btnRecordTimeIn.Text = "Record Time In";
            this.btnRecordTimeIn.Click += new System.EventHandler(this.BtnRecordTimeIn_Click);
            // 
            // btnUpdateTimeOut
            // 
            this.btnUpdateTimeOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnUpdateTimeOut.Location = new System.Drawing.Point(402, 355);
            this.btnUpdateTimeOut.Name = "btnUpdateTimeOut";
            this.btnUpdateTimeOut.Size = new System.Drawing.Size(125, 45);
            this.btnUpdateTimeOut.TabIndex = 12;
            this.btnUpdateTimeOut.Text = "Update Time Out";
            this.btnUpdateTimeOut.Click += new System.EventHandler(this.BtnUpdateTimeOut_Click);
            // 
            // dgvAttendance
            // 
            this.dgvAttendance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAttendance.ColumnHeadersHeight = 29;
            this.dgvAttendance.Location = new System.Drawing.Point(20, 458);
            this.dgvAttendance.MultiSelect = false;
            this.dgvAttendance.Name = "dgvAttendance";
            this.dgvAttendance.RowHeadersWidth = 51;
            this.dgvAttendance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAttendance.Size = new System.Drawing.Size(951, 180);
            this.dgvAttendance.TabIndex = 13;
            this.dgvAttendance.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAttendance_CellContentClick);
            // 
            // vScrollBar1
            // 
            this.vScrollBar1.Location = new System.Drawing.Point(950, 60);
            this.vScrollBar1.Name = "vScrollBar1";
            this.vScrollBar1.Size = new System.Drawing.Size(21, 190);
            this.vScrollBar1.TabIndex = 14;
            // 
            // vScrollBar2
            // 
            this.vScrollBar2.Location = new System.Drawing.Point(950, 458);
            this.vScrollBar2.Name = "vScrollBar2";
            this.vScrollBar2.Size = new System.Drawing.Size(21, 180);
            this.vScrollBar2.TabIndex = 15;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.button1.Location = new System.Drawing.Point(827, 265);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 40);
            this.button1.TabIndex = 16;
            this.button1.Text = "Delete";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // StaffForm
            // 
            this.BackgroundImage = global::RestManagement.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1003, 650);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.vScrollBar2);
            this.Controls.Add(this.vScrollBar1);
            this.Controls.Add(this.btnAddStaff);
            this.Controls.Add(this.dgvStaff);
            this.Controls.Add(this.lblAttendanceDate);
            this.Controls.Add(this.dtpAttendanceDate);
            this.Controls.Add(this.lblTimeIn);
            this.Controls.Add(this.dtpTimeIn);
            this.Controls.Add(this.lblTimeOut);
            this.Controls.Add(this.dtpTimeOut);
            this.Controls.Add(this.btnRecordTimeIn);
            this.Controls.Add(this.btnUpdateTimeOut);
            this.Controls.Add(this.dgvAttendance);
            this.Name = "StaffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Staff Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvStaff)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAttendance)).EndInit();
            this.ResumeLayout(false);

        }

        private VScrollBar vScrollBar1;
        private VScrollBar vScrollBar2;
        private Button button1;
    }
}
