using System;
using System.Windows.Forms;

namespace ProductManagementSystem.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            new ProductsListForm().ShowDialog();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            new AddProductForm().ShowDialog();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            new EditProductForm().ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            new DeleteProductForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchProductForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
