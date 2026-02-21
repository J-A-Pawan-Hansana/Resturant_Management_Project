using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace RestaurantManagement
{
    partial class Dashboard
    {
        private Panel panelHeader;
        private Panel panelSidebar;
        private Panel panelMain;

        private Label lblTitle;
        private Label lblProfile;

        private Button btnDashboard;
        private Button btnMenu;
        private Button btnProducts;
        private Button btnToD;
        private Button btnStaff;
        private Button btnCashier;
        private Button btnLogout;

        private Label lblTotalSales;
        private Label lblTotalOrders;
        private Label lblStaffOnDuty;
        private Label lblLowStock;

        private Chart chartSalesTrend;
        private Chart chartTopDishes;

        private Panel panelNotifications;
        private Label lblNotifTitle;
        private ListBox lstNotifications;

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblProfile = new System.Windows.Forms.Label();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnMenu = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnToD = new System.Windows.Forms.Button();
            this.btnStaff = new System.Windows.Forms.Button();
            this.btnCashier = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.vScrollBar1 = new System.Windows.Forms.VScrollBar();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblTotalOrders = new System.Windows.Forms.Label();
            this.lblStaffOnDuty = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.chartSalesTrend = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTopDishes = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panelNotifications = new System.Windows.Forms.Panel();
            this.lstNotifications = new System.Windows.Forms.ListBox();
            this.lblNotifTitle = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesTrend)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDishes)).BeginInit();
            this.panelNotifications.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Controls.Add(this.lblProfile);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1280, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(395, 41);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "🍴 ECO BITES - Dashboard";
            // 
            // lblProfile
            // 
            this.lblProfile.AutoSize = true;
            this.lblProfile.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblProfile.ForeColor = System.Drawing.Color.White;
            this.lblProfile.Location = new System.Drawing.Point(1100, 25);
            this.lblProfile.Name = "lblProfile";
            this.lblProfile.Size = new System.Drawing.Size(102, 28);
            this.lblProfile.TabIndex = 1;
            this.lblProfile.Text = "👤 Admin";
            // 
            // panelSidebar
            // 
            this.panelSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.panelSidebar.Controls.Add(this.btnDashboard);
            this.panelSidebar.Controls.Add(this.btnMenu);
            this.panelSidebar.Controls.Add(this.btnProducts);
            this.panelSidebar.Controls.Add(this.btnToD);
            this.panelSidebar.Controls.Add(this.btnStaff);
            this.panelSidebar.Controls.Add(this.btnCashier);
            this.panelSidebar.Controls.Add(this.btnLogout);
            this.panelSidebar.Location = new System.Drawing.Point(0, 70);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(200, 730);
            this.panelSidebar.TabIndex = 1;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(10, 10);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(180, 50);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "🏠 Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnMenu
            // 
            this.btnMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnMenu.FlatAppearance.BorderSize = 0;
            this.btnMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMenu.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMenu.ForeColor = System.Drawing.Color.White;
            this.btnMenu.Location = new System.Drawing.Point(10, 70);
            this.btnMenu.Name = "btnMenu";
            this.btnMenu.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnMenu.Size = new System.Drawing.Size(180, 50);
            this.btnMenu.TabIndex = 1;
            this.btnMenu.Text = "📖 Menu";
            this.btnMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMenu.UseVisualStyleBackColor = false;
            this.btnMenu.Click += new System.EventHandler(this.btnMenu_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Location = new System.Drawing.Point(10, 130);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnProducts.Size = new System.Drawing.Size(180, 50);
            this.btnProducts.TabIndex = 2;
            this.btnProducts.Text = "🍔 Products";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnToD
            // 
            this.btnToD.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnToD.FlatAppearance.BorderSize = 0;
            this.btnToD.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToD.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnToD.ForeColor = System.Drawing.Color.White;
            this.btnToD.Location = new System.Drawing.Point(10, 190);
            this.btnToD.Name = "btnToD";
            this.btnToD.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnToD.Size = new System.Drawing.Size(180, 50);
            this.btnToD.TabIndex = 3;
            this.btnToD.Text = "📝 ToD";
            this.btnToD.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnToD.UseVisualStyleBackColor = false;
            this.btnToD.Click += new System.EventHandler(this.btnToD_Click);
            // 
            // btnStaff
            // 
            this.btnStaff.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnStaff.FlatAppearance.BorderSize = 0;
            this.btnStaff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStaff.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnStaff.ForeColor = System.Drawing.Color.White;
            this.btnStaff.Location = new System.Drawing.Point(10, 250);
            this.btnStaff.Name = "btnStaff";
            this.btnStaff.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnStaff.Size = new System.Drawing.Size(180, 50);
            this.btnStaff.TabIndex = 4;
            this.btnStaff.Text = "👨‍🍳 Staff";
            this.btnStaff.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStaff.UseVisualStyleBackColor = false;
            this.btnStaff.Click += new System.EventHandler(this.btnStaff_Click);
            // 
            // btnCashier
            // 
            this.btnCashier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnCashier.FlatAppearance.BorderSize = 0;
            this.btnCashier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCashier.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnCashier.ForeColor = System.Drawing.Color.White;
            this.btnCashier.Location = new System.Drawing.Point(10, 310);
            this.btnCashier.Name = "btnCashier";
            this.btnCashier.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnCashier.Size = new System.Drawing.Size(180, 50);
            this.btnCashier.TabIndex = 5;
            this.btnCashier.Text = "💵 Cashier";
            this.btnCashier.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCashier.UseVisualStyleBackColor = false;
            this.btnCashier.Click += new System.EventHandler(this.btnCashier_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(73)))), ((int)(((byte)(94)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(10, 370);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.btnLogout.Size = new System.Drawing.Size(180, 50);
            this.btnLogout.TabIndex = 6;
            this.btnLogout.Text = "🚪 Log Out";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // panelMain
            // 
            this.panelMain.AutoScroll = true;
            this.panelMain.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.panelMain.Controls.Add(this.vScrollBar1);
            this.panelMain.Controls.Add(this.label2);
            this.panelMain.Controls.Add(this.label1);
            this.panelMain.Controls.Add(this.lblTotalSales);
            this.panelMain.Controls.Add(this.lblTotalOrders);
            this.panelMain.Controls.Add(this.lblStaffOnDuty);
            this.panelMain.Controls.Add(this.lblLowStock);
            this.panelMain.Controls.Add(this.chartSalesTrend);
            this.panelMain.Controls.Add(this.chartTopDishes);
            this.panelMain.Controls.Add(this.panelNotifications);
            this.panelMain.Location = new System.Drawing.Point(200, 70);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(1080, 730);
            this.panelMain.TabIndex = 2;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // vScrollBar1
            // 
            this.vScrollBar1.Location = new System.Drawing.Point(1058, 10);
            this.vScrollBar1.Name = "vScrollBar1";
            this.vScrollBar1.Size = new System.Drawing.Size(21, 820);
            this.vScrollBar1.TabIndex = 9;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new System.Drawing.Point(736, 443);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Top Dishes Chart";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new System.Drawing.Point(179, 443);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 18);
            this.label1.TabIndex = 7;
            this.label1.Text = "Sales Trend Chart";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.lblTotalSales.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalSales.ForeColor = System.Drawing.Color.White;
            this.lblTotalSales.Location = new System.Drawing.Point(20, 20);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(220, 100);
            this.lblTotalSales.TabIndex = 0;
            this.lblTotalSales.Text = "💰 Total Sales\n0";
            this.lblTotalSales.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalSales.Click += new System.EventHandler(this.lblTotalSales_Click);
            // 
            // lblTotalOrders
            // 
            this.lblTotalOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(196)))), ((int)(((byte)(15)))));
            this.lblTotalOrders.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotalOrders.ForeColor = System.Drawing.Color.White;
            this.lblTotalOrders.Location = new System.Drawing.Point(273, 20);
            this.lblTotalOrders.Name = "lblTotalOrders";
            this.lblTotalOrders.Size = new System.Drawing.Size(220, 100);
            this.lblTotalOrders.TabIndex = 1;
            this.lblTotalOrders.Text = "🛒 Total Orders\n0";
            this.lblTotalOrders.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTotalOrders.Click += new System.EventHandler(this.lblTotalOrders_Click);
            // 
            // lblStaffOnDuty
            // 
            this.lblStaffOnDuty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(76)))), ((int)(((byte)(60)))));
            this.lblStaffOnDuty.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblStaffOnDuty.ForeColor = System.Drawing.Color.White;
            this.lblStaffOnDuty.Location = new System.Drawing.Point(535, 20);
            this.lblStaffOnDuty.Name = "lblStaffOnDuty";
            this.lblStaffOnDuty.Size = new System.Drawing.Size(220, 100);
            this.lblStaffOnDuty.TabIndex = 2;
            this.lblStaffOnDuty.Text = "👥 Staff On Duty\n0";
            this.lblStaffOnDuty.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblStaffOnDuty.Click += new System.EventHandler(this.lblStaffOnDuty_Click);
            // 
            // lblLowStock
            // 
            this.lblLowStock.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(89)))), ((int)(((byte)(182)))));
            this.lblLowStock.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblLowStock.ForeColor = System.Drawing.Color.White;
            this.lblLowStock.Location = new System.Drawing.Point(790, 20);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(220, 100);
            this.lblLowStock.TabIndex = 3;
            this.lblLowStock.Text = "⚠ Low Stock\n0";
            this.lblLowStock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLowStock.Click += new System.EventHandler(this.lblLowStock_Click);
            // 
            // chartSalesTrend
            // 
            chartArea1.BackColor = System.Drawing.Color.White;
            chartArea1.Name = "ChartArea1";
            this.chartSalesTrend.ChartAreas.Add(chartArea1);
            this.chartSalesTrend.Location = new System.Drawing.Point(20, 140);
            this.chartSalesTrend.Name = "chartSalesTrend";
            this.chartSalesTrend.Size = new System.Drawing.Size(500, 300);
            this.chartSalesTrend.TabIndex = 4;
            this.chartSalesTrend.Click += new System.EventHandler(this.chartSalesTrend_Click);
            // 
            // chartTopDishes
            // 
            chartArea2.BackColor = System.Drawing.Color.White;
            chartArea2.Name = "ChartArea1";
            this.chartTopDishes.ChartAreas.Add(chartArea2);
            this.chartTopDishes.Location = new System.Drawing.Point(540, 140);
            this.chartTopDishes.Name = "chartTopDishes";
            this.chartTopDishes.Size = new System.Drawing.Size(500, 300);
            this.chartTopDishes.TabIndex = 5;
            this.chartTopDishes.Click += new System.EventHandler(this.chartTopDishes_Click);
            // 
            // panelNotifications
            // 
            this.panelNotifications.BackColor = System.Drawing.Color.White;
            this.panelNotifications.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelNotifications.Controls.Add(this.lstNotifications);
            this.panelNotifications.Controls.Add(this.lblNotifTitle);
            this.panelNotifications.Location = new System.Drawing.Point(25, 477);
            this.panelNotifications.Name = "panelNotifications";
            this.panelNotifications.Size = new System.Drawing.Size(1020, 250);
            this.panelNotifications.TabIndex = 6;
            // 
            // lstNotifications
            // 
            this.lstNotifications.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstNotifications.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstNotifications.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstNotifications.ItemHeight = 23;
            this.lstNotifications.Location = new System.Drawing.Point(0, 40);
            this.lstNotifications.Name = "lstNotifications";
            this.lstNotifications.Size = new System.Drawing.Size(1018, 208);
            this.lstNotifications.TabIndex = 0;
            this.lstNotifications.SelectedIndexChanged += new System.EventHandler(this.lstNotifications_SelectedIndexChanged);
            // 
            // lblNotifTitle
            // 
            this.lblNotifTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblNotifTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblNotifTitle.Location = new System.Drawing.Point(0, 0);
            this.lblNotifTitle.Name = "lblNotifTitle";
            this.lblNotifTitle.Padding = new System.Windows.Forms.Padding(10, 5, 0, 0);
            this.lblNotifTitle.Size = new System.Drawing.Size(1018, 40);
            this.lblNotifTitle.TabIndex = 1;
            this.lblNotifTitle.Text = "🔔 Notifications";
            // 
            // Dashboard
            // 
            this.BackgroundImage = global::RestManagement.Properties.Resources.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelMain);
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Restaurant Dashboard";
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelSidebar.ResumeLayout(false);
            this.panelMain.ResumeLayout(false);
            this.panelMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesTrend)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopDishes)).EndInit();
            this.panelNotifications.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Label label1;
        private Label label2;
        private VScrollBar vScrollBar1;
    }
}
