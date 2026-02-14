using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLife_System_AD_Assignment_Final
{
    public partial class FrmProductManage : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        int selectedProductId = 0;
        void LoadProducts(string keyword = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT ProductId, Name, Category, Stock, Price, DiscountPercent, Supplier
                     FROM Products
                     WHERE IsActive=1 AND Name LIKE @k
                     ORDER BY ProductId DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvProducts.DataSource = dt;

                if (dgvProducts.Columns["ProductId"] != null)
                    dgvProducts.Columns["ProductId"].Visible = false;
            }
        }
        void LoadCategories()
        {
            cmbCategory.Items.Clear();

            // you can keep fixed categories too, but DB-based is better
            cmbCategory.Items.Add("Grains");
            cmbCategory.Items.Add("Vegetables");
            cmbCategory.Items.Add("Fruits");
            cmbCategory.Items.Add("Oils");
            cmbCategory.Items.Add("Sweeteners");
            cmbCategory.Items.Add("Beverages");
            cmbCategory.Items.Add("Dairy");
            cmbCategory.Items.Add("Bakery");
            cmbCategory.Items.Add("Other");

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;
        }
        void ClearFields()
        {
            selectedProductId = 0;
            txtName.Text = "";
            txtStock.Text = "";
            txtPrice.Text = "";
            txtDiscount.Text = "";
            txtSupplier.Text = "";
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }

        public FrmProductManage()
        {
            InitializeComponent();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            if (MessageBox.Show("Deactivate this product?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string q = "UPDATE Products SET IsActive=0 WHERE ProductId=@id";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedProductId);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product removed (deactivated).");
                ClearFields();
                LoadProducts(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProductId == 0)
            {
                MessageBox.Show("Select a product from the table.");
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock))
            {
                MessageBox.Show("Stock must be a number.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            int discount = 0;
            int.TryParse(txtDiscount.Text.Trim(), out discount);

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string q = @"UPDATE Products
                         SET Name=@n, Category=@c, Stock=@s, Price=@p, DiscountPercent=@d, Supplier=@sup
                         WHERE ProductId=@id";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedProductId);
                        cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@c", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("@s", stock);
                        cmd.Parameters.AddWithValue("@p", price);
                        cmd.Parameters.AddWithValue("@d", discount);
                        cmd.Parameters.AddWithValue("@sup", txtSupplier.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product updated!");
                LoadProducts(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Name is required.");
                return;
            }

            if (!int.TryParse(txtStock.Text.Trim(), out int stock))
            {
                MessageBox.Show("Stock must be a number.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price))
            {
                MessageBox.Show("Price must be a number.");
                return;
            }

            int discount = 0;
            int.TryParse(txtDiscount.Text.Trim(), out discount);

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string q = @"INSERT INTO Products(Name, Category, Stock, Price, DiscountPercent, Supplier, IsActive)
                         VALUES(@n,@c,@s,@p,@d,@sup,1)";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@n", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@c", cmbCategory.Text);
                        cmd.Parameters.AddWithValue("@s", stock);
                        cmd.Parameters.AddWithValue("@p", price);
                        cmd.Parameters.AddWithValue("@d", discount);
                        cmd.Parameters.AddWithValue("@sup", txtSupplier.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Product added!");
                ClearFields();
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void FrmProductManage_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            selectedProductId = Convert.ToInt32(row.Cells["ProductId"].Value);

            txtName.Text = row.Cells["Name"].Value.ToString();
            cmbCategory.Text = row.Cells["Category"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtDiscount.Text = row.Cells["DiscountPercent"].Value.ToString();
            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadProducts(txtSearch.Text.Trim());
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            ClearFields();
            LoadProducts();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmAdminDashboard dashboard = new FrmAdminDashboard();
            dashboard.Show();
            this.Close();
        }
    }

}
