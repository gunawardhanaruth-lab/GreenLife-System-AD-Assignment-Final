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
    public partial class FrmOrderManage : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        int selectedOrderId = 0;

        void LoadOrders(string status = "All")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT o.OrderId, c.FullName AS CustomerName, o.OrderDate, o.Status, o.TotalAmount
                     FROM Orders o
                     INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                     WHERE (@status='All' OR o.Status=@status)
                     ORDER BY o.OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@status", status);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvOrders.DataSource = dt;
            }
        }
        void LoadOrderItems(int orderId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT p.Name, oi.Quantity, oi.UnitPrice, oi.DiscountPercent,
                            (oi.UnitPrice * (1 - oi.DiscountPercent/100.0) * oi.Quantity) AS LineTotal
                     FROM OrderItems oi
                     INNER JOIN Products p ON oi.ProductId = p.ProductId
                     WHERE oi.OrderId=@oid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@oid", orderId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
            }
        }

        public FrmOrderManage()
        {
            InitializeComponent();
        }

        private void FrmOrderManage_Load(object sender, EventArgs e)
        {
            cmbFilterStatus.Items.Clear();
            cmbFilterStatus.Items.Add("All");
            cmbFilterStatus.Items.Add("Pending");
            cmbFilterStatus.Items.Add("Shipped");
            cmbFilterStatus.Items.Add("Delivered");
            cmbFilterStatus.SelectedIndex = 0;

            cmbUpdateStatus.Items.Clear();
            cmbUpdateStatus.Items.Add("Pending");
            cmbUpdateStatus.Items.Add("Shipped");
            cmbUpdateStatus.Items.Add("Delivered");
            cmbUpdateStatus.SelectedIndex = 0;

            LoadOrders();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            selectedOrderId = Convert.ToInt32(dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value);
            LoadOrderItems(selectedOrderId);

            string currentStatus = dgvOrders.Rows[e.RowIndex].Cells["Status"].Value.ToString();
            cmbUpdateStatus.Text = currentStatus;
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            LoadOrders(cmbFilterStatus.Text);
        }

        private void tnUpdateStatus_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == 0)
            {
                MessageBox.Show("Please select an order first.");
                return;
            }

            string newStatus = cmbUpdateStatus.Text;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string q = "UPDATE Orders SET Status=@s WHERE OrderId=@id";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@s", newStatus);
                        cmd.Parameters.AddWithValue("@id", selectedOrderId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Order status updated!");
                LoadOrders(cmbFilterStatus.Text);

                // reload items for selected order
                LoadOrderItems(selectedOrderId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            selectedOrderId = 0;
            dgvItems.DataSource = null;
            LoadOrders(cmbFilterStatus.Text);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmAdminDashboard dashboard = new FrmAdminDashboard();
            dashboard.Show();
            this.Close();
        }

        private void dgvItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
