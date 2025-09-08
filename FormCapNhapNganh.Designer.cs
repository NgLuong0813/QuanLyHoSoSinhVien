namespace QuanLiHoSoSinhVien
{
    partial class FormCapNhapNganh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCapNhapNganh));
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn9 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn10 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn11 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.UI.GridViewTextBoxColumn gridViewTextBoxColumn12 = new Telerik.WinControls.UI.GridViewTextBoxColumn();
            Telerik.WinControls.Data.SortDescriptor sortDescriptor3 = new Telerik.WinControls.Data.SortDescriptor();
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition3 = new Telerik.WinControls.UI.TableViewDefinition();
            this.radGroupBox3 = new Telerik.WinControls.UI.RadGroupBox();
            this.btThem = new Telerik.WinControls.UI.RadButton();
            this.btLuu = new Telerik.WinControls.UI.RadButton();
            this.radGroupBox2 = new Telerik.WinControls.UI.RadGroupBox();
            this.dgvnganh = new Telerik.WinControls.UI.RadGridView();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.cbmakhoa = new System.Windows.Forms.ComboBox();
            this.txttennganh = new Telerik.WinControls.UI.RadTextBox();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel3 = new Telerik.WinControls.UI.RadLabel();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.txtmanganh = new Telerik.WinControls.UI.RadTextBox();
            this.radWaitingBar1 = new Telerik.WinControls.UI.RadWaitingBar();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).BeginInit();
            this.radGroupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btThem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.btLuu)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).BeginInit();
            this.radGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvnganh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvnganh.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txttennganh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmanganh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radWaitingBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // radGroupBox3
            // 
            this.radGroupBox3.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox3.Controls.Add(this.btThem);
            this.radGroupBox3.Controls.Add(this.btLuu);
            this.radGroupBox3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.radGroupBox3.HeaderText = "Chức năng";
            this.radGroupBox3.Location = new System.Drawing.Point(25, 164);
            this.radGroupBox3.Name = "radGroupBox3";
            this.radGroupBox3.Size = new System.Drawing.Size(708, 93);
            this.radGroupBox3.TabIndex = 22;
            this.radGroupBox3.Text = "Chức năng";
            // 
            // btThem
            // 
            this.btThem.Image = ((System.Drawing.Image)(resources.GetObject("btThem.Image")));
            this.btThem.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btThem.Location = new System.Drawing.Point(19, 44);
            this.btThem.Name = "btThem";
            this.btThem.Size = new System.Drawing.Size(140, 38);
            this.btThem.TabIndex = 12;
            this.btThem.Text = "THÊM";
            this.btThem.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btThem.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btThem.Click += new System.EventHandler(this.btThem_Click);
            // 
            // btLuu
            // 
            this.btLuu.Image = ((System.Drawing.Image)(resources.GetObject("btLuu.Image")));
            this.btLuu.ImageAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.btLuu.Location = new System.Drawing.Point(208, 44);
            this.btLuu.Name = "btLuu";
            this.btLuu.Size = new System.Drawing.Size(135, 38);
            this.btLuu.TabIndex = 14;
            this.btLuu.Text = "LƯU";
            this.btLuu.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.btLuu.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btLuu.Click += new System.EventHandler(this.btLuu_Click);
            // 
            // radGroupBox2
            // 
            this.radGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox2.Controls.Add(this.dgvnganh);
            this.radGroupBox2.HeaderText = "";
            this.radGroupBox2.Location = new System.Drawing.Point(25, 263);
            this.radGroupBox2.Name = "radGroupBox2";
            this.radGroupBox2.Size = new System.Drawing.Size(708, 367);
            this.radGroupBox2.TabIndex = 21;
            // 
            // dgvnganh
            // 
            this.dgvnganh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(191)))), ((int)(((byte)(219)))), ((int)(((byte)(255)))));
            this.dgvnganh.Cursor = System.Windows.Forms.Cursors.Default;
            this.dgvnganh.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.dgvnganh.ForeColor = System.Drawing.Color.Black;
            this.dgvnganh.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.dgvnganh.Location = new System.Drawing.Point(19, 16);
            this.dgvnganh.Margin = new System.Windows.Forms.Padding(26);
            // 
            // 
            // 
            this.dgvnganh.MasterTemplate.AllowAddNewRow = false;
            this.dgvnganh.MasterTemplate.AllowDragToGroup = false;
            gridViewTextBoxColumn9.EnableExpressionEditor = false;
            gridViewTextBoxColumn9.FieldName = "MaNganh";
            gridViewTextBoxColumn9.HeaderText = "Mã ngành";
            gridViewTextBoxColumn9.MinWidth = 34;
            gridViewTextBoxColumn9.Name = "MaNganh";
            gridViewTextBoxColumn9.SortOrder = Telerik.WinControls.UI.RadSortOrder.Ascending;
            gridViewTextBoxColumn9.Width = 188;
            gridViewTextBoxColumn10.EnableExpressionEditor = false;
            gridViewTextBoxColumn10.FieldName = "TenNganh";
            gridViewTextBoxColumn10.HeaderText = "Tên Ngành";
            gridViewTextBoxColumn10.MinWidth = 22;
            gridViewTextBoxColumn10.Name = "TenNganh";
            gridViewTextBoxColumn10.Width = 182;
            gridViewTextBoxColumn11.EnableExpressionEditor = false;
            gridViewTextBoxColumn11.ExcelExportType = Telerik.WinControls.UI.Export.DisplayFormatType.None;
            gridViewTextBoxColumn11.FieldName = "MaKhoa";
            gridViewTextBoxColumn11.HeaderText = "Mã Khoa";
            gridViewTextBoxColumn11.MinWidth = 22;
            gridViewTextBoxColumn11.Name = "MaKhoa";
            gridViewTextBoxColumn11.Width = 181;
            gridViewTextBoxColumn12.EnableExpressionEditor = false;
            gridViewTextBoxColumn12.FieldName = "TenKhoa";
            gridViewTextBoxColumn12.HeaderText = "Tên khoa";
            gridViewTextBoxColumn12.MinWidth = 34;
            gridViewTextBoxColumn12.Name = "TenKhoa";
            gridViewTextBoxColumn12.Width = 170;
            this.dgvnganh.MasterTemplate.Columns.AddRange(new Telerik.WinControls.UI.GridViewDataColumn[] {
            gridViewTextBoxColumn9,
            gridViewTextBoxColumn10,
            gridViewTextBoxColumn11,
            gridViewTextBoxColumn12});
            sortDescriptor3.PropertyName = "MaNganh";
            this.dgvnganh.MasterTemplate.SortDescriptors.AddRange(new Telerik.WinControls.Data.SortDescriptor[] {
            sortDescriptor3});
            this.dgvnganh.MasterTemplate.ViewDefinition = tableViewDefinition3;
            this.dgvnganh.Name = "dgvnganh";
            this.dgvnganh.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.dgvnganh.Size = new System.Drawing.Size(666, 283);
            this.dgvnganh.TabIndex = 0;
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI Black", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.radLabel4.Location = new System.Drawing.Point(233, 12);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(347, 33);
            this.radLabel4.TabIndex = 19;
            this.radLabel4.Text = "CẬP NHẬT THÔNG TIN NGÀNH";
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.cbmakhoa);
            this.radGroupBox1.Controls.Add(this.txttennganh);
            this.radGroupBox1.Controls.Add(this.radLabel5);
            this.radGroupBox1.Controls.Add(this.radLabel3);
            this.radGroupBox1.Controls.Add(this.radLabel1);
            this.radGroupBox1.Controls.Add(this.txtmanganh);
            this.radGroupBox1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radGroupBox1.HeaderText = "Thông tin";
            this.radGroupBox1.Location = new System.Drawing.Point(25, 51);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(708, 107);
            this.radGroupBox1.TabIndex = 20;
            this.radGroupBox1.Text = "Thông tin";
            // 
            // cbmakhoa
            // 
            this.cbmakhoa.FormattingEnabled = true;
            this.cbmakhoa.Location = new System.Drawing.Point(468, 27);
            this.cbmakhoa.Name = "cbmakhoa";
            this.cbmakhoa.Size = new System.Drawing.Size(181, 24);
            this.cbmakhoa.TabIndex = 10;
            this.cbmakhoa.SelectedIndexChanged += new System.EventHandler(this.cbmakhoa_SelectedIndexChanged);
            this.cbmakhoa.TextChanged += new System.EventHandler(this.cbmakhoa_TextChanged);
            // 
            // txttennganh
            // 
            this.txttennganh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttennganh.Location = new System.Drawing.Point(134, 63);
            this.txttennganh.Name = "txttennganh";
            this.txttennganh.Size = new System.Drawing.Size(209, 28);
            this.txttennganh.TabIndex = 9;
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(366, 26);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(48, 23);
            this.radLabel5.TabIndex = 6;
            this.radLabel5.Text = "Khoa:";
            // 
            // radLabel3
            // 
            this.radLabel3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel3.Location = new System.Drawing.Point(32, 62);
            this.radLabel3.Name = "radLabel3";
            this.radLabel3.Size = new System.Drawing.Size(87, 23);
            this.radLabel3.TabIndex = 5;
            this.radLabel3.Text = "Tên ngành:";
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel1.Location = new System.Drawing.Point(32, 21);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(87, 23);
            this.radLabel1.TabIndex = 3;
            this.radLabel1.Text = " Mã ngành:";
            // 
            // txtmanganh
            // 
            this.txtmanganh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtmanganh.Location = new System.Drawing.Point(134, 21);
            this.txtmanganh.Name = "txtmanganh";
            this.txtmanganh.Size = new System.Drawing.Size(209, 28);
            this.txtmanganh.TabIndex = 2;
            // 
            // radWaitingBar1
            // 
            this.radWaitingBar1.Location = new System.Drawing.Point(535, 130);
            this.radWaitingBar1.Name = "radWaitingBar1";
            this.radWaitingBar1.Size = new System.Drawing.Size(8, 8);
            this.radWaitingBar1.TabIndex = 18;
            this.radWaitingBar1.Text = "radWaitingBar1";
            // 
            // FormCapNhapNganh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 664);
            this.Controls.Add(this.radGroupBox3);
            this.Controls.Add(this.radGroupBox2);
            this.Controls.Add(this.radLabel4);
            this.Controls.Add(this.radGroupBox1);
            this.Controls.Add(this.radWaitingBar1);
            this.Name = "FormCapNhapNganh";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "Cập nhập ngành";
            this.Load += new System.EventHandler(this.FormCapNhapNganh_Load);
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox3)).EndInit();
            this.radGroupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btThem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.btLuu)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).EndInit();
            this.radGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvnganh.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvnganh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            this.radGroupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.txttennganh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtmanganh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radWaitingBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGroupBox radGroupBox3;
        private Telerik.WinControls.UI.RadButton btThem;
        private Telerik.WinControls.UI.RadButton btLuu;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox2;
        private Telerik.WinControls.UI.RadGridView dgvnganh;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private System.Windows.Forms.ComboBox cbmakhoa;
        private Telerik.WinControls.UI.RadTextBox txttennganh;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadLabel radLabel3;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadTextBox txtmanganh;
        private Telerik.WinControls.UI.RadWaitingBar radWaitingBar1;
    }
}
