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
    public partial class FrmCustomerRegister : Form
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

        public FrmCustomerRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            string name = txtCusname.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtCusNum.Text.Trim();
            string address = txtCusAddr.Text.Trim();
            string pass = txtCusPass.Text.Trim();


            // ✅ Validation
            if (name == "" || name.Length < 3)
            {
                ShowFieldError("Full Name does not match the required format (min 3 characters).");
                txtCusname.Focus();
                return;
            }

            if (email == "" || !IsValidEmail(email))
            {
                ShowFieldError("Email does not match the required format (example: name@gmail.com).");
                txtEmail.Focus();
                return;
            }

            if (phone != "" && !IsValidPhone(phone))
            {
                ShowFieldError("Phone number does not match the required format (10 digits).");
                txtCusNum.Focus();
                return;
            }

            if (pass == "" || pass.Length < 4)
            {
                ShowFieldError("Password does not match the required format (min 4 characters).");
                txtCusPass.Focus();
                return;
            }

            // ✅ DB insert
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    // Check if email already exists
                    string checkQ = "SELECT COUNT(*) FROM Customers WHERE Email=@e";
                    using (SqlCommand cmd = new SqlCommand(checkQ, con))
                    {
                        cmd.Parameters.AddWithValue("@e", email);
                        int exists = Convert.ToInt32(cmd.ExecuteScalar());

                        if (exists > 0)
                        {
                            ShowFieldError("This email is already registered. Please use a different email.");
                            return;
                        }
                    }

                    // Insert customer
                    string insertQ = @"INSERT INTO Customers(FullName, Email, Phone, Address, Password, IsActive)
                               VALUES(@n,@e,@ph,@ad,@p,1)";

                    using (SqlCommand cmd = new SqlCommand(insertQ, con))
                    {
                        cmd.Parameters.AddWithValue("@n", name);
                        cmd.Parameters.AddWithValue("@e", email);
                        cmd.Parameters.AddWithValue("@ph", phone);
                        cmd.Parameters.AddWithValue("@ad", address);
                        cmd.Parameters.AddWithValue("@p", pass);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Registration successful! You can now login.");

                new FrmCustomerLogin().Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}