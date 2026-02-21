using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class CategoryCardControl
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox picCategory;
        private Label lblName;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.picCategory = new System.Windows.Forms.PictureBox();
            this.lblName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picCategory)).BeginInit();
            this.SuspendLayout();
            // 
            // picCategory
            // 
            this.picCategory.BackColor = System.Drawing.Color.LightGray;
            this.picCategory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picCategory.Dock = System.Windows.Forms.DockStyle.Top;
            this.picCategory.Location = new System.Drawing.Point(0, 0);
            this.picCategory.Name = "picCategory";
            this.picCategory.Size = new System.Drawing.Size(180, 150);
            this.picCategory.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picCategory.TabIndex = 0;
            this.picCategory.TabStop = false;
            this.picCategory.Click += new System.EventHandler(this.picCategory_Click);
            // 
            // lblName
            // 
            this.lblName.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblName.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblName.Location = new System.Drawing.Point(0, 160);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(180, 40);
            this.lblName.TabIndex = 1;
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblName.Click += new System.EventHandler(this.lblName_Click);
            // 
            // CategoryCardControl
            // 
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.picCategory);
            this.Controls.Add(this.lblName);
            this.Name = "CategoryCardControl";
            this.Size = new System.Drawing.Size(180, 200);
            ((System.ComponentModel.ISupportInitialize)(this.picCategory)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
