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
    public partial class BrandModule : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();
        Brand brand;
        public BrandModule(Brand br)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.myConnection());
            brand = br;
        }

        //disable button when click add button for add brand
        public void DisableUpdateButton()
        {
            button2.Enabled = false; // Assuming updateButton is the name of the Update button
        }

        public BrandModule()
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
           
        }

        private void BrandModule_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                //to insert brand name to the brand table
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Brand Name cannot be empty. Please provide a valid brand name.", "Input Error!");
                    return; // Exit the method early
                }


                else if (MessageBox.Show("are you sure you want to save this Brand?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tbBrand(brand) VALUES(@brand)", cn);
                    cm.Parameters.AddWithValue("@brand", textBox1.Text);
                    cm.ExecuteNonQuery();
                    MessageBox.Show("Brand Name Saved Successfully", "SupperShop");
                    brand.LoadBrand();
                    textBox1.Clear();
                    this.Dispose();//this methood will be work when save the brand and close brand module.
                }

            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error");
            }
            finally
            {
                cn.Close();    
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if the brand name is empty
                if (string.IsNullOrWhiteSpace(textBox1.Text))
                {
                    MessageBox.Show("Please input your Brand Name!", "Input Error!");
                    return; // Exit the method early
                }

                // Check if the new brand name is the same as the existing name
                string existingBrandName = string.Empty;

                // Open connection to fetch the existing brand name
                cn.Open();
                SqlCommand checkCommand = new SqlCommand("SELECT brand FROM tbBrand WHERE id = @id", cn);
                checkCommand.Parameters.AddWithValue("@id", lblid.Text);
                using (SqlDataReader reader = checkCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        existingBrandName = reader["brand"].ToString();
                    }
                }
                cn.Close();

                // Compare the new brand name with the existing one
                if (existingBrandName.Equals(textBox1.Text, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("The new brand name is the same as the existing brand name. Please enter a different name.", "Warning!");
                    return;
                }

                // Confirm and update the brand name
                if (MessageBox.Show("Are you sure you want to update the name of this brand?", "Update Brand!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    SqlCommand updateCommand = new SqlCommand("UPDATE tbBrand SET brand=@brand WHERE id=@id", cn);
                    updateCommand.Parameters.AddWithValue("@brand", textBox1.Text);
                    updateCommand.Parameters.AddWithValue("@id", lblid.Text);
                    updateCommand.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show("Brand has been successfully updated", "Updated!");
                    textBox1.Clear();
                    this.Dispose();
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"A database error occurred: {sqlEx.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Ensure the connection is closed even if an error occurs
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Brand Name is Already Clear", "Error!");
                return; // Exit the method early
            }
            textBox1.Clear();
        }
    }
}