using Login;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class DanhMucQuanLy : Form
    {
        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;
        private string connStr = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;User ID=sa;Password=sa;";

        // Chuoi ket noi CSDL
        string chuoikn = @"Data Source=.;Initial Catalog=QL_QuanCafe;Integrated Security=False;User ID=sa;Password=lehoaiphuong_18;TrustServerCertificate=True;";

        void ketnoi()
        {
            cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }

        void ngatkn()
        {
            if (cnn != null && cnn.State == ConnectionState.Open)
                cnn.Close();
        }

        private class BanInfo
        {
            public string MaBan { get; set; }
            public string TenBan { get; set; }
            public bool CoNguoi { get; set; }
            public List<ChiTietMon> MonDaGoi { get; set; } = new List<ChiTietMon>();
        }

        private class ChiTietMon
        {
            public string MaMon { get; set; }
            public string TenMon { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien => SoLuong * DonGia;
        }

        private readonly Color MauBanTrong = Color.FromArgb(238, 220, 198);
        private readonly Color MauBanCoNguoi = Color.FromArgb(111, 69, 38);
        private readonly Color MauChuBanTrong = Color.FromArgb(62, 39, 23);

        private List<BanInfo> dsBan = new List<BanInfo>();
        private BanInfo banDangChon;

        public DanhMucQuanLy()
        {
            InitializeComponent();
            this.Load += DanhMucQuanLy_Load;
            cbDanhMuc.SelectedIndexChanged += cbDanhMuc_SelectedIndexChanged;
            btnThemMon.Click += btnThemMon_Click;
            btnThanhToan.Click += btnThanhToan_Click;
            btnChuyenBan.Click += btnChuyenBan_Click;
            btnGopBan.Click += btnGopBan_Click;
            nmGiamGia.ValueChanged += nmGiamGia_ValueChanged;
        }

        private void DanhMucQuanLy_Load(object sender, EventArgs e)
        {
            LoadBanTuSQL();
            LoadLoaiMonTuSQL();
            LoadBanDich();

            if (dsBan.Count > 0)
            {
                ChonBan(dsBan[0]);
            }
            else
            {
                VeSoDoBan();
                HienThiHoaDon();
            }
        }

        void capNhatTrangThaiBanSQL(string maBan, bool coKhach)
        {
            try
            {
                ketnoi();
                string trangThai = coKhach ? "Có khách" : "Trống";
                string sql = "update Ban set TrangThai = N'" + trangThai + "' where MaBan = '" + maBan + "'";
                cmd = new SqlCommand(sql, cnn);
                cmd.ExecuteNonQuery();
                ngatkn();
            }
            catch (Exception ex)
            {
                ngatkn();
                MessageBox.Show("Lỗi cập nhật trạng thái bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBanTuSQL()
        {
            dsBan.Clear();

            try
            {
                ketnoi();
                string sql = "select MaBan, TenBan, TrangThai from Ban order by MaBan";
                cmd = new SqlCommand(sql, cnn);
                dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    string trangThai = dr["TrangThai"]?.ToString()?.Trim() ?? "";
                    bool coKhach = trangThai.Equals("Có khách", StringComparison.OrdinalIgnoreCase)
                                || trangThai.Equals("Có người", StringComparison.OrdinalIgnoreCase);

                    dsBan.Add(new BanInfo
                    {
                        MaBan = dr["MaBan"].ToString(),
                        TenBan = dr["TenBan"].ToString(),
                        CoNguoi = coKhach
                    });
                }

                dr.Close();
                ngatkn();
            }
            catch (Exception ex)
            {
                ngatkn();
                MessageBox.Show("Lỗi tải danh sách bàn từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLoaiMonTuSQL()
        {
            try
            {
                ketnoi();
                string sql = "select MaLoai, TenLoai from LoaiMon order by MaLoai";
                da = new SqlDataAdapter(sql, cnn);
                dt = new DataTable();
                da.Fill(dt);
                ngatkn();

                cbDanhMuc.SelectedIndexChanged -= cbDanhMuc_SelectedIndexChanged;
                cbDanhMuc.DataSource = null;
                cbDanhMuc.DisplayMember = "TenLoai";
                cbDanhMuc.ValueMember = "MaLoai";
                cbDanhMuc.DataSource = dt;
                cbDanhMuc.SelectedIndexChanged += cbDanhMuc_SelectedIndexChanged;

                if (dt.Rows.Count > 0)
                {
                    cbDanhMuc.SelectedIndex = 0;
                    LoadMonTheoLoaiSQL(dt.Rows[0]["MaLoai"].ToString());
                }
                else
                {
                    cbMon.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                ngatkn();
                MessageBox.Show("Lỗi tải loại món từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonTheoLoaiSQL(string maLoai)
        {
            if (string.IsNullOrWhiteSpace(maLoai)) return;

            try
            {
                ketnoi();
                string sql = "select MaMon, TenMon, GiaBan from Mon where MaLoai = '" + maLoai + "' and (TrangThai = 1 or TrangThai is null) order by TenMon";
                da = new SqlDataAdapter(sql, cnn);
                dt = new DataTable();
                da.Fill(dt);

                cbMon.DisplayMember = "TenMon";
                cbMon.ValueMember = "MaMon";
                cbMon.DataSource = dt;

                ngatkn();
            }
            catch (Exception ex)
            {
                ngatkn();
                MessageBox.Show("Lỗi tải món từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDanhMuc.SelectedValue != null && !(cbDanhMuc.SelectedValue is DataRowView))
            {
                LoadMonTheoLoaiSQL(cbDanhMuc.SelectedValue.ToString());
            }
        }

        private void VeSoDoBan()
        {
            flpBan.Controls.Clear();

            foreach (var ban in dsBan)
            {
                bool dangChon = (banDangChon != null && ban.MaBan == banDangChon.MaBan);

                Button btn = new Button
                {
                    Width = 88,
                    Height = 76,
                    Margin = new Padding(6),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Text = $"{ban.TenBan}\n{(ban.CoNguoi ? "Có khách" : "Trống")}",
                    Tag = ban
                };

                if (ban.CoNguoi)
                {
                    btn.BackColor = MauBanCoNguoi;
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = MauBanTrong;
                    btn.ForeColor = MauChuBanTrong;
                }

                btn.FlatAppearance.BorderSize = dangChon ? 3 : 1;
                btn.FlatAppearance.BorderColor = dangChon
                    ? Color.FromArgb(205, 115, 35)
                    : Color.FromArgb(150, 110, 75);

                btn.Click += (s, ev) =>
                {
                    if ((s as Button)?.Tag is BanInfo clickedBan)
                    {
                        ChonBan(clickedBan);
                    }
                };

                flpBan.Controls.Add(btn);
            }
        }

        private void LoadBanDich()
        {
            cbBanDich.DataSource = null;
            cbBanDich.DataSource = dsBan;
            cbBanDich.DisplayMember = "TenBan";
        }

        private void ChonBan(BanInfo ban)
        {
            banDangChon = ban;
            nmGiamGia.Value = 0;
            VeSoDoBan();
            HienThiHoaDon();
        }

        private void HienThiHoaDon()
        {
            lsvBill.Rows.Clear();
            if (banDangChon == null) return;

            decimal tongTien = 0;

            foreach (var item in banDangChon.MonDaGoi)
            {
                lsvBill.Rows.Add(
                    item.TenMon,
                    item.SoLuong,
                    item.DonGia.ToString("N0"),
                    item.ThanhTien.ToString("N0")
                );

                tongTien += item.ThanhTien;
            }

            int giamGia = (int)nmGiamGia.Value;
            decimal thanhTienSauGiam = tongTien * (100 - giamGia) / 100m;
            lblTongTien.Text = $"{thanhTienSauGiam:N0}đ";
        }

        private void btnThemMon_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || cbMon.SelectedItem == null) return;

            if (!(cbMon.SelectedItem is DataRowView rowMon)) return;

            string maMon = rowMon["MaMon"].ToString();
            string tenMon = rowMon["TenMon"].ToString();
            decimal donGia = Convert.ToDecimal(rowMon["GiaBan"]);
            int soLuong = (int)nmSoLuong.Value;

            var monTonTai = banDangChon.MonDaGoi.FirstOrDefault(x => x.MaMon == maMon);
            if (monTonTai != null)
            {
                monTonTai.SoLuong += soLuong;
            }
            else
            {
                banDangChon.MonDaGoi.Add(new ChiTietMon
                {
                    MaMon = maMon,
                    TenMon = tenMon,
                    SoLuong = soLuong,
                    DonGia = donGia
                });
            }

            banDangChon.CoNguoi = banDangChon.MonDaGoi.Count > 0;
            capNhatTrangThaiBanSQL(banDangChon.MaBan, banDangChon.CoNguoi);

            VeSoDoBan();
            HienThiHoaDon();
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (banDangChon == null || !banDangChon.CoNguoi)
            {
                MessageBox.Show("Bàn hiện tại chưa có món để thanh toán.");
                return;
            }

            if (MessageBox.Show($"Xác nhận thanh toán cho {banDangChon.TenBan} ({lblTongTien.Text})?",
                "Thanh toán", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                banDangChon.MonDaGoi.Clear();
                banDangChon.CoNguoi = false;
                nmGiamGia.Value = 0;

                capNhatTrangThaiBanSQL(banDangChon.MaBan, false);

                VeSoDoBan();
                HienThiHoaDon();
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            var banDich = cbBanDich.SelectedItem as BanInfo;
            if (banDangChon == null || banDich == null || banDangChon.MaBan == banDich.MaBan) return;

            if (!banDangChon.CoNguoi)
            {
                MessageBox.Show("Bàn đang chọn không có khách.");
                return;
            }

            if (banDich.CoNguoi)
            {
                var chon = MessageBox.Show(
                    $"{banDich.TenBan} đang có khách. Bạn có muốn gộp món sang {banDich.TenBan} không?",
                    "Bàn đích đang có khách",
                    MessageBoxButtons.YesNo);

                if (chon != DialogResult.Yes) return;

                btnGopBan_Click(sender, e);
                return;
            }

            banDich.MonDaGoi = banDangChon.MonDaGoi.ToList();
            banDich.CoNguoi = true;

            banDangChon.MonDaGoi.Clear();
            banDangChon.CoNguoi = false;

            capNhatTrangThaiBanSQL(banDich.MaBan, true);
            capNhatTrangThaiBanSQL(banDangChon.MaBan, false);

            ChonBan(banDich);
        }

        private void btnGopBan_Click(object sender, EventArgs e)
        {
            var banDich = cbBanDich.SelectedItem as BanInfo;
            if (banDangChon == null || banDich == null || banDangChon.MaBan == banDich.MaBan) return;

            foreach (var mon in banDangChon.MonDaGoi)
            {
                var trung = banDich.MonDaGoi.FirstOrDefault(x => x.MaMon == mon.MaMon);
                if (trung != null)
                    trung.SoLuong += mon.SoLuong;
                else
                    banDich.MonDaGoi.Add(new ChiTietMon
                    {
                        MaMon = mon.MaMon,
                        TenMon = mon.TenMon,
                        SoLuong = mon.SoLuong,
                        DonGia = mon.DonGia
                    });
            }

            banDich.CoNguoi = banDich.MonDaGoi.Count > 0;
            banDangChon.MonDaGoi.Clear();
            banDangChon.CoNguoi = false;

            capNhatTrangThaiBanSQL(banDich.MaBan, banDich.CoNguoi);
            capNhatTrangThaiBanSQL(banDangChon.MaBan, false);

            ChonBan(banDich);
        }

        private void nmGiamGia_ValueChanged(object sender, EventArgs e)
        {
            HienThiHoaDon();
        }

        private void đăngXuấtToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void lblTongTien_Click(object sender, EventArgs e)
        {
        }

        private void frm_ThucDon_Click(object sender, EventArgs e)
        {
            frm_ThucDon nv = new frm_ThucDon();
            nv.ShowDialog();
        }

        private void frm_Ban_Click(object sender, EventArgs e)
        {
            frm_Ban ban = new frm_Ban();
            ban.ShowDialog();
        }

        private void frm_NhanVien_Click(object sender, EventArgs e)
        {
            frm_NhanVien nv = new frm_NhanVien();
            nv.ShowDialog();
        }

        private void frm_ThongKe_Click(object sender, EventArgs e)
        {
            frm_ThongKe tke = new frm_ThongKe();
            tke.ShowDialog();
        }

        private void cbDanhMuc_SelectedIndexChanged_1(object sender, EventArgs e)
        {
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void trợGiúpToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hướngDẫnSửDụngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Hướng_dẫn_sử_dụng frm = new Hướng_dẫn_sử_dụng())
            {
                frm.ShowDialog(this);
            }
        }
    }
}