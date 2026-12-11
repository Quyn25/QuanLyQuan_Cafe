using QuanLyQuanCafe;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;
        string chuoikn = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;User ID=sa;Trust Server Certificate=True";
        void ketnoi()
        {
            cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }
        void ngatketnoi()
        {
            cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Close();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Leave(object sender, EventArgs e)
        {

        }

        private void txt_ten_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_ten_Leave(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            if (ctr.Text.Trim().Length == 0)
                this.errorProvider1.SetError(txt_ten, "Tên đăng nhập không được để trống!");
            else
                this.errorProvider1.Clear();
        }

        private void txt_mk_TextChanged(object sender, EventArgs e)
        {
            Control ctr = (Control)sender;
            if (ctr.Text.Trim().Length == 0)
                this.errorProvider1.SetError(txt_ten, "Mật khẩu không được để trống!");
            else
                this.errorProvider1.Clear();
        }

        private void btn_ĐN_Click(object sender, EventArgs e)
        {
            if (this.txt_ten.Text == "admin" && this.txt_mk.Text == "123")
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Hide();
                // Khởi tạo và hiển thị Form màn hình làm việc mới (thay Form2 bằng tên Form của bạn, ví dụ: FrmMain)
                DanhMucQuanLy fMain = new DanhMucQuanLy();
                fMain.ShowDialog();

                // Đóng hoàn toàn Form đăng nhập sau khi thoát màn hình chính
                this.Close();
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác. Vui lòng thử lại!", "Lỗi đăng nhập",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txt_mk.Clear();
                this.txt_mk.Focus();
            }
        }

        private void txt_mk_IconRightClick(object sender, EventArgs e)
        {
            txt_mk.UseSystemPasswordChar = !txt_mk.UseSystemPasswordChar;
        }

        private void login_Load(object sender, EventArgs e)
        {

        }
    }
}
