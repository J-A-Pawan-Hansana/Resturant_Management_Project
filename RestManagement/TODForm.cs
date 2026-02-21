using System;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantManagement
{
    public partial class TODForm : Form
    {
        public TODForm()
        {
            InitializeComponent();
            AddCards();
        }

        private void AddCards()
        {
            //// Takeaway Card
            //TODCard takeawayCard = new TODCard
            //{
            //    CardTitle = "Takeaway",
            //    CardColor = Color.DodgerBlue,
            //};
            //try { takeawayCard.CardImage = Image.FromFile("C:\\Users\\pawan\\Downloads\\WhatsApp Image 2025-09-09 at 20.27.23_0d48fd9e.jpg"); }
            //catch { takeawayCard.CardImage = null; }
            //takeawayCard.CardClick += () => OpenOrderList("Takeaway");

            // Delivery Card
            TODCard deliveryCard = new TODCard
            {
                CardTitle = "Delivery",
                CardColor = Color.Orange,
            };
            try { deliveryCard.CardImage = Image.FromFile("C:\\Users\\pawan\\Downloads\\Delivery.jpg"); }
            catch { deliveryCard.CardImage = null; }
            deliveryCard.CardClick += () => OpenOrderList("Delivery");

            // Add to flow panel
            //flowPanel.Controls.Add(takeawayCard);
            flowPanel.Controls.Add(deliveryCard);
        }

        private void OpenOrderList(string type)
        {
            OrderListForm orderForm = new OrderListForm();
            orderForm.ShowDialog();
        }

        private void flowPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
