using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class CategoryCardControl : UserControl
    {
        // Properties
        public string CategoryName
        {
            get => lblName.Text;
            set => lblName.Text = value;
        }

        public Image CategoryImage
        {
            get => picCategory.Image;
            set => picCategory.Image = value;
        }

        public event EventHandler CardClicked;

        public CategoryCardControl()
        {
            InitializeComponent();
            picCategory.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);
        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void picCategory_Click(object sender, EventArgs e)
        {
            
        }
    }
}
