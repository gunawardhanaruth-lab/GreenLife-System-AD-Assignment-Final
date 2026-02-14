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
    public partial class FrmCustomerLogin : Form
    {
        bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        bool IsValidPhone(string phone)
        {
            // Sri Lanka style simple check: 10 digits
            phone = phone.Replace(" ", "").Trim();
            return phone.Length == 10 && phone.All(char.IsDigit);
        }

        void ShowFieldError(string message)
        {
            MessageBox.Show(message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public FrmCustomerLogin()
        {
            InitializeComponent();
        }

        private void btnCustomerLogin2_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            string email = txtEmail.Text.Trim();
            string pass = txtCusPass.Text.Trim();

            // ✅ Validation
            if (email == "")
            {
                ShowFieldError("Email is required.");
                txtEmail.Focus();
                return;
            }

            if (!IsValidEmail(email))
            {
                ShowFieldError("Email does not match the required format (example: name@gmail.com).");
                txtEmail.Focus();
                return;
            }

            if (pass == "")
            {
                ShowFieldError("Password is required.");
                txtCusPass.Focus();
                return;
            }

            if (pass.Length < 4)
            {
                ShowFieldError("Password does not match the required format (min 4 characters).");
                txtCusPass.Focus();
                return;
            }

            // ✅ DB check
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string q = @"SELECT CustomerId, FullName, Email
                         FROM Customers
                         WHERE Email=@e AND Password=@p AND IsActive=1";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@e", email);
                        cmd.Parameters.AddWithValue("@p", pass);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                Session.LoggedCustomer = new Customer
                                {
                                    Id = Convert.ToInt32(dr["CustomerId"]),
                                    FullName = dr["FullName"].ToString(),
                                    Email = dr["Email"].ToString()
                                };

                                MessageBox.Show("Customer login successful!");
                                new FrmCustomerHomePage().Show();
                                this.Hide();
                            }
                            else
                            {
                                ShowFieldError("Login failed. The email or password does not match our records.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void lblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            new FrmCustomerRegister().Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmRoleSelect Role = new FrmRoleSelect();
            Role.Show();
            this.Hide();
        }
    }
}
