using System;
using System.Windows.Forms;
using ProductManagementSystem.Classes;

namespace ProductManagementSystem.Forms
{
    public partial class AddProductForm : Form
    {
        public AddProductForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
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

            DbHelper.AddProduct(
                txtName.Text.Trim(),
                cmbCategory.SelectedItem.ToString(),
                price,
                qty,
                addedDate,
                isAvailable
            );

            AppMessages.ShowInfo(AppMessages.SuccessAdd);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
