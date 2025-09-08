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
    public partial class FormHocBong : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        private int ID;
        public FormHocBong()
        {
            InitializeComponent();
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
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
            dgvhocbong.DataSource = tb;
            dgvhocbong.Refresh();
            btLuu.Enabled = true;
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvhocbong.Rows.Count; i++)
            {

                ID = Convert.ToInt32(dgvhocbong.Rows[i].Cells["ID"].Value.ToString());
                String TenHocBong = dgvhocbong.Rows[i].Cells["TenHocBong"].Value.ToString();
                String kihoc = dgvhocbong.Rows[i].Cells["TenKy"].Value.ToString();  
                string NamHoc = dgvhocbong.Rows[i].Cells["NamHoc"].Value.ToString();
              
                string p_ghichu = "";
                if (dgvhocbong.Rows[i].Cells["GhiChu"].Value != null)
                    p_ghichu = dgvhocbong.Rows[i].Cells["GhiChu"].Value.ToString();
                themHocbong(ID, kihoc, TenHocBong, NamHoc, p_ghichu);
            }
            load_luoi();
        }
        private void themHocbong(int p_id,string p_kyhoc,string p_tenhocbong,string p_namhoc,string p_ghiChu)
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("HocBong_Insert", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@id", SqlDbType.Int).Value = p_id;
            cmd.Parameters.Add("@tenky", SqlDbType.NVarChar,50).Value = p_kyhoc;
            cmd.Parameters.Add("@TenHocBong ", SqlDbType.NVarChar, 50).Value = p_tenhocbong;
            cmd.Parameters.Add("@NamHoc", SqlDbType.NVarChar, 50).Value = p_namhoc;
            cmd.Parameters.Add("@ghichu", SqlDbType.NVarChar, 50).Value = p_ghiChu;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Thêm mới thành công");
        }

        private void FormHocBong_Load(object sender, EventArgs e)
        {
            load_luoi();
        }
        private void load_luoi()
        {
            String lg = "select l.Id,sv.MaSV,HoDem,Ten,lp.MaLop ,l.TenHocBong,l.TenKy,l.NamHoc from HocBong l,SinhVien sv ,Lop lp where l.MaSV = sv.ID and sv.MaLop= lp.ID";
            SqlConnection conect = new SqlConnection(kn.con);
            conect.Open();
            SqlCommand cmd = new SqlCommand(lg, conect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            cmd.Dispose();
            conect.Close();
            da.Fill(tb);
            dgvhocbong.DataSource = tb;
            dgvhocbong.Refresh();
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0; i < dgvhocbong.Rows.Count; i++)
                {

                    ID = Convert.ToInt32(dgvhocbong.Rows[i].Cells["ID"].Value.ToString());
                    String TenHocBong = dgvhocbong.Rows[i].Cells["TenHocBong"].Value.ToString();
                    String kihoc = dgvhocbong.Rows[i].Cells["TenKy"].Value.ToString();
                    string NamHoc = dgvhocbong.Rows[i].Cells["NamHoc"].Value.ToString();

                    string p_ghichu = "";
                    if (dgvhocbong.Rows[i].Cells["GhiChu"].Value != null)
                        p_ghichu = dgvhocbong.Rows[i].Cells["GhiChu"].Value.ToString();
                    sua(ID, kihoc, TenHocBong, NamHoc, p_ghichu);
                }
                MessageBox.Show("sua thanh cong");

                load_luoi();
            }
            catch
            {
                MessageBox.Show("Mời bạn xem lại");
            }
        }
        private void sua(int p_id, string p_kyhoc, string p_tenhocbong, string p_namhoc, string p_ghiChu)
        {

            SqlConnection conect = new SqlConnection(kn.con);
            conect.Open();
            SqlCommand cmd = new SqlCommand("hocbong_update", conect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Id ", SqlDbType.Int).Value = p_id;
            cmd.Parameters.Add("@tenky", SqlDbType.NVarChar, 50).Value = p_kyhoc;
            cmd.Parameters.Add("@TenHocBong ", SqlDbType.NVarChar, 50).Value = p_tenhocbong;
            cmd.Parameters.Add("@NamHoc ", SqlDbType.NVarChar, 50).Value = p_namhoc;
            cmd.Parameters.Add("@ghichu", SqlDbType.NVarChar, 50).Value = p_ghiChu;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            conect.Close();
           
        }

        private void btXoa_Click(object sender, EventArgs e)
        {

            SqlConnection conect = new SqlConnection(kn.con);
            conect.Open();
            SqlCommand cmd = new SqlCommand("Delete From HocBong Where Id=N'" + ID + "'", conect);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            conect.Close();
            MessageBox.Show("Ban da xoa thanh cong!");
            load_luoi();
        }

        private void dgvhocbong_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            ID = Convert.ToInt32(dgvhocbong.Rows[i].Cells[0].Value.ToString());
            btXoa.Enabled = true;
            btSua.Enabled = true;
        }

        private void btDacoHocbong_Click(object sender, EventArgs e)
        {
            btLuu.Enabled = false;
            string p_masv = txtMasinhvien.Text.Trim();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("HocBong_TimKiemMaSv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvhocbong.DataSource = tb;
            dgvhocbong.Refresh();
        }
        private void Text_Clear()
        {
            txtMasinhvien.Clear();

        }

        private void btThem_Click(object sender, EventArgs e)
        {

        }
    }
}
