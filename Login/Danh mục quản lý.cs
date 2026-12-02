using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyQuanCafe
{

    public partial class DanhMucQuanLy : Form
    {
        // Dữ liệu giả lập nhanh để test giao diện trước khi nối SQL
        private class BanInfo
        {
            public int Id { get; set; }
            public string TenBan { get; set; }
            public bool CoNguoi { get; set; }
            public List<ChiTietMon> MonDaGoi { get; set; } = new List<ChiTietMon>();
        }

        private class ChiTietMon
        {
            public string TenMon { get; set; }
            public int SoLuong { get; set; }
            public decimal DonGia { get; set; }
            public decimal ThanhTien => SoLuong * DonGia;
        }

        private readonly Color MauBanTrong = Color.FromArgb(238, 220, 198);
        private readonly Color MauBanCoNguoi = Color.FromArgb(111, 69, 38);

        private List<BanInfo> dsBan = new List<BanInfo>();
        private BanInfo banDangChon;

        private void DanhMucQuanLy_Load(object sender, EventArgs e)
        {
            KhoiTaoDuLieuMau();
            LoadDanhMucVaMon();
            VeSoDoBan();
            LoadBanDich();

            if (dsBan.Count > 0)
            {
                ChonBan(dsBan[0]);
            }
        }

        private void KhoiTaoDuLieuMau()
        {
            dsBan.Clear();
            for (int i = 0; i < 16; i++)
            {
                dsBan.Add(new BanInfo
                {
                    Id = i,
                    TenBan = $"Bàn {i}",
                    CoNguoi = false
                });
            }

            // Ví dụ bàn 4 có khách sẵn
            dsBan[4].CoNguoi = true;
            dsBan[4].MonDaGoi.Add(new ChiTietMon
            {
                TenMon = "Cà phê đen",
                SoLuong = 2,
                DonGia = 25000
            });
        }

        private void LoadDanhMucVaMon()
        {
            var menuTheoDanhMuc = new Dictionary<string, Dictionary<string, decimal>>
            {
                ["Cà phê"] = new Dictionary<string, decimal>
                {
                    ["Cà phê đen"] = 25000,
                    ["Cà phê sữa"] = 30000,
                    ["Bạc xỉu"] = 35000
                },
                ["Trà"] = new Dictionary<string, decimal>
                {
                    ["Trà đào cam sả"] = 40000,
                    ["Trà vải"] = 38000
                }
            };

            cbDanhMuc.DataSource = new BindingSource(menuTheoDanhMuc.Keys.ToList(), null);
            cbDanhMuc.SelectedIndexChanged += (s, ev) =>
            {
                string dm = cbDanhMuc.SelectedItem?.ToString();
                if (!string.IsNullOrEmpty(dm) && menuTheoDanhMuc.ContainsKey(dm))
                {
                    cbMon.DataSource = new BindingSource(menuTheoDanhMuc[dm].Keys.ToList(), null);
                    cbMon.Tag = menuTheoDanhMuc[dm];
                }
            };

            if (cbDanhMuc.Items.Count > 0)
            {
                string dmDau = cbDanhMuc.Items[0].ToString();
                cbMon.DataSource = new BindingSource(menuTheoDanhMuc[dmDau].Keys.ToList(), null);
                cbMon.Tag = menuTheoDanhMuc[dmDau];
            }
        }

        private void VeSoDoBan()
        {
            flpBan.Controls.Clear();

            foreach (var ban in dsBan)
            {
                Button btn = new Button
                {
                    Width = 88,
                    Height = 76,
                    Margin = new Padding(6),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Text = $"{ban.TenBan}\n{(ban.CoNguoi ? "Có người" : "Trống")}",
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
                    btn.ForeColor = Color.FromArgb(62, 39, 23);
                }

                btn.Click += (s, ev) =>
                {
                    var clickedBan = (s as Button)?.Tag as BanInfo;
                    if (clickedBan != null) ChonBan(clickedBan);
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

            string tenMon = cbMon.SelectedItem.ToString();
            int soLuong = (int)nmSoLuong.Value;
            var bangGia = cbMon.Tag as Dictionary<string, decimal>;
            decimal donGia = (bangGia != null && bangGia.ContainsKey(tenMon)) ? bangGia[tenMon] : 0;

            var monTonTai = banDangChon.MonDaGoi.FirstOrDefault(x => x.TenMon == tenMon);
            if (monTonTai != null)
            {
                monTonTai.SoLuong += soLuong;
            }
            else
            {
                banDangChon.MonDaGoi.Add(new ChiTietMon
                {
                    TenMon = tenMon,
                    SoLuong = soLuong,
                    DonGia = donGia
                });
            }

            banDangChon.CoNguoi = banDangChon.MonDaGoi.Count > 0;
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

                VeSoDoBan();
                HienThiHoaDon();
            }
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            var banDich = cbBanDich.SelectedItem as BanInfo;
            if (banDangChon == null || banDich == null || banDangChon.Id == banDich.Id) return;

            if (!banDangChon.CoNguoi)
            {
                MessageBox.Show("Bàn đang chọn không có khách.");
                return;
            }

            banDich.MonDaGoi = banDangChon.MonDaGoi.ToList();
            banDich.CoNguoi = true;

            banDangChon.MonDaGoi = new List<ChiTietMon>();
            banDangChon.CoNguoi = false;

            ChonBan(banDich);
            VeSoDoBan();
        }

        private void btnGopBan_Click(object sender, EventArgs e)
        {
            var banDich = cbBanDich.SelectedItem as BanInfo;
            if (banDangChon == null || banDich == null || banDangChon.Id == banDich.Id) return;

            foreach (var mon in banDangChon.MonDaGoi)
            {
                var trung = banDich.MonDaGoi.FirstOrDefault(x => x.TenMon == mon.TenMon);
                if (trung != null)
                    trung.SoLuong += mon.SoLuong;
                else
                    banDich.MonDaGoi.Add(new ChiTietMon
                    {
                        TenMon = mon.TenMon,
                        SoLuong = mon.SoLuong,
                        DonGia = mon.DonGia
                    });
            }

            banDich.CoNguoi = banDich.MonDaGoi.Count > 0;
            banDangChon.MonDaGoi.Clear();
            banDangChon.CoNguoi = false;

            ChonBan(banDich);
            VeSoDoBan();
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
    }
}