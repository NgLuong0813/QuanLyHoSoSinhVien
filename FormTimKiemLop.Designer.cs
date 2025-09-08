namespace QuanLiHoSoSinhVien
{
    partial class FormTimKiemLop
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition1 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dgvDanhSach = new Telerik.WinControls.UI.RadGridView();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.cbLop = new Telerik.WinControls.UI.RadDropDownList();
            this.radLabel2 = new Telerik.WinControls.UI.RadLabel();
            this.btXuatEX = new Telerik.WinControls.UI.RadButton();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.lbTongSo = new System.Windows.Forms.Label();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btXuatEX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDanhSach
            // 
            this.dgvDanhSach.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.dgvDanhSach.Cursor = System.Windows.Forms.Cursors.Default;
            this.dgvDanhSach.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dgvDanhSach.ForeColor = System.Drawing.Color.Black;
            this.dgvDanhSach.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvDanhSach.Location = new System.Drawing.Point(28, 178);
            this.dgvDanhSach.Margin = new System.Windows.Forms.Padding(5);
            // 
            // 
            // 
            this.dgvDanhSach.MasterTemplate.AllowAddNewRow = false;
            this.dgvDanhSach.MasterTemplate.AllowDragToGroup = false;
            gridViewTextBoxColumn1.EnableExpressionEditor = false;
            gridViewTextBoxColumn1.FieldName = "MaSV";
            gridViewTextBoxColumn1.HeaderText = "Mã Sinh Viên";
            gridViewTextBoxColumn1.MinWidth = 8;
            gridViewTextBoxColumn1.Name = "MaSV";
            gridViewTextBoxColumn1.Width = 148;
            gridViewTextBoxColumn2.EnableExpressionEditor = false;
            gridViewTextBoxColumn2.FieldName = "HoDem";
            gridViewTextBoxColumn2.HeaderText = "Họ Đệm";
            gridViewTextBoxColumn2.MinWidth = 8;
            gridViewTextBoxColumn2.Name = "HoDem";
            gridViewTextBoxColumn2.Width = 176;
            gridViewTextBoxColumn3.EnableExpressionEditor = false;
            gridViewTextBoxColumn3.FieldName = "Ten";
            gridViewTextBoxColumn3.HeaderText = "Tên";
            gridViewTextBoxColumn3.MinWidth = 8;
            gridViewTextBoxColumn3.Name = "Ten";
            gridViewTextBoxColumn3.Width = 125;
            gridViewTextBoxColumn4.EnableExpressionEditor = false;
            gridViewTextBoxColumn4.FieldName = "GioiTinh";
            gridViewTextBoxColumn4.HeaderText = "Giới Tính";
            gridViewTextBoxColumn4.MinWidth = 8;
            gridViewTextBoxColumn4.Name = "GioiTinh";
            gridViewTextBoxColumn4.Width = 125;
            gridViewTextBoxColumn5.EnableExpressionEditor = false;
            gridViewTextBoxColumn5.FieldName = "MaLop";
            gridViewTextBoxColumn5.HeaderText = "Lớp";
            gridViewTextBoxColumn5.MinWidth = 8;
            gridViewTextBoxColumn5.Name = "MaLop";
            gridViewTextBoxColumn5.Width = 160;
            gridViewTextBoxColumn6.EnableExpressionEditor = false;
            gridViewTextBoxColumn6.FieldName = "TenNganh";
            gridViewTextBoxColumn6.HeaderText = "Ngành";
            gridViewTextBoxColumn6.MinWidth = 8;
            gridViewTextBoxColumn6.Name = "TenNganh";
            gridViewTextBoxColumn6.Width = 222;
            this.dgvDanhSach.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn1,
            gridViewTextBoxColumn2,
            gridViewTextBoxColumn3,
            gridViewTextBoxColumn4,
            gridViewTextBoxColumn5,
            gridViewTextBoxColumn6});
            this.dgvDanhSach.MasterTemplate.ViewDefinition = tableViewDefinition1;
            this.dgvDanhSach.Name = "dgvDanhSach";
            this.dgvDanhSach.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvDanhSach.Size = new System.Drawing.Size(914, 416);
            this.dgvDanhSach.TabIndex = 27;
            this.dgvDanhSach.CellClick += new Telerik.WinControls.UI.GridViewCellEventHandler(this.dgvDanhSach_CellClick);
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.ForeColor = System.Drawing.Color.RoyalBlue;
            this.radLabel1.Location = new System.Drawing.Point(384, 31);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(202, 37);
            this.radLabel1.TabIndex = 22;
            this.radLabel1.Text = "THÔNG TIN LỚP";
            // 
            // cbLop
            // 
            this.cbLop.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbLop.Location = new System.Drawing.Point(92, 21);
            this.cbLop.Name = "cbLop";
            this.cbLop.Size = new System.Drawing.Size(245, 24);
            this.cbLop.TabIndex = 34;
            this.cbLop.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.cbLop_SelectedIndexChanged_1);
            // 
            // radLabel2
            // 
            this.radLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel2.Location = new System.Drawing.Point(28, 21);
            this.radLabel2.Name = "radLabel2";
            this.radLabel2.Size = new System.Drawing.Size(35, 25);
            this.radLabel2.TabIndex = 33;
            this.radLabel2.Text = "Lớp";
            // 
            // btXuatEX
            // 
            this.btXuatEX.Location = new System.Drawing.Point(92, 59);
            this.btXuatEX.Name = "btXuatEX";
            this.btXuatEX.Size = new System.Drawing.Size(245, 30);
            this.btXuatEX.TabIndex = 35;
            this.btXuatEX.Text = "Xuất Excel";
            this.btXuatEX.Click += new System.EventHandler(this.btXuatEX_Click);
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.lbTongSo);
            this.radGroupBox1.Controls.Add(this.radLabel5);
            this.radGroupBox1.Controls.Add(this.radLabel2);
            this.radGroupBox1.Controls.Add(this.btXuatEX);
            this.radGroupBox1.Controls.Add(this.cbLop);
            this.radGroupBox1.HeaderText = "Thông tin cập nhập";
            this.radGroupBox1.Location = new System.Drawing.Point(28, 74);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(598, 96);
            this.radGroupBox1.TabIndex = 36;
            this.radGroupBox1.Text = "Thông tin cập nhập";
            // 
            // lbTongSo
            // 
            this.lbTongSo.AutoSize = true;
            this.lbTongSo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTongSo.Location = new System.Drawing.Point(439, 61);
            this.lbTongSo.Name = "lbTongSo";
            this.lbTongSo.Size = new System.Drawing.Size(0, 23);
            this.lbTongSo.TabIndex = 37;
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.radLabel5.Location = new System.Drawing.Point(356, 59);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(66, 25);
            this.radLabel5.TabIndex = 36;
            this.radLabel5.Text = "Tổng số";
            // 
            // FormTimKiemLop
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(995, 667);
            this.Controls.Add(this.radGroupBox1);
            this.Controls.Add(this.dgvDanhSach);
            this.Controls.Add(this.radLabel1);
            this.Name = "FormTimKiemLop";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "FormTimKiemLop";
            this.Load += new System.EventHandler(this.FormTimKiemLop_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cbLop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btXuatEX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            this.radGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Telerik.WinControls.UI.RadGridView dgvDanhSach;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadDropDownList cbLop;
        private Telerik.WinControls.UI.RadLabel radLabel2;
        private Telerik.WinControls.UI.RadButton btXuatEX;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private System.Windows.Forms.Label lbTongSo;
        private Telerik.WinControls.UI.RadLabel radLabel5;
    }
}
