using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;

namespace RestaurantManagement
{
    public partial class TODCard : UserControl
    {
        public event Action CardClick;

        public TODCard()
        {
            InitializeComponent();

            // Designer-safe runtime events
            this.pic.Click += (s, e) => CardClick?.Invoke();
            this.lblText.Click += (s, e) => CardClick?.Invoke();
            this.Click += (s, e) => CardClick?.Invoke();
        }

        // Expose properties to set from form
        public Image CardImage
        {
            get => pic.Image;
            set => pic.Image = value;
        }

        public string CardTitle
        {
            get => lblText.Text;
            set => lblText.Text = value;
        }

        public Color CardColor
        {
            get => this.BackColor;
            set => this.BackColor = value;
        }

      

        private void lblText_Click_1(object sender, EventArgs e)
        {

        }

        private void pic_Click_1(object sender, EventArgs e)
        {

        }
    }
}
