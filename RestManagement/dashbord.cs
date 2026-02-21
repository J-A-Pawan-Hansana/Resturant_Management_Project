using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RestaurantManagement
{
    public partial class Dashboard : Form
    {
       

        public Dashboard()
        {
            InitializeComponent();
            InitializeCharts();
            LoadDashboardData();
        }

        private void InitializeCharts()
        {
            // Sales Trend chart
            chartSalesTrend.Series.Clear();
            ChartArea area1 = new ChartArea();
            area1.AxisX.MajorGrid.Enabled = false;
            area1.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartSalesTrend.ChartAreas.Clear();
            chartSalesTrend.ChartAreas.Add(area1);
            Series series1 = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.FromArgb(41, 128, 185)
            };
            chartSalesTrend.Series.Add(series1);

            // Top Dishes chart
            chartTopDishes.Series.Clear();
            ChartArea area2 = new ChartArea();
            area2.AxisX.MajorGrid.Enabled = false;
            area2.AxisY.MajorGrid.LineColor = Color.LightGray;
            chartTopDishes.ChartAreas.Clear();
            chartTopDishes.ChartAreas.Add(area2);
            Series series2 = new Series
            {
                ChartType = SeriesChartType.Column,
                IsValueShownAsLabel = true,
                Color = Color.FromArgb(231, 76, 60)
            };
            chartTopDishes.Series.Add(series2);
        }

        private void LoadDashboardView()
        {
            panelMain.Controls.Clear();
            panelMain.Controls.Add(lblTotalSales);
            panelMain.Controls.Add(lblTotalOrders);
            panelMain.Controls.Add(lblStaffOnDuty);
            panelMain.Controls.Add(lblLowStock);
            panelMain.Controls.Add(chartSalesTrend);
            panelMain.Controls.Add(chartTopDishes);
            panelMain.Controls.Add(panelNotifications);

            LoadDashboardData();
        }

        private void OpenChildForm(Form childForm)
        {
            panelMain.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMain.Controls.Add(childForm);
            childForm.Show();
        }

        private void LoadDashboardData()
        {
            using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
            {
                con.Open();

                // Cards
                lblTotalSales.Text = "💰 Total Sales\n" +
                    new SqlCommand("SELECT ISNULL(SUM(TotalAmount),0) FROM Orders WHERE CAST(OrderDate AS DATE)=CAST(GETDATE() AS DATE)", con)
                    .ExecuteScalar().ToString();

                lblTotalOrders.Text = "🛒 Total Orders\n" +
                    new SqlCommand("SELECT COUNT(*) FROM Orders WHERE CAST(OrderDate AS DATE)=CAST(GETDATE() AS DATE)", con)
                    .ExecuteScalar().ToString();

                lblStaffOnDuty.Text = "👥 Staff On Duty\n" +
                    new SqlCommand(@"
        SELECT COUNT(*) 
        FROM StaffAttendance 
        WHERE CAST(Date AS DATE) = CAST(GETDATE() AS DATE) 
          AND TimeIn IS NOT NULL 
          AND TimeOut IS NULL", con)
                    .ExecuteScalar().ToString();


                lblLowStock.Text = "⚠ Low Stock\n" +
                    new SqlCommand("SELECT COUNT(*) FROM Menu WHERE IsAvailable=0", con)
                    .ExecuteScalar().ToString();

                LoadSalesTrend(con);
                LoadTopDishes(con);
                LoadNotifications(con);
            }
        }

        private void LoadSalesTrend(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT CAST(OrderDate AS DATE), ISNULL(SUM(TotalAmount),0) " +
                "FROM Orders WHERE OrderDate >= DATEADD(day,-7,GETDATE()) " +
                "GROUP BY CAST(OrderDate AS DATE) ORDER BY CAST(OrderDate AS DATE)", con);

            SqlDataReader reader = cmd.ExecuteReader();
            chartSalesTrend.Series[0].Points.Clear();
            while (reader.Read())
            {
                chartSalesTrend.Series[0].Points.AddXY(
                    ((DateTime)reader[0]).ToString("dd MMM"),
                    reader[1]
                );
            }
            reader.Close();
        }

        private void LoadTopDishes(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(
                @"SELECT TOP 5 M.DishName, ISNULL(SUM(OD.Quantity),0) AS TotalSold
                  FROM OrderDetails OD
                  INNER JOIN Menu M ON OD.DishID = M.DishID
                  GROUP BY M.DishName
                  ORDER BY TotalSold DESC", con);

            SqlDataReader reader = cmd.ExecuteReader();
            chartTopDishes.Series[0].Points.Clear();
            while (reader.Read())
            {
                chartTopDishes.Series[0].Points.AddXY(
                    reader["DishName"].ToString(),
                    reader["TotalSold"] != DBNull.Value ? Convert.ToInt32(reader["TotalSold"]) : 0
                );
            }
            reader.Close();
        }

        private void LoadNotifications(SqlConnection con)
        {
            SqlCommand cmd = new SqlCommand(
                "SELECT DishName + ' is unavailable' FROM Menu WHERE IsAvailable=0 " +
                "UNION SELECT 'Order #' + CAST(OrderID AS VARCHAR) + ' is unpaid' FROM Orders WHERE IsPaid=0", con);

            SqlDataReader reader = cmd.ExecuteReader();
            lstNotifications.Items.Clear();
            while (reader.Read())
            {
                lstNotifications.Items.Add(reader[0].ToString());
            }
            reader.Close();
        }

        // --- Button click events with logic integrated ---
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboardView();
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            OpenChildForm(new MenuForm());
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ProductForm());
        }

        private void btnToD_Click(object sender, EventArgs e)
        {
            OpenChildForm(new TODForm());
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            OpenChildForm(new StaffForm());
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CashierForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Create and show login form
            LoginForm login = new LoginForm();
            login.Show();

            // Close current form
            this.Close();
        }


        // ===== Designer-safe Click Handlers =====
        private void panelMain_Paint(object sender, PaintEventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }

        private void lblStaffOnDuty_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
                MessageBox.Show("Number of staff currently on duty.", "Staff On Duty");
        }

        private void lblTotalSales_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
                MessageBox.Show("Total sales collected today.", "Total Sales");
        }

        private void lblTotalOrders_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
                MessageBox.Show("Total orders placed today.", "Total Orders");
        }

        private void lblLowStock_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
                MessageBox.Show("Items currently out of stock.", "Low Stock");
        }

        private void lstNotifications_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!DesignMode && lstNotifications.SelectedItem != null)
                MessageBox.Show(lstNotifications.SelectedItem.ToString(), "Notification Detail");
        }

        private void chartSalesTrend_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                MessageBox.Show("This chart shows sales trend over the last 7 days.", "Sales Trend");
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    con.Open();
                    LoadSalesTrend(con);
                }
            }
        }

        private void chartTopDishes_Click(object sender, EventArgs e)
        {
            if (!DesignMode)
            {
                MessageBox.Show("This shows the Top 5 sold dishes.", "Top Dishes");
                using (SqlConnection con = new SqlConnection(DatabaseConfig.ConnectionString))
                {
                    con.Open();
                    LoadTopDishes(con);
                }
            }
        }
    }
}
