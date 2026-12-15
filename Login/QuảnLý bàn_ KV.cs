using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Login
{
    public partial class frm_Ban : Form
    {
        private readonly string _chuoikn = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;User ID=sa;Password=sa;";

        private class BanModel
        {
            public string MaBan { get; set; }
            public string TenBan { get; set; }
            public string MaKhuVuc { get; set; }
            public string TenKhuVuc { get; set; }
            public string TrangThai { get; set; }
        }

        private class KhuVucItem
        {
            public string MaKhuVuc { get; set; }
            public string TenKhuVuc { get; set; }
            public override string ToString() => TenKhuVuc;
        }

        private List<BanModel> _danhSachBan = new List<BanModel>();
        private string _khuVucDangChon = "Tất cả";
        private string _maBanDangChon = null;

        public frm_Ban()
        {
            InitializeComponent();
        }

        private bool XacNhan(string noiDung)
        {
            return MessageBox.Show(
                noiDung,
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes;
        }

        private void frm_Ban_Load(object sender, EventArgs e)
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.AddRange(new object[] { "● Trống", "● Có khách", "● Đã đặt" });
            cboTrangThai.SelectedIndex = 0;

            LoadKhuVuc();
            GanSuKien();
            CapNhatMauTabKhuVuc();
            LoadDanhSachBan();
        }

        private void LoadKhuVuc()
        {
            cboKhuVuc.Items.Clear();
            try
            {
                using (SqlConnection conn = new SqlConnection(_chuoikn))
                using (SqlCommand cmd = new SqlCommand("SELECT MaKhuVuc, TenKhuVuc FROM KhuVuc ORDER BY MaKhuVuc", conn))
                {
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            cboKhuVuc.Items.Add(new KhuVucItem
                            {
                                MaKhuVuc = rd["MaKhuVuc"].ToString(),
                                TenKhuVuc = rd["TenKhuVuc"].ToString()
                            });
                        }
                    }
                }
                if (cboKhuVuc.Items.Count > 0)
                    cboKhuVuc.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khu vực: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachBan()
        {
            _danhSachBan.Clear();
            try
            {
                string sql = @"
                    SELECT b.MaBan, b.TenBan, b.MaKhuVuc, ISNULL(kv.TenKhuVuc, b.MaKhuVuc) AS TenKhuVuc, ISNULL(b.TrangThai, N'Trống') AS TrangThai
                    FROM Ban b
                    LEFT JOIN KhuVuc kv ON b.MaKhuVuc = kv.MaKhuVuc
                    ORDER BY b.MaBan";

                using (SqlConnection conn = new SqlConnection(_chuoikn))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    using (SqlDataReader rd = cmd.ExecuteReader())
                    {
                        while (rd.Read())
                        {
                            _danhSachBan.Add(new BanModel
                            {
                                MaBan = rd["MaBan"].ToString(),
                                TenBan = rd["TenBan"].ToString(),
                                MaKhuVuc = rd["MaKhuVuc"].ToString(),
                                TenKhuVuc = rd["TenKhuVuc"].ToString(),
                                TrangThai = rd["TrangThai"].ToString()
                            });
                        }
                    }
                }

                HienThiDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bàn: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GanSuKien()
        {
            btnTatCa.Click += (s, e) => { _khuVucDangChon = "Tất cả"; CapNhatMauTabKhuVuc(); HienThiDanhSachBan(); };
            btnTang1.Click += (s, e) => { _khuVucDangChon = "Tầng 1"; CapNhatMauTabKhuVuc(); HienThiDanhSachBan(); };
            btnTang2.Click += (s, e) => { _khuVucDangChon = "Tầng 2"; CapNhatMauTabKhuVuc(); HienThiDanhSachBan(); };
            btnTang3.Click += (s, e) => { _khuVucDangChon = "Tầng 3"; CapNhatMauTabKhuVuc(); HienThiDanhSachBan(); };

            txtTimKiem.TextChanged += (s, e) => HienThiDanhSachBan();

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += BtnLamMoi_Click;
        }

        private void CapNhatMauTabKhuVuc()
        {
            Color mauDangChon = Color.FromArgb(143, 98, 63);
            Color mauChuaChon = Color.FromArgb(238, 230, 219);
            Color chuNau = Color.FromArgb(84, 52, 32);

            SetTabStyle(btnTatCa, _khuVucDangChon == "Tất cả", mauDangChon, mauChuaChon, chuNau);
            SetTabStyle(btnTang1, _khuVucDangChon == "Tầng 1", mauDangChon, mauChuaChon, chuNau);
            SetTabStyle(btnTang2, _khuVucDangChon == "Tầng 2", mauDangChon, mauChuaChon, chuNau);
            SetTabStyle(btnTang3, _khuVucDangChon == "Tầng 3", mauDangChon, mauChuaChon, chuNau);
        }

        private void SetTabStyle(Guna.UI2.WinForms.Guna2Button btn, bool active, Color activeBg, Color inactiveBg, Color inactiveFg)
        {
            btn.FillColor = active ? activeBg : inactiveBg;
            btn.ForeColor = active ? Color.White : inactiveFg;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            string maBan = txtMaBan.Text.Trim();
            string tenBan = txtTenBan.Text.Trim();
            string trangThai = cboTrangThai.Text.Replace("●", "").Trim();
            var kvChon = cboKhuVuc.SelectedItem as KhuVucItem;

            if (string.IsNullOrEmpty(maBan) || string.IsNullOrEmpty(tenBan) || kvChon == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Mã bàn, Tên bàn và chọn Khu vực.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(_chuoikn))
                {
                    conn.Open();

                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Ban WHERE MaBan = @MaBan", conn))
                    {
                        checkCmd.Parameters.AddWithValue("@MaBan", maBan);
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Mã bàn này đã tồn tại trong cơ sở dữ liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    if (!XacNhan($"Bạn có chắc chắn muốn thêm bàn '{tenBan}' ({maBan}) không?"))
                        return;

                    string insertSql = "INSERT INTO Ban (MaBan, TenBan, MaKhuVuc, TrangThai) VALUES (@MaBan, @TenBan, @MaKhuVuc, @TrangThai)";
                    using (SqlCommand cmd = new SqlCommand(insertSql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaBan", maBan);
                        cmd.Parameters.AddWithValue("@TenBan", tenBan);
                        cmd.Parameters.AddWithValue("@MaKhuVuc", kvChon.MaKhuVuc);
                        cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadDanhSachBan();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm bàn: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            string maBan = txtMaBan.Text.Trim();
            string tenBan = txtTenBan.Text.Trim();
            string trangThai = cboTrangThai.Text.Replace("●", "").Trim();
            var kvChon = cboKhuVuc.SelectedItem as KhuVucItem;

            if (string.IsNullOrEmpty(maBan) || string.IsNullOrEmpty(tenBan) || kvChon == null)
            {
                MessageBox.Show("Vui lòng chọn bàn và nhập đầy đủ thông tin.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!XacNhan($"Bạn có chắc chắn muốn sửa thông tin bàn '{maBan}' không?"))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_chuoikn))
                using (SqlCommand cmd = new SqlCommand("UPDATE Ban SET TenBan = @TenBan, MaKhuVuc = @MaKhuVuc, TrangThai = @TrangThai WHERE MaBan = @MaBan", conn))
                {
                    cmd.Parameters.AddWithValue("@MaBan", maBan);
                    cmd.Parameters.AddWithValue("@TenBan", tenBan);
                    cmd.Parameters.AddWithValue("@MaKhuVuc", kvChon.MaKhuVuc);
                    cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                    conn.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows == 0)
                    {
                        MessageBox.Show("Không tìm thấy Mã bàn cần sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                LoadDanhSachBan();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật bàn: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            string maBan = _maBanDangChon ?? txtMaBan.Text.Trim();
            if (string.IsNullOrEmpty(maBan))
            {
                MessageBox.Show("Vui lòng chọn bàn cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!XacNhan($"Bạn có chắc chắn muốn xóa bàn có mã '{maBan}' không?"))
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(_chuoikn))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Ban WHERE MaBan = @MaBan", conn))
                {
                    cmd.Parameters.AddWithValue("@MaBan", maBan);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadDanhSachBan();
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi xóa bàn (có thể bàn đang có hóa đơn liên kết): " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLamMoi_Click(object sender, EventArgs e)
        {
            if (!XacNhan("Bạn có chắc chắn muốn làm mới các ô nhập liệu không?"))
                return;

            LamMoiForm();
        }

        private void LamMoiForm()
        {
            _maBanDangChon = null;
            txtMaBan.Clear();
            txtTenBan.Clear();
            txtMaBan.Enabled = true;
            if (cboKhuVuc.Items.Count > 0) cboKhuVuc.SelectedIndex = 0;
            if (cboTrangThai.Items.Count > 0) cboTrangThai.SelectedIndex = 0;
        }

        private void HienThiDanhSachBan()
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            var ketQua = _danhSachBan.Where(b =>
                (_khuVucDangChon == "Tất cả" || b.TenKhuVuc == _khuVucDangChon) &&
                (string.IsNullOrEmpty(tuKhoa) ||
                 b.TenBan.ToLower().Contains(tuKhoa) ||
                 b.MaBan.ToLower().Contains(tuKhoa) ||
                 b.TenKhuVuc.ToLower().Contains(tuKhoa))
            ).ToList();

            flpDanhSachBan.Controls.Clear();
            foreach (var ban in ketQua)
            {
                flpDanhSachBan.Controls.Add(TaoTheBan(ban));
            }

            btnTatCa.Text = $"Tất cả ({_danhSachBan.Count})";
            btnTang1.Text = $"Tầng 1 ({_danhSachBan.Count(x => x.TenKhuVuc == "Tầng 1")})";
            btnTang2.Text = $"Tầng 2 ({_danhSachBan.Count(x => x.TenKhuVuc == "Tầng 2")})";
            btnTang3.Text = $"Tầng 3 ({_danhSachBan.Count(x => x.TenKhuVuc == "Tầng 3")})";
        }

        private Panel TaoTheBan(BanModel ban)
        {
            Color mauTrangThai = Color.FromArgb(62, 168, 114);
            if (ban.TrangThai == "Có khách") mauTrangThai = Color.FromArgb(224, 92, 92);
            else if (ban.TrangThai == "Đã đặt") mauTrangThai = Color.FromArgb(52, 122, 226);

            Panel card = new Panel
            {
                Size = new Size(182, 96),
                Margin = new Padding(0, 0, 12, 12),
                BackColor = Color.White,
                Cursor = Cursors.Hand
            };

            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen vien = new Pen(Color.FromArgb(228, 216, 200), 1))
                {
                    e.Graphics.DrawRectangle(vien, 0, 0, card.Width - 1, card.Height - 1);
                }
                using (SolidBrush vachMau = new SolidBrush(mauTrangThai))
                {
                    e.Graphics.FillRectangle(vachMau, 0, 6, 4, card.Height - 12);
                }
            };

            Label lblTen = new Label
            {
                Text = ban.TenBan,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(74, 44, 24),
                Location = new Point(14, 12),
                Size = new Size(155, 22)
            };

            Label lblKV = new Label
            {
                Text = $"{ban.MaBan} • {ban.TenKhuVuc}",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(130, 115, 102),
                Location = new Point(14, 35),
                Size = new Size(155, 18)
            };

            Label lblTT = new Label
            {
                Text = $"● {ban.TrangThai}",
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = mauTrangThai,
                Location = new Point(14, 60),
                Size = new Size(155, 22)
            };

            EventHandler chonThe = (s, e) =>
            {
                _maBanDangChon = ban.MaBan;
                txtMaBan.Text = ban.MaBan;
                txtMaBan.Enabled = false;
                txtTenBan.Text = ban.TenBan;

                for (int i = 0; i < cboKhuVuc.Items.Count; i++)
                {
                    if (cboKhuVuc.Items[i] is KhuVucItem kv && kv.MaKhuVuc == ban.MaKhuVuc)
                    {
                        cboKhuVuc.SelectedIndex = i;
                        break;
                    }
                }

                for (int i = 0; i < cboTrangThai.Items.Count; i++)
                {
                    if (cboTrangThai.Items[i].ToString().Contains(ban.TrangThai))
                    {
                        cboTrangThai.SelectedIndex = i;
                        break;
                    }
                }
            };

            card.Click += chonThe;
            foreach (Control c in new Control[] { lblTen, lblKV, lblTT })
            {
                c.Click += chonThe;
                card.Controls.Add(c);
            }

            return card;
        }
    }
}