using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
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

            if (!decimal.TryParse(txtGiamGia.Text, out giamGia))
                giamGia = 0;

            ThanhToan("TienMat");

            // 🔥 gửi email nếu có
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                GuiEmailHoaDon(txtEmail.Text.Trim());
            }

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
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                GuiEmailHoaDon(txtEmail.Text.Trim());
            }
            f.Controls.Add(pic);
            f.ShowDialog();
            
            if (!XacNhanThanhToan()) return;

            ThanhToan("ChuyenKhoan");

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

        void ThanhToan(string phuongthuc)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_ThanhToanHoaDon", conn)) // ✅ đúng tên PROC
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@MaHoaDon", maHoaDon);
                cmd.Parameters.AddWithValue("@GiamGia", giamGia);
                cmd.Parameters.AddWithValue("@PhuongThucThanhToan", phuongthuc);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi thanh toán: " + ex.Message);
                }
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


        void GuiEmailHoaDon(string emailKhach)
        {
            try
            {
                string noiDung = TaoNoiDungHoaDonHTML();

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("kietsoobin147@gmail.com");
                mail.To.Add(emailKhach);
                mail.Subject = "Hóa đơn nhà hàng";
                mail.Body = noiDung;

                mail.IsBodyHtml = true; 
                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new NetworkCredential("kietsoobin147@gmail.com", "spfc jres oxzi fsos");
                smtp.EnableSsl = true;

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gửi email thất bại: " + ex.Message);
            }
        }

        string TaoNoiDungHoaDonHTML()
        {
            StringBuilder rows = new StringBuilder();

            foreach (DataGridViewRow row in dgvHoaDon.Rows)
            {
                if (row.IsNewRow) continue;

                rows.Append($@"
<tr>
    <td style='padding:12px;border-bottom:1px solid #eee'>{row.Cells["TenMon"].Value}</td>
    <td style='padding:12px;text-align:center;border-bottom:1px solid #eee'>{row.Cells["SoLuong"].Value}</td>
    <td style='padding:12px;text-align:right;border-bottom:1px solid #eee;font-weight:500;color:#2c3e50'>
        {Convert.ToDecimal(row.Cells["ThanhTien"].Value).ToString("N0")}đ
    </td>
</tr>");
            }

            decimal thanhToan = tongTien - giamGia;
            if (thanhToan < 0) thanhToan = 0;

            string html = $@"
<div style='background:#f4f6f8;padding:30px 0;font-family:Segoe UI,Arial'>

<div style='max-width:650px;margin:auto;background:#fff;border-radius:12px;
            overflow:hidden;box-shadow:0 8px 30px rgba(0,0,0,0.1)'>

    <!-- HEADER -->
    <div style='background:linear-gradient(135deg,#ff7e5f,#feb47b);
                padding:25px;text-align:center;color:white'>
        <h1 style='margin:0;font-size:26px;letter-spacing:1px'>BETU RESTAURANT</h1>
        <p style='margin:5px 0 0;font-size:14px;opacity:0.9'>
            Premium Dining Experience
        </p>
    </div>

    <!-- BODY -->
    <div style='padding:25px'>

        <h2 style='margin-top:0;color:#2c3e50'>HÓA ĐƠN THANH TOÁN</h2>

        <div style='font-size:14px;color:#555;margin-bottom:15px'>
            <p><b>Mã hóa đơn:</b> {maHoaDon}</p>
            <p><b>Thời gian:</b> {DateTime.Now:dd/MM/yyyy HH:mm}</p>
        </div>

        <!-- TABLE -->
        <table style='width:100%;border-collapse:collapse;font-size:14px'>
            <thead>
                <tr style='background:#f8f9fa;color:#2c3e50'>
                    <th style='padding:12px;text-align:left'>Món</th>
                    <th style='padding:12px;text-align:center'>SL</th>
                    <th style='padding:12px;text-align:right'>Thành tiền</th>
                </tr>
            </thead>
            <tbody>
                {rows}
            </tbody>
        </table>

        <!-- SUMMARY -->
        <div style='margin-top:20px;padding-top:15px;border-top:2px dashed #eee'>

            <div style='display:flex;justify-content:space-between;margin:6px 0'>
                <span>Tổng tiền:</span>
                <span><b>{tongTien.ToString("N0")}đ</b></span>
            </div>

            <div style='display:flex;justify-content:space-between;margin:6px 0;color:#e67e22'>
                <span>Giảm giá:</span>
                <span><b>- {giamGia.ToString("N0")}đ</b></span>
            </div>

            <div style='display:flex;justify-content:space-between;
                        margin-top:10px;font-size:18px;color:#e74c3c'>
                <span><b>THANH TOÁN</b></span>
                <span><b>{thanhToan.ToString("N0")}đ</b></span>
            </div>

        </div>

    </div>

    <!-- FOOTER -->
    <div style='background:#fafafa;padding:20px;text-align:center;
                font-size:13px;color:#777'>

        <p style='margin:5px 0'>Cảm ơn quý khách đã sử dụng dịch vụ 💖</p>
        <p style='margin:5px 0'>Hotline: 0909.xxx.xxx</p>
        <p style='margin:5px 0'>Địa chỉ: TP.HCM</p>

    </div>

</div>
</div>";

            return html;
        }
    }
}
