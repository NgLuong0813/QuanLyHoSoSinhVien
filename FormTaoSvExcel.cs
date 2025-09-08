using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Telerik.WinControls;
using xls = Microsoft.Office.Interop.Excel;

namespace QuanLiHoSoSinhVien
{
    public partial class FormTaoSvExcel : Telerik.WinControls.UI.RadForm
    {
        private String filename;
        KetNoiSql kn = new KetNoiSql();
        public FormTaoSvExcel()
        {
            InitializeComponent();
        }

        private void FormTaoSvExcel_Load(object sender, EventArgs e)
        {

        }
        private void ReadExcel()
        {
            //kiểm tra xem filename đã có dữ liệu chưa
            if (filename == null)
            {
                MessageBox.Show("Chưa chọn file");
            }
            else
            {
                xls.Application Excel = new xls.Application();// tạp một app làm việc mới
                // mở dữ liệu từ file
                Excel.Workbooks.Open(filename);
                //đọc dữ liệu từng sheet của excel
                foreach (xls.Worksheet wsheet in Excel.Worksheets)
                {
                    int i = 2;  //để đọc từng dòng của sheet bắt đầu từ dòng số 2
                    do
                    {
                        if (wsheet.Cells[i, 1].Value == null && wsheet.Cells[i, 2].Value == null )// && wsheet.Cells[i, 8].Value == null && wsheet.Cells[i, 9].Value == null
                           //&& wsheet.Cells[i, 10].Value == null && wsheet.Cells[i, 11].Value == null && wsheet.Cells[i, 12].Value == null && wsheet.Cells[i, 13].Value == null && wsheet.Cells[i, 14].Value == null && wsheet.Cells[i, 15].Value == null && wsheet.Cells[i, 16].Value == null && wsheet.Cells[i, 17].Value == null && wsheet.Cells[i, 18].Value == null && wsheet.Cells[i, 19].Value == null && wsheet.Cells[i, 20].Value == null)
                        {
                            break;
                        }
                        else
                        {
                            //Đổ dòng dữ liệu vào DB
                            ThemmoiSinhvien(wsheet.Cells[i, 1].Value, wsheet.Cells[i, 2].Value, wsheet.Cells[i, 3].Value,
                                wsheet.Cells[i, 4].Value, wsheet.Cells[i, 5].Value, wsheet.Cells[i, 6].Value,
                                 wsheet.Cells[i, 7].Value, wsheet.Cells[i, 8].Value);
                                
                            i++;
                        }
                    }
                    while (true);
                }
            }
        }
        private void ThemmoiSinhvien(string p_hodem, string p_ten, string p_gioitinh,
           /*string p_cmnd,*/
           
            string p_noisinh, string p_quequan, string p_dantoc, string p_manganh, string p_khoahoc)
        {


            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("SinhVien_InsertExcel", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@hodem", SqlDbType.NVarChar, 20).Value = p_hodem;
            cmd.Parameters.Add("@ten", SqlDbType.NVarChar, 10).Value = p_ten;
            //cmd.Parameters.Add("@ngaysinh", SqlDbType.Date).Value = p_ngaysinh;
            cmd.Parameters.Add("@gioitinh", SqlDbType.NVarChar, 10).Value = p_gioitinh;
            cmd.Parameters.Add("@noisinh", SqlDbType.NVarChar, 100).Value = p_noisinh;
            cmd.Parameters.Add("@quequan", SqlDbType.NVarChar, 50).Value = p_quequan;
            cmd.Parameters.Add("@dantoc", SqlDbType.NVarChar, 30).Value = p_dantoc;
            //cmd.Parameters.Add("@cmnd", SqlDbType.NVarChar,50).Value = p_cmnd;
            cmd.Parameters.Add("@manganh", SqlDbType.VarChar, 20).Value = p_manganh;
            cmd.Parameters.Add("@makhoahoc", SqlDbType.VarChar, 50).Value = p_khoahoc;
            // cmd.Parameters.Add("@")
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            connect.Close();
            
        }

        private void btOpen_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog f = new OpenFileDialog();
                f.Filter = "excel file |*.xls;*.xlsx";
                f.FilterIndex = 1; //trỏ vào vị trí đầu tiên của bộ lọc
                f.RestoreDirectory = true; // nhớ đường dẫn của lần truy cập trước
                f.Multiselect = false; //không cho phép chọn nhiều file 1 lúc
                if (f.ShowDialog() == DialogResult.OK)
                {
                    txtTenfile.Text = f.FileName;
                    filename = f.FileName;
                    ReadExcel();
                }
                //Hiển thị lên lưới
                SqlConnection conect = new SqlConnection(kn.con);
                conect.Open();
                SqlCommand cmd = new SqlCommand("Select * From Sinhvien", conect);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable tb = new DataTable();
                da.Fill(tb);
                cmd.Dispose();
                conect.Close();
                dtaDanhSach.DataSource = tb;
                dtaDanhSach.Refresh();
                MessageBox.Show("Them moi thanh cong");
                DialogResult chon = MessageBox.Show("Bạn có muốn cập nhập mã sinh viên ", "Thông Báo ", MessageBoxButtons.YesNo);
                if (chon == DialogResult.Yes)
                {
                    FormCapNhapLop cn = new FormCapNhapLop();
                    cn.Show();
                    this.Close();
                }
            }
            catch
            {
                MessageBox.Show("Liên hệ bên hệ thống");
            }
        }

        private void btCapNhap_Click(object sender, EventArgs e)
        {

        }
    }
}
