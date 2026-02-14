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
    public partial class FrmCart : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public FrmCart()
        {
            InitializeComponent();
        }
        void LoadCartGrid()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("ProductId", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("DiscountPercent", typeof(int));
            dt.Columns.Add("FinalPrice", typeof(decimal));
            dt.Columns.Add("Quantity", typeof(int));
            dt.Columns.Add("LineTotal", typeof(decimal));

            decimal total = 0;

            foreach (var item in Session.Cart)
            {
                decimal finalPrice = item.Price * (1 - item.DiscountPercent / 100.0m);
                decimal lineTotal = finalPrice * item.Quantity;
                total += lineTotal;

                dt.Rows.Add(item.ProductId, item.Name, item.Price, item.DiscountPercent, finalPrice, item.Quantity, lineTotal);
            }

            dgvCart.DataSource = dt;              
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvCart.Columns["ProductId"] != null) dgvCart.Columns["ProductId"].Visible = false;

            lblTotalItems.Text = "Items: " + Session.Cart.Sum(x => x.Quantity);
            lblTotal.Text = "Total: " + total.ToString("0.00");
        }

        void UpdateTotals(DataTable dt)
        {
            int totalItems = Session.Cart.Sum(x => x.Quantity);

            decimal totalAmount = 0;
            foreach (DataRow r in dt.Rows)
                totalAmount += Convert.ToDecimal(r["LineTotal"]);

            lblTotalItems.Text = "Items: " + totalItems;
            lblTotal.Text = "Total: " + totalAmount.ToString("0.00");
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmCart_Load(object sender, EventArgs e)
        {
            LoadCartGrid();
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Select an item.");
                return;
            }

            int productId = Convert.ToInt32(dgvCart.CurrentRow.Cells["ProductId"].Value);

            var item = Session.Cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
                Session.Cart.Remove(item);

            LoadCartGrid();

        }

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            if (Session.Cart.Count == 0)
            {
                MessageBox.Show("Cart is already empty.");
                return;
            }

            Session.Cart.Clear();
            LoadCartGrid();

        }

        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            if (Session.LoggedCustomer == null)
            {
                MessageBox.Show("Please login again.");
                return;
            }

            if (Session.Cart.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlTransaction tx = con.BeginTransaction();

                    try
                    {
                        // 1) Check stock
                        foreach (var item in Session.Cart)
                        {
                            string stockQ = "SELECT Stock FROM Products WHERE ProductId=@pid AND IsActive=1";
                            using (SqlCommand cmd = new SqlCommand(stockQ, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                object result = cmd.ExecuteScalar();
                                if (result == null)
                                {
                                    tx.Rollback();
                                    MessageBox.Show("A product was removed from the store.");
                                    return;
                                }

                                int stock = Convert.ToInt32(result);
                                if (item.Quantity > stock)
                                {
                                    tx.Rollback();
                                    MessageBox.Show($"Not enough stock for: {item.Name}");
                                    return;
                                }
                            }
                        }

                        // 2) Total
                        decimal total = 0;

                        foreach (var item in Session.Cart)
                        {
                            total += item.Price *
                                     (1 - item.DiscountPercent / 100.0m) *
                                     item.Quantity;
                        }


                        // 3) Insert order
                        int orderId;
                        string orderQ = @"INSERT INTO Orders(CustomerId, Status, TotalAmount)
                              OUTPUT INSERTED.OrderId
                              VALUES(@cid, 'Pending', @total)";
                        using (SqlCommand cmd = new SqlCommand(orderQ, con, tx))
                        {
                            cmd.Parameters.AddWithValue("@cid", Session.LoggedCustomer.Id);
                            cmd.Parameters.AddWithValue("@total", total);
                            orderId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 4) Insert items + reduce stock
                        foreach (var item in Session.Cart)
                        {
                            string itemQ = @"INSERT INTO OrderItems(OrderId, ProductId, Quantity, UnitPrice, DiscountPercent)
                                 VALUES(@oid,@pid,@qty,@price,@disc)";
                            using (SqlCommand cmd = new SqlCommand(itemQ, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@oid", orderId);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@price", item.Price);
                                cmd.Parameters.AddWithValue("@disc", item.DiscountPercent);
                                cmd.ExecuteNonQuery();
                            }

                            string reduceQ = @"UPDATE Products SET Stock = Stock - @qty WHERE ProductId=@pid";
                            using (SqlCommand cmd = new SqlCommand(reduceQ, con, tx))
                            {
                                cmd.Parameters.AddWithValue("@qty", item.Quantity);
                                cmd.Parameters.AddWithValue("@pid", item.ProductId);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();

                        Session.Cart.Clear();
                        LoadCartGrid();

                        MessageBox.Show("Order placed successfully!");
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmCustomerHomePage Home = new FrmCustomerHomePage();
            Home.Show();
            this.Close();

        }
    }
}
