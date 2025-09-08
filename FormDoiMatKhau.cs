using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLiHoSoSinhVien
{
    public partial class FormDoiMatKhau : Form
    {
        KetNoiSql kn = new KetNoiSql();
      

        public FormDoiMatKhau()
        {
            InitializeComponent();
        }
        
        private void FormDoiMatKhau_Load(object sender, EventArgs e)
        {
           
            txtTenAdmin.Text = Form1.chuyenTen;

        }

        private void btDoiPass_Click(object sender, EventArgs e)
        {
            if(txtMatkhauCu.Text == Form1.chuyenPass)
            {
                if(txtMatKhauMoi.Text == txtXacnhan.Text)
                {
                    SqlConnection conect = new SqlConnection(kn.con);
                    conect.Open();
                    SqlCommand cmd = new SqlCommand("Login_update", conect);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@mkmoi", SqlDbType.NVarChar, 10).Value = txtMatKhauMoi.Text;
                    cmd.Parameters.Add("@tendangnhap", SqlDbType.VarChar, 50).Value = txtTenAdmin.Text;
                    cmd.ExecuteNonQuery();
                    SqlDataAdapter dta = new SqlDataAdapter(cmd);
                    DataTable tb = new DataTable();
                    dta.Fill(tb);
                    cmd.Dispose();
                    conect.Close();
                    MessageBox.Show("Đổi mật khẩu thành công");
                }    
                else
                {
                    MessageBox.Show("Mật khẩu mới không trùng");
                }    
            }
            else
            {
                MessageBox.Show("Mật khẩu cũ không đúng");
            } 
                
        }

        private void btThoa_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
