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
    public partial class FormThongtinSv : Telerik.WinControls.UI.RadForm
    {
       
        KetNoiSql kn = new KetNoiSql();
        public FormThongtinSv()
        {
            InitializeComponent();
        }

        private void FormThongtinSv_Load(object sender, EventArgs e)
        {
            Load_KhoaHoc();
            Load_Khoa();
            Load_luoi();

            Load_tinhTrang();
        }
        private void Load_Khoa()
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
            r["TenKhoa"] = "";
            r["MaKhoa"] = "";
            tb.Rows.InsertAt(r, 0);
            cbKhoa.DataSource = tb;
            cbKhoa.DisplayMember = "TenKhoa";
            cbKhoa.ValueMember = "MaKhoa";
        }
        private void Load_Nganh()
        {
            string p_makhoa = cbKhoa.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select MaNganh,TenNganh from Nganh,Khoa where Nganh.MaKhoa= Khoa.MaKhoa and Khoa.MaKhoa =N'" + p_makhoa + "'", connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["TenNganh"] = "";
            r["MaNganh"] = "";
            tb.Rows.InsertAt(r, 0);
            cbNganh.DataSource = tb;
            cbNganh.DisplayMember = "TenNganh";
            cbNganh.ValueMember = "MaNganh";
        }
        private void Load_KhoaHoc()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select * from KhoaHoc", connect);
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            DataRow r = tb.NewRow();
            r["TenKhoaHoc"] = "";
            r["MaKhoaHoc"] = "";
            tb.Rows.InsertAt(r, 0);
            cbKhoaHoc.DataSource = tb;
            cbKhoaHoc.DisplayMember = "TenKhoaHoc";
            cbKhoaHoc.ValueMember = "MaKhoaHoc";
        }

        private void cbKhoa_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            Load_Nganh();
        }
        private void Load_luoi()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select * from SinhVien", connect);
            /*cmd.CommandType = CommandType.StoredProcedure;
            cmd.ExecuteNonQuery();*/
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dtaDanhSach.DataSource = tb;
            dtaDanhSach.Refresh();
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            save();
        }
        private void save()
        {
            try
            {
                string p_hodem = txtHoDem.Text.Trim();
                string p_ten = txtTen.Text.Trim();
                DateTime p_ngaysinh = dtNgaySinh.Value;

                string p_noisinh = txtNoiSinh.Text.Trim();
                string p_quequan = txtQueQuan.Text.Trim();
                string p_dantoc = txtDanToc.Text.Trim();
                string p_tongiao = txtTonGiao.Text.Trim();

                string p_sdt = txtSdt.Text.Trim();
                string p_email = txtEmail.Text.Trim();
                DateTime p_vaotruong = dtVaoTruong.Value;
                DateTime p_vaodang = dtVaoDang.Value;
                string p_cmnd = txtCmt.Text.Trim();
                string p_hotencha = txtTenCha.Text.Trim();
                string p_hotenme = txtTenMe.Text.Trim();
                string p_diachilienhe = txtDiaChiLienhe.Text.Trim();
                string p_sdtlienlac = txtSdtBome.Text.Trim();
               

                int p_kt = 0;
                if (string.IsNullOrEmpty(p_hodem))
                {
                    txtHoDem.Focus();
                    txtHoDem.BackColor = Color.Aqua;

                    MessageBox.Show("Bạn chưa nhập đủ thông tin họ đệm . Vui lòng nhập lại!");
                }
                else if (string.IsNullOrEmpty(p_ten))
                {
                    txtTen.Focus();
                    txtTen.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa nhập đủ thông tin Ten. Vui lòng nhập lại!");
                }
                else if (string.IsNullOrEmpty(p_cmnd))
                {
                    txtCmt.Focus();
                    txtCmt.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa nhập đủ thông tin CMND . Vui lòng nhập lại!");
                }
                else if (string.IsNullOrEmpty(cbGioiTinh.Text))
                {
                    cbGioiTinh.Focus();
                    cbGioiTinh.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chon giới tính . Vui lòng chọn lại!");
                }
                else if (string.IsNullOrEmpty(cbQuocTich.Text))
                {
                    cbQuocTich.Focus();
                    cbQuocTich.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chọn quốc tịch . Vui lòng chọn lại!");
                }
                else if (string.IsNullOrEmpty(cbKhoaHoc.Text))
                {
                    cbKhoaHoc.Focus();
                    cbKhoaHoc.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chọn khoá hoc . Vui lòng chọn lại!");
                }
                else if (string.IsNullOrEmpty(cbKhoa.Text))
                {
                    cbKhoa.Focus();
                    cbKhoa.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chọn khoa . Vui lòng chọn lại!");
                }
                else if (string.IsNullOrEmpty(cbNganh.Text))
                {
                    cbNganh.Focus();
                    cbNganh.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chọn ngành . Vui lòng chọn lại!");

                }
                else if (string.IsNullOrEmpty(cbTinhTrang.Text))
                {
                    cbTinhTrang.Focus();
                    cbTinhTrang.BackColor = Color.Blue;
                    MessageBox.Show("Bạn chưa chọn tình trạng học . Vui lòng chọn lại!");

                }
                else
                {
                    string p_maTinhTrang = cbTinhTrang.SelectedValue.ToString();
                    string p_gioitinh = cbGioiTinh.SelectedItem.ToString();
                    string p_quoctich = cbQuocTich.SelectedItem.ToString();
                    string p_manganh = cbNganh.SelectedValue.ToString();
                    string p_khoahoc = cbKhoaHoc.SelectedValue.ToString();
                    Check_CMND(p_cmnd, ref p_kt);
                    if (p_kt == 1)
                    {
                        txtCmt.Focus();
                        txtCmt.BackColor = Color.Aqua;
                        MessageBox.Show("CMND đã tồn tại. Vui lòng nhập lại!");
                    }
                    else
                    {
                        SqlConnection connect = new SqlConnection(kn.con);
                        connect.Open();
                        SqlCommand cmd = new SqlCommand("SinhVien_Insert", connect);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("@hodem", SqlDbType.NVarChar, 20).Value = p_hodem;
                        cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 10).Value = p_ten;
                        cmd.Parameters.Add("@ngaysinh", SqlDbType.Date).Value = p_ngaysinh;
                        cmd.Parameters.Add("@gioitinh", SqlDbType.NVarChar, 10).Value = p_gioitinh;
                        cmd.Parameters.Add("@noisinh", SqlDbType.NVarChar, 100).Value = p_noisinh;
                        cmd.Parameters.Add("@quequan", SqlDbType.NVarChar, 50).Value = p_quequan;
                        cmd.Parameters.Add("@dantoc", SqlDbType.NVarChar, 30).Value = p_dantoc;
                        cmd.Parameters.Add("@tongiao", SqlDbType.NVarChar, 30).Value = p_tongiao;
                        cmd.Parameters.Add("@quoctich", SqlDbType.NVarChar, 30).Value = p_quoctich;
                        cmd.Parameters.Add("@sdt", SqlDbType.NVarChar, 50).Value = p_sdt;
                        cmd.Parameters.Add("@email", SqlDbType.VarChar, 30).Value = p_email;
                        cmd.Parameters.Add("@timevaotruong", SqlDbType.Date).Value = p_vaotruong;
                        cmd.Parameters.Add("@timevaodang", SqlDbType.Date).Value = p_vaodang;
                        cmd.Parameters.Add("@cmnd", SqlDbType.NVarChar, 50).Value = p_cmnd;
                        cmd.Parameters.Add("@hotencha", SqlDbType.NVarChar, 50).Value = p_hotencha;
                        cmd.Parameters.Add("@hotenme", SqlDbType.NVarChar, 50).Value = p_hotenme;
                        cmd.Parameters.Add("@diachilienhe", SqlDbType.NVarChar, 30).Value = p_diachilienhe;
                        cmd.Parameters.Add("@sodienthoailienlac", SqlDbType.NVarChar, 50).Value = p_sdtlienlac;
                        cmd.Parameters.Add("@manganh", SqlDbType.VarChar, 20).Value = p_manganh;
                        cmd.Parameters.Add("@makhoahoc", SqlDbType.VarChar, 50).Value = p_khoahoc;
                        cmd.Parameters.Add("@matinhtrang", SqlDbType.Int).Value = p_maTinhTrang;
                        cmd.Parameters.Add("@");
                        cmd.ExecuteNonQuery();
                        cmd.Dispose();
                        connect.Close();
                        MessageBox.Show("Them moi thanh cong");
                        Load_luoi();
                    }
                }
            }
            catch
            {
                MessageBox.Show("Bạn vui lòng nhập đúng thông tin  : ", "Thông báo");
            }
        }

        private void btSua_Click(object sender, EventArgs e)
        {
            try
            {


               // btSua.BackColor= Color.
               // btSua.ForeColor = Color.White;
               // btSua.BackColor = Color.Green;
              //  string p_malop = cbMaLop.Text.Trim();
                string p_hodem = txtHoDem.Text.Trim();
                string p_ten = txtTen.Text.Trim();
                DateTime p_ngaysinh = dtNgaySinh.Value;
                string p_gioitinh = cbGioiTinh.Text.Trim();
                string p_noisinh = txtNoiSinh.Text.Trim();
                string p_quequan = txtQueQuan.Text.Trim();
                string p_dantoc = txtDanToc.Text.Trim();
                string p_tongiao = txtTonGiao.Text.Trim();
                string p_quoctich = cbQuocTich.Text.Trim();
                string p_sdt = txtSdt.Text.Trim();
                string p_email = txtEmail.Text.Trim();
                DateTime p_vaotruong = dtVaoTruong.Value;
                DateTime p_vaodang = dtVaoDang.Value;
                string p_cmnd = txtCmt.Text.Trim();
                string p_hotencha = txtTenCha.Text.Trim();
                string p_hotenme = txtTenMe.Text.Trim();
                string p_diachilienhe = txtDiaChiLienhe.Text.Trim();
                string p_sdtlienlac = txtSdtBome.Text.Trim();
                // string p_makhoa = cbKhoa.SelectedValue.ToString();
                //string p_manganh = cbNganh.SelectedValue.ToString();
                string p_TinhTrang = cbTinhTrang.SelectedValue.ToString();
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();
                SqlCommand cmd = new SqlCommand("SinhVien_update", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@ID", SqlDbType.Int).Value = ID;
                cmd.Parameters.Add("@hodem", SqlDbType.NVarChar, 20).Value = p_hodem;
                cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 10).Value = p_ten;
                cmd.Parameters.Add("@ngaysinh", SqlDbType.Date).Value = p_ngaysinh;
                cmd.Parameters.Add("@gioitinh", SqlDbType.NVarChar, 10).Value = p_gioitinh;
                cmd.Parameters.Add("@noisinh", SqlDbType.NVarChar, 100).Value = p_noisinh;
                cmd.Parameters.Add("@quequan", SqlDbType.NVarChar, 50).Value = p_quequan;
                cmd.Parameters.Add("@dantoc", SqlDbType.NVarChar, 30).Value = p_dantoc;
                cmd.Parameters.Add("@tongiao", SqlDbType.NVarChar, 30).Value = p_tongiao;
                cmd.Parameters.Add("@quoctich", SqlDbType.NVarChar, 30).Value = p_quoctich;
                cmd.Parameters.Add("@sdt", SqlDbType.NVarChar, 50).Value = p_sdt;
                cmd.Parameters.Add("@email", SqlDbType.VarChar, 30).Value = p_email;
                cmd.Parameters.Add("@timevaotruong", SqlDbType.Date).Value = p_vaotruong;
                cmd.Parameters.Add("@timevaodang", SqlDbType.Date).Value = p_vaodang;
                cmd.Parameters.Add("@cmnd", SqlDbType.NVarChar, 50).Value = p_cmnd;
                cmd.Parameters.Add("@hotencha", SqlDbType.NVarChar, 50).Value = p_hotencha;
                cmd.Parameters.Add("@hotenme", SqlDbType.NVarChar, 50).Value = p_hotenme;
                cmd.Parameters.Add("@diachilienhe", SqlDbType.NVarChar, 30).Value = p_diachilienhe;
                cmd.Parameters.Add("@sodienthoailienlac", SqlDbType.NVarChar, 50).Value = p_sdtlienlac;
                cmd.Parameters.Add("@tinhtrang", SqlDbType.Int).Value = p_TinhTrang;
                //cmd.Parameters.Add("@manganh", SqlDbType.VarChar, 20).Value = p_manganh;
                //cmd.Parameters.Add("@makhoahoc", SqlDbType.VarChar, 50).Value = p_makhoahoc;

                cmd.ExecuteNonQuery();
                cmd.Dispose();
                connect.Close();
                MessageBox.Show("Sua moi thanh cong!");
                Load_luoi();
            }
            catch
            {
                MessageBox.Show("Lien he voi ben he thong!");
            }
        }

        private void Check_CMND(String p_cmnd, ref int p_kq)
        {
            // buoc 1: Tao ket noi DB
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();

            // buoc 2: tao doi tuong Command
            SqlCommand cmd = new SqlCommand("Check_CMND ", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@cmnd", SqlDbType.NVarChar, 20).Value = p_cmnd;
            SqlParameter kq = new SqlParameter("@kq", SqlDbType.Int);
            cmd.Parameters.Add(kq).Direction = ParameterDirection.Output;
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            p_kq = (int)kq.Value;
        }

        private void txtHoDem_Click(object sender, EventArgs e)
        {
            txtHoDem.BackColor = Color.White;
        }



        private void txtTen_Click(object sender, EventArgs e)
        {
            txtTen.BackColor = Color.White;
        }

        private void cbGioiTinh_Click(object sender, EventArgs e)
        {
            cbGioiTinh.BackColor = Color.White;
        }

        private void cbQuocTich_Click(object sender, EventArgs e)
        {
            cbQuocTich.BackColor = Color.White;
        }

        private void cbKhoaHoc_Click(object sender, EventArgs e)
        {
            cbKhoaHoc.BackColor = Color.White;
        }

        private void cbKhoa_Click(object sender, EventArgs e)
        {
            cbKhoa.BackColor = Color.White;
        }

        private void cbNganh_Click(object sender, EventArgs e)
        {
            cbNganh.BackColor = Color.White;
        }

        private void txtCmt_Click(object sender, EventArgs e)
        {
             txtCmt.BackColor = Color.White;
        }
        private int ID;

        private void dtaDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            try
            {
                btSua.Enabled = true;
                btXoa.Enabled = true;
                int i = e.RowIndex;

                ID = int.Parse(dtaDanhSach.Rows[i].Cells[0].Value.ToString());
                txtHoDem.Text = dtaDanhSach.Rows[i].Cells[1].Value.ToString();
                txtTen.Text = dtaDanhSach.Rows[i].Cells[2].Value.ToString();
                dtNgaySinh.Text = dtaDanhSach.Rows[i].Cells[3].Value.ToString();
                cbGioiTinh.Text = dtaDanhSach.Rows[i].Cells[4].Value.ToString();
                txtNoiSinh.Text = dtaDanhSach.Rows[i].Cells[5].Value.ToString();
                txtQueQuan.Text = dtaDanhSach.Rows[i].Cells[6].Value.ToString();
                txtDanToc.Text = dtaDanhSach.Rows[i].Cells[7].Value.ToString();
                txtTonGiao.Text = dtaDanhSach.Rows[i].Cells[8].Value.ToString();
                cbQuocTich.Text = dtaDanhSach.Rows[i].Cells[9].Value.ToString();
                txtSdt.Text = dtaDanhSach.Rows[i].Cells[10].Value.ToString();
                txtEmail.Text = dtaDanhSach.Rows[i].Cells[11].Value.ToString();
                dtVaoTruong.Text = dtaDanhSach.Rows[i].Cells[12].Value.ToString();
                dtVaoDang.Text = dtaDanhSach.Rows[i].Cells[13].Value.ToString();
                txtCmt.Text = dtaDanhSach.Rows[i].Cells[14].Value.ToString();
                txtTenCha.Text = dtaDanhSach.Rows[i].Cells[15].Value.ToString();
                txtTenMe.Text = dtaDanhSach.Rows[i].Cells[16].Value.ToString();
                txtSdtBome.Text = dtaDanhSach.Rows[i].Cells[17].Value.ToString();
                txtDiaChiLienhe.Text = dtaDanhSach.Rows[i].Cells[18].Value.ToString();
                cbTinhTrang.Text = dtaDanhSach.Rows[i].Cells[23].Value.ToString();
            }
            catch
            {
                MessageBox.Show("Lien hệ với bên hệ thống ");
            }
        }

        private void btXoa_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult dg = MessageBox.Show("Bạn có chắc chắn muốn xoá sinh viên này : ", "Thông báo", MessageBoxButtons.YesNo);
                if (dg == DialogResult.Yes)
                {
                    SqlConnection connect = new SqlConnection(kn.con);
                    connect.Open();
                    SqlCommand cmd = new SqlCommand("DELETE From SinhVien Where ID = N'" + ID + "'", connect);
                    cmd.ExecuteNonQuery();
                    cmd.Dispose();
                    connect.Close();
                    MessageBox.Show(" Ban da xoa  thanh cong ");
                    Load_luoi();
                }
            }
            catch
            {
                MessageBox.Show("Lien hệ với bên hệ thống ");
            }
            
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSV.Text))
            {
                MessageBox.Show("Bạn chưa nhập mã sinh viên ", "Thông báo");
            }
            else
            {


                string p_masv = txtMaSV.Text.Trim();
                SqlConnection connect = new SqlConnection(kn.con);
                connect.Open();

                SqlCommand cmd = new SqlCommand("TimKiem_SinhVien", connect);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
                cmd.ExecuteNonQuery();
                SqlDataAdapter dta = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                dta.Fill(tb);
                cmd.Dispose();
                connect.Close();
                dtaDanhSach.DataSource = tb;
                dtaDanhSach.Refresh();
            }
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
            /*DataRow r = tb.NewRow();
            r["TenTinhTrang"] = "";
            r["MaTinhTrang"] = "";
            tb.Rows.InsertAt(r, 0);*/
            cbTinhTrang.DataSource = tb;
            cbTinhTrang.DisplayMember = "TenTinhTrang";
            cbTinhTrang.ValueMember = "MaTinhTrang";
        }

        private void dtaDanhSach_Click(object sender, EventArgs e)
        {

        }
    }
}
