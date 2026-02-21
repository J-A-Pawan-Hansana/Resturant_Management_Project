using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class AddStaffForm : Form
    {
        private string connectionString =
            @"Server=DESKTOP-T5L1TFU\SQLEXPRESS;Database=RestaurantDB;Trusted_Connection=True;Encrypt=False;";

        public AddStaffForm()
        {
            InitializeComponent();

            //// Event handlers
            //btnSave.Click += BtnSave_Click;
            //btnCancel.Click += (s, e) => this.Close();

            // Restrict DOB: must be at least 15 years old
            dtpDOB.MaxDate = DateTime.Today.AddYears(-15);
            dtpDOB.MinDate = DateTime.Today.AddYears(-100);
            dtpDOB.Value = DateTime.Today.AddYears(-18); // default 18 years ago
        }
        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }


        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter name.");
                return;
            }

            DateTime dob = dtpDOB.Value.Date;
            if (dob > DateTime.Today.AddYears(-15))
            {
                MessageBox.Show("Staff must be at least 15 years old.");
                return;
            }

            string contact = txtContact.Text.Trim();
            string address = txtAddress.Text.Trim();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO Staff (Name, DOB, Contact, Address) VALUES (@name, @dob, @contact, @addr)",
                    con);

                cmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                cmd.Parameters.AddWithValue("@dob", dob);
                cmd.Parameters.AddWithValue("@contact", string.IsNullOrEmpty(contact) ? (object)DBNull.Value : contact);
                cmd.Parameters.AddWithValue("@addr", string.IsNullOrEmpty(address) ? (object)DBNull.Value : address);

                cmd.ExecuteNonQuery();
            }

            // Signal StaffForm that a new staff was added
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
