using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class StaffForm : Form
    {
      

        public StaffForm()
        {
            InitializeComponent();

            // Add columns to dgvStaff
            dgvStaff.Columns.Clear();
            dgvStaff.Columns.Add("colStaffID", "Staff ID");
            dgvStaff.Columns.Add("colName", "Name");

            // Add columns to dgvAttendance
            dgvAttendance.Columns.Clear();
            dgvAttendance.Columns.Add("colAttendanceID", "Attendance ID");
            dgvAttendance.Columns.Add("colStaffID", "Staff ID");
            dgvAttendance.Columns.Add("colDate", "Date");
            dgvAttendance.Columns.Add("colTimeIn", "Time In");
            dgvAttendance.Columns.Add("colTimeOut", "Time Out");

            // Event wiring
            //btnAddStaff.Click += BtnAddStaff_Click;
            //btnRecordTimeIn.Click += BtnRecordTimeIn_Click;
            //btnUpdateTimeOut.Click += BtnUpdateTimeOut_Click;
            dgvStaff.SelectionChanged += DgvStaff_SelectionChanged;

            LoadStaffList();
        }

        private void LoadStaffList()
        {
            dgvStaff.Rows.Clear();
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand("SELECT StaffID, Name FROM Staff ORDER BY StaffID", con);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvStaff.Rows.Add(
                        reader["StaffID"],
                        reader["Name"]
                    );
                }
            }
        }

        private void BtnAddStaff_Click(object sender, EventArgs e)
        {
            using (var addForm = new AddStaffForm())
            {
                // Open as modal dialog
                var result = addForm.ShowDialog();

                // Only reload staff list if a new staff was added
                if (result == DialogResult.OK)
                {
                    LoadStaffList(); // reload list or append the new staff
                }
            }
        }


        private void DgvStaff_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["colStaffID"].Value);
            LoadAttendanceForStaff(id);
        }

        private void LoadAttendanceForStaff(int staffId)
        {
            dgvAttendance.Rows.Clear();
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "SELECT AttendanceID, [Date], TimeIn, TimeOut FROM StaffAttendance WHERE StaffID=@id ORDER BY [Date] DESC, AttendanceID DESC",
                    con);
                cmd.Parameters.AddWithValue("@id", staffId);
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvAttendance.Rows.Add(
                        reader["AttendanceID"],
                        staffId,
                        Convert.ToDateTime(reader["Date"]).ToString("yyyy-MM-dd"),
                        reader["TimeIn"] == DBNull.Value ? "" : reader["TimeIn"].ToString(),
                        reader["TimeOut"] == DBNull.Value ? "" : reader["TimeOut"].ToString()
                    );
                }
            }
        }

        private void BtnRecordTimeIn_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a staff first.");
                return;
            }

            int staffId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["colStaffID"].Value);
            DateTime date = dtpAttendanceDate.Value.Date;
            TimeSpan timeIn = dtpTimeIn.Value.TimeOfDay;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO StaffAttendance (StaffID, [Date], TimeIn) VALUES (@sid, @date, @timeIn)",
                    con);
                cmd.Parameters.AddWithValue("@sid", staffId);
                cmd.Parameters.AddWithValue("@date", date);
                cmd.Parameters.AddWithValue("@timeIn", timeIn);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Time-in recorded.");
            LoadAttendanceForStaff(staffId);
        }

        private void BtnUpdateTimeOut_Click(object sender, EventArgs e)
        {
            if (dgvAttendance.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an attendance row to update Time-out.");
                return;
            }

            var row = dgvAttendance.SelectedRows[0];
            int attendanceId = Convert.ToInt32(row.Cells["colAttendanceID"].Value);
            TimeSpan timeOut = dtpTimeOut.Value.TimeOfDay;

            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();
                var cmd = new SqlCommand("UPDATE StaffAttendance SET TimeOut=@timeOut WHERE AttendanceID=@aid", con);
                cmd.Parameters.AddWithValue("@timeOut", timeOut);
                cmd.Parameters.AddWithValue("@aid", attendanceId);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Time-out updated.");

            if (dgvStaff.SelectedRows.Count > 0)
            {
                int staffId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["colStaffID"].Value);
                LoadAttendanceForStaff(staffId);
            }
        }

        private void dgvStaff_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblAttendanceDate_Click(object sender, EventArgs e)
        {

        }

        private void dtpAttendanceDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTimeIn_Click(object sender, EventArgs e)
        {

        }

        private void dtpTimeIn_ValueChanged(object sender, EventArgs e)
        {

        }

        private void lblTimeOut_Click(object sender, EventArgs e)
        {

        }

        private void dtpTimeOut_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dgvAttendance_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dgvStaff.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a staff member to delete.");
                return;
            }

            // Get selected staff ID
            int staffId = Convert.ToInt32(dgvStaff.SelectedRows[0].Cells["colStaffID"].Value);

            // Confirm deletion
            var confirm = MessageBox.Show(
                "Are you sure you want to delete this staff member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    con.Open();

                    // First delete staff attendance records (to avoid FK constraint errors)
                    var cmdAttendance = new SqlCommand("DELETE FROM StaffAttendance WHERE StaffID=@sid", con);
                    cmdAttendance.Parameters.AddWithValue("@sid", staffId);
                    cmdAttendance.ExecuteNonQuery();

                    // Then delete staff
                    var cmdStaff = new SqlCommand("DELETE FROM Staff WHERE StaffID=@sid", con);
                    cmdStaff.Parameters.AddWithValue("@sid", staffId);
                    cmdStaff.ExecuteNonQuery();
                }

                MessageBox.Show("Staff deleted successfully.");
                LoadStaffList(); // Refresh staff list
                dgvAttendance.Rows.Clear(); // Clear attendance grid
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting staff: " + ex.Message);
            }
        }

    }
}
