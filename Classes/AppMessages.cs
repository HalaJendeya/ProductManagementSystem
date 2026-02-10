using System.Windows.Forms;

namespace ProductManagementSystem.Classes
{
    public static class AppMessages
    {
        public static void ShowError(string msg)
        {
            MessageBox.Show(msg, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        public static void ShowInfo(string msg)
        {
            MessageBox.Show(msg, "معلومات", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
        }

        public static bool ConfirmDelete()
        {
            DialogResult result = MessageBox.Show("هل أنت متأكد من الحذف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading);
            return result == DialogResult.Yes;
        }

        public static string SuccessAdd = "تمت الإضافة بنجاح";
        public static string SuccessUpdate = "تم التعديل بنجاح";
        public static string SuccessDelete = "تم الحذف بنجاح";
        public static string RequiredFields = "يرجى تعبئة جميع الحقول المطلوبة بشكل صحيح";
        public static string InvalidPrice = "يرجى إدخال سعر صحيح (رقم موجب)";
        public static string InvalidQuantity = "يرجى إدخال كمية صحيحة (0 أو أكثر)";
    }
}
