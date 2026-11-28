namespace MiniSupermarket.WinForms
{
    // Form menu chính: chọn mở form Nhóm hàng hoặc form Khách hàng
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            using var f = new FormCategoryManagement();
            f.ShowDialog();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            using var f = new FormCustomerManagement();
            f.ShowDialog();
        }
    }
}
