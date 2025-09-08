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
    public partial class FormGiaoVienCn : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormGiaoVienCn()
        {
            InitializeComponent();
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            tao_lop();
        }
        private void FormGiaoVienCn_Load(object sender, EventArgs e)
        {
            Load_luoi();
            load_Khoa();
        }
        private void Load_luoi()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            String lg = "Select ID,MaGv,HoTenGv,NgaySinh,SDT,Email,MaLop,TenKhoa From GiaoVienCN,Khoa Where GiaoVienCN.MaKhoa=Khoa.MaKhoa";
            SqlCommand cmd = new SqlCommand(lg, connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dataDanhSach.DataSource = tb;
            dataDanhSach.Refresh();
        }
        private void tao_lop()
        {
            String HoTen = txtHoten.Text;
            int SDT = Convert.ToInt32(txtSoDienThoai.Text);
            //int _MaId = Convert.ToInt32(txtIdLop.Text);
            String Email = txtEmail.Text;
            DateTime NgaySinh = dateNgaySinh.Value;
            String MaKhoa = cbKhoa.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            //String lg = "select * from SinhVien where MaSV = '"+ sv.maSv + "'";
            SqlCommand cmd = new SqlCommand("taoMaGv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.Add("@masv", SqlDbType.VarChar, 20).Value = sv.maSv;
            cmd.Parameters.Add("@HoTen", SqlDbType.NVarChar, 50).Value = HoTen;
            cmd.Parameters.Add("@nganhsinh", SqlDbType.Date).Value = NgaySinh;
            cmd.Parameters.Add("@Sdt", SqlDbType.Int).Value = SDT;
            cmd.Parameters.Add("@Email", SqlDbType.VarChar,50).Value = Email;
            cmd.Parameters.Add("@MaKhoa", SqlDbType.VarChar,20).Value = MaKhoa;
            
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            MessageBox.Show("Bạn đã input dữ liệu thành công");
            Load_luoi();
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

        private void dataDanhSach_RowPaint(object sender, Telerik.WinControls.UI.GridViewRowPaintEventArgs e)
        {

        }

        private void radGroupBox1_Click(object sender, EventArgs e)
        {

        }
        private int ID;
        private void btSua_Click(object sender, EventArgs e)
        {
            try
            {
                String HoTen = txtHoten.Text;
                string SDT = txtSoDienThoai.Text;
                String Email = txtEmail.Text;
                DateTime NgaySinh = dateNgaySinh.Value;
                //String MaKhoa = cbKhoa.SelectedValue.ToString();
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();
                SqlCommand cmd = new SqlCommand("GiaoVien_update", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                cmd.Parameters.Add("@HoTenGV", SqlDbType.NVarChar, 50).Value = HoTen;
                cmd.Parameters.Add("@NgaySinh", SqlDbType.Date).Value = NgaySinh;
                cmd.Parameters.Add("@SDT", SqlDbType.Int).Value = SDT;
                cmd.Parameters.Add("@Email", SqlDbType.VarChar, 20).Value = Email;
                cmd.ExecuteNonQuery();
                cmd.Dispose();
                connect.Close();
                MessageBox.Show("Sua moi thanh cong!");
                Load_luoi();
            }
            catch
            {
                MessageBox.Show("Bạn xem lai");
            }
        }

        private void dataDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            ID = int.Parse(dataDanhSach.Rows[i].Cells[0].Value.ToString());
            txtHoten.Text = dataDanhSach.Rows[i].Cells[2].Value.ToString();
            dateNgaySinh.Text = dataDanhSach.Rows[i].Cells[3].Value.ToString();
            txtSoDienThoai.Text = dataDanhSach.Rows[i].Cells[4].Value.ToString();
            txtEmail.Text = dataDanhSach.Rows[i].Cells[5].Value.ToString();
        }

     
    }
}
