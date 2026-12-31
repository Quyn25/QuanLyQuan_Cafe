using QuanLyQuanCafe;
using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Login
{
    public partial class login : Form
    {
        public static string TenDangNhapHienTai = "";
        KNoi db = new KNoi();

        public login()
        {
            InitializeComponent();
        }

        private void txt_ten_Leave(object sender, EventArgs e)
        {
            if (txt_ten.Text.Trim().Length == 0)
                errorProvider1.SetError(txt_ten, "Tên đăng nhập không được để trống!");
            else
                errorProvider1.SetError(txt_ten, "");
        }

        private void txt_mk_TextChanged(object sender, EventArgs e)
        {
            if (txt_mk.Text.Trim().Length == 0)
                errorProvider1.SetError(txt_mk, "Mật khẩu không được để trống!");
            else
                errorProvider1.SetError(txt_mk, "");
        }

        private void btn_ĐN_Click(object sender, EventArgs e)
        {
            string user = txt_ten.Text.Trim();
            string pass = txt_mk.Text.Trim();

            if (string.IsNullOrEmpty(user))
            {
                errorProvider1.SetError(txt_ten, "Tên đăng nhập không được để trống!");
                txt_ten.Focus();
                return;
            }

            if (string.IsNullOrEmpty(pass))
            {
                errorProvider1.SetError(txt_mk, "Mật khẩu không được để trống!");
                txt_mk.Focus();
                return;
            }

            errorProvider1.SetError(txt_ten, "");
            errorProvider1.SetError(txt_mk, "");

            try
            {
                string sql = "SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @User AND MatKhau = @Pass";
                object ketQua = KNoi.LayGiaTri(
                    sql,
                    new SqlParameter("@User", user),
                    new SqlParameter("@Pass", pass)
                );

                int soLuong = (ketQua != null && ketQua != DBNull.Value) ? Convert.ToInt32(ketQua) : 0;

                if (soLuong > 0)
                {
                    TenDangNhapHienTai = user;

                    MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.Hide();
                    DanhMucQuanLy fMain = new DanhMucQuanLy();
                    fMain.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác. Vui lòng thử lại!", "Lỗi đăng nhập",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_mk.Clear();
                    errorProvider1.SetError(txt_mk, "");
                    txt_mk.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

        private void txt_mk_IconRightClick(object sender, EventArgs e)
        {
            txt_mk.UseSystemPasswordChar = !txt_mk.UseSystemPasswordChar;
        }

        // Giữ lại các hàm sự kiện rỗng để tránh lỗi Designer (CS1061)
        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void Form1_Leave(object sender, EventArgs e)
        {
        }

        private void txt_ten_TextChanged(object sender, EventArgs e)
        {
        }

        private void login_Load(object sender, EventArgs e)
        {
        }
    }
}