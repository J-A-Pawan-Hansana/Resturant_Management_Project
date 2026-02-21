using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class MenuForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelContent;
        private Panel panelHeader;
        private FlowLayoutPanel flowCategories;
        private FlowLayoutPanel flowItems;
        private Panel panelOrder;
        private ComboBox cmbTable;
        private ComboBox cmbOrderType;
        private ListBox lstOrder;
        private Label lblTotal;
        private Button btnDelete;
        private Button btnClear;
        private Button btnAddCategory;
        private Button btnBack;
        private Button btnSaveAndDownload; // New combined button
        private Label label1;
        private Label label2;
        private VScrollBar vScrollBar1;

        private void InitializeComponent()
        {
            this.panelContent = new Panel();
            this.flowCategories = new FlowLayoutPanel();
            this.flowItems = new FlowLayoutPanel();
            this.panelHeader = new Panel();
            this.btnAddCategory = new Button();
            this.btnBack = new Button();
            this.panelOrder = new Panel();
            this.vScrollBar1 = new VScrollBar();
            this.label2 = new Label();
            this.label1 = new Label();
            this.cmbOrderType = new ComboBox();
            this.cmbTable = new ComboBox();
            this.lstOrder = new ListBox();
            this.lblTotal = new Label();
            this.btnDelete = new Button();
            this.btnClear = new Button();
            this.btnSaveAndDownload = new Button();

            // panelContent
            this.panelContent.BackColor = Color.White;
            this.panelContent.Controls.Add(this.flowCategories);
            this.panelContent.Controls.Add(this.flowItems);
            this.panelContent.Controls.Add(this.panelHeader);
            this.panelContent.Dock = DockStyle.Fill;
            this.panelContent.Location = new Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new Size(880, 700);

            // flowCategories
            this.flowCategories.AutoScroll = true;
            this.flowCategories.Dock = DockStyle.Fill;
            this.flowCategories.Location = new Point(0, 45);
            this.flowCategories.Name = "flowCategories";
            this.flowCategories.Padding = new Padding(20);
            this.flowCategories.Size = new Size(880, 655);

            // flowItems
            this.flowItems.AutoScroll = true;
            this.flowItems.Dock = DockStyle.Fill;
            this.flowItems.Location = new Point(0, 45);
            this.flowItems.Name = "flowItems";
            this.flowItems.Padding = new Padding(20);
            this.flowItems.Size = new Size(880, 655);
            this.flowItems.Visible = false;

            // panelHeader
            this.panelHeader.BackColor = Color.DarkSlateGray;
            this.panelHeader.Controls.Add(this.btnAddCategory);
            this.panelHeader.Controls.Add(this.btnBack);
            this.panelHeader.Dock = DockStyle.Top;
            this.panelHeader.Location = new Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new Size(880, 45);

            // btnAddCategory
            this.btnAddCategory.BackColor = Color.SeaGreen;
            this.btnAddCategory.FlatStyle = FlatStyle.Flat;
            this.btnAddCategory.ForeColor = Color.White;
            this.btnAddCategory.Location = new Point(120, 8);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new Size(505, 28);
            this.btnAddCategory.Text = "➕ Add Category";
            this.btnAddCategory.UseVisualStyleBackColor = false;
            this.btnAddCategory.Click += new EventHandler(this.BtnAddCategory_Click);

            // btnBack
            this.btnBack.BackColor = Color.Gray;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(5, 8);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(100, 28);
            this.btnBack.Text = "⬅ Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Visible = false;
            this.btnBack.Click += new EventHandler(this.BtnBack_Click);

            // panelOrder
            this.panelOrder.BackColor = Color.LightGray;
            this.panelOrder.Controls.Add(this.cmbTable);
            this.panelOrder.Controls.Add(this.label2);
            this.panelOrder.Controls.Add(this.vScrollBar1);
            this.panelOrder.Controls.Add(this.label1);
            this.panelOrder.Controls.Add(this.cmbOrderType);
            this.panelOrder.Controls.Add(this.lstOrder);
            this.panelOrder.Controls.Add(this.lblTotal);
            this.panelOrder.Controls.Add(this.btnDelete);
            this.panelOrder.Controls.Add(this.btnClear);
            this.panelOrder.Controls.Add(this.btnSaveAndDownload);
            this.panelOrder.Dock = DockStyle.Right;
            this.panelOrder.Location = new Point(880, 0);
            this.panelOrder.Name = "panelOrder";
            this.panelOrder.Size = new Size(320, 700);

            // vScrollBar1
            this.vScrollBar1.Location = new Point(-32, 45);
            this.vScrollBar1.Size = new Size(42, 652);

            // label1
            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new Point(12, 8);
            this.label1.Text = "Order Type";

            // label2
            this.label2.AutoSize = true;
            this.label2.Font = new Font("Microsoft Sans Serif", 9F);
            this.label2.Location = new Point(13, 77);
            this.label2.Text = "Table Number";

            // cmbOrderType
            this.cmbOrderType.Location = new Point(15, 39);
            this.cmbOrderType.Size = new Size(260, 24);

            // cmbTable
            this.cmbTable.Location = new Point(15, 104);
            this.cmbTable.Size = new Size(260, 24);

            // lstOrder
            this.lstOrder.ItemHeight = 16;
            this.lstOrder.Location = new Point(15, 137);
            this.lstOrder.Size = new Size(260, 324);

            // lblTotal
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new Font("Microsoft Sans Serif", 9F);
            this.lblTotal.Location = new Point(79, 474);
            this.lblTotal.Text = "Total Price: Rs.0.00";

            // btnDelete
            this.btnDelete.BackColor = Color.Red;
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.Location = new Point(32, 510);
            this.btnDelete.Size = new Size(75, 28);
            this.btnDelete.Text = "DELETE";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new EventHandler(this.BtnDelete_Click);

            // btnClear
            this.btnClear.BackColor = Color.Gray;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.Location = new Point(180, 510);
            this.btnClear.Size = new Size(77, 28);
            this.btnClear.Text = "CLEAR";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new EventHandler(this.BtnClear_Click);

            // btnSaveAndDownload
            this.btnSaveAndDownload.BackColor = Color.MediumSeaGreen;
            this.btnSaveAndDownload.ForeColor = Color.White;
            this.btnSaveAndDownload.Location = new Point(15, 561);
            this.btnSaveAndDownload.Size = new Size(260, 41);
            this.btnSaveAndDownload.Text = "SAVE & DOWNLOAD";
            this.btnSaveAndDownload.UseVisualStyleBackColor = false;
            this.btnSaveAndDownload.Click += new EventHandler(this.btnSaveAndDownload_Click);

            // MenuForm
            this.ClientSize = new Size(1200, 700);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelOrder);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Menu Dashboard";

            this.panelContent.ResumeLayout(false);
            this.panelHeader.ResumeLayout(false);
            this.panelOrder.ResumeLayout(false);
            this.panelOrder.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
