using System.Data;
using System.Windows.Forms;
using ProductManagementSystem.Classes;

namespace ProductManagementSystem.Forms
{
    public partial class SearchProductForm : Form
    {
        public SearchProductForm()
        {
            InitializeComponent();
        }

        private void btnSearch_Click(object sender, System.EventArgs e)
        {
            string k = txtKeyword.Text.Trim();

            if (string.IsNullOrWhiteSpace(k))
            {
                AppMessages.ShowError("يرجى إدخال كلمة بحث");
                return;
            }

            DataTable dt = DbHelper.SearchProducts(k);
            dgvResults.DataSource = dt;
        }

        private void btnClose_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}