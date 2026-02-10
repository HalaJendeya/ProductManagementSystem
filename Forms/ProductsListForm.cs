using System;
using System.Data;
using System.Windows.Forms;
using ProductManagementSystem.Classes;

namespace ProductManagementSystem.Forms
{
    public partial class ProductsListForm : Form
    {
        public ProductsListForm()
        {
            InitializeComponent();
        }

        private void ViewProductsForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            DataTable dt = DbHelper.GetAllProducts();
            dgvProducts.DataSource = dt;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
