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
    public partial class FormTimKiemHocBong : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormTimKiemHocBong()
        {
            InitializeComponent();
        }

        private void FormTimKiemHocBong_Load(object sender, EventArgs e)
        {
            Load_KhoaHoc();
            Load_Khoa();
            Load_Lop();
           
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
            SqlCommand cmd = new SqlCommand("select MaNganh,TenNganh from Nganh,Khoa where Nganh.MaKhoa= Khoa.MaKhoa and Khoa.MaKhoa ='" + p_makhoa + "'", connect);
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
            //}
        }
        private void Load_Lop()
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
            //}
        }
        private void cbKhoa_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

            Load_Nganh();
        }
        private void load_Lop()
        {
            string p_khoahoc = cbKhoaHoc.SelectedValue.ToString();
            string p_Nganh = cbNganh.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("select MaLop,TenLop from Lop,Nganh n,KhoaHoc where Lop.MaNganh=n.MaNganh and KhoaHoc.MaKhoaHoc=Lop.MaKhoaHoc and n.MaNganh='"+ p_Nganh + "' and KhoaHoc.MaKhoaHoc='"+ p_khoahoc + "'", connect);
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

        private void cbNganh_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            //Load_Lop();
        }

        private void cbKhoaHoc_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            // Load_Lop();
           
        }

        private void btTimKiem_Click(object sender, EventArgs e)
        {
            timKiem();
            btXuatEX.Enabled = true;
            int dem = 0;
            for (int i = 0; i < dgvhocbong.RowCount; i++)
            {
                dem++;
            }
            lbTongSo.Text = Convert.ToString(dem);
        }
        private void timKiem()
        {
            dgvhocbong.DataSource = null;// vô hiệu hóa nguồn dữ liệu:
            dgvhocbong.Rows.Clear();//Sau đó xóa các hàng:
            dgvhocbong.Refresh();
            //string p_masv = txtMasinhvien.Text.Trim();
            string p_maNganh = cbNganh.SelectedValue.ToString();
            string p_maLop = cbLop.SelectedValue.ToString();
            string maKhoahoc = cbKhoaHoc.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("HocBong_TimKiemSV", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.Parameters.Add("@manganh ", SqlDbType.VarChar, 20).Value = p_maNganh;
            cmd.Parameters.Add("@malop", SqlDbType.VarChar, 20).Value = p_maLop;
            cmd.Parameters.Add("@makhoahoc", SqlDbType.VarChar, 20).Value = maKhoahoc;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvhocbong.DataSource = tb;
            dgvhocbong.Refresh();
        }

        private void txtMasinhvien_Click(object sender, EventArgs e)
        {
            //txtMasinhvien.Text = "";
        }
       
        private void btTimSV_Click(object sender, EventArgs e)
        {
          //  string p_masv = txtMasinhvien.Text.Trim();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("HocBong_TimKiemMaSv", connect);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvhocbong.DataSource = tb;
            dgvhocbong.Refresh();
            ExportExcel(tb, "DANH SACH SINH VIEN");
        }

        private void btTaoMoi_Click(object sender, EventArgs e)
        {
            btXuatEX.Enabled = false;
           // txtMasinhvien.Text = "";
            cbKhoaHoc.SelectedValue = "";
            cbNganh.SelectedValue = "";
            cbKhoa.SelectedValue = "";
            cbLop.SelectedValue = "";

            this.dgvhocbong.DataSource = null;// vô hiệu hóa nguồn dữ liệu:
            this.dgvhocbong.Rows.Clear();//Sau đó xóa các hàng:
            dgvhocbong.Refresh();

        }

        private void btXuatEX_Click(object sender, EventArgs e)
        {
            string p_maNganh = cbNganh.SelectedValue.ToString();
            string p_maLop = cbLop.SelectedValue.ToString();
            string maKhoahoc = cbKhoaHoc.SelectedValue.ToString();
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("HocBong_TimKiemSV", connect);
            cmd.CommandType = CommandType.StoredProcedure;
           //cmd.Parameters.Add("@masv ", SqlDbType.VarChar, 20).Value = p_masv;
            cmd.Parameters.Add("@manganh ", SqlDbType.VarChar, 20).Value = p_maNganh;
            cmd.Parameters.Add("@malop", SqlDbType.VarChar, 20).Value = p_maLop;
            cmd.Parameters.Add("@makhoahoc", SqlDbType.VarChar, 20).Value = maKhoahoc;
            cmd.ExecuteNonQuery();
            SqlDataAdapter dta = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            dta.Fill(tb);
            cmd.Dispose();
            connect.Close();

            dgvhocbong.DataSource = tb;
            ExportExcel(tb, "DANH SACH SINH VIEN");
        }
        public void ExportExcel(DataTable tb, string sheetname)
        {
            try
            {


                //Tạo các đối tượng Excel

                Microsoft.Office.Interop.Excel.Application oExcel = new Microsoft.Office.Interop.Excel.Application();
                Microsoft.Office.Interop.Excel.Workbooks oBooks;
                Microsoft.Office.Interop.Excel.Sheets oSheets;
                Microsoft.Office.Interop.Excel.Workbook oBook;
                Microsoft.Office.Interop.Excel.Worksheet oSheet;
                //Tạo mới một Excel WorkBook 
                oExcel.Visible = true;
                oExcel.DisplayAlerts = false;
                oExcel.Application.SheetsInNewWorkbook = 1;
                oBooks = oExcel.Workbooks;
                oBook = (Microsoft.Office.Interop.Excel.Workbook)(oExcel.Workbooks.Add(Type.Missing));
                oSheets = oBook.Worksheets;
                oSheet = (Microsoft.Office.Interop.Excel.Worksheet)oSheets.get_Item(1);
                oSheet.Name = sheetname;
                // Tạo phần đầu nếu muốn
                Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "J1");
                head.MergeCells = true;
                head.Value2 = "DANH SACH HOC BONG CỦA SINH VIÊN";
                head.Font.Bold = true;
                head.Font.Name = "Tahoma";
                head.Font.Size = "18";
                head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                // Tạo tiêu đề cột 
                Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
                cl1.Value2 = "STT";
                cl1.ColumnWidth = 7.5;
                Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
                cl2.Value2 = "MÃ SINH VIÊN";

                cl2.ColumnWidth = 25.0;
                Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");
                cl3.Value2 = "HỌ ĐỆM";
                cl3.ColumnWidth = 40.0;
                Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");
                cl4.Value2 = "TEN";
                cl4.ColumnWidth = 15.0;
                Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");
                cl5.Value2 = "TEN lOP";
                cl5.ColumnWidth = 25.0;
                Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");
                cl6.Value2 = "TEN NGANH";
                cl6.ColumnWidth = 15.0;
                Microsoft.Office.Interop.Excel.Range cl7 = oSheet.get_Range("G3", "G3");
                cl7.Value2 = "TEN HOC BONG";
                cl7.ColumnWidth = 20;
                Microsoft.Office.Interop.Excel.Range cl8 = oSheet.get_Range("H3", "H3");
                cl8.Value2 = "TEN KY";
                cl8.ColumnWidth = 15.0;
                Microsoft.Office.Interop.Excel.Range cl9 = oSheet.get_Range("I3", "I3");
                cl9.Value2 = "NAM HOC";
                cl9.ColumnWidth = 15.0;
                Microsoft.Office.Interop.Excel.Range c20 = oSheet.get_Range("J3", "J3");
                c20.Value2 = "GHI CHÚ";
                c20.ColumnWidth = 15.0;
                Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "J3");
                rowHead.Font.Bold = true;
                // Kẻ viền
                rowHead.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
                // Thiết lập màu nền
                rowHead.Interior.ColorIndex = 15;
                rowHead.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                // Tạo mảng đối tượng để lưu dữ toàn bồ dữ liệu trong DataTable,
                // vì dữ liệu được được gán vào các Cell trong Excel phải thông qua object thuần.
                object[,] arr = new object[tb.Rows.Count, tb.Columns.Count];
                //Chuyển dữ liệu từ DataTable vào mảng đối tượng
                for (int r = 0; r < tb.Rows.Count; r++)
                {
                    DataRow dr = tb.Rows[r];
                    for (int c = 0; c < tb.Columns.Count; c++)

                    {
                        arr[r, c] = dr[c];
                    }
                }
                //Thiết lập vùng điền dữ liệu
                int rowStart = 4;
                int columnStart = 1;
                int rowEnd = rowStart + tb.Rows.Count - 1;
                int columnEnd = tb.Columns.Count;
                // Ô bắt đầu điền dữ liệu
                Microsoft.Office.Interop.Excel.Range c1 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowStart, columnStart];
                // Ô kết thúc điền dữ liệu
                Microsoft.Office.Interop.Excel.Range c2 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnEnd];
                // Lấy về vùng điền dữ liệu
                Microsoft.Office.Interop.Excel.Range range = oSheet.get_Range(c1, c2);
                //Điền dữ liệu vào vùng đã thiết lập
                range.Value2 = arr;
                // Kẻ viền
                range.Borders.LineStyle = Microsoft.Office.Interop.Excel.Constants.xlSolid;
                // Căn giữa cột STT
                Microsoft.Office.Interop.Excel.Range c3 = (Microsoft.Office.Interop.Excel.Range)oSheet.Cells[rowEnd, columnStart];
                Microsoft.Office.Interop.Excel.Range c4 = oSheet.get_Range(c1, c3);
                oSheet.get_Range(c3, c4).HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            }
            catch
            {
                MessageBox.Show("Mời bạn xem lại");
            }
        }
    }
}
