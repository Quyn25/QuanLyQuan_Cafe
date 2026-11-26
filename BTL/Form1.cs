using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTL
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //private void button2_Click(object sender, EventArgs e)//hủy bỏ
        //{
        //    Application.Exit();
        //}

        private void button1_Click(object sender, EventArgs e)//đăng nhập
        {

            
           //hàm ko đc để trống
            if (string.IsNullOrEmpty(txtTenTK.Text))
            {
                MessageBox.Show("Tên tài khoản không được để trống!");
                return;
            }
            if(string.IsNullOrEmpty(txtMK.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống");
                return;
            }

            string thongbao;
            thongbao = "Tên đăng nhập là:";
            thongbao += this.txtTenTK.Text;
            thongbao = "\n\r Mật khẩu:";
            thongbao += this.txtMK.Text;
            //nhớ mk
            if (this.ckbNhoMK.Checked == true)
            {
                thongbao += "\n\r Bạn có ghi nhớ";

            }
            MessageBox.Show(thongbao, "Thông báo");


        }

        //private void btnXoa_Click(object sender, EventArgs e)
        //{
        //    this.txtMK.Clear();
        //    this.txtTenTK.Clear();
        //    this.txtTenTK.Focus();
        //}
    }
}
