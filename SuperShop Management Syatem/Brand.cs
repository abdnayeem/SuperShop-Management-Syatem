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
    public partial class Brand : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();
        SqlDataReader dr;
        public Brand()
        {
            InitializeComponent();
            cn = new SqlConnection(dbcon.myConnection());
            LoadBrand();
        }
        //data rechive from tbBrand to dgbBrand on Brand From
        public void LoadBrand()
        {
            int i = 0;
            dgvBrand.Rows.Clear();
            cn.Open();
            cm = new SqlCommand("SELECT * FROM tbBrand ORDER BY brand",cn);
            dr = cm.ExecuteReader();
            while(dr.Read())
            {
                ++i;
                dgvBrand.Rows.Add(i,dr["id"].ToString(),dr["brand"].ToString());
            }
            dr.Close();
            cn.Close();
        }
        private void btnadd_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvBrand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //update & delete 
            string colName = dgvBrand.Columns[e.ColumnIndex].Name;
            if (colName == "Delete")
            {
                if(MessageBox.Show("are you want to delete This Brand?","Delete Brand", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    cn.Open();
                    cm = new SqlCommand("DELETE FROM tbBrand WHERE id LIKE'" + dgvBrand[1, e.RowIndex].Value.ToString() + "'", cn);
                    cm.ExecuteNonQuery();
                    cn.Close();
                    MessageBox.Show("Delete Successfull", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else if (colName == "Edit")
            {
                BrandModule brandModule = new BrandModule(this);
                brandModule.lblid.Text = dgvBrand[1,e.RowIndex].Value.ToString();
                brandModule.textBox1.Text = dgvBrand[2, e.RowIndex].Value.ToString();
                brandModule.button1.Enabled = false;
                brandModule.button2.Enabled = true;
                brandModule.ShowDialog();
            }
            LoadBrand();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BrandModule brandForm = new BrandModule(this);
            //brandForm.Show();
            brandForm.DisableUpdateButton(); // Disable the Update button
            brandForm.ShowDialog();
        }
    }
}
