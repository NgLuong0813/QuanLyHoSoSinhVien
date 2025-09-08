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
    public partial class FormTimKiemNganh : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormTimKiemNganh()
        {
            InitializeComponent();
        }

        private void FormTimKiemNganh_Load(object sender, EventArgs e)
        {
            load_Khoa();
            load_KhoaHoc();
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
                                                            // String maNganh = cbNganh.SelectedValue.ToString();//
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

        private void cbKhoa_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            load_Nganh();
        }
        private void Timkiemsinhvien_Nganh()
        {
            if(string.IsNullOrEmpty(cbKhoa.Text) || string.IsNullOrEmpty(cbKhoaHoc.Text) || string.IsNullOrEmpty(cbNganh.Text))
            {
                MessageBox.Show("Bạn chưa nhập đủ thông tin ","Thông báo");
            }
            else
            {
                String p_MaKhoaHoc = cbKhoaHoc.SelectedValue.ToString();
                String p_MaNganh = cbNganh.SelectedValue.ToString();
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();

                SqlCommand cmd = new SqlCommand("SinhVien_TimKiemNganh", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@manganh ", SqlDbType.VarChar, 20).Value = p_MaNganh;
                cmd.Parameters.Add("@khoahoc ", SqlDbType.VarChar, 50).Value = p_MaKhoaHoc;
                cmd.ExecuteNonQuery();
                SqlDataAdapter dta = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                dta.Fill(tb);
                cmd.Dispose();
                connect.Close();
                dgvTimKiem_khoa.DataSource = tb;
                dgvTimKiem_khoa.Refresh();
            }    
           

        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            Timkiemsinhvien_Nganh();
            int dem = 0;
            for (int i = 0; i < dgvTimKiem_khoa.RowCount; i++)
            {
                dem++;
            }
            lbTongSo.Text = Convert.ToString(dem);
        }

        private void radGroupBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
