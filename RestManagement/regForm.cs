using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class RegisterForm : Form
    {
       

        public RegisterForm()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.");
                return;
            }

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();

                // Use LTRIM/RTRIM to remove whitespace from username in DB
                SqlCommand checkCmd = new SqlCommand(
                    "SELECT COUNT(*) FROM registertable WHERE LTRIM(RTRIM(username)) = @user", con);
                checkCmd.Parameters.AddWithValue("@user", username);
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("❌ Username already exists.");
                    return;
                }

                SqlCommand insertCmd = new SqlCommand(
                    "INSERT INTO registertable (username, password) VALUES (@user, @pass)", con);
                insertCmd.Parameters.AddWithValue("@user", username);
                insertCmd.Parameters.AddWithValue("@pass", HashPassword(password));
                insertCmd.ExecuteNonQuery();
            }

            MessageBox.Show("✅ Registration successful! Redirecting to login...");

            // Clear textboxes before opening LoginForm
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirm.Clear();

            // Open login form and close this form
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close(); // Use Close() to avoid multiple forms stacking
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close();
        }

        // Empty event handlers to match designer
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
        private void lblConfirm_Click(object sender, EventArgs e) { }
        private void txtConfirm_TextChanged(object sender, EventArgs e) { }
        private void lblSidebarText_Click(object sender, EventArgs e) { }
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void pictureBoxLogo_Click(object sender, EventArgs e) { }
        private void sidebar_Paint(object sender, PaintEventArgs e) { }
        private void mainPanel_Paint(object sender, PaintEventArgs e) { }

       
    }
}
