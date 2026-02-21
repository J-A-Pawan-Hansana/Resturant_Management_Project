using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    partial class TODForm
    {
        private System.ComponentModel.IContainer components = null;
        private FlowLayoutPanel flowPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.flowPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowPanel
            // 
            this.flowPanel.AutoScroll = true;
            this.flowPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.flowPanel.BackgroundImage = global::RestManagement.Properties.Resources.background;
            this.flowPanel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.flowPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowPanel.Location = new System.Drawing.Point(0, 0);
            this.flowPanel.Name = "flowPanel";
            this.flowPanel.Padding = new System.Windows.Forms.Padding(50);
            this.flowPanel.Size = new System.Drawing.Size(900, 550);
            this.flowPanel.TabIndex = 0;
            this.flowPanel.WrapContents = false;
            this.flowPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.flowPanel_Paint);
            // 
            // TODForm
            // 
            this.ClientSize = new System.Drawing.Size(900, 550);
            this.Controls.Add(this.flowPanel);
            this.Name = "TODForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Takeaway or Delivery";
            this.ResumeLayout(false);

        }
    }
}
