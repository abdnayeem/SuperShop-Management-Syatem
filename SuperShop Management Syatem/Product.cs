using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperShop_Management_Syatem
{
    public partial class Product : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();
        SqlDataReader dr;
        public Product()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.myConnection());
            LoadProduct();
        }
        public void LoadProduct()
        {
            int i = 0; // Row counter
            dgvProduct.Rows.Clear(); // Clear existing rows

            try
            {
                // SQL query to fetch product details with brand and category
                cm = new SqlCommand( "SELECT p.pcode, p.barcode, p.pdesc, b.brand, c.category, p.price, p.reorder FROM tbProduct AS p INNER JOIN tbBrand AS b ON b.id = p.bid INNER JOIN tbCategory AS c ON c.id = p.cid", cn);

                cn.Open(); // Open database connection
                dr = cm.ExecuteReader();

                while (dr.Read()) // Read data from query result
                {
                    i++; // Increment row counter
                    dgvProduct.Rows.Add(i,dr[0].ToString(),dr[1].ToString(),dr[2].ToString(),dr[3].ToString(),dr[4].ToString(),dr[5].ToString(),dr[6].ToString());
                }

                dr.Close(); // Close data reader
                cn.Close(); // Close database connection
            }
            catch (Exception ex)
            {
                // Display error message if any issues occur
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void dgvBrand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            string colName = dgvProduct.Columns[e.ColumnIndex].Name;

            // Handle Delete Action
            if (colName == "Delete")
            {
                if (MessageBox.Show("Are you sure you want to delete this product?", "Delete Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        // Open connection to the database
                        cn.Open();

                        // Assuming column 1 is the product code (pcode)
                        string productCode = dgvProduct[1, e.RowIndex].Value.ToString();

                        // Prepare and execute the SQL delete command
                        cm = new SqlCommand("DELETE FROM tbProduct WHERE pcode = @pcode", cn);
                        cm.Parameters.AddWithValue("@pcode", productCode); // Safely pass the product code to the SQL query
                        cm.ExecuteNonQuery();

                        // Close the database connection
                        cn.Close();

                        // Show success message
                        MessageBox.Show("Product deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        // Show error message if something goes wrong
                        MessageBox.Show("Error deleting product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else if (colName == "Edit")
            {
                // Initialize the product module
                ProductModule product = new ProductModule(this);

                // Populate fields with selected product data
                product.txtPcode.Text = dgvProduct.Rows[e.RowIndex].Cells[1].Value.ToString();
                product.txtBarcode.Text = dgvProduct.Rows[e.RowIndex].Cells[2].Value.ToString();
                product.txtPdesc.Text = dgvProduct.Rows[e.RowIndex].Cells[3].Value.ToString();
                product.cboBrand.Text = dgvProduct.Rows[e.RowIndex].Cells[4].Value.ToString();
                product.cboCategory.Text = dgvProduct.Rows[e.RowIndex].Cells[5].Value.ToString();
                product.txtPrice.Text = dgvProduct.Rows[e.RowIndex].Cells[6].Value.ToString();
                product.UDReOrder.Text = dgvProduct.Rows[e.RowIndex].Cells[7].Value.ToString();

                // Set control states
                product.txtPcode.Enabled = false; // Disable editing of the product code
                product.btnSave.Enabled = false;  // Disable Save button
                product.btnUpdate.Enabled = true; // Enable Update button

                // Show the product module dialog
                product.ShowDialog();
            }

            // Reload the product list
            LoadProduct();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            ProductModule productModule = new ProductModule(this);
            productModule.disableUpdate();
            productModule.ShowDialog();

        }

        private void manageBrand_Click(object sender, EventArgs e)
        {

        }
    }
}
