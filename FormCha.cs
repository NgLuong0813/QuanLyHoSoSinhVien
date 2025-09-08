using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLiHoSoSinhVien
{
    public partial class FormCha : Form
    {
        private string iDLogin;
        FormDoiMatKhau doiPass = new FormDoiMatKhau();
        public FormCha()
        {
            InitializeComponent();
        }

        public FormCha(string iDLogin):this()
        {
            this.iDLogin = iDLogin;
        }

        private void sinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*FormTimKiemSv tkSv = new FormTimKiemSv();
            tkSv.Show();*/
        }

        private void đổiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /* Form1 f1;
             f1.doiPas();*/
            FormDoiMatKhau dp = new FormDoiMatKhau();
            //dp.doiPass();
            dp.Show();
            //doiPas();
        }

        private void FormCha_Load(object sender, EventArgs e)
        {
            //doiPass.iDLogin = iDLogin;
        }

        private void quảnLýSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            /*FormChinh fc = new FormChinh();
            fc.Show();*/
            
        }

        private void tạoLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void cậpNhậpLớpToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           
        }

        private void giáoViênChủNhiệmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormGiaoVienCn gv = new FormGiaoVienCn();
            gv.Show();
        }

        private void khoáHọcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormKhoaHoc kh = new FormKhoaHoc();
            kh.Show();
        }

        private void thêmMớiSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormThongtinSv tt = new FormThongtinSv();
            tt.Show();
        }

        private void cậpNhậpSinhViênVớiExcelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTaoSvExcel ex = new FormTaoSvExcel();
            ex.Show();
        }

        private void họcBổngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormHocBong hb = new FormHocBong();
            hb.Show();

        }

        private void kỷLuậtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormKyLuat kl = new FormKyLuat();
            kl.Show();
        }

        private void họcBổngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormTimKiemHocBong hb = new FormTimKiemHocBong();
            hb.Show();

        }

        private void kỷLuậtToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormTimKiemKyLuat kl = new FormTimKiemKyLuat();
            kl.Show();
        }

        private void tìmKiếmSinhViênTheoNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTimKiemNganh tk = new FormTimKiemNganh();
            tk.Show();
        }

        private void lớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTimKiemLop tl = new FormTimKiemLop();
            tl.Show();
        }

        private void tìnhTrạngHocToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTinhTrang tr = new FormTinhTrang();

            tr.Show();

        }

        private void cậpNhậpNgànhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCapNhapNganh nganh = new FormCapNhapNganh();
            nganh.Show();
        }

        private void tạoLớpToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormTaoLop tl = new FormTaoLop();
            tl.Show();
        }

        private void cậpNhậpLớpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCapNhapLop cn = new FormCapNhapLop();
            cn.Show();
        }

        private void đổiLớpChoSinhViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDoiLop dl = new FormDoiLop();
            dl.Show();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 f1 = new Form1();
            f1.Close();
        }
    }
}
