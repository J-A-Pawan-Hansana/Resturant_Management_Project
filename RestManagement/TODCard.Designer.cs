using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class TODCard
    {
        private System.ComponentModel.IContainer components = null;
        private PictureBox pic;
        private Label lblText;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblText = new System.Windows.Forms.Label();
            this.pic = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.SuspendLayout();
            // 
            // lblText
            // 
            this.lblText.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold);
            this.lblText.ForeColor = System.Drawing.Color.White;
            this.lblText.Location = new System.Drawing.Point(0, 220);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(350, 100);
            this.lblText.TabIndex = 1;
            this.lblText.Text = "Card Title";
            this.lblText.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblText.Click += new System.EventHandler(this.lblText_Click_1);
            // 
            // pic
            // 
            this.pic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //this.pic.Image = global::RestManagement.Properties.Resources.WhatsApp_Image_2025_09_09_at_20_27_23_0d48fd9e;
            this.pic.Location = new System.Drawing.Point(15, 15);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(320, 200);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic.TabIndex = 0;
            this.pic.TabStop = false;
            this.pic.Click += new System.EventHandler(this.pic_Click_1);
            // 
            // TODCard
            // 
            this.BackColor = System.Drawing.Color.DodgerBlue;
            this.Controls.Add(this.pic);
            this.Controls.Add(this.lblText);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Margin = new System.Windows.Forms.Padding(20);
            this.Name = "TODCard";
            this.Size = new System.Drawing.Size(350, 350);
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
