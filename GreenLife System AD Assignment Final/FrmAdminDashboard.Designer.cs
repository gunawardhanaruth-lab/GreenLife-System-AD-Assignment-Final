namespace GreenLife_System_AD_Assignment_Final
{
    partial class FrmAdminDashboard
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAdminDashboard));
            this.label4 = new System.Windows.Forms.Label();
            this.btnAdminLogout = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.btnManageOrders = new System.Windows.Forms.Button();
            this.btnManageCustomer = new System.Windows.Forms.Button();
            this.btnManageProdcuts = new System.Windows.Forms.Button();
            this.lblActiveOrders = new System.Windows.Forms.Label();
            this.lblProductsInStock = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.lblLowStock = new System.Windows.Forms.Label();
            this.btnLowStock = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Arial Black", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(206, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(481, 67);
            this.label4.TabIndex = 26;
            this.label4.Text = "Admin Dashboard";
            // 
            // btnAdminLogout
            // 
            this.btnAdminLogout.BackColor = System.Drawing.Color.OrangeRed;
            this.btnAdminLogout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminLogout.Location = new System.Drawing.Point(801, 12);
            this.btnAdminLogout.Name = "btnAdminLogout";
            this.btnAdminLogout.Size = new System.Drawing.Size(122, 37);
            this.btnAdminLogout.TabIndex = 25;
            this.btnAdminLogout.Text = "Log Out";
            this.btnAdminLogout.UseVisualStyleBackColor = false;
            this.btnAdminLogout.Click += new System.EventHandler(this.btnAdminLogout_Click);
            // 
            // btnReports
            // 
            this.btnReports.BackColor = System.Drawing.Color.SpringGreen;
            this.btnReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReports.Location = new System.Drawing.Point(769, 451);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(154, 64);
            this.btnReports.TabIndex = 24;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = false;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // btnManageOrders
            // 
            this.btnManageOrders.BackColor = System.Drawing.Color.SpringGreen;
            this.btnManageOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageOrders.Location = new System.Drawing.Point(556, 451);
            this.btnManageOrders.Name = "btnManageOrders";
            this.btnManageOrders.Size = new System.Drawing.Size(193, 64);
            this.btnManageOrders.TabIndex = 23;
            this.btnManageOrders.Text = "Manage Orders";
            this.btnManageOrders.UseVisualStyleBackColor = false;
            this.btnManageOrders.Click += new System.EventHandler(this.btnManageOrders_Click);
            // 
            // btnManageCustomer
            // 
            this.btnManageCustomer.BackColor = System.Drawing.Color.SpringGreen;
            this.btnManageCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageCustomer.Location = new System.Drawing.Point(227, 451);
            this.btnManageCustomer.Name = "btnManageCustomer";
            this.btnManageCustomer.Size = new System.Drawing.Size(191, 64);
            this.btnManageCustomer.TabIndex = 22;
            this.btnManageCustomer.Text = "Manage Customers";
            this.btnManageCustomer.UseVisualStyleBackColor = false;
            this.btnManageCustomer.Click += new System.EventHandler(this.btnManageCustomer_Click);
            // 
            // btnManageProdcuts
            // 
            this.btnManageProdcuts.BackColor = System.Drawing.Color.SpringGreen;
            this.btnManageProdcuts.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnManageProdcuts.Location = new System.Drawing.Point(18, 451);
            this.btnManageProdcuts.Name = "btnManageProdcuts";
            this.btnManageProdcuts.Size = new System.Drawing.Size(189, 64);
            this.btnManageProdcuts.TabIndex = 21;
            this.btnManageProdcuts.Text = "Manage Products";
            this.btnManageProdcuts.UseVisualStyleBackColor = false;
            this.btnManageProdcuts.Click += new System.EventHandler(this.btnManageProdcuts_Click);
            // 
            // lblActiveOrders
            // 
            this.lblActiveOrders.AutoSize = true;
            this.lblActiveOrders.BackColor = System.Drawing.Color.Lime;
            this.lblActiveOrders.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveOrders.Location = new System.Drawing.Point(67, 155);
            this.lblActiveOrders.Name = "lblActiveOrders";
            this.lblActiveOrders.Size = new System.Drawing.Size(244, 42);
            this.lblActiveOrders.TabIndex = 20;
            this.lblActiveOrders.Text = "Active Orders";
            // 
            // lblProductsInStock
            // 
            this.lblProductsInStock.AutoSize = true;
            this.lblProductsInStock.BackColor = System.Drawing.Color.DarkGreen;
            this.lblProductsInStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductsInStock.Location = new System.Drawing.Point(564, 141);
            this.lblProductsInStock.Name = "lblProductsInStock";
            this.lblProductsInStock.Size = new System.Drawing.Size(309, 42);
            this.lblProductsInStock.TabIndex = 19;
            this.lblProductsInStock.Text = "Products in Stock";
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.BackColor = System.Drawing.Color.ForestGreen;
            this.lblTotalSales.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalSales.Location = new System.Drawing.Point(91, 292);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(205, 42);
            this.lblTotalSales.TabIndex = 18;
            this.lblTotalSales.Text = "Total Sales";
            // 
            // lblLowStock
            // 
            this.lblLowStock.AutoSize = true;
            this.lblLowStock.BackColor = System.Drawing.Color.GreenYellow;
            this.lblLowStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLowStock.Location = new System.Drawing.Point(594, 246);
            this.lblLowStock.Name = "lblLowStock";
            this.lblLowStock.Size = new System.Drawing.Size(181, 42);
            this.lblLowStock.TabIndex = 27;
            this.lblLowStock.Text = "LowStock";
            // 
            // btnLowStock
            // 
            this.btnLowStock.BackColor = System.Drawing.Color.SeaGreen;
            this.btnLowStock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLowStock.Location = new System.Drawing.Point(748, 579);
            this.btnLowStock.Name = "btnLowStock";
            this.btnLowStock.Size = new System.Drawing.Size(175, 42);
            this.btnLowStock.TabIndex = 28;
            this.btnLowStock.Text = "Check Low Stock";
            this.btnLowStock.UseVisualStyleBackColor = false;
            this.btnLowStock.Click += new System.EventHandler(this.btnLowStock_Click);
            // 
            // FrmAdminDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(944, 645);
            this.Controls.Add(this.btnLowStock);
            this.Controls.Add(this.lblLowStock);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnAdminLogout);
            this.Controls.Add(this.btnReports);
            this.Controls.Add(this.btnManageOrders);
            this.Controls.Add(this.btnManageCustomer);
            this.Controls.Add(this.btnManageProdcuts);
            this.Controls.Add(this.lblActiveOrders);
            this.Controls.Add(this.lblProductsInStock);
            this.Controls.Add(this.lblTotalSales);
            this.Name = "FrmAdminDashboard";
            this.Text = "FrmAdminDashboard";
            this.Load += new System.EventHandler(this.FrmAdminDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnAdminLogout;
        private System.Windows.Forms.Button btnReports;
        private System.Windows.Forms.Button btnManageOrders;
        private System.Windows.Forms.Button btnManageCustomer;
        private System.Windows.Forms.Button btnManageProdcuts;
        private System.Windows.Forms.Label lblActiveOrders;
        private System.Windows.Forms.Label lblProductsInStock;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Button btnLowStock;
    }
}