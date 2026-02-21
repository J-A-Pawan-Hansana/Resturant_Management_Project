using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class AddStaffForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblName;
        private TextBox txtName;
        private Label lblDOB;
        private DateTimePicker dtpDOB;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblAddress;
        private TextBox txtAddress;
        private Button btnSave;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblName = new Label();
            this.txtName = new TextBox();
            this.lblDOB = new Label();
            this.dtpDOB = new DateTimePicker();
            this.lblContact = new Label();
            this.txtContact = new TextBox();
            this.lblAddress = new Label();
            this.txtAddress = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            this.SuspendLayout();

            // lblName
            this.lblName.Text = "Name:";
            this.lblName.Location = new Point(30, 30);
            this.lblName.Size = new Size(80, 25);

            // txtName
            this.txtName.Location = new Point(120, 30);
            this.txtName.Size = new Size(200, 25);

            // lblDOB
            this.lblDOB.Text = "Date of Birth:";
            this.lblDOB.Location = new Point(30, 70);
            this.lblDOB.Size = new Size(80, 25);

            // dtpDOB
            this.dtpDOB.Location = new Point(120, 70);
            this.dtpDOB.Size = new Size(200, 25);
            this.dtpDOB.Format = DateTimePickerFormat.Short;

            // lblContact
            this.lblContact.Text = "Contact No:";
            this.lblContact.Location = new Point(30, 110);
            this.lblContact.Size = new Size(80, 25);

            // txtContact
            this.txtContact.Location = new Point(120, 110);
            this.txtContact.Size = new Size(200, 25);

            // lblAddress
            this.lblAddress.Text = "Address:";
            this.lblAddress.Location = new Point(30, 150);
            this.lblAddress.Size = new Size(80, 25);

            // txtAddress
            this.txtAddress.Location = new Point(120, 150);
            this.txtAddress.Size = new Size(200, 25);

            // btnSave
            this.btnSave.Text = "Save";
            this.btnSave.Location = new Point(120, 200);
            this.btnSave.Size = new Size(80, 30);
            this.btnSave.Click += new EventHandler(this.BtnSave_Click);  // ✅ wire event

            // btnCancel
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new Point(240, 200);
            this.btnCancel.Size = new Size(80, 30);
            this.btnCancel.Click += new EventHandler(this.BtnCancel_Click);  // ✅ wire event


            // AddStaffForm
            this.ClientSize = new Size(400, 270);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblDOB);
            this.Controls.Add(this.dtpDOB);
            this.Controls.Add(this.lblContact);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.lblAddress);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Add Staff";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
