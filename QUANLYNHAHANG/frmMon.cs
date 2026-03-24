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

namespace QUANLYNHAHANG
{
    public partial class frmMon : Form
    {
        string connectionString = @"Data source=.\MSSQLSERVER1;Initial Catalog=QLNH;Integrated Security=True";
        DataTable gioHang = new DataTable();
        DataTable dtHienThi = new DataTable();
        string maBan;
        string maHoaDon;

        public frmMon(string maBan, string maHoaDon)
        {
            InitializeComponent();
            this.maBan = maBan;
            this.maHoaDon = maHoaDon;
        }
        public frmMon()
        {
            InitializeComponent();
        }

        private void frmMon_Load(object sender, EventArgs e)
        {
            TaoGioHang();        // 🔥 trước
            TaoBangHienThi();    // 🔥 sau
            LoadMon("DMKV");
            LoadHoaDon();
        }

        void LoadMon(string maDanhMuc)
        {
            flpMon.Controls.Clear();

            // 🔥 setup layout 3 cột
            flpMon.WrapContents = true;
            flpMon.AutoScroll = true;

            int panelWidth = (flpMon.Width / 3) - 15; // chia 3 cột

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_LayMonTheoDanhMuc", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaDanhMuc", maDanhMuc);

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    // ===== PANEL (TO HƠN) =====
                    Panel pnl = new Panel();
                    pnl.Width = panelWidth;
                    pnl.Height = 200;
                    pnl.Margin = new Padding(5);
                    pnl.BackColor = Color.White;
                    pnl.BorderStyle = BorderStyle.FixedSingle;

                    // ===== IMAGE (TO HƠN) =====
                    PictureBox pic = new PictureBox();
                    pic.Width = pnl.Width - 10;
                    pic.Height = 110;
                    pic.Top = 5;
                    pic.Left = 5;
                    pic.SizeMode = PictureBoxSizeMode.Zoom;

                    string imgPath = rd["HinhAnh"].ToString();

                    try
                    {
                        if (!string.IsNullOrEmpty(imgPath) && System.IO.File.Exists(imgPath))
                            pic.Image = Image.FromFile(imgPath);
                        else
                            pic.Image = null;
                    }
                    catch
                    {
                        pic.Image = null;
                    }

                    // ===== LABEL =====
                    Label lbl = new Label();
                    lbl.Width = pnl.Width - 10;
                    lbl.Height = 70;
                    lbl.Top = 120;
                    lbl.Left = 5;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                    lbl.Text = rd["TenMon"].ToString() + "\n" +
                               Convert.ToDecimal(rd["GiaBan"]).ToString("N0") + "đ";

                    string maMon = rd["MaMon"].ToString();

                    // ===== TAG =====
                    pnl.Tag = maMon;
                    pic.Tag = maMon;
                    lbl.Tag = maMon;

                    // ===== CLICK =====
                    pnl.Click += BtnMon_Click;
                    pic.Click += BtnMon_Click;
                    lbl.Click += BtnMon_Click;

                    // ===== HOVER EFFECT =====
                    pnl.MouseEnter += (s, e) =>
                    {
                        pnl.BackColor = Color.FromArgb(200, 230, 255);
                        pnl.Cursor = Cursors.Hand;
                    };

                    pnl.MouseLeave += (s, e) =>
                    {
                        pnl.BackColor = Color.White;
                    };

                    pnl.Controls.Add(pic);
                    pnl.Controls.Add(lbl);

                    flpMon.Controls.Add(pnl);
                }
            }
        }


        private void BtnMon_Click(object sender, EventArgs e)
        {
            string maMon = ((Control)sender).Tag.ToString();

            string tenMon = "";
            decimal gia = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_LayThongTinMon", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaMon", maMon);

                SqlDataReader rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    tenMon = rd["TenMon"].ToString();
                    gia = Convert.ToDecimal(rd["GiaBan"]);
                }
            }

            DataRow row = gioHang.AsEnumerable()
                .FirstOrDefault(r => r["MaMon"].ToString() == maMon);

            if (row != null)
            {
                row["SoLuong"] = Convert.ToInt32(row["SoLuong"]) + 1;
            }
            else
            {
                gioHang.Rows.Add(maMon, tenMon, 1, gia);
            }

            LoadHoaDon();
           
        }

        // =====================================================
        // LOAD HÓA ĐƠN
        // =====================================================
        void LoadHoaDon()
        {
            dtHienThi.Clear();

            decimal tong = 0;

            // ===== 1. LOAD DB =====
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_LayChiTietHoaDon", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    decimal thanhTien = Convert.ToDecimal(rd["ThanhTien"]);

                    dtHienThi.Rows.Add(
                        rd["MaMon"],
                        rd["TenMon"],
                        rd["SoLuong"],
                        rd["DonGia"],
                        thanhTien,
                        "OLD" // đã order
                    );

                    tong += thanhTien;
                }
            }

            // ===== 2. LOAD GIỎ HÀNG =====
            foreach (DataRow row in gioHang.Rows)
            {
                decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);

                dtHienThi.Rows.Add(
                    row["MaMon"],
                    row["TenMon"],
                    row["SoLuong"],
                    row["DonGia"],
                    thanhTien,
                    "NEW" // chưa order
                );

                tong += thanhTien;
            }

            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + "đ";
        }

        private void btnComMi_Click(object sender, EventArgs e)
        {
            LoadMon("DMCM");
        }

        private void btnMonChinh_Click(object sender, EventArgs e)
        {
            LoadMon("DMMC");
        }

        private void btnLau_Click(object sender, EventArgs e)
        {
            LoadMon("DMML");
        }

        private void btnTrangMieng_Click(object sender, EventArgs e)
        {
            LoadMon("DMTM");
        }

        private void btnDoUong_Click(object sender, EventArgs e)
        {
            LoadMon("DMDU");
        }

        private void btnKhaiVi_Click(object sender, EventArgs e)
        {
            LoadMon("DMKV");
        }


        void TaoGioHang()
        {
            gioHang.Columns.Clear();

            gioHang.Columns.Add("MaMon");
            gioHang.Columns.Add("TenMon");
            gioHang.Columns.Add("SoLuong", typeof(int));
            gioHang.Columns.Add("DonGia", typeof(decimal));
            gioHang.Columns.Add("ThanhTien", typeof(decimal), "SoLuong * DonGia");

        }


        void CapNhatTongTien()
        {
            decimal tong = 0;

            foreach (DataRow row in gioHang.Rows)
            {
                tong += Convert.ToDecimal(row["ThanhTien"]);
            }

            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + "đ";
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (gioHang.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có món!");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                foreach (DataRow row in gioHang.Rows)
                {
                    SqlCommand cmd = new SqlCommand("sp_ThemMonVaoHoaDon", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                    cmd.Parameters.AddWithValue("@MaMon", row["MaMon"]);
                    cmd.Parameters.AddWithValue("@SoLuong", row["SoLuong"]);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Order thành công!");

            gioHang.Clear(); // 🔥 reset giỏ
            LoadHoaDon();    // 🔥 load lại (sẽ thành OLD)
        }


        void TaoBangHienThi()
        {
            dtHienThi.Columns.Clear(); // 🔥 tránh bị add trùng

            dtHienThi.Columns.Add("MaMon");
            dtHienThi.Columns.Add("TenMon");
            dtHienThi.Columns.Add("SoLuong", typeof(int));
            dtHienThi.Columns.Add("DonGia", typeof(decimal));
            dtHienThi.Columns.Add("ThanhTien", typeof(decimal));
            dtHienThi.Columns.Add("TrangThai"); // 🔥 BẮT BUỘC PHẢI CÓ

            dgvHoaDon.DataSource = dtHienThi;
        }

        private void dgvHoaDon_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (dgvHoaDon.Rows[e.RowIndex].Cells["TrangThai"].Value == null)
                return;

            string trangThai = dgvHoaDon.Rows[e.RowIndex].Cells["TrangThai"].Value.ToString();

            if (trangThai == "NEW")
            {
                dgvHoaDon.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.LightYellow;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow == null)
            {
                MessageBox.Show("Chọn món cần xóa!");
                return;
            }

            string maMon = dgvHoaDon.CurrentRow.Cells["MaMon"].Value.ToString();
            string trangThai = dgvHoaDon.CurrentRow.Cells["TrangThai"].Value.ToString();

            // ===== CHƯA ORDER =====
            if (trangThai == "NEW")
            {
                DataRow row = gioHang.AsEnumerable()
                    .FirstOrDefault(r => r["MaMon"].ToString() == maMon);

                if (row != null)
                {
                    int soLuong = Convert.ToInt32(row["SoLuong"]);

                    if (soLuong > 1)
                        row["SoLuong"] = soLuong - 1;
                    else
                        gioHang.Rows.Remove(row);
                }

                LoadHoaDon();
                return;
            }

            // ===== ĐÃ ORDER =====
            if (trangThai == "OLD")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_XoaMonKhoiHoaDon", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                    cmd.Parameters.AddWithValue("@MaMon", maMon);

                    cmd.ExecuteNonQuery();
                }

                LoadHoaDon(); 
            }
        }

        private void btnKVBan_Click(object sender, EventArgs e)
        {
            this.Close();
            
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(maHoaDon))
            {
                MessageBox.Show("Chưa có hóa đơn!");
                return;
            }

            frmThanhToan f = new frmThanhToan(maHoaDon);
            f.ShowDialog();

            this.Close(); // quay về frmBanHang
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btnResetBan_Click(object sender, EventArgs e)
        {

        }
    }
}
