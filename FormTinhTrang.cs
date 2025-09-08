using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;

namespace QuanLiHoSoSinhVien
{
    public partial class FormTinhTrang : Telerik.WinControls.UI.RadForm
    {

        KetNoiSql kn = new KetNoiSql();
        public FormTinhTrang()
        {
            InitializeComponent();
        }

        private void FormTinhTrang_Load(object sender, EventArgs e)
        {
            // Load_tinhTrang();
           // load_Lop();
            load_Tesnv();
        }
        private void Load_tinhTrang()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select * from TinhTrang", connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["TenTinhTrang"] = "";
            r["MaTinhTrang"] = 0;
            tb.Rows.InsertAt(r, 0);
            cbTinhTrang.DataSource = tb;
            cbTinhTrang.DisplayMember = "TenTinhTrang";
            cbTinhTrang.ValueMember = "MaTinhTrang";
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            if(String.IsNullOrEmpty(txtMaSv.Text))
            {
                timKiem();
                int dem = 0;
                for (int i = 0; i < dtaDanhSach.RowCount; i++)
                {
                    dem++;
                }
                lbTongSo.Text = Convert.ToString(dem);
            }    
            else
            {
                timKiemSV();
                int dem = 0;
                for (int i = 0; i < dtaDanhSach.RowCount; i++)
                {
                    dem++;
                }
                lbTongSo.Text = Convert.ToString(dem);
            }    


        }
        public void timKiem()
        {
            string p_lop = cbLop.SelectedValue.ToString();
          
            String maTinhtrang = cbTinhTrang.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("TinhTrang_timkiem", connect);
            cmd.CommandType = CommandType.StoredProcedure;
           
            cmd.Parameters.Add("@malop", SqlDbType.VarChar, 20).Value = p_lop;
            cmd.Parameters.Add("@tinhtrang", SqlDbType.Int).Value = maTinhtrang;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
            dtaDanhSach.Refresh();
        }
        public void timKiemSV()
        {         
            String _Masv = txtMaSv.Text;
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("TinhTrang_timkiemMasv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = _Masv;
      
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
            dtaDanhSach.Refresh();
        }
        private void btChonLop_Click(object sender, EventArgs e)
        {
          
        
        }
       
        
        
        private void load_Lop()
        {
        
               
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();
                SqlCommand cmd = new SqlCommand("select * from Lop", connect);
                SqlDataAdapter dta = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                dta.Fill(tb);
                cmd.Dispose();
                connect.Close();
                DataRow r = tb.NewRow();
                r["TenLop"] = "";
                r["MaLop"] = "";
                tb.Rows.InsertAt(r, 0);
                cbLop.DataSource = tb;
                cbLop.DisplayMember = "TenLop";
                cbLop.ValueMember = "MaLop";
         
        }

        private void load_Tesnv()
        {


            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select * from SinhVien", connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["Ten"] = "";
            r["MaSV"] = "";
            tb.Rows.InsertAt(r, 0);
            cbLop.DataSource = tb;
            cbLop.DisplayMember = "Ten";
            cbLop.ValueMember = "MaSV";

        }



        private void cbNganh_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            
            load_Lop();
          
        }

        private void btThemMoi_Click(object sender, EventArgs e)
        {
            btSua.Enabled = false;
            txtMaSv.Enabled = true;
            txtMaSv.Clear();
            cbTinhTrang.ResetText();
            cbLop.ResetText();
            //timKiem();
            this.dtaDanhSach.DataSource = null;// vô hiệu hóa nguồn dữ liệu:
            this.dtaDanhSach.Rows.Clear();//Sau đó xóa các hàng:
            dtaDanhSach.Refresh();
            
        }

        private void cbLop_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            // txtMaSv.Text = "";
            //  cbLop.DataSource = DataTable;
            // cbLop
           // load_Tesnv();


        }

        private void btSua_Click(object sender, EventArgs e)
        {
            String _Masv = txtMaSv.Text;

            String maTinhtrang = cbTinhTrang.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("TinhTrang_update", connect);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = _Masv;
            cmd.Parameters.Add("@tinhtrang", SqlDbType.Int).Value = maTinhtrang;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
            dtaDanhSach.Refresh();
            MessageBox.Show("Sửa thành công", "Thông báo");
            timKiemSV();

        }

        private void cbTinhTrang_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            
        }

        private void dtaDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            txtMaSv.Text = dtaDanhSach.Rows[i].Cells[1].Value.ToString();
            cbTinhTrang.Text = dtaDanhSach.Rows[i].Cells[6].Value.ToString();
            btSua.Enabled = true;
            txtMaSv.Enabled = false;
        }
    }
}
