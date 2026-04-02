using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYNHAHANG
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAdminBan frmAdminBan = new frmAdminBan();
            frmAdminBan.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmAdminDanhMuc frmAdminDanhMuc = new frmAdminDanhMuc();
            frmAdminDanhMuc.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmAdminMon frmAdminMon = new frmAdminMon();
            frmAdminMon.ShowDialog();
        }
    }
}
