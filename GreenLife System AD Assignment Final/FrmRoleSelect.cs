using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GreenLife_System_AD_Assignment_Final
{
    public partial class FrmRoleSelect : Form
    {
        public FrmRoleSelect()
        {
            InitializeComponent();
        }

        private void btnAdminlogin_Click(object sender, EventArgs e)
        {
            FrmAdminLogin Login = new FrmAdminLogin();
            Login.Show();
            this.Hide();
        }

        private void btnCustomerlogin_Click(object sender, EventArgs e)
        {
            FrmCustomerLogin Login = new FrmCustomerLogin();
            Login.Show();
            this.Hide();
        }
    }
}
