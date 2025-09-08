namespace QuanLiHoSoSinhVien
{
    partial class FormTaoSvExcel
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
            Telerik.WinControls.UI.TableViewDefinition tableViewDefinition2 = new Telerik.WinControls.UI.TableViewDefinition();
            this.dtaDanhSach = new Telerik.WinControls.UI.RadGridView();
            this.radGroupBox1 = new Telerik.WinControls.UI.RadGroupBox();
            this.radLabel1 = new Telerik.WinControls.UI.RadLabel();
            this.txtTenfile = new Telerik.WinControls.UI.RadTextBox();
            this.radGroupBox2 = new Telerik.WinControls.UI.RadGroupBox();
            this.btOpen = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach.MasterTemplate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).BeginInit();
            this.radGroupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).BeginInit();
            this.radGroupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.btOpen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            this.SuspendLayout();
            // 
            // dtaDanhSach
            // 
            this.dtaDanhSach.Location = new System.Drawing.Point(17, 21);
            // 
            // 
            // 
            this.dtaDanhSach.MasterTemplate.ViewDefinition = tableViewDefinition2;
            this.dtaDanhSach.Name = "dtaDanhSach";
            this.dtaDanhSach.Size = new System.Drawing.Size(792, 520);
            this.dtaDanhSach.TabIndex = 0;
            // 
            // radGroupBox1
            // 
            this.radGroupBox1.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox1.Controls.Add(this.dtaDanhSach);
            this.radGroupBox1.HeaderText = "Danh sách sinh viên";
            this.radGroupBox1.Location = new System.Drawing.Point(258, 123);
            this.radGroupBox1.Name = "radGroupBox1";
            this.radGroupBox1.Size = new System.Drawing.Size(838, 558);
            this.radGroupBox1.TabIndex = 1;
            this.radGroupBox1.Text = "Danh sách sinh viên";
            // 
            // radLabel1
            // 
            this.radLabel1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radLabel1.Location = new System.Drawing.Point(125, 70);
            this.radLabel1.Name = "radLabel1";
            this.radLabel1.Size = new System.Drawing.Size(83, 23);
            this.radLabel1.TabIndex = 2;
            this.radLabel1.Text = "Đường dẫn";
            // 
            // txtTenfile
            // 
            this.txtTenfile.Location = new System.Drawing.Point(258, 69);
            this.txtTenfile.Name = "txtTenfile";
            this.txtTenfile.Size = new System.Drawing.Size(798, 24);
            this.txtTenfile.TabIndex = 3;
            // 
            // radGroupBox2
            // 
            this.radGroupBox2.AccessibleRole = System.Windows.Forms.AccessibleRole.Grouping;
            this.radGroupBox2.Controls.Add(this.btOpen);
            this.radGroupBox2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.radGroupBox2.HeaderText = "Chức năng";
            this.radGroupBox2.Location = new System.Drawing.Point(15, 123);
            this.radGroupBox2.Name = "radGroupBox2";
            this.radGroupBox2.Size = new System.Drawing.Size(216, 541);
            this.radGroupBox2.TabIndex = 4;
            this.radGroupBox2.Text = "Chức năng";
            // 
            // btOpen
            // 
            this.btOpen.Image = global::QuanLiHoSoSinhVien.Properties.Resources.dscshdchsd;
            this.btOpen.Location = new System.Drawing.Point(6, 52);
            this.btOpen.Name = "btOpen";
            this.btOpen.Size = new System.Drawing.Size(210, 44);
            this.btOpen.TabIndex = 0;
            this.btOpen.Text = "Open File";
            this.btOpen.Click += new System.EventHandler(this.btOpen_Click);
            // 
            // FormTaoSvExcel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1108, 693);
            this.Controls.Add(this.radGroupBox2);
            this.Controls.Add(this.txtTenfile);
            this.Controls.Add(this.radLabel1);
            this.Controls.Add(this.radGroupBox1);
            this.Name = "FormTaoSvExcel";
            // 
            // 
            // 
            this.RootElement.ApplyShapeToControl = true;
            this.Text = "FormTaoSvExcel";
            this.Load += new System.EventHandler(this.FormTaoSvExcel_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach.MasterTemplate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dtaDanhSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox1)).EndInit();
            this.radGroupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.radLabel1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtTenfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radGroupBox2)).EndInit();
            this.radGroupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.btOpen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadGridView dtaDanhSach;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox1;
        private Telerik.WinControls.UI.RadLabel radLabel1;
        private Telerik.WinControls.UI.RadTextBox txtTenfile;
        private Telerik.WinControls.UI.RadGroupBox radGroupBox2;
        private Telerik.WinControls.UI.RadButton btOpen;
    }
}
