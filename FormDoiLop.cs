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
    public partial class FormDoiLop : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        
        public FormDoiLop()
        {
            InitializeComponent();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            string maSv = txtMaSv.Text;        
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("DoiLop_timkiemMasv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = maSv;    
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
            dtaDanhSach.Refresh();
            txtMaSv.Clear();
        }

        private void dtaDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {

            int i = e.RowIndex;
            txtMaSv.Text = dtaDanhSach.Rows[i].Cells[1].Value.ToString();
            Id = int.Parse(dtaDanhSach.Rows[i].Cells[0].Value.ToString());
        }
        int Id;
        private void btSua_Click(object sender, EventArgs e)
        {
            try
            {
                string maSv = txtMaSv.Text;
                string lop = cbLop.SelectedValue.ToString();
                string nganh = cbNganh.SelectedValue.ToString();
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();
                SqlCommand cmd = new SqlCommand("DOILOP_updatelop", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Id;
                cmd.Parameters.Add("@masvcu", SqlDbType.VarChar, 20).Value = maSv;
                cmd.Parameters.Add("@malop", SqlDbType.Int, 20).Value = lop;
                cmd.Parameters.Add("@manganh", SqlDbType.VarChar, 20).Value = nganh;
                cmd.ExecuteNonQuery();
                SqlDataAdapter dta = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                dta.Fill(tb);
                cmd.Dispose();
                connect.Close();
                dtaDanhSach.DataSource = tb;
                dtaDanhSach.Refresh();
                MessageBox.Show("Bạn đã sửa thành công");
                txtMaSv.Clear();
            }
            catch
            {
                MessageBox.Show("Liên hệ với hệ thống");
            }
            
        }

        private void FormDoiLop_Load(object sender, EventArgs e)
        {
            load_Nganh();
            load_Lop();
        }
        private void load_Nganh()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String lg = "select * from Nganh";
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
        private void load_Lop()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String lg = "select * from Lop";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
           /* DataRow r = tb.NewRow();
            r["ID"] = "";
            r["TenLop"] = "";
            tb.Rows.InsertAt(r, 0);*/
            cbLop.DataSource = tb;
            cbLop.DisplayMember = "TenLop";
            cbLop.ValueMember = "ID";
            //DOILOP_updatelop
        }

    }
}
