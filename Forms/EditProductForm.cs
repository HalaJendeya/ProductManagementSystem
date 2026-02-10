using System;
using System.Data;
using System.Windows.Forms;
using ProductManagementSystem.Classes;

namespace ProductManagementSystem.Forms
{
    public partial class EditProductForm : Form
    {
        int currentId = -1;

        public EditProductForm()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                AppMessages.ShowError("يرجى إدخال رقم منتج صحيح");
                return;
            }

            DataTable dt = DbHelper.GetProductById(id);

            if (dt.Rows.Count == 0)
            {
                AppMessages.ShowError("المنتج غير موجود");
                return;
            }

            DataRow r = dt.Rows[0];
            currentId = id;

            txtName.Text = r["ProductName"].ToString();
            cmbCategory.Text = r["Category"].ToString();
            mtbPrice.Text = r["Price"].ToString();
            numQuantity.Value = Convert.ToDecimal(r["Quantity"]);

            // AddedDate مخزّن كنص "yyyy-MM-dd"
            DateTime d;
            if (DateTime.TryParse(r["AddedDate"].ToString(), out d))
                dtpAddedDate.Value = d;

            chkAvailable.Checked = Convert.ToInt32(r["IsAvailable"]) == 1;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (currentId == -1)
            {
                AppMessages.ShowError("حمّلي بيانات المنتج أولاً");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbCategory.SelectedIndex == -1)
            {
                AppMessages.ShowError(AppMessages.RequiredFields);
                return;
            }

            if (!decimal.TryParse(mtbPrice.Text, out decimal price) || price < 0)
            {
                AppMessages.ShowError(AppMessages.InvalidPrice);
                return;
            }

            int qty = (int)numQuantity.Value;
            if (qty < 0)
            {
                AppMessages.ShowError(AppMessages.InvalidQuantity);
                return;
            }

            string addedDate = dtpAddedDate.Value.ToString("yyyy-MM-dd");
            int isAvailable = chkAvailable.Checked ? 1 : 0;

            DbHelper.UpdateProduct(
                currentId,
                txtName.Text.Trim(),
                cmbCategory.SelectedItem.ToString(),
                price,
                qty,
                addedDate,
                isAvailable
            );

            AppMessages.ShowInfo(AppMessages.SuccessUpdate);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}