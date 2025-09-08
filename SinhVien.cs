using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLiHoSoSinhVien
{
    public class SinhVien
    {
        public String maSv { set; get; }
        public String hoDem;
        public String ten;
        public DateTime ngaySinh;
        public String gioiTinh;
        public String noiSinh;
        public String queQuan;
        public String danToc;
        public String tonGiao;
        public String quocTich;
        public int soDienThoai;
        public String email;
        public DateTime timeVaotruong;
        public DateTime timeRatruong;
        public DateTime timeVaodang;
        public int soCMND;
        public String tenCha;
        public String tenMe;
        public String diaChilienHe;
        public int sdtLienhe;
        public String maLop;
        public String tenLop;
        public String maNganh;
        public String tenNganh;
        public String maKhoa;
        public String tenKhoa;
        public String khenThuong;
        public String kyLuat;
        public String hocBong;
        public String ngaySinh_txt;
        public String conver_SDT(String sdt_cv)
        {
            
            sdt_cv = Convert.ToString(soDienThoai);
            return sdt_cv;
        }

    }
}
