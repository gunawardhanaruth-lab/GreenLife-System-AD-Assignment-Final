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
    public partial class FrmAdminLogin : Form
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

        public FrmAdminLogin()
        {
            InitializeComponent();
        }

        private void btnAdminLogin2_Click(object sender, EventArgs e)
        {
            string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;TrustServerCertificate=True;";
            string u = txtusername.Text.Trim();
            string p = txtpassword.Text.Trim();

            // ✅ Validation
            if (u == "")
            {
                ShowFieldError("Username is required.");
                txtusername.Focus();
                return;
            }

            if (u.Length < 3)
            {
                ShowFieldError("Username does not match the required format (min 3 characters).");
                txtusername.Focus();
                return;
            }

            if (p == "")
            {
                ShowFieldError("Password is required.");
                txtpassword.Focus();
                return;
            }

            if (p.Length < 4)
            {
                ShowFieldError("Password does not match the required format (min 4 characters).");
                txtpassword.Focus();
                return;
            }

            // ✅ DB check
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string q = @"SELECT AdminId, Username
                         FROM Admins
                         WHERE Username=@u AND Password=@p";

                    using (SqlCommand cmd = new SqlCommand(q, con))
                    {
                        cmd.Parameters.AddWithValue("@u", u);
                        cmd.Parameters.AddWithValue("@p", p);

                        using (SqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Optional session
                                Session.LoggedAdmin = new Admin
                                {
                                    Id = Convert.ToInt32(dr["AdminId"]),
                                    Username = dr["Username"].ToString()
                                };

                                MessageBox.Show("Admin login successful!");
                                new FrmAdminDashboard().Show();
                                this.Hide();
                            }
                            else
                            {
                                ShowFieldError("Login failed. The username or password does not match our records.");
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



        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmRoleSelect Role = new FrmRoleSelect();
            Role.Show();
            this.Hide();
        }
    }
}
