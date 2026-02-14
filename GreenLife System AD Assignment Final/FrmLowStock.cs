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
    public partial class FrmLowStock : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        int LOW_STOCK_THRESHOLD = 10;

        public FrmLowStock()
        {
            InitializeComponent();
        }

        void LoadLowStock()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT ProductId, Name, Category, Stock, Price, DiscountPercent, Supplier
                             FROM Products
                             WHERE IsActive = 1 AND Stock <= @t
                             ORDER BY Stock ASC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@t", LOW_STOCK_THRESHOLD);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvLowStock.DataSource = dt;

                if (dgvLowStock.Columns["ProductId"] != null)
                    dgvLowStock.Columns["ProductId"].Visible = false;

                // highlight very low stock (<=3)
                foreach (DataGridViewRow row in dgvLowStock.Rows)
                {
                    if (row.Cells["Stock"].Value != null)
                    {
                        int s = Convert.ToInt32(row.Cells["Stock"].Value);
                        if (s <= 3)
                            row.DefaultCellStyle.BackColor = Color.LightPink;
                    }
                }

                // optional count label
                if (lblCount != null)
                    lblCount.Text = "Low stock items: " + dt.Rows.Count;
            }
        }

        private void FrmLowStock_Load(object sender, EventArgs e)
        {
            LoadLowStock();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmAdminDashboard dashboard = new FrmAdminDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadLowStock();
        }
    }
}