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
    public partial class FormKhoaHoc : Telerik.WinControls.UI.RadForm
    {
        public FormKhoaHoc()
        {
            InitializeComponent();
        }
        KhoaHoc_Khoa kh = new KhoaHoc_Khoa();
        KetNoiSql kn = new KetNoiSql();
        private void btLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaKhoaHoc.Text) || string.IsNullOrEmpty(txtSoluong.Text) || string.IsNullOrEmpty(txtNamvao.Text))
            {
                MessageBox.Show("Bạn chưa nhập đủ thông tin ", "Thông báo");
            }
            else
            {
                int p_kq=0;
                kh.MaKhoaHoc = Convert.ToInt32(txtMaKhoaHoc.Text);
                kh.soLuong = Convert.ToInt32(txtSoluong.Text);
                kh.namVao = Convert.ToInt32(txtNamvao.Text);
                Check_MA(kh.namVao, ref p_kq);
                if (p_kq == 1)
                {
                    MessageBox.Show("Năm học đã trùng ", "Thông báo ");
                }    
                else
                {
                    SqlConnection connect = new SqlConnection(kn.con);
                    connect.Open();
                    //String lg = "select * from SinhVien where MaSV = '"+ sv.maSv + "'";
                    SqlCommand cmd = new SqlCommand("TaoKhoaHoc", connect);
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = sv.maSv;
                    cmd.Parameters.Add("@MaKhoa", SqlDbType.Int).Value = kh.MaKhoaHoc;
                    //cmd.Parameters.Add("@TenKhoaHoc", SqlDbType.NVarChar,50).Value = kh.TenKhoaHoc;
                    cmd.Parameters.Add("@NamHoc", SqlDbType.Int).Value = kh.namVao;
                    cmd.Parameters.Add("@Soluong", SqlDbType.VarChar, 50).Value = kh.soLuong;

                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    connect.Close();
                    MessageBox.Show("Bạn đã input dữ liệu thành công");
                    Load_luoi();
                }    
                    //kh.TenKhoaHoc = txtTenKhoa.Text;
              
            }
        }

        private void FormKhoaHoc_Load(object sender, EventArgs e)
        {
            Load_luoi();
        }
        private void Load_luoi()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String lg = "Select * From KhoaHoc";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dataDanhSach.DataSource = tb;
            dataDanhSach.Refresh();
        }

        private void dataDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            lbTenKhoa.Visible = true;
            txtTenkhoa.Visible = true;
            btSua.Enabled = true;
            btLuu.Enabled = false;
            int i = e.RowIndex;
            txtMaKhoaHoc.Enabled = false;
            txtMaKhoaHoc.Text = dataDanhSach.Rows[i].Cells[0].Value.ToString();
            txtTenkhoa.Text = dataDanhSach.Rows[i].Cells[1].Value.ToString();
            txtNamvao.Text = dataDanhSach.Rows[i].Cells[2].Value.ToString();
            txtSoluong.Text = dataDanhSach.Rows[i].Cells[3].Value.ToString();
            
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            string maKhoahoc = txtMaKhoaHoc.Text;
            int soLuong =Convert.ToInt32(txtSoluong.Text);
            int namVao =Convert.ToInt32(txtNamvao.Text);
            string tenkhoahoc = txtTenkhoa.Text;
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("suaKhoaHoc", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@MaKhoa", SqlDbType.VarChar,50).Value = maKhoahoc;
            cmd.Parameters.Add("@TenKhoaHoc", SqlDbType.NVarChar,50).Value = tenkhoahoc;
            cmd.Parameters.Add("@NamHoc", SqlDbType.Int).Value = namVao;
            cmd.Parameters.Add("@Soluong", SqlDbType.Int).Value = soLuong;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Bạn đã sửa dữ liệu thành công","Thông báo");
            Load_luoi();
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            lbTenKhoa.Visible = false;
            txtTenkhoa.Visible = false;
            txtMaKhoaHoc.Enabled = true;
            btLuu.Enabled = true;
            btSua.Enabled = false;
            txtMaKhoaHoc.Clear();
            txtNamvao.Clear();
            txtSoluong.Clear();
            txtTenkhoa.Clear();
        }
        private void Check_MA(int namHoc ,ref int p_kq)
        {
            // buoc 1: Tao ket noi DB
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();

            // buoc 2: tao doi tuong Command
            SqlCommand cmd = new SqlCommand("Check_maKhoa ", connect);
            cmd.CommandType = CommandType.StoredProcedure;
           
            cmd.Parameters.Add("@namhoc", SqlDbType.Int).Value = namHoc;
            SqlParameter kq = new SqlParameter("@kq", SqlDbType.Int);
            cmd.Parameters.Add(kq).Direction = ParameterDirection.Output;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            p_kq = (int)kq.Value;
        }

        private void radGroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
