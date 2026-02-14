using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GreenLife_System_AD_Assignment_Final
{
    public partial class FrmOrderTracking : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        void LoadOrders()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT OrderId, OrderDate, Status, TotalAmount
                         FROM Orders
                         WHERE CustomerId = @cid
                         ORDER BY OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@cid", Session.LoggedCustomer.Id);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrders.DataSource = dt;
            }
        }
        void LoadOrderItems(int orderId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = @"SELECT p.Name, oi.Quantity, oi.UnitPrice, oi.DiscountPercent,
                         (oi.UnitPrice * (1 - oi.DiscountPercent/100.0) * oi.Quantity) AS LineTotal
                         FROM OrderItems oi
                         INNER JOIN Products p ON oi.ProductId = p.ProductId
                         WHERE oi.OrderId = @oid";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                da.SelectCommand.Parameters.AddWithValue("@oid", orderId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrderItems.DataSource = dt;
            }
        }

        public FrmOrderTracking()
        {
            InitializeComponent();
        }

        private void FrmOrderTracking_Load(object sender, EventArgs e)
        {
            LoadOrders();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int orderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value);

            LoadOrderItems(orderId);

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmCart Cart = new FrmCart();
            Cart.Show();
            this.Close();
        }
    }
}
