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
    public partial class FrmAdminDashboard : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        int LOW_STOCK_THRESHOLD = 10;
        void LoadLowStockNotification()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // 1) Count low stock items
                string countQ = @"SELECT COUNT(*)
                          FROM Products
                          WHERE IsActive = 1 AND Stock <= @t";

                int lowCount = 0;
                using (SqlCommand cmd = new SqlCommand(countQ, con))
                {
                    cmd.Parameters.AddWithValue("@t", LOW_STOCK_THRESHOLD);
                    lowCount = Convert.ToInt32(cmd.ExecuteScalar());
                }

                lblLowStock.Text = "Low Stock: " + lowCount;

                // 2) Show popup only if low stock exists
                if (lowCount > 0)
                {
                    string listQ = @"SELECT TOP 10 Name, Stock
                             FROM Products
                             WHERE IsActive = 1 AND Stock <= @t
                             ORDER BY Stock ASC";

                    using (SqlCommand cmd = new SqlCommand(listQ, con))
                    {
                        cmd.Parameters.AddWithValue("@t", LOW_STOCK_THRESHOLD);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            string msg = "Low stock items:\n\n";
                            while (dr.Read())
                            {
                                msg += $"{dr["Name"]} - Stock: {dr["Stock"]}\n";
                            }

                            MessageBox.Show(msg, "Low Stock Alert");
                        }
                    }
                }
            }
        }
        void ShowLowStockAlert()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT COUNT(*) 
                     FROM Products 
                     WHERE IsActive = 1 AND Stock <= 10";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    int lowCount = Convert.ToInt32(cmd.ExecuteScalar());

                    if (lowCount > 0)
                    {
                        MessageBox.Show(
                            $"⚠ {lowCount} product(s) are low in stock and need immediate attention.",
                            "Low Stock Alert",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );
                    }
                }
            }
        }

        void LoadDashboardData()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // Total Sales
                using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(TotalAmount),0) FROM Orders", con))
                {
                    decimal totalSales = Convert.ToDecimal(cmd.ExecuteScalar());
                    lblTotalSales.Text = "Total Sales: " + totalSales.ToString("0.00");
                }

                // Active Orders
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Orders WHERE Status IN ('Pending','Shipped')", con))
                {
                    int activeOrders = Convert.ToInt32(cmd.ExecuteScalar());
                    lblActiveOrders.Text = "Active Orders: " + activeOrders;
                }

                // Products in Stock
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Products WHERE IsActive=1", con))
                {
                    int totalProducts = Convert.ToInt32(cmd.ExecuteScalar());
                    lblProductsInStock.Text = "Products in Stock: " + totalProducts;
                }

                // Low Stock (less than 10)
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Products WHERE Stock < 10 AND IsActive=1", con))
                {
                    int lowStock = Convert.ToInt32(cmd.ExecuteScalar());
                    lblLowStock.Text = "Low Stock: " + lowStock;
                }
            }
        }

        public FrmAdminDashboard()
        {
            InitializeComponent();
        }

        private async void FrmAdminDashboard_Load(object sender, EventArgs e)
        {
            LoadDashboardData();
            await Task.Delay(3000);// 3 seconds delay
            ShowLowStockAlert();

        }

        private void btnManageProdcuts_Click(object sender, EventArgs e)
        {
            FrmProductManage Manage = new FrmProductManage();
            Manage.Show();
            this.Close();

        }

        private void btnManageCustomer_Click(object sender, EventArgs e)
        {
            FrmCustomerManage Manage = new FrmCustomerManage();
            Manage.Show();
            this.Close();
        }

        private void btnManageOrders_Click(object sender, EventArgs e)
        {
            FrmOrderManage Manage = new FrmOrderManage();
            Manage.Show();
            this.Close();
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            FrmReport Report = new FrmReport();
            Report.Show();
            this.Close();
        }

        private void btnAdminLogout_Click(object sender, EventArgs e)
        {
            Session.LoggedAdmin = null;   // ✅ clear admin session
            Session.Cart.Clear();         // optional: clear cart just in case

            FrmAdminLogin login = new FrmAdminLogin();
            login.Show();
            this.Close();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            FrmLowStock stock = new FrmLowStock();
            stock.Show();
            this.Close();
        }
    }
}
