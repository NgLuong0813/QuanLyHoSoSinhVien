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
    public partial class FormCapNhapNganh : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();

        public FormCapNhapNganh()
        {
            InitializeComponent();
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            String p_MaNganh = txtmanganh.Text.Trim();
            String p_MaKhoa = cbmakhoa.SelectedValue.ToString();
            String p_TenNganh = txttennganh.Text.Trim();

            if (string.IsNullOrEmpty(p_TenNganh))
            {
                txttennganh.BackColor = Color.Aqua;
                MessageBox.Show("Bạn chưa nhập thông tin. Vui lòng nhập lại !");
            }
            else if (kiemtramanganh(txtmanganh.Text) == true)
            {
                MessageBox.Show("Mã ngành đã tồn tại");
            }

            else
            {
                SqlConnection con = new SqlConnection(kn.con);
                con.Open();
                SqlCommand cmd = new SqlCommand("Nganh_Insert", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@MaNganh ", SqlDbType.VarChar, 20).Value = p_MaNganh;
                cmd.Parameters.Add("@TenNganh", SqlDbType.NVarChar, 50).Value = p_TenNganh;
                cmd.Parameters.Add("@MaKhoa ", SqlDbType.VarChar, 20).Value = p_MaKhoa;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                con.Close();
                MessageBox.Show("Thêm mới thành công");
                load_luoi();
                Text_Clear();
            }
        }
        private void load_khoa()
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
            cbmakhoa.DataSource = tb;
            cbmakhoa.DisplayMember = "TenKhoa";
            cbmakhoa.ValueMember = "MaKhoa";
        }
        private void load_luoi()
        {
            String lg = "select Nganh.MaNganh, Nganh.TenNganh, Khoa.MaKhoa, Khoa.TenKhoa FROM Nganh, Khoa WHERE Nganh.MaKhoa = Khoa.MaKhoa";
            SqlConnection con = new SqlConnection(kn.con);
            con.Open();
            SqlCommand cmd = new SqlCommand(lg, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            cmd.Dispose();
            con.Close();
            da.Fill(tb);
            dgvnganh.DataSource = tb;
            dgvnganh.Refresh();
        }
        private void Text_Clear()
        {
            txtmanganh.Clear();
            //cbmakhoa.ResetText();
            txttennganh.Clear();
        }
        public bool kiemtramanganh(string MaNganh)
        {
            SqlConnection con = new SqlConnection(kn.con);
            con.Open();
            string sql = "select MaNganh From Nganh Where MaNganh='" + MaNganh + "'";
            SqlCommand cmd = new SqlCommand(sql, con);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read() == true)
            {
                con.Close();
                return true;
            }
            con.Close();
            return false;
        }

        private void FormCapNhapNganh_Load(object sender, EventArgs e)
        {
            load_khoa();
            load_luoi();
        }

        private void btThem_Click(object sender, EventArgs e)
        {
            Text_Clear();
        }

        private void cbmakhoa_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbmakhoa_SelectedIndexChanged(object sender, EventArgs e)
        {
            String lg = "select * from Nganh,Khoa where Nganh.MaKhoa = Khoa.MaKhoa and Nganh.MaKhoa = '"+cbmakhoa.SelectedValue+"'";
            SqlConnection con = new SqlConnection(kn.con);
            con.Open();
            SqlCommand cmd = new SqlCommand(lg, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            cmd.Dispose();
            con.Close();
            da.Fill(tb);
            dgvnganh.DataSource = tb;
            dgvnganh.Refresh();
        }
    }
}
