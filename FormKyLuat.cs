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
    public partial class FormKyLuat : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormKyLuat()
        {
            InitializeComponent();
        }
        private int ID;
        private void btTimKiem_Click(object sender, EventArgs e)
        {
            btLuu.Enabled = true;
            btXoa.Enabled = false;
            btSua.Enabled = false;
            string p_masv = txtMasinhvien.Text.Trim();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("SinhVien_TimKiemMaSv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvkyluat.DataSource = tb;
            dgvkyluat.Refresh();
          
        }

        private void FormKyLuat_Load(object sender, EventArgs e)
        {
            load_luoi();
        }
        
        private void load_luoi()
        {
            String lg = "select l.ID,sv.MaSV,HoDem,Ten,lp.MaLop, l.TenKyLuat,l.TenKy,l.NamHoc,l.LyDo from KyLuat l,SinhVien sv,Lop lp where l.MaSV = sv.ID and sv.MaLop=lp.ID";
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            cmd.Dispose();
            connect.Close();
            da.Fill(tb);
            dgvkyluat.DataSource = tb;
            dgvkyluat.Refresh();
        }
       
        private void dgvkyluat_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            int i = e.RowIndex;

            ID =Convert.ToInt32(dgvkyluat.Rows[i].Cells[0].Value.ToString());
           
            btXoa.Enabled = true;
            btSua.Enabled = true;
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            
          
           
            for (int i = 0; i < dgvkyluat.Rows.Count; i++)
            {
            
                    ID = Convert.ToInt32(dgvkyluat.Rows[i].Cells["ID"].Value.ToString());
                    String TenKyLuat = dgvkyluat.Rows[i].Cells["TenKyLuat"].Value.ToString();

                    String kihoc = dgvkyluat.Rows[i].Cells["TenKy"].Value.ToString();

                    String Lydo = dgvkyluat.Rows[i].Cells["LyDo"].Value.ToString();
                    string NamHoc = dgvkyluat.Rows[i].Cells["NamHoc"].Value.ToString();
                    themkyluat(ID, kihoc, TenKyLuat, NamHoc, Lydo);
                        

            }
            load_luoi();
            Text_Clear();
        }
        private void themkyluat(int p_id,String p_kyhoc,String p_tenkyluat,String p_namhoc,String p_lydo)
        {
            SqlConnection conect = new SqlConnection(kn.con);
            conect.Open();
            SqlCommand cmd = new SqlCommand("KyLuat_Insert", conect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv", SqlDbType.Int).Value = p_id;
            cmd.Parameters.Add("@tenky ", SqlDbType.NVarChar,50).Value = p_kyhoc;
            cmd.Parameters.Add("@TenKyLuat ", SqlDbType.NVarChar, 10).Value = p_tenkyluat;
            cmd.Parameters.Add("@namhoc ", SqlDbType.VarChar, 50).Value = p_namhoc;
            cmd.Parameters.Add("@lydo ", SqlDbType.NVarChar, 10).Value = p_lydo;

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            conect.Close();
            MessageBox.Show("Thêm mới thành công!");
        }

        private void btDabikyluat_Click(object sender, EventArgs e)
        {
            btLuu.Enabled = false;
            string p_masv = txtMasinhvien.Text.Trim();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("KyLuat_TimKiemMaSv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvkyluat.DataSource = tb;
            dgvkyluat.Refresh();
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvkyluat.Rows.Count; i++)
            {
                ID = Convert.ToInt32(dgvkyluat.Rows[i].Cells["ID"].Value.ToString());
                String TenKyLuat = dgvkyluat.Rows[i].Cells["TenKyLuat"].Value.ToString();

                String kihoc = dgvkyluat.Rows[i].Cells["TenKy"].Value.ToString();

                String Lydo = dgvkyluat.Rows[i].Cells["LyDo"].Value.ToString();
                string NamHoc = dgvkyluat.Rows[i].Cells["NamHoc"].Value.ToString();
                suaKyLuat(ID, kihoc, TenKyLuat, NamHoc, Lydo);



            }
            MessageBox.Show("Sửa thành công!");
            load_luoi();
        }
        private void suaKyLuat(int p_id, String p_kyhoc, String p_tenkyluat, String p_namhoc, String p_lydo)
        {
            
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("kyluat_update", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@id ", SqlDbType.Int).Value = p_id;
            cmd.Parameters.Add("@tenki ", SqlDbType.NVarChar,50).Value = p_kyhoc;
            cmd.Parameters.Add("@tenkyluat ", SqlDbType.NVarChar, 50).Value = p_tenkyluat;
            cmd.Parameters.Add("@namhoc ", SqlDbType.VarChar, 50).Value = p_namhoc;
            cmd.Parameters.Add("@lydo ", SqlDbType.NVarChar, 100).Value = p_lydo;

            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
           
            
        }
        private void xoa()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("Delete From KyLuat Where ID=N'" + ID + "'", connect);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Bạn đã xóa thành công!");
            load_luoi();
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            xoa();
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            Text_Clear();
        }
        private void Text_Clear()
        {
            txtMasinhvien.Clear();

        }
    }
}
