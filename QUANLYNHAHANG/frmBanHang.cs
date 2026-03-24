using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYNHAHANG
{
    public partial class frmBanHang : Form
    {
        public frmBanHang()
        {
            InitializeComponent();
        }

          string connectionString = @"Server=.\MSSQLSERVER1;Database=QLNH;Trusted_Connection=True";
       
        string maBanNguon = "";
        string maBanDich = "";
        string maBanDangChon;

        bool dangChuyenBan = false;
        bool dangGopBan = false;
        bool dangTachBan = false;

       

        // ============================================================
        // ====== LOAD DANH SÁCH BÀN ======
        // ============================================================

        List<(string MaBan, string TenBan, int SoCho, int TrangThai)> GetBan()
        {
            var ds = new List<(string, string, int, int)>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_GetBan", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    ds.Add((
                        rd["MaBan"].ToString(),
                        rd["TenBan"].ToString(),
                        Convert.ToInt32(rd["SoChoNgoi"]),
                        Convert.ToInt32(rd["TrangThai"])
                    ));
                }
            }

            return ds;
        }

        HashSet<string> LayBanDangCoHoaDon()
        {
            HashSet<string> ds = new HashSet<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_GetBanDangCoHoaDon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataReader rd = cmd.ExecuteReader();

                while (rd.Read())
                {
                    ds.Add(rd["MaBan"].ToString());
                }
            }

            return ds;
        }

        // ============================================================
        // ====== UI ======
        // ============================================================

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            using (LinearGradientBrush brush = new LinearGradientBrush(
                this.ClientRectangle,
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(44, 62, 80),
                90F))
            {
                e.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }

        void BoGocButton(Button btn)
        {
            GraphicsPath path = new GraphicsPath();
            int r = 20;

            path.AddArc(0, 0, r, r, 180, 90);
            path.AddArc(btn.Width - r, 0, r, r, 270, 90);
            path.AddArc(btn.Width - r, btn.Height - r, r, r, 0, 90);
            path.AddArc(0, btn.Height - r, r, r, 90, 90);

            btn.Region = new Region(path);
        }

        void VeShadow(Button btn)
        {
            btn.Paint += (s, e) =>
            {
                Rectangle rect = new Rectangle(3, 3, btn.Width - 6, btn.Height - 6);

                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = 20;

                    path.AddArc(rect.X, rect.Y, r, r, 180, 90);
                    path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
                    path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
                    path.CloseFigure();

                    using (Pen pen = new Pen(Color.FromArgb(40, 0, 0, 0), 3))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            };
        }

        // ============================================================
        // ====== LOAD BÀN ======
        // ============================================================

        void LoadBan(string khu)
        {
            var dsBan = GetBan();
            var banDangOrder = LayBanDangCoHoaDon();

            // ===== LỌC KHU =====
            if (khu == "A")
                dsBan = dsBan.Where(x => x.MaBan.StartsWith("BA")).ToList();
            else if (khu == "B")
                dsBan = dsBan.Where(x => x.MaBan.StartsWith("BB")).ToList();
            else
                dsBan = dsBan.Where(x => x.MaBan.StartsWith("BV")).ToList();

            // ===== SẮP XẾP =====
            dsBan = dsBan.OrderBy(x =>
            {
                string so = new string(x.MaBan.SkipWhile(c => !char.IsDigit(c)).ToArray());
                return int.Parse(so);
            }).ToList();

            flpBan.Controls.Clear();

            // ===== CONFIG 4 CỘT =====
            int soCot = 4;
            int margin = 10;

            int panelWidth = flpBan.ClientSize.Width;

            int btnWidth = (panelWidth / soCot) - (margin * 2);
            int btnHeight = 200;

            foreach (var ban in dsBan)
            {
                Button btn = new Button();

                btn.Width = btnWidth;
                btn.Height = btnHeight;
                btn.Margin = new Padding(margin);

                btn.Tag = ban.MaBan;

                // ===== TEXT HIỂN THỊ =====
                btn.Text = $"🍽 {ban.TenBan}\n({ban.MaBan})\n{ban.SoCho} chỗ";

                btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                btn.TextAlign = ContentAlignment.MiddleCenter;

                // ===== MÀU TRẠNG THÁI =====
                if (banDangOrder.Contains(ban.MaBan))
                    btn.BackColor = Color.FromArgb(241, 196, 15); // vàng
                else if (ban.TrangThai == 0)
                    btn.BackColor = Color.FromArgb(46, 204, 113); // xanh
                else
                    btn.BackColor = Color.Gray;

                btn.ForeColor = Color.White;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                btn.Click += BtnBan_Click;

                // ===== BO GÓC + SHADOW =====
                BoGocButton(btn);
                VeShadow(btn);

                flpBan.Controls.Add(btn);
            }
        }

        // ============================================================
        // ====== CLICK BÀN ======
        // ============================================================

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string maBan = btn.Tag.ToString();

            // ===== CHUYỂN BÀN =====
            if (dangChuyenBan)
            {
                if (maBanNguon == "")
                {
                    maBanNguon = maBan;
                    MessageBox.Show("Chọn bàn đích");
                    return;
                }

                maBanDich = maBan;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_ChuyenBan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BanCu", maBanNguon);
                    cmd.Parameters.AddWithValue("@BanMoi", maBanDich);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Chuyển bàn thành công");
                ResetTrangThai();
                return;
            }

            // ===== GỘP BÀN =====
            if (dangGopBan)
            {
                if (maBanNguon == "")
                {
                    maBanNguon = maBan;
                    MessageBox.Show("Chọn bàn thứ 2");
                    return;
                }

                maBanDich = maBan;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_GopBan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BanChinh", maBanNguon);
                    cmd.Parameters.AddWithValue("@BanPhu", maBanDich);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Gộp bàn thành công");
                ResetTrangThai();
                return;
            }

            // ===== TÁCH BÀN =====
            if (dangTachBan)
            {
                if (maBanNguon == "")
                {
                    maBanNguon = maBan;
                    MessageBox.Show("Chọn bàn mới để tách");
                    return;
                }

                maBanDich = maBan;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("sp_TachBan", conn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@BanCu", maBanNguon);
                    cmd.Parameters.AddWithValue("@BanMoi", maBanDich);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Tách bàn thành công");
                ResetTrangThai();
                return;
            }

            // ===== MỞ FORM MÓN =====
            maBanDangChon = maBan;
            string maHoaDon = null;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_LayHoaDonTheoBan", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaBan", maBanDangChon);

                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    maHoaDon = result.ToString();
                }
                else
                {
                    SqlCommand cmd2 = new SqlCommand("sp_TaoHoaDon", conn);
                    cmd2.CommandType = CommandType.StoredProcedure;

                    cmd2.Parameters.AddWithValue("@MaBan", maBanDangChon);
                    cmd2.Parameters.AddWithValue("@MaNhanVien", "NVNV1");

                    maHoaDon = cmd2.ExecuteScalar().ToString();
                }
            }

            frmMon f = new frmMon(maBanDangChon, maHoaDon);
            f.ShowDialog();

            LoadBanDangChon();
        }

        // ============================================================
        // ====== RESET ======
        // ============================================================

        void ResetTrangThai()
        {
            dangChuyenBan = false;
            dangGopBan = false;
            dangTachBan = false;
            maBanNguon = "";
            maBanDich = "";

            LoadBanDangChon();
        }

        void LoadBanDangChon()
        {
            LoadBan("A");
        }

        private void frmBanHang_Load(object sender, EventArgs e)
        {
            flpBan.FlowDirection = FlowDirection.LeftToRight;
            flpBan.WrapContents = true;
            flpBan.AutoScroll = true;

            LoadBan("A");
        }

        private void btnA_Click(object sender, EventArgs e)
        {
            LoadBan("A");
        }

        private void btnB_Click(object sender, EventArgs e)
        {
            LoadBan("B");
        }

        private void btnVip_Click(object sender, EventArgs e)
        {
            LoadBan("V");
        }

        private void btnChuyenBan_Click(object sender, EventArgs e)
        {
            dangChuyenBan = true;
            MessageBox.Show("Chọn bàn nguồn → bàn đích");
        }

        private void btnGopBan_Click(object sender, EventArgs e)
        {
            dangGopBan = true;
            MessageBox.Show("Chọn 2 bàn để gộp");
        }

        private void btnTachBan_Click(object sender, EventArgs e)
        {
            dangTachBan = true;
            MessageBox.Show("Chọn bàn nguồn → bàn mới");
        }
    }
}
