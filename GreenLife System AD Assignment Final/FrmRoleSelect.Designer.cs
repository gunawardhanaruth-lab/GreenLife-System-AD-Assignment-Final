namespace GreenLife_System_AD_Assignment_Final
{
    partial class FrmRoleSelect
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmRoleSelect));
            this.label1 = new System.Windows.Forms.Label();
            this.btnCustomerlogin = new System.Windows.Forms.Button();
            this.btnAdminlogin = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.OliveDrab;
            this.label1.Location = new System.Drawing.Point(106, 384);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(614, 108);
            this.label1.TabIndex = 8;
            this.label1.Text = "Select your role";
            // 
            // btnCustomerlogin
            // 
            this.btnCustomerlogin.BackColor = System.Drawing.Color.DarkOrange;
            this.btnCustomerlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomerlogin.Location = new System.Drawing.Point(491, 530);
            this.btnCustomerlogin.Name = "btnCustomerlogin";
            this.btnCustomerlogin.Size = new System.Drawing.Size(175, 60);
            this.btnCustomerlogin.TabIndex = 7;
            this.btnCustomerlogin.Text = "Customer";
            this.btnCustomerlogin.UseVisualStyleBackColor = false;
            this.btnCustomerlogin.Click += new System.EventHandler(this.btnCustomerlogin_Click);
            // 
            // btnAdminlogin
            // 
            this.btnAdminlogin.BackColor = System.Drawing.Color.GreenYellow;
            this.btnAdminlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAdminlogin.Location = new System.Drawing.Point(135, 530);
            this.btnAdminlogin.Name = "btnAdminlogin";
            this.btnAdminlogin.Size = new System.Drawing.Size(175, 60);
            this.btnAdminlogin.TabIndex = 6;
            this.btnAdminlogin.Text = "Admin";
            this.btnAdminlogin.UseVisualStyleBackColor = false;
            this.btnAdminlogin.Click += new System.EventHandler(this.btnAdminlogin_Click);
            // 
            // FrmRoleSelect
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 642);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCustomerlogin);
            this.Controls.Add(this.btnAdminlogin);
            this.Name = "FrmRoleSelect";
            this.Text = "FrmRoleSelect";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCustomerlogin;
        private System.Windows.Forms.Button btnAdminlogin;
    }
}