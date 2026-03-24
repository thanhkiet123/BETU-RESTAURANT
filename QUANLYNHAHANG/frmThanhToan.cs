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
    public partial class frmThanhToan : Form
    {
        string connectionString = @"Data source=.\MSSQLSERVER1;Initial Catalog=QLNH;Integrated Security=True";

        string maHoaDon;
        decimal tongTien = 0;
        decimal giamGia = 0;

        public frmThanhToan(string maHD)
        {
            InitializeComponent();
            maHoaDon = maHD;
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            lblMaHD.Text = "Mã hóa đơn: " + maHoaDon;

            LoadHoaDon();
            tongTien = TinhTongTien();

            lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + "đ";
            lblTongTienSauGiamGia.Text = "Sau giảm: " + tongTien.ToString("N0") + "đ";
            CapNhatTongTien();
        }

        void LoadHoaDon()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_LayChiTietHoaDon", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvHoaDon.DataSource = dt;
            }
        }


        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtGiamGia.Text, out giamGia))
            {
                decimal sauGiam = tongTien - giamGia;

                if (sauGiam < 0) sauGiam = 0;

                lblTongTienSauGiamGia.Text = "Sau giảm: " + sauGiam.ToString("N0") + "đ";
            }
            else
            {
                lblTongTienSauGiamGia.Text = "Sau giảm: " + tongTien.ToString("N0") + "đ";
            }
        }

        private void btnTienMat_Click(object sender, EventArgs e)
        {
            if (!XacNhanThanhToan()) return;

            ThanhToan();

            MessageBox.Show("Thanh toán tiền mặt thành công!");
            this.Close();
        }
        decimal TinhTongTien()
        {
            decimal tong = 0;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_TinhTongTienHoaDon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                    tong = Convert.ToDecimal(result);
            }

            return tong;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            decimal tienThanhToan = tongTien - giamGia;
            if (tienThanhToan < 0) tienThanhToan = 0;

            string qrUrl = $"https://img.vietqr.io/image/970422-123456789-compact.png?amount={tienThanhToan}&addInfo={maHoaDon}";

            Form f = new Form();
            f.Text = "Quét QR thanh toán";
            f.Width = 300;
            f.Height = 350;

            PictureBox pic = new PictureBox();
            pic.Dock = DockStyle.Fill;
            pic.SizeMode = PictureBoxSizeMode.Zoom;

            try
            {
                pic.Load(qrUrl);
            }
            catch
            {
                MessageBox.Show("Không tải được QR!");
                return;
            }

            f.Controls.Add(pic);
            f.ShowDialog();

            if (!XacNhanThanhToan()) return;

            ThanhToan();

            MessageBox.Show("Thanh toán chuyển khoản thành công!");
            this.Close();
        }

        bool XacNhanThanhToan()
        {
            if (dgvHoaDon.Rows.Count == 0)
            {
                MessageBox.Show("Hóa đơn chưa có món!");
                return false;
            }

            return MessageBox.Show("Xác nhận thanh toán?", "Thanh toán",
                MessageBoxButtons.YesNo) == DialogResult.Yes;
        }

        void ThanhToan()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("sp_ThanhToanHoaDon", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);

                cmd.ExecuteNonQuery();
            }
        }

        void CapNhatTongTien()
        {
            decimal giam = 0;

            // đọc giảm giá
            if (!decimal.TryParse(txtGiamGia.Text, out giam))
                giam = 0;

            decimal sauGiam = tongTien - giam;

            if (sauGiam < 0)
                sauGiam = 0;

            lblTongTien.Text = "Tổng tiền: " + tongTien.ToString("N0") + "đ";
            lblTongTienSauGiamGia.Text = "Sau giảm: " + sauGiam.ToString("N0") + "đ";
        }

        private void txtGiamGia_TextChanged_1(object sender, EventArgs e)
        {
            CapNhatTongTien();
        }
    }
}
