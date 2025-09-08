using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;

namespace QuanLiHoSoSinhVien
{
    public partial class FormTaoLop : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormTaoLop()
        {
            InitializeComponent();
        }

        private void FormTaoLop_Load(object sender, EventArgs e)
        {
            load_DanhsachLop();
            load_Khoa();
            load_KhoaHoc();
        }
        private void load_DanhsachLop()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            //String lg = "Select MaSV, HoDem, Ten, NgaySinh, GioiTinh, NoiSinh, QueQuan, DanToc, TonGiao, QuocTich,SDT, Email, TimeVaoTruong, TimeRaTruong, TimeVaoDang, CMND, HoTenCha, HoTenMe, DiaChiLienHe, SoDienThoaiLienHe, TenLop, TenNganh, TenKhoa, KhenThuong, KyLuat, HocBong From SinhVien";

            //String lg = "select * from SinhVien where MaSV = '"+ sv.maSv + "'";
            String lg = "Select Lop.ID,Lop.MaLop,TenLop,SiSo,TenNganh,Nganh.MaNganh,HoTenGv,GiaoVienCN.MaGv,MaKhoaHoc from Lop,Nganh,GiaoVienCN where Lop.MaNganh = Nganh.MaNganh and Lop.MaGv = GiaoVienCN.MaGv";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
         
            dtaDanhSach.Refresh();
        }
        private void load_Khoa()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select * from Khoa", connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["MaKhoa"] = "";
            r["TenKhoa"] = "";
            tb.Rows.InsertAt(r, 0);
            cbKhoa.DataSource = tb;
            cbKhoa.DisplayMember = "TenKhoa";
            cbKhoa.ValueMember = "MaKhoa";

        }
        private void load_Nganh()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String maKhoa = cbKhoa.SelectedValue.ToString();// =null
            String lg = "select MaNganh,TenNganh from Nganh,Khoa where Nganh.MaKhoa= Khoa.MaKhoa and Khoa.MaKhoa =N'" + maKhoa + "'";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["MaNganh"] = "";
            r["TenNganh"] = "";
            tb.Rows.InsertAt(r, 0);
            cbNganh.DataSource = tb;
            cbNganh.DisplayMember = "TenNganh";
            cbNganh.ValueMember = "MaNganh";
        }
        private void load_KhoaHoc()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String maKhoa = cbKhoa.SelectedValue.ToString();// =null
            String lg = "select * from KhoaHoc";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["MaKhoaHoc"] = "";
            r["TenKhoaHoc"] = "";
            tb.Rows.InsertAt(r, 0);
            cbKhoaHoc.DataSource = tb;
            cbKhoaHoc.DisplayMember = "TenKhoaHoc";
            cbKhoaHoc.ValueMember = "MaKhoaHoc";
        }
        private void load_GVCN()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String maKhoa = cbKhoa.SelectedValue.ToString();// =null
            String lg = "select MaGv,HoTenGv from GiaoVienCN,Khoa where GiaoVienCN.MaKhoa = Khoa.MaKhoa and Khoa.MaKhoa = N'" + maKhoa + "'";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["MaGv"] = "";
            r["HoTenGv"] = "";
            tb.Rows.InsertAt(r, 0);
            cbGiaoVienCn.DataSource = tb;
            cbGiaoVienCn.DisplayMember = "HoTenGv";
            cbGiaoVienCn.ValueMember = "MaGv";
        }
        private void tao_lop()
        {
            String _MaKhoaHoc = cbKhoaHoc.SelectedValue.ToString();
            String _MaNganh = cbNganh.SelectedValue.ToString();
            String _MaGv = cbGiaoVienCn.SelectedValue.ToString();
            int _Siso = Convert.ToInt32(txtSiSo.Text);
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("taoMalop", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@MaKhoaHoc", SqlDbType.VarChar, 50).Value = _MaKhoaHoc;           
            cmd.Parameters.Add("@MaNganh", SqlDbType.NVarChar, 20).Value = _MaNganh;
            cmd.Parameters.Add("@MaGv", SqlDbType.NVarChar, 50).Value = _MaGv;
            cmd.Parameters.Add("@SiSo", SqlDbType.Int).Value = _Siso;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Bạn đã input dữ liệu thành công");
        }

        private void cbKhoa_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            load_Nganh();
            load_GVCN();
        }

        private void btTaoLop_Click(object sender, EventArgs e)
        {
            tao_lop();
            load_DanhsachLop();
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            radLabel6.Visible = false;
            txtTenLop.Visible = false;
            txtSiSo.Clear();
            cbKhoa.ResetText();
            cbKhoaHoc.ResetText();
            cbNganh.ResetText();
            cbGiaoVienCn.ResetText();
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            
        }
        private int ID;
        private void dtaDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            radLabel6.Visible = true;
            txtTenLop.Visible = true;
            int i = e.RowIndex;
            txtTenLop.Text = dtaDanhSach.Rows[i].Cells[2].Value.ToString();
            txtSiSo.Text = dtaDanhSach.Rows[i].Cells[3].Value.ToString();
            cbNganh.Text = dtaDanhSach.Rows[i].Cells[4].Value.ToString();
            cbGiaoVienCn.Text = dtaDanhSach.Rows[i].Cells[6].Value.ToString();
            ID =int.Parse(dtaDanhSach.Rows[i].Cells[0].Value.ToString());

           cbKhoa.Text = dtaDanhSach.Rows[i].Cells[7].Value.ToString();
          
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            string GiaoVien = cbGiaoVienCn.SelectedValue.ToString();
            int sySo = Convert.ToInt32(txtSiSo.Text);
           
            string tenlop = txtTenLop.Text;
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("sualop", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = ID;
            cmd.Parameters.Add("@tenlop", SqlDbType.VarChar, 50).Value = tenlop;

            cmd.Parameters.Add("@SiSo", SqlDbType.Int).Value = sySo;
            
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Bạn đã sửa dữ liệu thành công", "Thông báo");
            load_DanhsachLop();
        }

        private void radGroupBox3_Click(object sender, EventArgs e)
        {

        }
    }
}
