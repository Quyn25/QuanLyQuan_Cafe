using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace Login
{
    public partial class frm_ThucDon : Form
    {
        public frm_ThucDon()
        {
            InitializeComponent();
        }

        SqlConnection cnn;
        SqlCommand cmd;
        SqlDataReader dr;
        SqlDataAdapter da;
        DataTable dt;

        string chuoikn = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;User ID=sa;Password=sa;";

        void ketnoi()
        {
            if (cnn == null)
                cnn = new SqlConnection(chuoikn);
            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }

        void ngatketnoi()
        {
            if (cnn != null && cnn.State == ConnectionState.Open)
                cnn.Close();
        }

        private void frm_ThucDon_Shown(object sender, EventArgs e)
        {
            this.ActiveControl = txt_IDmon; // Hoặc txt_IDmon nếu bạn nhập mã tay
            txt_IDmon.Focus();
        }
        public static class TienIch
        {
            private static readonly CultureInfo Vn = new CultureInfo("vi-VN");

            // 1. Tự động định dạng tiền (5.000) khi gõ vào TextBox
            public static void DinhDangTienTextBox(Control txt)
            {
                if (txt == null || !LayGiaTriTien(txt.Text, out decimal soTien)) return;

                string ketQua = soTien.ToString("N0", Vn);
                if (txt.Text == ketQua) return;

                txt.Text = ketQua;

                if (txt is TextBox tb) tb.SelectionStart = ketQua.Length;
                else if (txt is Guna2TextBox gtb) gtb.SelectionStart = ketQua.Length;
            }

            // 2. Lấy số nguyên vẹn từ chuỗi có dấu chấm ("5.000" -> 5000)
            public static bool LayGiaTriTien(string text, out decimal giaTri)
            {
                string soSach = (text ?? "").Replace(".", "").Replace(",", "").Trim();
                return decimal.TryParse(soSach, out giaTri);
            }

            // 3. Định dạng cột tiền trên DataGridView (5.000 + căn phải)
            public static void DinhDangCotTien(DataGridView dgv, params string[] tenCot)
            {
                foreach (string col in tenCot)
                {
                    if (dgv.Columns[col] == null) continue;

                    dgv.Columns[col].DefaultCellStyle.Format = "N0";
                    dgv.Columns[col].DefaultCellStyle.FormatProvider = Vn;
                    dgv.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            }
        }

        private void frm_ThucDon_Load(object sender, EventArgs e)
        {
            cnn = new SqlConnection(chuoikn);
            LoadLoaiMon();
            LoadDuLieu();
            LamMoi();
        }

        // 1. Nạp danh mục Loại món 
        private void LoadLoaiMon()
        {
            try
            {
                string sql = "SELECT MaLoai, TenLoai FROM LoaiMon";
                da = new SqlDataAdapter(sql, cnn);
                DataTable dtLoai = new DataTable();
                da.Fill(dtLoai);

                cbo_Danhmuc.DisplayMember = "TenLoai";
                cbo_Danhmuc.ValueMember = "MaLoai";
                cbo_Danhmuc.DataSource = dtLoai;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại món: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. Hiển thị danh sách món lên DataGridView
        private void LoadDuLieu()
        {
            try
            {
                string sql = @"SELECT m.MaMon AS [Mã Món], 
                                      m.TenMon AS [Tên Món], 
                                      l.TenLoai AS [Danh Mục], 
                                      m.GiaBan AS [Giá Bán], 
                                      m.GiaNhap AS [Giá Nhập], 
                                      m.DVT AS [ĐVT], 
                                      m.SoLuongTon AS [Tồn Kho], 
                                      CASE WHEN m.TrangThai = 1 THEN N'Đang bán' ELSE N'Ngưng bán' END AS [Trạng Thái],
                                      m.MaLoai
                               FROM Mon m 
                               LEFT JOIN LoaiMon l ON m.MaLoai = l.MaLoai";

                da = new SqlDataAdapter(sql, cnn);
                dt = new DataTable();
                da.Fill(dt);
                dgv_ThucDon.DataSource = dt;

                if (dgv_ThucDon.Columns["MaLoai"] != null)
                    dgv_ThucDon.Columns["MaLoai"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Nút THÊM
        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_NameMon.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên món!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_NameMon.Focus();
                return;
            }

            if (!decimal.TryParse(txt_giaMon.Text.Trim(), out decimal giaBan) || !decimal.TryParse(txt_giaNhap.Text.Trim(), out decimal giaNhap))
            {
                MessageBox.Show("Giá bán và Giá nhập phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_SLton.Text.Trim(), out int slTon))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //hiện thông báo 
            DialogResult xacNhan = MessageBox.Show($"Bạn có chắc chắn muốn thêm món \"{txt_NameMon.Text.Trim()}\" vào thực đơn không?",
                                           "Xác nhận thêm", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.No) return;

            try
            {
                ketnoi();
                // Lưu ý: Nếu bảng Mon không tự tăng MaMon mà bạn nhập tay txt_IDmon thì thêm cột MaMon vào câu INSERT
                string sql = @"INSERT INTO Mon (MaMon, TenMon, MaLoai, GiaBan, GiaNhap, DVT, SoLuongTon, TrangThai) 
                               VALUES (@MaMon, @TenMon, @MaLoai, @GiaBan, @GiaNhap, @DVT, @SoLuongTon, @TrangThai)";

                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaMon", txt_IDmon.Text.Trim());
                cmd.Parameters.AddWithValue("@TenMon", txt_NameMon.Text.Trim());
                cmd.Parameters.AddWithValue("@MaLoai", cbo_Danhmuc.SelectedValue);
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                cmd.Parameters.AddWithValue("@DVT", string.IsNullOrWhiteSpace(cbo_DVtinh.Text) ? "Ly" : cbo_DVtinh.Text.Trim());
                cmd.Parameters.AddWithValue("@SoLuongTon", slTon);
                cmd.Parameters.AddWithValue("@TrangThai", cbo_TrangThai.Text == "Đang bán" ? 1 : 0);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm món mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDuLieu();
                LamMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm món: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ngatketnoi();
            }
        }

        // 4. Nút SỬA
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_IDmon.Text))
            {
                MessageBox.Show("Vui lòng chọn món cần sửa từ bảng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txt_giaMon.Text.Trim(), out decimal giaBan) || !decimal.TryParse(txt_giaNhap.Text.Trim(), out decimal giaNhap))
            {
                MessageBox.Show("Giá bán và Giá nhập phải là số hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txt_SLton.Text.Trim(), out int slTon))
            {
                MessageBox.Show("Số lượng tồn phải là số nguyên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            //hiện thông báo 
            DialogResult xacNhan = MessageBox.Show($"Bạn có chắc chắn muốn cập nhật thông tin cho món \"{txt_NameMon.Text.Trim()}\" không?",
                                           "Xác nhận sửa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (xacNhan == DialogResult.No) return;

            try
            {
                ketnoi();
                string sql = @"UPDATE Mon 
                               SET TenMon = @TenMon, 
                                   MaLoai = @MaLoai, 
                                   GiaBan = @GiaBan, 
                                   GiaNhap = @GiaNhap, 
                                   DVT = @DVT, 
                                   SoLuongTon = @SoLuongTon, 
                                   TrangThai = @TrangThai 
                               WHERE MaMon = @MaMon";

                cmd = new SqlCommand(sql, cnn);
                cmd.Parameters.AddWithValue("@MaMon", txt_IDmon.Text.Trim());
                cmd.Parameters.AddWithValue("@TenMon", txt_NameMon.Text.Trim());
                cmd.Parameters.AddWithValue("@MaLoai", cbo_Danhmuc.SelectedValue);
                cmd.Parameters.AddWithValue("@GiaBan", giaBan);
                cmd.Parameters.AddWithValue("@GiaNhap", giaNhap);
                cmd.Parameters.AddWithValue("@DVT", cbo_DVtinh.Text.Trim());
                cmd.Parameters.AddWithValue("@SoLuongTon", slTon);
                cmd.Parameters.AddWithValue("@TrangThai", cbo_TrangThai.Text == "Đang bán" ? 1 : 0);

                int rows = cmd.ExecuteNonQuery();
                if (rows > 0)
                {
                    MessageBox.Show("Cập nhật thông tin món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDuLieu();
                    LamMoi();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa dữ liệu: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ngatketnoi();
            }
        }

        // 5. Nút XÓA
        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_IDmon.Text))
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult hoi = MessageBox.Show($"Bạn có chắc chắn muốn xóa món {txt_NameMon.Text} không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (hoi == DialogResult.No) return;

            try
            {
                ketnoi();
                cmd = new SqlCommand("DELETE FROM Mon WHERE MaMon = @MaMon", cnn);
                cmd.Parameters.AddWithValue("@MaMon", txt_IDmon.Text.Trim());

                cmd.ExecuteNonQuery();
                MessageBox.Show("Xóa món thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDuLieu();
                LamMoi();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("Không thể xóa món này vì đã phát sinh trong hóa đơn! Hãy đổi Trạng thái thành 'Ngưng bán' rồi bấm Sửa.", "Cảnh báo ràng buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ngatketnoi();
            }
        }
        // 8. Nút LÀM MỚI
                private void btn_lamMoi_Click(object sender, EventArgs e)
                {
                    LamMoi();
                    MessageBox.Show("Đã làm mới toàn bộ ô nhập liệu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                private void LamMoi()
                {
                    txt_IDmon.Clear();
                    txt_IDmon.Enabled = true;
                    txt_NameMon.Clear();
                    txt_giaMon.Text = "";
                    txt_giaNhap.Text = "";
                    txt_SLton.Text = "";

                    if (cbo_Danhmuc.Items.Count > 0) cbo_Danhmuc.SelectedIndex = 0;
                    if (cbo_DVtinh.Items.Count > 0) cbo_DVtinh.SelectedIndex = 0;
                    if (cbo_TrangThai.Items.Count > 0) cbo_TrangThai.SelectedIndex = 0;

                    txt_IDmon.Focus();
                }
        
        // 6. Click dòng trên bảng đổ ngược lên các ô nhập liệu
        private void dgv_ThucDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_ThucDon.Rows[e.RowIndex];
                txt_IDmon.Text = row.Cells["Mã Món"].Value?.ToString();
                txt_NameMon.Text = row.Cells["Tên Món"].Value?.ToString();
                txt_giaMon.Text = row.Cells["Giá Bán"].Value?.ToString();
                txt_giaNhap.Text = row.Cells["Giá Nhập"].Value?.ToString();
                cbo_DVtinh.Text = row.Cells["ĐVT"].Value?.ToString();
                txt_SLton.Text = row.Cells["Tồn Kho"].Value?.ToString();
                cbo_TrangThai.Text = row.Cells["Trạng Thái"].Value?.ToString();

                if (row.Cells["MaLoai"].Value != null && row.Cells["MaLoai"].Value != DBNull.Value)
                {
                    cbo_Danhmuc.SelectedValue = row.Cells["MaLoai"].Value;
                }

                txt_IDmon.Enabled = false; // Khóa mã món khi đang chọn để sửa
            }
        }

        // 7. Tìm kiếm nhanh theo Tên món hoặc Mã món
        private void txt_Search_TextChanged(object sender, EventArgs e)
        {
            if (dt == null) return;

            string tuKhoa = txt_Search.Text.Trim().Replace("'", "''");

            // Nếu ô tìm kiếm trống thì hiển thị lại toàn bộ danh sách
            if (string.IsNullOrEmpty(tuKhoa))
            {
                dt.DefaultView.RowFilter = "";
                return;
            }

            // Nếu người dùng gõ SỐ: chỉ tìm các món có Giá Bán đúng bằng hoặc chứa chuỗi số đó
            if (decimal.TryParse(tuKhoa, out decimal giaTimKiem))
            {
                dt.DefaultView.RowFilter = $"[Giá Bán] = {giaTimKiem} OR Convert([Giá Bán], 'System.String') LIKE '%{tuKhoa}%'";
                dt.DefaultView.Sort = "[Giá Bán] ASC";
            }
            else
            {
                // Nếu người dùng gõ CHỮ: tìm theo Tên Món, Mã Món hoặc Danh Mục
                dt.DefaultView.RowFilter = $"[Tên Món] LIKE '%{tuKhoa}%' OR [Mã Món] LIKE '%{tuKhoa}%' OR [Danh Mục] LIKE '%{tuKhoa}%'";
                dt.DefaultView.Sort = "[Mã Món] ASC";
            }
        }

        

        

        private void pnl_ThongTin_Paint(object sender, PaintEventArgs e) { }
        private void cbo_Danhmuc_SelectedIndexChanged(object sender, EventArgs e) { }
        private void pnl_danhsach_Paint(object sender, PaintEventArgs e) { }

        private void frm_ThucDon_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                // Ngăn tiếng kêu "bíp" mặc định của Windows khi nhấn Enter trong TextBox
                e.SuppressKeyPress = true;

                // Di chuyển con trỏ tới control tiếp theo theo đúng thứ tự TabIndex đã xếp
                this.SelectNextControl((Control)sender, true, true, true, true);
            }
        }

        private void txt_giaMon_TextChanged(object sender, EventArgs e)
        {

        }
    }
}