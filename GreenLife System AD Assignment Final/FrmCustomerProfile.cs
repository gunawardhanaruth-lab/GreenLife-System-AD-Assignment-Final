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
    public partial class FrmCustomerProfile : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        void LoadProfile()
        {
            if (Session.LoggedCustomer == null)
            {
                MessageBox.Show("Please login again.");
                this.Close();
                return;
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string q = @"SELECT FullName, Email, Phone, Address
                     FROM Customers
                     WHERE CustomerId=@id";

                using (SqlCommand cmd = new SqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            txtFullName.Text = dr["FullName"].ToString();
                            txtEmail.Text = dr["Email"].ToString();
                            txtPhone.Text = dr["Phone"].ToString();
                            txtAddress.Text = dr["Address"].ToString();
                        }
                    }
                }
            }
        }
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            string current = txtCurrentPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirm = txtConfirmNewPassword.Text.Trim();

            if (current == "" || newPass == "" || confirm == "")
            {
                MessageBox.Show("Please fill all password fields.");
                return;
            }

            if (newPass != confirm)
            {
                MessageBox.Show("New password and confirm password do not match.");
                return;
            }

            if (newPass.Length < 4)
            {
                MessageBox.Show("New password must be at least 4 characters.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // 1) Check current password
                    string checkQ = "SELECT COUNT(*) FROM Customers WHERE CustomerId=@id AND Password=@p";
                    using (SqlCommand cmd = new SqlCommand(checkQ, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);
                        cmd.Parameters.AddWithValue("@p", current);

                        int ok = Convert.ToInt32(cmd.ExecuteScalar());
                        if (ok == 0)
                        {
                            MessageBox.Show("Current password is incorrect.");
                            return;
                        }
                    }

                    // 2) Update password
                    string updateQ = "UPDATE Customers SET Password=@newp WHERE CustomerId=@id";
                    using (SqlCommand cmd = new SqlCommand(updateQ, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);
                        cmd.Parameters.AddWithValue("@newp", newPass);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Password changed successfully!");

                // clear fields
                txtCurrentPassword.Text = "";
                txtNewPassword.Text = "";
                txtConfirmNewPassword.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        public FrmCustomerProfile()
        {
            InitializeComponent();
        }

        private void FrmCustomerProfile_Load(object sender, EventArgs e)
        {
            LoadProfile();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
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
                        cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);
                        cmd.Parameters.AddWithValue("@name", txtFullName.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@address", txtAddress.Text.Trim());

                        cmd.ExecuteNonQuery();
                    }
                }

                // update session name also
                Session.LoggedCustomer.FullName = txtFullName.Text.Trim();
                Session.LoggedCustomer.Phone = txtPhone.Text.Trim();
                Session.LoggedCustomer.Address = txtAddress.Text.Trim();

                MessageBox.Show("Profile updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmCustomerHomePage HomePage = new FrmCustomerHomePage();
            HomePage.Show();
            this.Close();
        }

        private void btnChangePassword_Click_1(object sender, EventArgs e)
        {
            if (Session.LoggedCustomer == null)
            {
                MessageBox.Show("Please login again.");
                return;
            }

            string currentPass = txtCurrentPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmNewPassword.Text.Trim();

            if (currentPass == "" || newPass == "" || confirmPass == "")
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            if (newPass != confirmPass)
            {
                MessageBox.Show("New passwords do not match.");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // 1️⃣ Check current password
                    string checkQ = "SELECT COUNT(*) FROM Customers WHERE CustomerId=@id AND Password=@pass";

                    using (SqlCommand cmd = new SqlCommand(checkQ, con))
                    {
                        cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);
                        cmd.Parameters.AddWithValue("@pass", currentPass);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count == 0)
                        {
                            MessageBox.Show("Current password is incorrect.");
                            return;
                        }
                    }

                    // 2️⃣ Update password
                    string updateQ = "UPDATE Customers SET Password=@newPass WHERE CustomerId=@id";

                    using (SqlCommand cmd = new SqlCommand(updateQ, con))
                    {
                        cmd.Parameters.AddWithValue("@newPass", newPass);
                        cmd.Parameters.AddWithValue("@id", Session.LoggedCustomer.Id);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Password changed successfully!");

                    txtCurrentPassword.Clear();
                    txtNewPassword.Clear();
                    txtConfirmNewPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtConfirmNewPassword_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

