
namespace QuanLiHoSoSinhVien
{
    partial class FormDoiMatKhau
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtXacnhan = new System.Windows.Forms.TextBox();
            this.txtMatKhauMoi = new System.Windows.Forms.TextBox();
            this.txtMatkhauCu = new System.Windows.Forms.TextBox();
            this.txtTenAdmin = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btThoa = new Telerik.WinControls.UI.RadButton();
            this.btDoiPass = new Telerik.WinControls.UI.RadButton();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btThoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btDoiPass)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(240, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 42);
            this.label1.TabIndex = 0;
            this.label1.Text = "Đổi mật khẩu";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(21, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(76, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Tên Admin";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(85, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Mật khẩu cũ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(21, 124);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "Mật khẩu mới";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtXacnhan);
            this.groupBox1.Controls.Add(this.txtMatKhauMoi);
            this.groupBox1.Controls.Add(this.txtMatkhauCu);
            this.groupBox1.Controls.Add(this.txtTenAdmin);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(44, 104);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(518, 224);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Đổi mật khẩu";
            // 
            // txtXacnhan
            // 
            this.txtXacnhan.Location = new System.Drawing.Point(189, 167);
            this.txtXacnhan.Name = "txtXacnhan";
            this.txtXacnhan.Size = new System.Drawing.Size(278, 22);
            this.txtXacnhan.TabIndex = 8;
            this.txtXacnhan.UseSystemPasswordChar = true;
            // 
            // txtMatKhauMoi
            // 
            this.txtMatKhauMoi.Location = new System.Drawing.Point(189, 124);
            this.txtMatKhauMoi.Name = "txtMatKhauMoi";
            this.txtMatKhauMoi.Size = new System.Drawing.Size(278, 22);
            this.txtMatKhauMoi.TabIndex = 7;
            this.txtMatKhauMoi.UseSystemPasswordChar = true;
            // 
            // txtMatkhauCu
            // 
            this.txtMatkhauCu.Location = new System.Drawing.Point(189, 80);
            this.txtMatkhauCu.Name = "txtMatkhauCu";
            this.txtMatkhauCu.Size = new System.Drawing.Size(278, 22);
            this.txtMatkhauCu.TabIndex = 6;
            this.txtMatkhauCu.UseSystemPasswordChar = true;
            // 
            // txtTenAdmin
            // 
            this.txtTenAdmin.Enabled = false;
            this.txtTenAdmin.Location = new System.Drawing.Point(189, 37);
            this.txtTenAdmin.Name = "txtTenAdmin";
            this.txtTenAdmin.Size = new System.Drawing.Size(278, 22);
            this.txtTenAdmin.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 167);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(130, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "Xác nhận mật khẩu\r\n";
            // 
            // btThoa
            // 
            this.btThoa.Location = new System.Drawing.Point(233, 383);
            this.btThoa.Name = "btThoa";
            this.btThoa.Size = new System.Drawing.Size(137, 30);
            this.btThoa.TabIndex = 5;
            this.btThoa.Text = "Thoát";
            this.btThoa.Click += new System.EventHandler(this.btThoa_Click);
            // 
            // btDoiPass
            // 
            this.btDoiPass.Location = new System.Drawing.Point(425, 383);
            this.btDoiPass.Name = "btDoiPass";
            this.btDoiPass.Size = new System.Drawing.Size(137, 30);
            this.btDoiPass.TabIndex = 6;
            this.btDoiPass.Text = "Đổi pass";
            this.btDoiPass.Click += new System.EventHandler(this.btDoiPass_Click);
            // 
            // FormDoiMatKhau
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(671, 450);
            this.Controls.Add(this.btDoiPass);
            this.Controls.Add(this.btThoa);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "FormDoiMatKhau";
            this.Text = "Đổi mật khẩu";
            this.Load += new System.EventHandler(this.FormDoiMatKhau_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btThoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btDoiPass)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtXacnhan;
        private System.Windows.Forms.TextBox txtMatKhauMoi;
        private System.Windows.Forms.TextBox txtMatkhauCu;
        private System.Windows.Forms.TextBox txtTenAdmin;
        private System.Windows.Forms.Label label5;
        private Telerik.WinControls.UI.RadButton btThoa;
        private Telerik.WinControls.UI.RadButton btDoiPass;
    }
}