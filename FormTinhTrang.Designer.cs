namespace QuanLiHoSoSinhVien
{
    partial class FormTinhTrang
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn1 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn2 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn3 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn4 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn5 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn6 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn7 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dtaDanhSach = new Telerik.WinControls.UI.RadGridView();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.radGroupBox2 = new Telerik.WinControls.UI.RadGroupBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.lbTongSo = new System.Windows.Forms.Label();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel8 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.btThemMoi = new Telerik.WinControls.UI.RadButton();
            this.btTimKiem = new Telerik.WinControls.UI.RadButton();
            this.cbTinhTrang = new Telerik.WinControls.UI.RadDropDownList();
            this.btSua = new Telerik.WinControls.UI.RadButton();
            this.txtMaSv = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.cbLop = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).BeginInit();
            this.radGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btThemMoi)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btTimKiem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTinhTrang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btSua)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaSv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // dtaDanhSach
            // 
            this.dtaDanhSach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.dtaDanhSach.Cursor = System.Windows.Forms.Cursors.Default;
            this.dtaDanhSach.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dtaDanhSach.ForeColor = System.Drawing.Color.Black;
            this.dtaDanhSach.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dtaDanhSach.Location = new System.Drawing.Point(30, 34);
            this.dtaDanhSach.Margin = new System.Windows.Forms.Padding(4);
            // 
            // 
            // 
            this.dtaDanhSach.MasterTemplate.AllowAddNewRow = false;
            this.dtaDanhSach.MasterTemplate.AllowDragToGroup = false;
            gridViewTextBoxColumn1.EnableExpressionEditor = false;
            gridViewTextBoxColumn1.FieldName = "STT";
            gridViewTextBoxColumn1.HeaderText = "STT";
            gridViewTextBoxColumn1.MinWidth = 6;
            gridViewTextBoxColumn1.Name = "STT";
            gridViewTextBoxColumn1.Width = 98;
            gridViewTextBoxColumn2.EnableExpressionEditor = false;
            gridViewTextBoxColumn2.FieldName = "MaSV";
            gridViewTextBoxColumn2.HeaderText = "Mã sinh viên";
            gridViewTextBoxColumn2.MinWidth = 6;
            gridViewTextBoxColumn2.Name = "MaSV";
            gridViewTextBoxColumn2.Width = 189;
            gridViewTextBoxColumn3.EnableExpressionEditor = false;
            gridViewTextBoxColumn3.FieldName = "HoDem";
            gridViewTextBoxColumn3.HeaderText = "Họ đệm";
            gridViewTextBoxColumn3.MinWidth = 6;
            gridViewTextBoxColumn3.Name = "HoDem";
            gridViewTextBoxColumn3.Width = 206;
            gridViewTextBoxColumn4.EnableExpressionEditor = false;
            gridViewTextBoxColumn4.FieldName = "Ten";
            gridViewTextBoxColumn4.HeaderText = "Tên";
            gridViewTextBoxColumn4.MinWidth = 6;
            gridViewTextBoxColumn4.Name = "Ten";
            gridViewTextBoxColumn4.Width = 139;
            gridViewTextBoxColumn5.EnableExpressionEditor = false;
            gridViewTextBoxColumn5.FieldName = "GioiTinh";
            gridViewTextBoxColumn5.HeaderText = "Giới tính";
            gridViewTextBoxColumn5.MinWidth = 6;
            gridViewTextBoxColumn5.Name = "GioiTinh";
            gridViewTextBoxColumn5.Width = 122;
            gridViewTextBoxColumn6.EnableExpressionEditor = false;
            gridViewTextBoxColumn6.FieldName = "MaLop";
            gridViewTextBoxColumn6.HeaderText = "Mã lớp";
            gridViewTextBoxColumn6.MinWidth = 6;
            gridViewTextBoxColumn6.Name = "MaLop";
            gridViewTextBoxColumn6.Width = 152;
            gridViewTextBoxColumn7.EnableExpressionEditor = false;
            gridViewTextBoxColumn7.FieldName = "TenTinhTrang";
            gridViewTextBoxColumn7.HeaderText = "Tình trạng học";
            gridViewTextBoxColumn7.MinWidth = 6;
            gridViewTextBoxColumn7.Name = "TenTinhTrang";
            gridViewTextBoxColumn7.Width = 130;
            this.dtaDanhSach.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6,
            gridViewTextBoxColumn7});
            this.dtaDanhSach.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dtaDanhSach.Name = "dtaDanhSach";
            this.dtaDanhSach.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dtaDanhSach.Size = new System.Drawing.Size(785, 363);
            this.dtaDanhSach.TabIndex = 0;
            this.dtaDanhSach.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dtaDanhSach_CellClick);
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.dtaDanhSach);
            this.radGroupBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radGroupBox1.HeaderText = "Danh sách sinh viên";
            this.radGroupBox1.Location = new System.Drawing.Point(21, 167);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(837, 403);
            this.radGroupBox1.TabIndex = 1;
            this.radGroupBox1.Text = "Danh sách sinh viên";
            // 
            // radGroupBox2
            // 
            this.radGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox2.Controls.Add(this.checkBox1);
            this.radGroupBox2.Controls.Add(this.lbTongSo);
            this.radGroupBox2.Controls.Add(this.radLabel2);
            this.radGroupBox2.Controls.Add(this.radLabel8);
            this.radGroupBox2.Controls.Add(this.radLabel5);
            this.radGroupBox2.Controls.Add(this.btThemMoi);
            this.radGroupBox2.Controls.Add(this.btTimKiem);
            this.radGroupBox2.Controls.Add(this.cbTinhTrang);
            this.radGroupBox2.Controls.Add(this.btSua);
            this.radGroupBox2.Controls.Add(this.txtMaSv);
            this.radGroupBox2.Controls.Add(this.radLabel3);
            this.radGroupBox2.Controls.Add(this.cbLop);
            this.radGroupBox2.Controls.Add(this.radLabel1);
            this.radGroupBox2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radGroupBox2.HeaderText = "Thông tin";
            this.radGroupBox2.Location = new System.Drawing.Point(21, 24);
            this.radGroupBox2.Name = "radGroupBox2";
            this.radGroupBox2.Size = new System.Drawing.Size(837, 137);
            this.radGroupBox2.TabIndex = 2;
            this.radGroupBox2.Text = "Thông tin";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(681, 30);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(92, 23);
            this.checkBox1.TabIndex = 42;
            this.checkBox1.Text = "checkBox1";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // lbTongSo
            // 
            this.lbTongSo.AutoSize = true;
            this.lbTongSo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongSo.Location = new System.Drawing.Point(675, 31);
            this.lbTongSo.Name = "lbTongSo";
            this.lbTongSo.Size = new System.Drawing.Size(0, 19);
            this.lbTongSo.TabIndex = 41;
            // 
            // radLabel2
            // 
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel2.Location = new System.Drawing.Point(592, 29);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(66, 25);
            this.radLabel2.TabIndex = 40;
            this.radLabel2.Text = "Tổng số";
            // 
            // radLabel8
            // 
            this.radLabel8.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel8.ForeColor = System.Drawing.Color.Red;
            this.radLabel8.Location = new System.Drawing.Point(318, 21);
            this.radLabel8.Name = "radLabel8";
            this.radLabel8.Size = new System.Drawing.Size(14, 23);
            this.radLabel8.TabIndex = 19;
            this.radLabel8.Text = "*";
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(281, 34);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(43, 22);
            this.radLabel5.TabIndex = 4;
            this.radLabel5.Text = "Lớp:";
            // 
            // btThemMoi
            // 
            this.btThemMoi.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btThemMoi.Location = new System.Drawing.Point(592, 74);
            this.btThemMoi.Name = "btThemMoi";
            this.btThemMoi.Size = new System.Drawing.Size(165, 38);
            this.btThemMoi.TabIndex = 7;
            this.btThemMoi.Text = "Thêm mới";
            this.btThemMoi.Click += new System.EventHandler(this.btThemMoi_Click);
            // 
            // btTimKiem
            // 
            this.btTimKiem.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btTimKiem.Image = global::QuanLiHoSoSinhVien.Properties.Resources.telegram_icon;
            this.btTimKiem.Location = new System.Drawing.Point(434, 74);
            this.btTimKiem.Name = "btTimKiem";
            this.btTimKiem.Size = new System.Drawing.Size(152, 38);
            this.btTimKiem.TabIndex = 6;
            this.btTimKiem.Text = "Tìm kiếm";
            this.btTimKiem.Click += new System.EventHandler(this.btTimKiem_Click);
            // 
            // cbTinhTrang
            // 
            this.cbTinhTrang.Location = new System.Drawing.Point(129, 76);
            this.cbTinhTrang.Name = "cbTinhTrang";
            this.cbTinhTrang.Size = new System.Drawing.Size(125, 20);
            this.cbTinhTrang.TabIndex = 9;
            this.cbTinhTrang.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbTinhTrang_SelectedIndexChanged);
            // 
            // btSua
            // 
            this.btSua.Enabled = false;
            this.btSua.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btSua.Image = global::QuanLiHoSoSinhVien.Properties.Resources.edit_validated_icon;
            this.btSua.Location = new System.Drawing.Point(273, 76);
            this.btSua.Name = "btSua";
            this.btSua.Size = new System.Drawing.Size(155, 36);
            this.btSua.TabIndex = 8;
            this.btSua.Text = "Sửa";
            this.btSua.Click += new System.EventHandler(this.btSua_Click);
            // 
            // txtMaSv
            // 
            this.txtMaSv.Location = new System.Drawing.Point(129, 35);
            this.txtMaSv.Name = "txtMaSv";
            this.txtMaSv.Size = new System.Drawing.Size(125, 20);
            this.txtMaSv.TabIndex = 3;
            // 
            // radLabel3
            // 
            this.radLabel3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.radLabel3.Location = new System.Drawing.Point(6, 76);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(74, 21);
            this.radLabel3.TabIndex = 2;
            this.radLabel3.Text = "Tình trạng";
            // 
            // cbLop
            // 
            this.cbLop.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbLop.Location = new System.Drawing.Point(347, 32);
            this.cbLop.Name = "cbLop";
            this.cbLop.Size = new System.Drawing.Size(239, 20);
            this.cbLop.TabIndex = 12;
            this.cbLop.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbLop_SelectedIndexChanged);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.radLabel1.Location = new System.Drawing.Point(6, 35);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(89, 21);
            this.radLabel1.TabIndex = 0;
            this.radLabel1.Text = "Mã sinh viên";
            // 
            // FormTinhTrang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(921, 591);
            this.Controls.Add(this.radGroupBox2);
            this.Controls.Add(this.radGroupBox1);
            this.Name = "FormTinhTrang";
            this.Text = "Tình trạng học sinh viên";
            this.Load += new System.EventHandler(this.FormTinhTrang_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).EndInit();
            this.radGroupBox2.ResumeLayout(false);
            this.radGroupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btThemMoi)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btTimKiem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbTinhTrang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btSua)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtMaSv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dtaDanhSach;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox2;
        private Telerik.WinControls.UI.RadDropDownList cbTinhTrang;
        private Telerik.WinControls.UI.RadButton btSua;
        private Telerik.WinControls.UI.RadButton btThemMoi;
        private Telerik.WinControls.UI.RadButton btTimKiem;
        private Telerik.WinControls.UI.RadTextBox txtMaSv;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadLabel radLabel8;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadDropDownList cbLop;
        private System.Windows.Forms.Label lbTongSo;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}
