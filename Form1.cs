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
    public partial class Form1 : Form
    {
        static String _IDLogin;
        static String _PassWord;
        public static string chuyenTen
        {
            get { return _IDLogin; }
            set { _IDLogin = value; }
        }
        public static string chuyenPass
        {
            get { return _PassWord; }
            set { _PassWord = value; }
        }
        public Form1()
        {
            InitializeComponent();
        }
        KetNoiSql kn = new KetNoiSql();

        private void txtUsername_Click(object sender, EventArgs e)
        {
            txtUsername.Text = "";//chuyen text ve rong
            txtUsername.ForeColor = Color.Black;//cho mau thanh chu thanh mau den
        }

        private void txtPass_Click(object sender, EventArgs e)
        {
            txtPass.Text = "";
            txtPass.UseSystemPasswordChar = true;
            txtPass.ForeColor = Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult chon = MessageBox.Show("Bạn có muốn thoát ","Thông Báo ", MessageBoxButtons.YesNo);
            if(chon == DialogResult.Yes)
            {
                Application.Exit();
            }    
        }
        
        private void btbLogin_Click(object sender, EventArgs e)
        {
            Login();
            
        }

        private void cbxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            if (cbxShowPass.Checked == true)
            {
                txtPass.UseSystemPasswordChar = false;
            }
            else
                txtPass.UseSystemPasswordChar = true;
        }
        private void Login()
        {
            //UserLogin us = new UserLogin();
             _IDLogin = txtUsername.Text.Trim();
             _PassWord = txtPass.Text.Trim();

            String lg = "Select * from TaiKhoan Where UserName = '" + _IDLogin + "' and MatKhau = '"
                + _PassWord + "'";

            SqlConnection connect = new SqlConnection(kn.con);
            connect.Open();
            SqlCommand cmd = new SqlCommand(lg,connect);
            SqlDataReader dta = cmd.ExecuteReader();//ham doc du lieu sql
            if(dta.Read() == true)
            {
                MessageBox.Show("Dang nhap thanh cong  ");
                
                FormCha fc = new FormCha();
                
                fc.Show();
                //this.Close();
                this.Hide();
                
            }   
            else
                MessageBox.Show("Dang nhap that bai ");

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btDoiPass_Click(object sender, EventArgs e)
        {
            //doiPas();
        }
       
    }
}
