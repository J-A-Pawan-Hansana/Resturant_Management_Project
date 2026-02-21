using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class DishCardControl
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picDish;
        private Label lblName;
        private Label lblPrice;
        private NumericUpDown nudQty;
        private Button btnAdd;

        private void InitializeComponent()
        {
            this.picDish = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picDish)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();
            // 
            // picDish
            // 
            this.picDish.Dock = System.Windows.Forms.DockStyle.Top;
            this.picDish.Location = new System.Drawing.Point(0, 0);
            this.picDish.Name = "picDish";
            this.picDish.Size = new System.Drawing.Size(248, 150);
            this.picDish.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picDish.TabIndex = 4;
            this.picDish.TabStop = false;
            this.picDish.Click += new System.EventHandler(this.picDish_Click);
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(0, 150);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(248, 30);
            this.lblName.TabIndex = 3;
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPrice.Location = new System.Drawing.Point(0, 180);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(248, 25);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(95, 210);
            this.nudQty.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nudQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(60, 22);
            this.nudQty.TabIndex = 1;
            this.nudQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.ValueChanged += new System.EventHandler(this.nudQty_ValueChanged);
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.Green;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(75, 240);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // DishCardControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudQty);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.picDish);
            this.Margin = new System.Windows.Forms.Padding(10);
            this.Name = "DishCardControl";
            this.Size = new System.Drawing.Size(248, 298);
            ((System.ComponentModel.ISupportInitialize)(this.picDish)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
