namespace MiniSupermarket.WinForms
{
    // Form menu chính sau khi đăng nhập: chọn mở form Nhóm hàng hoặc Khách hàng
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
            lblWelcome.Text = $"Xin chào {SessionManager.Username} - Quyền: {SessionManager.CurrentRole}";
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

        // Đăng xuất: đóng form chính, FormLogin sẽ xóa phiên và hiện lại
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
