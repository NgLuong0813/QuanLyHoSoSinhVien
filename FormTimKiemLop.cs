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
    public partial class FormTimKiemLop : Telerik.WinControls.UI.RadForm
    {
        KetNoiSql kn = new KetNoiSql();
        public FormTimKiemLop()
        {
            InitializeComponent();
        }

        private void FormTimKiemLop_Load(object sender, EventArgs e)
        {
            Load_luoi();
            Load_Lop();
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
        }

        private void Load_luoi()
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("Select MaSV,HoDem,Ten,GioiTinh,Lop.MaLop, Nganh.TenNganh From SinhVien, Lop, Nganh, KhoaHoc where SinhVien.MaLop=Lop.ID and SinhVien.MaKhoaHoc=KhoaHoc.MaKhoaHoc and SinhVien.MaNganh=Nganh.MaNganh ", connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvDanhSach.DataSource = tb;
            dgvDanhSach.Refresh();
        }
    

        private void dgvDanhSach_CellClick(object sender, Telerik.WinControls.UI.GridViewCellEventArgs e)
        {
            int i = e.RowIndex;
            cbLop.Text = dgvDanhSach.Rows[i].Cells[0].Value.ToString();
           
        }

        private void cbLop_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {

        }

        private void cbLop_SelectedIndexChanged_1(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("Select MaSV,HoDem,Ten,GioiTinh,Lop.MaLop, Nganh.TenNganh From SinhVien, Lop, Nganh, KhoaHoc where SinhVien.MaLop=Lop.ID and SinhVien.MaKhoaHoc=KhoaHoc.MaKhoaHoc and SinhVien.MaNganh=Nganh.MaNganh and Lop.MaLop = '"+cbLop.SelectedValue+"' ", connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvDanhSach.DataSource = tb;
            dgvDanhSach.Refresh();
            int dem = 0;
            for (int i = 0; i < dgvDanhSach.RowCount; i++)
            {
                dem++;
            }
            lbTongSo.Text = Convert.ToString(dem);
        }
        public void ExportExcel(DataTable tb, string sheetname)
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
            Microsoft.Office.Interop.Excel.Range head = oSheet.get_Range("A1", "F1");
            head.MergeCells = true;
            head.Value2 = "DANH SACH SINH VIÊN";
            head.Font.Bold = true;
            head.Font.Name = "Tahoma";
            head.Font.Size = "18";
            head.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
            // Tạo tiêu đề cột 
            Microsoft.Office.Interop.Excel.Range cl1 = oSheet.get_Range("A3", "A3");
            cl1.Value2 = "MÃ SINH VIÊN";
            cl1.ColumnWidth = 7.5;
            Microsoft.Office.Interop.Excel.Range cl2 = oSheet.get_Range("B3", "B3");
            cl2.Value2 = "HỌ ĐỆM";

            cl2.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl3 = oSheet.get_Range("C3", "C3");
            cl3.Value2 = "TEN";
            cl3.ColumnWidth = 40.0;
            Microsoft.Office.Interop.Excel.Range cl4 = oSheet.get_Range("D3", "D3");
            cl4.Value2 = "GIOI TINH";
            cl4.ColumnWidth = 15.0;
            Microsoft.Office.Interop.Excel.Range cl5 = oSheet.get_Range("E3", "E3");
            cl5.Value2 = "TEN lOP";
            cl5.ColumnWidth = 25.0;
            Microsoft.Office.Interop.Excel.Range cl6 = oSheet.get_Range("F3", "F3");
            cl6.Value2 = "TEN NGANH";
            cl6.ColumnWidth = 15.0;
      
            Microsoft.Office.Interop.Excel.Range rowHead = oSheet.get_Range("A3", "F3");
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

        private void btXuatEX_Click(object sender, EventArgs e)
        {
            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand("Select MaSV,HoDem,Ten,GioiTinh,Lop.MaLop, Nganh.TenNganh From SinhVien, Lop, Nganh, KhoaHoc where SinhVien.MaLop=Lop.ID and SinhVien.MaKhoaHoc=KhoaHoc.MaKhoaHoc and SinhVien.MaNganh=Nganh.MaNganh and Lop.MaLop = '" + cbLop.SelectedValue + "' ", connect);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable tb = new DataTable();
            da.Fill(tb);
            cmd.Dispose();
            connect.Close();
            dgvDanhSach.DataSource = tb;
            ExportExcel(tb, "DANH SACH SINH VIEN");
        }
    }
}
