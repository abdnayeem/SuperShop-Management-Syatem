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
    public partial class CategoryModule : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();
        Category category;
        public CategoryModule(Category ct)
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.myConnection());
            category = ct;
        }

        // Method to disable the Update button
        public void DisableUpdateButton()
        {
            btnUpdate.Enabled = false; // Assuming `updateButton` is the name of the Update button
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {

                //to insert brand name to the brand table
                if (string.IsNullOrWhiteSpace(textCategory.Text))
                {
                    MessageBox.Show("Category Name cannot be empty. Please provide a valid  Name.", "Input Error!");
                    return; // Exit the method early
                }


                else if (MessageBox.Show("are you sure you want to save this Category?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("INSERT INTO tbCategory(category) VALUES(@category)", cn);
                    cm.Parameters.AddWithValue("@category", textCategory.Text);
                    cm.ExecuteNonQuery();
                    MessageBox.Show("Category Name Saved Successfully", "Saved");
                    //category.LoadCategory();
                    category.LoadCategory();

                    textCategory.Clear();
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

        private void btnClear_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textCategory.Text))
            {
                MessageBox.Show("Category Name is Already Clear", "Error!");
                return; // Exit the method early
            }
            textCategory.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textCategory.Text))
                {
                    MessageBox.Show("Please input your Category Name!", "Input Error!");
                    return;
                }

                string existingCategoryName = string.Empty;

                cn.Open();
                SqlCommand checkCommand = new SqlCommand("SELECT category FROM tbCategory WHERE id = @id", cn);
                checkCommand.Parameters.AddWithValue("@id", lblid.Text);
                using (SqlDataReader reader = checkCommand.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        existingCategoryName = reader["category"].ToString();
                    }
                }
                cn.Close();

                if (existingCategoryName.Equals(textCategory.Text, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("The new Category name is the same as the existing Category name. Please enter a different name.", "Warning!");
                    return;
                }

                if (MessageBox.Show("Are you sure you want to update the name of this Category?", "Update Category!", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    SqlCommand updateCommand = new SqlCommand("UPDATE tbCategory SET category = @category WHERE id = @id", cn);
                    updateCommand.Parameters.AddWithValue("@category", textCategory.Text);
                    updateCommand.Parameters.AddWithValue("@id", lblid.Text);
                    updateCommand.ExecuteNonQuery();
                    cn.Close();

                    MessageBox.Show("Category has been successfully updated", "Updated!");
                    textCategory.Clear();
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
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }

        }

        private void picClose_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
