using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.IO;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace GreenLife_System_AD_Assignment_Final
{
    public partial class FrmReport : Form
    {
        string cs = "Data Source=DESKTOP-13UHCRS\\SQLEXPRESS;Initial Catalog=GreenLifeDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        DataTable printTable; // for PDF print
        void LoadCustomers()
{
    using (SqlConnection con = new SqlConnection(cs))
    {
        con.Open();
        string q = "SELECT CustomerId, FullName FROM Customers WHERE IsActive = 1 ORDER BY FullName";

        SqlDataAdapter da = new SqlDataAdapter(q, con);
        DataTable dt = new DataTable();
        da.Fill(dt);

        cmbCustomers.DisplayMember = "FullName";
        cmbCustomers.ValueMember = "CustomerId";
        cmbCustomers.DataSource = dt;
    }
}
        void LoadSalesReport()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                DateTime from = dtSalesFrom.Value.Date;
                DateTime to = dtSalesTo.Value.Date.AddDays(1).AddSeconds(-1);

                string q = @"SELECT OrderId, OrderDate, Status, TotalAmount
                     FROM Orders
                     WHERE OrderDate BETWEEN @from AND @to
                     ORDER BY OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@from", from);
                da.SelectCommand.Parameters.AddWithValue("@to", to);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSales.DataSource = dt;

                decimal total = 0;
                foreach (DataRow r in dt.Rows)
                    total += Convert.ToDecimal(r["TotalAmount"]);

                lblSalesTotal.Text = "Total: " + total.ToString("0.00");
            }
        }
        void LoadStockReport()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT ProductId, Name, Category, Stock, Price, DiscountPercent, Supplier
                     FROM Products
                     WHERE IsActive = 1
                     ORDER BY Stock ASC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvStock.DataSource = dt;

                if (dgvStock.Columns["ProductId"] != null)
                    dgvStock.Columns["ProductId"].Visible = false;

                // highlight low stock (<10)
                foreach (DataGridViewRow row in dgvStock.Rows)
                {
                    if (row.Cells["Stock"].Value != null && Convert.ToInt32(row.Cells["Stock"].Value) < 10)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                    }
                }
            }
        }
        void LoadCustomerOrders()
        {
            if (cmbCustomers.SelectedValue == null) return;

            int cid = Convert.ToInt32(cmbCustomers.SelectedValue);

            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT OrderId, OrderDate, Status, TotalAmount
                     FROM Orders
                     WHERE CustomerId = @cid
                     ORDER BY OrderDate DESC";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@cid", cid);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCustomerOrders.DataSource = dt;
            }
        }
        void ExportDataGridToCsv(DataGridView dgv)
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV File (*.csv)|*.csv";
            sfd.FileName = "CustomerOrderHistory.csv";

            if (sfd.ShowDialog() != DialogResult.OK) return;

            using (StreamWriter sw = new StreamWriter(sfd.FileName))
            {
                // headers
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    if (dgv.Columns[i].Visible)
                    {
                        sw.Write(dgv.Columns[i].HeaderText);
                        sw.Write(",");
                    }
                }
                sw.WriteLine();

                // rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    for (int i = 0; i < dgv.Columns.Count; i++)
                    {
                        if (!dgv.Columns[i].Visible) continue;

                        string value = row.Cells[i].Value?.ToString() ?? "";
                        value = value.Replace(",", " "); // avoid breaking CSV
                        sw.Write(value + ",");
                    }
                    sw.WriteLine();
                }
            }

            MessageBox.Show("CSV exported successfully!");
        }
        void PrintDataGridToPdf(DataGridView dgv)
        {
            if (dgv.DataSource == null || dgv.Rows.Count == 0)
            {
                MessageBox.Show("No data to export.");
                return;
            }

            // convert grid to DataTable for printing
            DataTable dt = new DataTable();
            foreach (DataGridViewColumn col in dgv.Columns)
                if (col.Visible) dt.Columns.Add(col.HeaderText);

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.IsNewRow) continue;

                var dr = dt.NewRow();
                int idx = 0;
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (!col.Visible) continue;
                    dr[idx++] = row.Cells[col.Index].Value?.ToString() ?? "";
                }
                dt.Rows.Add(dr);
            }

            printTable = dt;

            PrintDocument pd = new PrintDocument();
            pd.PrintPage += Pd_PrintPage;

            PrintDialog dlg = new PrintDialog();
            dlg.Document = pd;

            MessageBox.Show("Select 'Microsoft Print to PDF' in the next window to save as PDF.");

            if (dlg.ShowDialog() == DialogResult.OK)
                pd.Print();
        }

        private void Pd_PrintPage(object sender, PrintPageEventArgs e)
        {
            int x = 20, y = 20;
            int rowH = 25;

            Font font = new Font("Arial", 10);
            Brush brush = Brushes.Black;

            // print headers
            int colW = (e.MarginBounds.Width - 40) / printTable.Columns.Count;
            for (int c = 0; c < printTable.Columns.Count; c++)
                e.Graphics.DrawString(printTable.Columns[c].ColumnName, font, brush, x + (c * colW), y);

            y += rowH;

            // print rows
            foreach (DataRow r in printTable.Rows)
            {
                for (int c = 0; c < printTable.Columns.Count; c++)
                    e.Graphics.DrawString(r[c].ToString(), font, brush, x + (c * colW), y);

                y += rowH;

                if (y > e.MarginBounds.Bottom - rowH)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            e.HasMorePages = false;
        }
        void LoadOrderItems(int orderId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string q = @"SELECT p.Name,
                            oi.Quantity,
                            oi.UnitPrice,
                            oi.DiscountPercent,
                            (oi.UnitPrice * (1 - oi.DiscountPercent/100.0) * oi.Quantity) AS LineTotal
                     FROM OrderItems oi
                     INNER JOIN Products p ON oi.ProductId = p.ProductId
                     WHERE oi.OrderId = @oid";

                SqlDataAdapter da = new SqlDataAdapter(q, con);
                da.SelectCommand.Parameters.AddWithValue("@oid", orderId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvCustomerOrderItems.DataSource = dt;
            }
        }
        void ExportDataTableToCsv(DataTable dt, string filePath)
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                // headers
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    sw.Write(dt.Columns[i].ColumnName);
                    if (i < dt.Columns.Count - 1) sw.Write(",");
                }
                sw.WriteLine();

                // rows
                foreach (DataRow row in dt.Rows)
                {
                    for (int i = 0; i < dt.Columns.Count; i++)
                    {
                        string val = row[i]?.ToString() ?? "";
                        val = val.Replace(",", " "); // keep CSV safe
                        sw.Write(val);

                        if (i < dt.Columns.Count - 1) sw.Write(",");
                    }
                    sw.WriteLine();
                }
            }
        }

        public FrmReport()
        {
            InitializeComponent();
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            dtSalesFrom.Value = DateTime.Today.AddDays(-30);
            dtSalesTo.Value = DateTime.Today;

            LoadCustomers();
        }

        private void btnLoadSales_Click(object sender, EventArgs e)
        {
            LoadSalesReport();
        }

        private void btnLoadStock_Click(object sender, EventArgs e)
        {
            LoadStockReport();
        }

        private void btnLoadCustomerOrders_Click(object sender, EventArgs e)
        {
            LoadCustomerOrders();
        }

        private void btnExportCSV_Click(object sender, EventArgs e)
        {
            ExportDataGridToCsv(dgvCustomerOrders);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            PrintDataGridToPdf(dgvCustomerOrders);
        }

        private void dgvCustomerOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int orderId = Convert.ToInt32(
                dgvCustomerOrders.Rows[e.RowIndex].Cells["OrderId"].Value
            );

            LoadOrderItems(orderId);
        }

        private void dgvCustomerOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FrmAdminDashboard dashboard = new FrmAdminDashboard();
            dashboard.Show();
            this.Close();
        }

        private void btnExportAllOrdersCSV_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string q = @"
                SELECT  o.OrderId,
                        c.FullName AS CustomerName,
                        o.OrderDate,
                        o.Status,
                        o.TotalAmount
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                ORDER BY o.OrderDate DESC;
            ";

                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "CSV File (*.csv)|*.csv";
                    sfd.FileName = "AllCustomerOrders.csv";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExportDataTableToCsv(dt, sfd.FileName);

                    MessageBox.Show("Exported all orders successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnExportAllOrdersWithItemsCSV_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string q = @"
                SELECT  o.OrderId,
                        c.FullName AS CustomerName,
                        o.OrderDate,
                        o.Status,
                        p.Name AS ProductName,
                        oi.Quantity,
                        oi.UnitPrice,
                        oi.DiscountPercent,
                        (oi.UnitPrice * (1 - oi.DiscountPercent/100.0) * oi.Quantity) AS LineTotal
                FROM Orders o
                INNER JOIN Customers c ON o.CustomerId = c.CustomerId
                INNER JOIN OrderItems oi ON o.OrderId = oi.OrderId
                INNER JOIN Products p ON oi.ProductId = p.ProductId
                ORDER BY o.OrderDate DESC, o.OrderId DESC;
            ";

                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.Filter = "CSV File (*.csv)|*.csv";
                    sfd.FileName = "AllCustomerOrders_WithItems.csv";

                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    ExportDataTableToCsv(dt, sfd.FileName);

                    MessageBox.Show("Exported all orders + items successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


    }
}


