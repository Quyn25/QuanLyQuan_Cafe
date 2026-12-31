using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyQuanCafe
{
    public class KNoi
    {
        // Chỉ cần sửa chuỗi kết nối tại ĐÚNG 1 DÒNG này khi đổi máy hoặc đổi Database
        public static string chuoikn = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;User ID=sa;Password=sa;";
        // Nếu dùng quyền Windows thì đổi thành:
        // public static string chuoikn = @"Data Source=DESKTOP-CCJ96GN\SQLEXPRESS;Initial Catalog=QL_QuanCafe;Integrated Security=True;";

        public SqlConnection cnn;
        public SqlCommand cmd;
        public SqlDataReader dr;

        // Mở kết nối (dùng cho mô hình kết nối / SqlDataReader)
        public void ketnoi()
        {
            if (cnn == null)
                cnn = new SqlConnection(chuoikn);

            if (cnn.State == ConnectionState.Closed)
                cnn.Open();
        }

        // Ngắt kết nối (đóng dr trước rồi mới đóng cnn)[cite: 7]
        public void ngatketnoi()
        {
            if (dr != null)
            {
                if (!dr.IsClosed)
                    dr.Close();
                dr.Dispose();
                dr = null;
            }

            if (cnn != null && cnn.State == ConnectionState.Open)
                cnn.Close();
        }

        // 1. Dùng cho SELECT (trả về SqlDataReader; nhớ gọi db.ngatketnoi() trong finally ở Form)[cite: 7]
        public SqlDataReader DocDuLieu(string sql, params SqlParameter[] ps)
        {
            if (dr != null && !dr.IsClosed)
                dr.Close();

            ketnoi();
            cmd = new SqlCommand(sql, cnn);
            if (ps != null && ps.Length > 0)
                cmd.Parameters.AddRange(ps);

            dr = cmd.ExecuteReader();
            return dr;
        }

        // 2. Dùng cho INSERT, UPDATE, DELETE (tự mở và đóng kết nối bằng using)
        public static int ThucThi(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(chuoikn))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.CommandType = CommandType.Text;
                if (ps != null && ps.Length > 0)
                    command.Parameters.AddRange(ps);

                conn.Open();
                return command.ExecuteNonQuery();
            }
        }

        // 3. Dùng khi lấy 1 giá trị duy nhất (COUNT, SUM, kiểm tra đăng nhập...)[cite: 7, 9]
        public static object LayGiaTri(string sql, params SqlParameter[] ps)
        {
            using (SqlConnection conn = new SqlConnection(chuoikn))
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.CommandType = CommandType.Text;
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        // 4. Dùng cho DataGridView / ComboBox (SqlDataAdapter tự mở và đóng kết nối)[cite: 9]
        public static DataTable LayDuLieu(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(chuoikn))
            using (SqlCommand command = new SqlCommand(sql, conn))
            {
                command.CommandType = CommandType.Text;
                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);

                using (SqlDataAdapter da = new SqlDataAdapter(command))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }
    }
}