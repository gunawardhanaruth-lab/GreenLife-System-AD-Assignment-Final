using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace GreenLife_System_AD_Assignment_Final
{
    public partial class FrmProductReview2 : Form
    {
        private int _productId;
        private string _productName;
        private FrmCustomerHomePage _home;

        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public FrmProductReview2(int productId, string productName, FrmCustomerHomePage home)
        {
            InitializeComponent();

            _productId = productId;
            _productName = productName;
            _home = home;

            lblProductName.Text = _productName;

            cmbRating.Items.Clear();
            cmbRating.Items.Add("1");
            cmbRating.Items.Add("2");
            cmbRating.Items.Add("3");
            cmbRating.Items.Add("4");
            cmbRating.Items.Add("5");
            cmbRating.SelectedIndex = 4; // default 5

            LoadReviews();
        }

        void LoadReviews()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"
                    SELECT  c.FullName AS Customer,
                            pr.Rating,
                            pr.ReviewText,
                            pr.ReviewDate
                    FROM ProductReviews pr
                    INNER JOIN Customers c ON pr.CustomerId = c.CustomerId
                    WHERE pr.ProductId = @pid AND pr.IsActive = 1
                    ORDER BY pr.ReviewDate DESC;
                ";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@pid", _productId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvReviews.DataSource = dt;
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (Session.LoggedCustomer == null)
            {
                MessageBox.Show("Please login again.");
                return;
            }

            if (cmbRating.SelectedIndex < 0)
            {
                MessageBox.Show("Please select a rating.");
                return;
            }

            int rating = Convert.ToInt32(cmbRating.Text);
            string reviewText = txtReview.Text.Trim();

            if (reviewText == "")
            {
                MessageBox.Show("Please type a review.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string checkQ = @"SELECT COUNT(*) FROM ProductReviews 
                                      WHERE ProductId=@pid AND CustomerId=@cid AND IsActive=1";

                    int exists = 0;
                    using (SqlCommand cmd = new SqlCommand(checkQ, con))
                    {
                        cmd.Parameters.AddWithValue("@pid", _productId);
                        cmd.Parameters.AddWithValue("@cid", Session.LoggedCustomer.Id);
                        exists = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    if (exists > 0)
                    {
                        string updateQ = @"UPDATE ProductReviews
                                           SET Rating=@r, ReviewText=@t, ReviewDate=GETDATE()
                                           WHERE ProductId=@pid AND CustomerId=@cid AND IsActive=1";

                        using (SqlCommand cmd = new SqlCommand(updateQ, con))
                        {
                            cmd.Parameters.AddWithValue("@r", rating);
                            cmd.Parameters.AddWithValue("@t", reviewText);
                            cmd.Parameters.AddWithValue("@pid", _productId);
                            cmd.Parameters.AddWithValue("@cid", Session.LoggedCustomer.Id);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Review updated!");
                    }
                    else
                    {
                        string insertQ = @"INSERT INTO ProductReviews(ProductId, CustomerId, Rating, ReviewText, IsActive, ReviewDate)
                                           VALUES(@pid, @cid, @r, @t, 1, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(insertQ, con))
                        {
                            cmd.Parameters.AddWithValue("@pid", _productId);
                            cmd.Parameters.AddWithValue("@cid", Session.LoggedCustomer.Id);
                            cmd.Parameters.AddWithValue("@r", rating);
                            cmd.Parameters.AddWithValue("@t", reviewText);
                            cmd.ExecuteNonQuery();
                        }

                        MessageBox.Show("Review submitted!");
                    }
                }

                LoadReviews();

                // go back to the SAME dashboard
                _home.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            _home.Show();
            this.Close();
        }

        // If user clicks X, also return to same dashboard
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            if (_home != null && !_home.Visible)
                _home.Show();
        }
    }
}
