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
    public partial class ProductModule : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();
        Product product;
        public ProductModule(Product pd)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.myConnection());
            product = pd;
            LoadBrand();
            loadCategory();
        }
        public void loadCategory()
        {
            try
            {
                cboCategory.DataSource = dbcon.GetTable("SELECT * FROM tbCategory");
                cboCategory.DisplayMember = "category";
                cboCategory.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load categories: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void LoadBrand()
        {
            try
            {
                cboBrand.DataSource = dbcon.GetTable("SELECT * FROM tbBrand");
                cboBrand.DisplayMember = "brand";
                cboBrand.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to load brands: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void ProductModule_Load(object sender, EventArgs e)
        {

        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        public void Clear()
        {
            txtPcode.Clear();
            txtBarcode.Clear();
            txtPdesc.Clear();
            cboBrand.SelectedIndex = 0; // Reset to no selection
            cboCategory.SelectedIndex = 0; // Reset to no selection
            UDReOrder.Value = 1; // Reset numeric up/down to 0
            txtPcode.Enabled = true;
            txtPcode.Focus();
            btnSave.Enabled = true; // Enable the Save button
            btnUpdate.Enabled = false; // Disable the Update button
        }

        public void disableUpdate()
        {
            btnUpdate.Enabled = false;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate required fields
                if (string.IsNullOrWhiteSpace(txtPcode.Text) ||
                    string.IsNullOrWhiteSpace(txtBarcode.Text) ||
                    string.IsNullOrWhiteSpace(txtPdesc.Text) ||
                    cboBrand.SelectedIndex == -1 ||
                    cboCategory.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtPrice.Text) ||
                    UDReOrder.Value <= 0)
                {
                    MessageBox.Show("Please fill in all fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if pcode or barcode already exists
                cm = new SqlCommand("SELECT COUNT(*) FROM tbProduct WHERE pcode = @pcode OR barcode = @barcode", cn);
                cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                cm.Parameters.AddWithValue("@barcode", txtBarcode.Text);

                cn.Open();
                int count = (int)cm.ExecuteScalar();  // Check the count of existing pcode/barcode
                cn.Close();

                if (count > 0)
                {
                    MessageBox.Show("A product with this pcode or barcode already exists.", "Duplicate Product", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // If no duplicate, proceed with saving the product
                if (MessageBox.Show("Are you sure you want to save this product?", "Save Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    // SQL insert query
                    cm = new SqlCommand(
                        "INSERT INTO tbProduct (pcode, barcode, pdesc, bid, cid, price, reorder) " +
                        "VALUES (@pcode, @barcode, @pdesc, @bid, @cid, @price, @reorder)", cn);

                    // Bind parameters
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cm.Parameters.AddWithValue("@pdesc", txtPdesc.Text);
                    cm.Parameters.AddWithValue("@bid", cboBrand.SelectedValue);
                    cm.Parameters.AddWithValue("@cid", cboCategory.SelectedValue);
                    cm.Parameters.AddWithValue("@price", double.Parse(txtPrice.Text));
                    cm.Parameters.AddWithValue("@reorder", UDReOrder.Value);

                    // Execute query
                    cn.Open();
                    cm.ExecuteNonQuery();
                    cn.Close();

                    // Success message and clear form
                    MessageBox.Show("Product saved successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Clear();
                    this.Close(); // Close the ProductModule form
                }

                product.LoadProduct(); // Refresh product list in parent form
            }
            catch (Exception ex)
            {
                // Show error message
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to update this product?", "Update Product", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // Open the database connection
                    cn.Open();

                    // Prepare the SQL update command
                    cm = new SqlCommand(
                        "UPDATE tbProduct SET barcode = @barcode, pdesc = @pdesc, bid = @bid, cid = @cid, price = @price, reorder = @reorder WHERE pcode = @pcode", cn);

                    // Bind parameters to avoid SQL injection
                    cm.Parameters.AddWithValue("@pcode", txtPcode.Text);
                    cm.Parameters.AddWithValue("@barcode", txtBarcode.Text);
                    cm.Parameters.AddWithValue("@pdesc", txtPdesc.Text);
                    cm.Parameters.AddWithValue("@bid", cboBrand.SelectedValue);
                    cm.Parameters.AddWithValue("@cid", cboCategory.SelectedValue);
                    cm.Parameters.AddWithValue("@price", double.Parse(txtPrice.Text));
                    cm.Parameters.AddWithValue("@reorder", UDReOrder.Value);

                    // Execute the query
                    cm.ExecuteNonQuery();

                    // Notify the user of success
                    MessageBox.Show("Product has been successfully updated.", "Update Product", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear the form and close it
                    Clear();
                    this.Dispose();
                }
                catch (Exception ex)
                {
                    // Handle any errors
                    MessageBox.Show("Error updating product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    // Ensure the connection is closed
                    if (cn.State == ConnectionState.Open)
                    {
                        cn.Close();
                    }
                }
            }
            loadCategory();
        }
    }
}
