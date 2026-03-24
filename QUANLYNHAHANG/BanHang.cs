using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QUANLYNHAHANG
{
    internal class BanHang
    {
        SqlConnection con = new SqlConnection();

        void KetNoi()
        {
            con.ConnectionString = @"Data source=.\MSSQLSERVER1
            ;Initial Catalog=QLNH;integrated Security=True";

            if (con.State == ConnectionState.Closed)
            {
                con.Open(); 
            }
        }


        void DongKetNoi()
        {
            con.Close();
        }

        public BanHang()
        {
            KetNoi();
        }

        public DataTable LayDanhSachBan(int? trangThai = null)
        {
            SqlCommand cmd = new SqlCommand("sp_LayDanhSachBan", con);
            cmd.CommandType = CommandType.StoredProcedure;

            if (trangThai != null)
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
            else
                cmd.Parameters.AddWithValue("@TrangThai", DBNull.Value);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return dt;
        }


        public bool DoiTrangThaiBan(string maBan, int trangThai)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_DoiTrangThaiBan", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaBan", maBan);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }


        public bool ChuyenBan(string banCu, string banMoi)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_ChuyenBan", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BanCu", banCu);
                cmd.Parameters.AddWithValue("@BanMoi", banMoi);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ==============================
        // 8. Gộp bàn
        // ==============================
        public bool GopBan(string banChinh, string banPhu)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_GopBan", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BanChinh", banChinh);
                cmd.Parameters.AddWithValue("@BanPhu", banPhu);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        // ==============================
        // 9. Tách bàn
        // ==============================
        public bool TachBan(string banCu, string banMoi, string maMon, int soLuong)
        {
            try
            {
                SqlCommand cmd = new SqlCommand("sp_TachBan", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BanCu", banCu);
                cmd.Parameters.AddWithValue("@BanMoi", banMoi);
                cmd.Parameters.AddWithValue("@MaMon", maMon);
                cmd.Parameters.AddWithValue("@SoLuong", soLuong);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }


    }
}
