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
    public partial class FrmCustomerHomePage : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        private DataTable _allProducts = new DataTable();

        void LoadProducts()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT ProductId, Name, Category, Price, Stock, DiscountPercent
                     FROM Products
                     WHERE IsActive = 1";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                _allProducts = new DataTable();
                da.Fill(_allProducts);

                dgvProducts.DataSource = _allProducts;
                if (dgvProducts.Columns["ProductId"] != null)
                    dgvProducts.Columns["ProductId"].Visible = false;
            }
        }

        DataTable LinearSearchProducts(string keyword, string category, decimal? minPrice, decimal? maxPrice)
        {
            keyword = keyword.ToLower();

            DataTable result = _allProducts.Clone();

            foreach (DataRow r in _allProducts.Rows)
            {
                string name = r["Name"].ToString().ToLower();
                string cat = r["Category"].ToString();
                decimal price = Convert.ToDecimal(r["Price"]);

                bool matchName = keyword == "" || name.Contains(keyword);
                bool matchCategory = category == "All" || cat == category;

                bool matchMin = !minPrice.HasValue || price >= minPrice.Value;
                bool matchMax = !maxPrice.HasValue || price <= maxPrice.Value;

                if (matchName && matchCategory && matchMin && matchMax)
                {
                    result.ImportRow(r);
                }
            }

            return result;
        }


        public FrmCustomerHomePage()
        {
            InitializeComponent();
        }
      
        void LoadCategories()
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All");

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string query = "SELECT DISTINCT Category FROM Products WHERE IsActive=1 ORDER BY Category";

                using (SqlCommand cmd = new SqlCommand(query, con))
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        cmbCategory.Items.Add(dr["Category"].ToString());
                    }
                }
            }

            cmbCategory.SelectedIndex = 0; // Default to All
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            string category = cmbCategory.Text;

            decimal? minPrice = null;
            decimal? maxPrice = null;

            if (decimal.TryParse(txtMinPrice.Text.Trim(), out decimal min))
                minPrice = min;

            if (decimal.TryParse(txtMaxPrice.Text.Trim(), out decimal max))
                maxPrice = max;

            DataTable filtered = LinearSearchProducts(keyword, category, minPrice, maxPrice);
            dgvProducts.DataSource = filtered;
        }


        private void FrmCustomerHomePage_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void btAddToCart_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
            string name = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();
            decimal price = Convert.ToDecimal(dgvProducts.CurrentRow.Cells["Price"].Value);
            int discount = Convert.ToInt32(dgvProducts.CurrentRow.Cells["DiscountPercent"].Value);
            int qty = Convert.ToInt32(numQty.Value);

            var existing = Session.Cart.Find(x => x.ProductId == productId);

            if (existing != null)
            {
                existing.Quantity += qty;
            }
            else
            {
               
                Session.Cart.Add(new CartItem
                {
                    ProductId = productId,
                    Name = name,
                    Price = price,
                    DiscountPercent = discount,
                    Quantity = qty
                });
            }

            MessageBox.Show("Added to cart successfully!");
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            FrmCart Cart = new FrmCart();
            Cart.Show();
            this.Hide();
        }

        private void btnTrackOrder_Click(object sender, EventArgs e)
        {
            FrmOrderTracking Track = new FrmOrderTracking();
            Track.Show();
            this.Hide();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            FrmCustomerProfile Profile = new FrmCustomerProfile();
            Profile.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Session.LoggedCustomer = null;

            this.Hide();
            new FrmCustomerLogin().Show();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            txtMinPrice.Text = "";
            txtMaxPrice.Text = "";

            if (cmbCategory.Items.Count > 0)
                cmbCategory.SelectedIndex = 0;

            LoadProducts();
        }
        

        private void btnReview_Click(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Select a product first.");
                return;
            }

            int productId = Convert.ToInt32(dgvProducts.CurrentRow.Cells["ProductId"].Value);
            string productName = dgvProducts.CurrentRow.Cells["Name"].Value.ToString();

            FrmProductReview2 review = new FrmProductReview2(productId, productName, this);
            review.Show();
            this.Hide();
        }

    }
}


