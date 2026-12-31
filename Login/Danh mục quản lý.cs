using Login;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{
    public partial class DanhMucQuanLy : Form
    {
        KNoi db = new KNoi();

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

        private class LoaiMonItem
        {
            public string MaLoai { get; set; }
            public string TenLoai { get; set; }
        }

        private class MonItem
        {
            public string MaMon { get; set; }
            public string TenMon { get; set; }
            public decimal GiaBan { get; set; }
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

        private void capNhatTrangThaiBanSQL(string maBan, bool coKhach)
        {
            try
            {
                string trangThai = coKhach ? "Có khách" : "Trống";
                string sql = "UPDATE Ban SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
                KNoi.ThucThi(sql,
                    new SqlParameter("@TrangThai", trangThai),
                    new SqlParameter("@MaBan", maBan));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật trạng thái bàn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadBanTuSQL()
        {
            dsBan.Clear();

            try
            {
                string sql = "SELECT MaBan, TenBan, TrangThai FROM Ban ORDER BY MaBan";
                SqlDataReader dr = db.DocDuLieu(sql);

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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách bàn từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.ngatketnoi();
            }
        }

        private void LoadLoaiMonTuSQL()
        {
            List<LoaiMonItem> dsLoai = new List<LoaiMonItem>();

            try
            {
                string sql = "SELECT MaLoai, TenLoai FROM LoaiMon ORDER BY MaLoai";
                SqlDataReader dr = db.DocDuLieu(sql);

                while (dr.Read())
                {
                    dsLoai.Add(new LoaiMonItem
                    {
                        MaLoai = dr["MaLoai"].ToString(),
                        TenLoai = dr["TenLoai"].ToString()
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại món từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.ngatketnoi();
            }

            cbDanhMuc.SelectedIndexChanged -= cbDanhMuc_SelectedIndexChanged;
            cbDanhMuc.DataSource = null;
            cbDanhMuc.DisplayMember = "TenLoai";
            cbDanhMuc.ValueMember = "MaLoai";
            cbDanhMuc.DataSource = dsLoai;

            if (dsLoai.Count > 0)
            {
                cbDanhMuc.SelectedIndex = 0;
                LoadMonTheoLoaiSQL(dsLoai[0].MaLoai);
            }
            else
            {
                cbMon.DataSource = null;
            }

            cbDanhMuc.SelectedIndexChanged += cbDanhMuc_SelectedIndexChanged;
        }

        private void LoadMonTheoLoaiSQL(string maLoai)
        {
            if (string.IsNullOrWhiteSpace(maLoai))
            {
                cbMon.DataSource = null;
                return;
            }

            List<MonItem> dsMon = new List<MonItem>();

            try
            {
                string sql = @"SELECT MaMon, TenMon, GiaBan
                               FROM Mon
                               WHERE MaLoai = @MaLoai AND (TrangThai = 1 OR TrangThai IS NULL)
                               ORDER BY TenMon";
                SqlDataReader dr = db.DocDuLieu(sql, new SqlParameter("@MaLoai", maLoai));

                while (dr.Read())
                {
                    dsMon.Add(new MonItem
                    {
                        MaMon = dr["MaMon"].ToString(),
                        TenMon = dr["TenMon"].ToString(),
                        GiaBan = dr["GiaBan"] != DBNull.Value ? Convert.ToDecimal(dr["GiaBan"]) : 0m
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải món từ SQL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                db.ngatketnoi();
            }

            cbMon.DataSource = null;
            cbMon.DisplayMember = "TenMon";
            cbMon.ValueMember = "MaMon";
            cbMon.DataSource = dsMon;
        }

        private void cbDanhMuc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbDanhMuc.SelectedItem is LoaiMonItem loai)
            {
                LoadMonTheoLoaiSQL(loai.MaLoai);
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
            if (banDangChon == null || !(cbMon.SelectedItem is MonItem mon)) return;

            int soLuong = (int)nmSoLuong.Value;
            if (soLuong <= 0) return;

            var monTonTai = banDangChon.MonDaGoi.FirstOrDefault(x => x.MaMon == mon.MaMon);
            if (monTonTai != null)
            {
                monTonTai.SoLuong += soLuong;
            }
            else
            {
                banDangChon.MonDaGoi.Add(new ChiTietMon
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    SoLuong = soLuong,
                    DonGia = mon.GiaBan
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

            if (!banDangChon.CoNguoi)
            {
                MessageBox.Show("Bàn đang chọn không có khách.");
                return;
            }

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

        // Các hàm rỗng bên dưới giữ nguyên để tránh lỗi Designer (CS1061)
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