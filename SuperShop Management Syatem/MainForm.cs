using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SuperShop_Management_Syatem
{
    public partial class MainForm : Form
    {
        SqlConnection cn = new SqlConnection();
        SqlCommand cm = new SqlCommand();
        DBConnect dbcon = new DBConnect();

        public MainForm()
        {
            InitializeComponent();// Sets up the UI components
            customizeDesign();
            cn = new SqlConnection(dbcon.myConnection());
            cn.Open();

            //MessageBox.Show("Connected Database");
        }
        #region Panelside
        private Form activeform = null;
        private void openChildForm(Form childFrom)
        {
            if (activeform != null)
                activeform.Close();
            activeform = childFrom;
            childFrom.TopLevel = false;
            childFrom.FormBorderStyle = FormBorderStyle.None;
            childFrom.Dock = DockStyle.Fill;
            //lblTitle.Text = childFrom.Text;
            panelMain.Controls.Add(childFrom);
            panelMain.Tag = childFrom;
           // childFrom.BringToFront();
           childFrom.Show();
        }
        private void customizeDesign()
        {
            panelSubProduct.Visible = false;
            panelsubStock.Visible = false;
            panelSubRecord.Visible = false;
            panelSubSetting.Visible = false;
        }

        private void hideSubmenu()
        {
            if (panelSubProduct.Visible == true)
                panelSubProduct.Visible = false;
            if (panelsubStock.Visible == true)
                panelsubStock.Visible = false;
            if (panelSubRecord.Visible == true)
                panelSubRecord.Visible = false;
            if (panelSubSetting.Visible == true)
                panelSubSetting.Visible = false;
        }

        private void showSubmenu(Panel submenu)
        {
            if (submenu.Visible == false)
            {
                hideSubmenu();
                submenu.Visible = true;
            }
            else
                submenu.Visible = false;
        }
        #endregion Panelside



        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnRecord_Click(object sender, EventArgs e)
        {
            showSubmenu(panelSubRecord);
        }

        private void lblRole_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnBrand_Click(object sender, EventArgs e)
        {
            hideSubmenu();
             lblTitle.Text = "Brand";//Manually set
            //Brand brandForm = new Brand();
            //brandForm.Show();
            openChildForm(new Brand());
        }

        private void btnDashBoard_Click(object sender, EventArgs e)
        {

        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            showSubmenu(panelSubProduct);
        }

        private void btnProductList_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "Product List";//Manually set
            openChildForm(new Product());
            hideSubmenu();
            
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            //this.Dispose();
            lblTitle.Text = "Category";//Manually set
            openChildForm(new Category());
            hideSubmenu();

        }

        private void btnInStock_Click(object sender, EventArgs e)
        {
            showSubmenu(panelsubStock);
        }

        private void btnStockAdjustment_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnSupplier_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnSaleHistory_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnPosRecord_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            showSubmenu(panelSubSetting);
        }

        private void btnUser_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            hideSubmenu();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            hideSubmenu();
            this.Dispose();
        }

        private void panelMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
