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
    public partial class FrmCustomerManage : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        int selectedCustomerId = 0;

        void LoadCustomers(string keyword = "")
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT CustomerId, FullName, Email, Phone, Address
                           FROM Customers
                           WHERE IsActive = 1
                           AND (FullName LIKE @k OR Email LIKE @k)
                           ORDER BY CustomerId DESC";


                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@k", "%" + keyword + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCustomers.DataSource = dt;

                if (dgvCustomers.Columns["CustomerId"] != null)
                    dgvCustomers.Columns["CustomerId"].Visible = false;
            }
        }

        public FrmCustomerManage()
        {
            InitializeComponent();
        }

        private void FrmCustomerManage_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadCustomers(txtSearch.Text.Trim());
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            LoadCustomers();
        }

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
 
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
            selectedCustomerId = Convert.ToInt32(row.Cells["CustomerId"].Value);

            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }

        private void btnUpdateCustomers_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the table.");
                return;
            }

            if (txtFullName.Text.Trim() == "")
            {
                MessageBox.Show("Full name cannot be empty.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string q = @"UPDATE Customers
                         SET FullName=@name, Phone=@phone, Address=@address
                         WHERE CustomerId=@id";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Customer updated successfully!");
                LoadCustomers(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmAdminDashboard dashboard = new FrmAdminDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnDeactivate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Select a customer first.");
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                string q = "UPDATE Customers SET IsActive = 0 WHERE CustomerId = @id";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@id", selectedCustomerId);
                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Customer deactivated.");
            LoadCustomers();
        }

    }
}


