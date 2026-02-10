using System.Data;
using System.Windows.Forms;
using ProductManagementSystem.Classes;

namespace ProductManagementSystem.Forms
{
    public partial class DeleteProductForm : Form
    {
        public DeleteProductForm()
        {
            InitializeComponent();
        }

        private void btnCheck_Click(object sender, System.EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                AppMessages.ShowError("يرجى إدخال رقم منتج صحيح");
                return;
            }

            DataTable dt = DbHelper.GetProductById(id);

            if (dt.Rows.Count > 0)
            {
                lblInfo.Text = "المنتج: " + dt.Rows[0]["ProductName"].ToString();
                btnDelete.Enabled = true;
            }
            else
            {
                lblInfo.Text = "المنتج غير موجود";
                btnDelete.Enabled = false;
            }
        }

        private void btnDelete_Click(object sender, System.EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                AppMessages.ShowError("يرجى إدخال رقم منتج صحيح");
                return;
            }

            if (AppMessages.ConfirmDelete())
            {
                DbHelper.DeleteProduct(id);
                AppMessages.ShowInfo(AppMessages.SuccessDelete);
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}