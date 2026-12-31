using System;
using System.Data;
using System.Data.SqlClient;

namespace Login
{
    public class Ketnoi
    {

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

        // 1. Dùng cho SELECT (trả về SqlDataReader để đọc bằng while (dr.Read()))
        // Lưu ý: nhớ gọi db.ngatketnoi() trong finally ở Form sau khi đọc xong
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

        // 2. Dùng cho INSERT, UPDATE, DELETE (trả về số dòng bị ảnh hưởng)
        public int ThucThi(string sql, params SqlParameter[] ps)
        {
            try
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();

                ketnoi();
                cmd = new SqlCommand(sql, cnn);
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);

                return cmd.ExecuteNonQuery();
            }
            finally
            {
                ngatketnoi();
            }
        }

        // 3. Dùng khi lấy 1 giá trị duy nhất (COUNT, SUM, kiểm tra đăng nhập...)
        public object LayGiaTri(string sql, params SqlParameter[] ps)
        {
            try
            {
                if (dr != null && !dr.IsClosed)
                    dr.Close();

                ketnoi();
                cmd = new SqlCommand(sql, cnn);
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);

                return cmd.ExecuteScalar();
            }
            finally
            {
                ngatketnoi();
            }
        }
    }
}