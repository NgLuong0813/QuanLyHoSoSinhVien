namespace QuanLiHoSoSinhVien
{
    partial class FormTimKiemNganh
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
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn13 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn14 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn15 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn16 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn17 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn18 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.Data.SortDescriptor sortDescriptor3 = new Telerik.WinControls.Data.SortDescriptor();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition3 = new Telerik.WinControls.UI.TableViewDefinition();
            this.radGroupBox2 = new Telerik.WinControls.UI.RadGroupBox();
            this.dgvTimKiem_khoa = new Telerik.WinControls.UI.RadGridView();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.cbKhoaHoc = new Telerik.WinControls.UI.RadDropDownList();
            this.btTimKiem = new Telerik.WinControls.UI.RadButton();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.cbNganh = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.cbKhoa = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.lbTongSo = new System.Windows.Forms.Label();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).BeginInit();
            this.radGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem_khoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem_khoa.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbKhoaHoc)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btTimKiem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbNganh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbKhoa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radGroupBox2
            // 
            this.radGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox2.Controls.Add(this.dgvTimKiem_khoa);
            this.radGroupBox2.HeaderText = "Danh sách ";
            this.radGroupBox2.Location = new System.Drawing.Point(315, 85);
            this.radGroupBox2.Name = "radGroupBox2";
            this.radGroupBox2.Size = new System.Drawing.Size(765, 375);
            this.radGroupBox2.TabIndex = 17;
            this.radGroupBox2.Text = "Danh sách ";
            // 
            // dgvTimKiem_khoa
            // 
            this.dgvTimKiem_khoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.dgvTimKiem_khoa.Cursor = System.Windows.Forms.Cursors.Default;
            this.dgvTimKiem_khoa.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dgvTimKiem_khoa.ForeColor = System.Drawing.Color.Black;
            this.dgvTimKiem_khoa.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvTimKiem_khoa.Location = new System.Drawing.Point(20, 23);
            this.dgvTimKiem_khoa.Margin = new System.Windows.Forms.Padding(5);
            // 
            // 
            // 
            this.dgvTimKiem_khoa.MasterTemplate.AllowAddNewRow = false;
            this.dgvTimKiem_khoa.MasterTemplate.AllowDragToGroup = false;
            gridViewTextBoxColumn13.EnableExpressionEditor = false;
            gridViewTextBoxColumn13.FieldName = "STT";
            gridViewTextBoxColumn13.HeaderText = "STT";
            gridViewTextBoxColumn13.MinWidth = 10;
            gridViewTextBoxColumn13.Name = "STT";
            gridViewTextBoxColumn13.Width = 138;
            gridViewTextBoxColumn14.EnableExpressionEditor = false;
            gridViewTextBoxColumn14.FieldName = "MaSV";
            gridViewTextBoxColumn14.HeaderText = "Mã Sinh Viên";
            gridViewTextBoxColumn14.MinWidth = 10;
            gridViewTextBoxColumn14.Name = "MaSV";
            gridViewTextBoxColumn14.Width = 228;
            gridViewTextBoxColumn15.EnableExpressionEditor = false;
            gridViewTextBoxColumn15.FieldName = "HoDem";
            gridViewTextBoxColumn15.HeaderText = "Họ đệm";
            gridViewTextBoxColumn15.MinWidth = 10;
            gridViewTextBoxColumn15.Name = "HoDem";
            gridViewTextBoxColumn15.Width = 259;
            gridViewTextBoxColumn16.EnableExpressionEditor = false;
            gridViewTextBoxColumn16.FieldName = "Ten";
            gridViewTextBoxColumn16.HeaderText = "Tên";
            gridViewTextBoxColumn16.MinWidth = 10;
            gridViewTextBoxColumn16.Name = "Ten";
            gridViewTextBoxColumn16.Width = 230;
            gridViewTextBoxColumn17.EnableExpressionEditor = false;
            gridViewTextBoxColumn17.FieldName = "GioiTinh";
            gridViewTextBoxColumn17.HeaderText = "Giới Tính";
            gridViewTextBoxColumn17.MinWidth = 10;
            gridViewTextBoxColumn17.Name = "GioiTinh";
            gridViewTextBoxColumn17.Width = 170;
            gridViewTextBoxColumn18.EnableExpressionEditor = false;
            gridViewTextBoxColumn18.FieldName = "MaLop";
            gridViewTextBoxColumn18.HeaderText = "Tên Lớp";
            gridViewTextBoxColumn18.MinWidth = 10;
            gridViewTextBoxColumn18.Name = "MaLop";
            gridViewTextBoxColumn18.Width = 201;
            this.dgvTimKiem_khoa.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn13,
            gridViewTextBoxColumn14,
            gridViewTextBoxColumn15,
            gridViewTextBoxColumn16,
            gridViewTextBoxColumn17,
            gridViewTextBoxColumn18});
            sortDescriptor3.PropertyName = "NgaySinh";
            this.dgvTimKiem_khoa.MasterTemplate.SortDescriptors.AddRange(new Telerik.WinControls.Data.SortDescriptor[] {
            sortDescriptor3});
            this.dgvTimKiem_khoa.MasterTemplate.ViewDefinition = tableViewDefinition3;
            this.dgvTimKiem_khoa.Name = "dgvTimKiem_khoa";
            this.dgvTimKiem_khoa.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvTimKiem_khoa.Size = new System.Drawing.Size(733, 333);
            this.dgvTimKiem_khoa.TabIndex = 4;
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.lbTongSo);
            this.radGroupBox1.Controls.Add(this.radLabel2);
            this.radGroupBox1.Controls.Add(this.cbKhoaHoc);
            this.radGroupBox1.Controls.Add(this.btTimKiem);
            this.radGroupBox1.Controls.Add(this.radLabel5);
            this.radGroupBox1.Controls.Add(this.cbNganh);
            this.radGroupBox1.Controls.Add(this.radLabel4);
            this.radGroupBox1.Controls.Add(this.cbKhoa);
            this.radGroupBox1.Controls.Add(this.radLabel6);
            this.radGroupBox1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.radGroupBox1.HeaderText = "Thông tin tìm kiếm";
            this.radGroupBox1.Location = new System.Drawing.Point(22, 85);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(273, 375);
            this.radGroupBox1.TabIndex = 16;
            this.radGroupBox1.Text = "Thông tin tìm kiếm";
            this.radGroupBox1.Click += new System.EventHandler(this.radGroupBox1_Click);
            // 
            // cbKhoaHoc
            // 
            this.cbKhoaHoc.Location = new System.Drawing.Point(117, 21);
            this.cbKhoaHoc.Name = "cbKhoaHoc";
            this.cbKhoaHoc.Size = new System.Drawing.Size(135, 24);
            this.cbKhoaHoc.TabIndex = 8;
            // 
            // btTimKiem
            // 
            this.btTimKiem.Location = new System.Drawing.Point(5, 182);
            this.btTimKiem.Name = "btTimKiem";
            this.btTimKiem.Size = new System.Drawing.Size(263, 36);
            this.btTimKiem.TabIndex = 12;
            this.btTimKiem.Text = "TÌM KIẾM";
            this.btTimKiem.Click += new System.EventHandler(this.btTimKiem_Click);
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(14, 26);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(73, 23);
            this.radLabel5.TabIndex = 9;
            this.radLabel5.Text = "Khóa học";
            // 
            // cbNganh
            // 
            this.cbNganh.Location = new System.Drawing.Point(117, 110);
            this.cbNganh.Name = "cbNganh";
            this.cbNganh.Size = new System.Drawing.Size(135, 24);
            this.cbNganh.TabIndex = 7;
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel4.Location = new System.Drawing.Point(5, 109);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(96, 23);
            this.radLabel4.TabIndex = 6;
            this.radLabel4.Text = "Chọn Ngành";
            // 
            // cbKhoa
            // 
            this.cbKhoa.Location = new System.Drawing.Point(117, 66);
            this.cbKhoa.Name = "cbKhoa";
            this.cbKhoa.Size = new System.Drawing.Size(135, 24);
            this.cbKhoa.TabIndex = 10;
            this.cbKhoa.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbKhoa_SelectedIndexChanged);
            // 
            // radLabel6
            // 
            this.radLabel6.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel6.Location = new System.Drawing.Point(2, 66);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(85, 23);
            this.radLabel6.TabIndex = 7;
            this.radLabel6.Text = "Chọn Khoa";
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI Black", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.ForeColor = System.Drawing.Color.Red;
            this.radLabel1.Location = new System.Drawing.Point(334, 12);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(346, 29);
            this.radLabel1.TabIndex = 15;
            this.radLabel1.Text = "TÌM KIẾM SINH VIÊN THEO NGÀNH";
            // 
            // lbTongSo
            // 
            this.lbTongSo.AutoSize = true;
            this.lbTongSo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongSo.Location = new System.Drawing.Point(97, 153);
            this.lbTongSo.Name = "lbTongSo";
            this.lbTongSo.Size = new System.Drawing.Size(0, 23);
            this.lbTongSo.TabIndex = 39;
            // 
            // radLabel2
            // 
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel2.Location = new System.Drawing.Point(14, 151);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(66, 25);
            this.radLabel2.TabIndex = 38;
            this.radLabel2.Text = "Tổng số";
            // 
            // FormTimKiemNganh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1112, 511);
            this.Controls.Add(this.radGroupBox2);
            this.Controls.Add(this.radGroupBox1);
            this.Controls.Add(this.radLabel1);
            this.Name = "FormTimKiemNganh";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "FormTimKiemNganh";
            this.Load += new System.EventHandler(this.FormTimKiemNganh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).EndInit();
            this.radGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem_khoa.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem_khoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            this.radGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cbKhoaHoc)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btTimKiem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbNganh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbKhoa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGroupBox radGroupBox2;
        private Telerik.WinControls.UI.RadGridView dgvTimKiem_khoa;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private Telerik.WinControls.UI.RadDropDownList cbKhoaHoc;
        private Telerik.WinControls.UI.RadButton btTimKiem;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadDropDownList cbNganh;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadDropDownList cbKhoa;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private System.Windows.Forms.Label lbTongSo;
        private Telerik.WinControls.UI.RadLabel radLabel2;
    }
}
