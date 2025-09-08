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
    public partial class FormCapNhapLop : Telerik.WinControls.UI.RadForm
    {
        KhoaHoc_Khoa kh = new KhoaHoc_Khoa();
        KetNoiSql kn = new KetNoiSql();
        public FormCapNhapLop()
        {
            InitializeComponent();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            
            timKiemSv();
        }

        private void FormCapNhapLop_Load(object sender, EventArgs e)
        {
            load_KhoaHoc();
            load_Khoa();
            
        }
        private void timKiemSv()
        {
            kh.TMaKhoaHoc = cbKhoaHoc.SelectedValue.ToString();
            kh.Nganh = cbNganh.SelectedValue.ToString();
            //kh.Lop = txtMaLop.Text;
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
          
            SqlCommand cmd = new SqlCommand("TimKiem_CnLop", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = sv.maSv;
            cmd.Parameters.Add("@MaKhoaHoc", SqlDbType.VarChar, 50).Value = kh.TMaKhoaHoc;
            cmd.Parameters.Add("@MaNganh", SqlDbType.VarChar, 20).Value = kh.Nganh;
            // cmd.Parameters.Add("@MaLop", SqlDbType.VarChar, 20).Value = kh.Lop;
            cmd.ExecuteNonQuery();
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
            //String maKhoa = cbKhoa.SelectedValue.ToString();// =null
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

        private void cbKhoa_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            load_Nganh();
        }

        private void cbLop_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
           // SqlConnection connect = new SqlConnection(kn.con);
          //  connect.Open();
//String maLop = cbLop.SelectedValue.ToString();// =null
          //  String lg = "select * from Lop where MaLop = '" + maLop + "'";
          //  SqlCommand cmd = new SqlCommand(lg, connect);
           // SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
          //  dta.Fill(tb);
          //  cmd.Dispose();
          //  connect.Close();
          //  radGridView1.DataSource = tb;
//radGridView1.Refresh();
        }

        private void btnCapNhatLop_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbNganh.SelectedValue.ToString()))
                {
                    MessageBox.Show("Vui lòng chọn ngành!");
                    return;
                }
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();
                SqlCommand cmd = new SqlCommand("usp_sinhvien_capnhat_lop_hoc", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaKhoaHoc", SqlDbType.VarChar, 50).Value = cbKhoaHoc.SelectedValue.ToString();
                cmd.Parameters.Add("@MaNganh", SqlDbType.VarChar, 20).Value = cbNganh.SelectedValue.ToString();
                int row = cmd.ExecuteNonQuery();
                connect.Close();
                if (row == -1)
                {
                    MessageBox.Show("Cập nhật thất bại!", "Thông báo");
                }
                else
                {
                    MessageBox.Show("Cập nhật thành công " + row + " sinh viên!", "Thông báo");
                    timKiemSv();
                }
            }
            catch
            {
                MessageBox.Show("Liên hệ nhóm", "Thông báo");
            }

          
        }

        private void radGroupBox2_Click(object sender, EventArgs e)
        {

        }

        private void dtaDanhSach_Click(object sender, EventArgs e)
        {

        }
    }
}
