using System.Drawing;
using System.Windows.Forms;

namespace Covid19
{
    partial class frmThongKe : Form
    {
        private System.ComponentModel.IContainer components = null;
        private GroupBox grpLoc;
        private Label lblTinhTrang;
        private ComboBox cboTinhTrang;
        private Button btnTimKiem;
        private DataGridView dgvThongKe;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            grpLoc = new GroupBox();
            lblTinhTrang = new Label();
            cboTinhTrang = new ComboBox();
            btnTimKiem = new Button();
            dgvThongKe = new DataGridView();
            grpLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            // 
            // grpLoc
            // 
            grpLoc.Controls.Add(lblTinhTrang);
            grpLoc.Controls.Add(cboTinhTrang);
            grpLoc.Controls.Add(btnTimKiem);
            grpLoc.Dock = DockStyle.Top;
            grpLoc.Location = new Point(0, 0);
            grpLoc.Name = "grpLoc";
            grpLoc.Size = new Size(820, 95);
            grpLoc.TabIndex = 1;
            grpLoc.TabStop = false;
            grpLoc.Text = "Thống kê theo tình trạng";
            grpLoc.Enter += grpLoc_Enter;
            // 
            // lblTinhTrang
            // 
            lblTinhTrang.AutoSize = true;
            lblTinhTrang.Location = new Point(220, 32);
            lblTinhTrang.Name = "lblTinhTrang";
            lblTinhTrang.Size = new Size(81, 20);
            lblTinhTrang.TabIndex = 0;
            lblTinhTrang.Text = "Tình Trạng:";
            // 
            // cboTinhTrang
            // 
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.FormattingEnabled = true;
            cboTinhTrang.Location = new Point(295, 28);
            cboTinhTrang.Name = "cboTinhTrang";
            cboTinhTrang.Size = new Size(220, 28);
            cboTinhTrang.TabIndex = 1;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(355, 60);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(100, 28);
            btnTimKiem.TabIndex = 2;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.UseVisualStyleBackColor = true;
            // 
            // dgvThongKe
            // 
            dgvThongKe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongKe.ColumnHeadersHeight = 29;
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.Location = new Point(0, 95);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.ReadOnly = true;
            dgvThongKe.RowHeadersWidth = 51;
            dgvThongKe.Size = new Size(820, 465);
            dgvThongKe.TabIndex = 0;
            // 
            // frmThongKe
            // 
            ClientSize = new Size(820, 560);
            Controls.Add(dgvThongKe);
            Controls.Add(grpLoc);
            Name = "frmThongKe";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thống kê";
            grpLoc.ResumeLayout(false);
            grpLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }
    }
}