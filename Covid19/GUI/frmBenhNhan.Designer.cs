using System;
using System.Drawing;
using System.Windows.Forms;

namespace Covid19
{
    partial class frmBenhNhan
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuChucNang;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuBieuDo;
        private ToolStripMenuItem mnuThoat;

        private Label lblTieuDe;
        private GroupBox grpThongTin;
        private Label lblMaBN, lblTenBN, lblTinhTrang, lblGhiChu, lblLayNhiemTu;
        private TextBox txtMaBN, txtTenBN, txtGhiChu;
        private ComboBox cboTinhTrang, cboLayNhiemTu;
        private Button btnCapNhat, btnThoat;
        private DataGridView dgvBenhNhan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuChucNang = new ToolStripMenuItem("Chức năng");
            mnuThongKe = new ToolStripMenuItem("Thống Kê") { ShortcutKeys = Keys.Control | Keys.R };
            mnuThoat = new ToolStripMenuItem("Thoát");

            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            lblMaBN = new Label();
            lblTenBN = new Label();
            lblTinhTrang = new Label();
            lblGhiChu = new Label();
            lblLayNhiemTu = new Label();

            txtMaBN = new TextBox();
            txtTenBN = new TextBox();
            txtGhiChu = new TextBox();
            cboTinhTrang = new ComboBox();
            cboLayNhiemTu = new ComboBox();

            btnCapNhat = new Button();
            btnThoat = new Button();
            dgvBenhNhan = new DataGridView();

            SuspendLayout();

            // MenuStrip
            mnuChucNang.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe, mnuThoat });
            menuStrip1.Items.Add(mnuChucNang);
            MainMenuStrip = menuStrip1;

            // Tiêu đề
            lblTieuDe.Text = "Thông Tin Ca Bệnh COVID-19 tại Việt Nam";
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.Red;
            lblTieuDe.Dock = DockStyle.Top;
            lblTieuDe.Height = 46;
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;

            // GroupBox Thông tin bệnh nhân
            grpThongTin.Text = "Thông tin bệnh nhân";
            grpThongTin.Location = new Point(12, 86);
            grpThongTin.Size = new Size(370, 360);
            grpThongTin.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;

            lblMaBN.Text = "Mã BN";
            lblMaBN.Location = new Point(15, 35);
            lblMaBN.AutoSize = true;
            txtMaBN.Location = new Point(115, 32);
            txtMaBN.Size = new Size(140, 27);
            txtMaBN.MaxLength = 6;

            lblTenBN.Text = "Tên BN";
            lblTenBN.Location = new Point(15, 75);
            lblTenBN.AutoSize = true;
            txtTenBN.Location = new Point(115, 72);
            txtTenBN.Size = new Size(235, 27);
            txtTenBN.MaxLength = 150;

            lblTinhTrang.Text = "Tình Trạng";
            lblTinhTrang.Location = new Point(15, 115);
            lblTinhTrang.AutoSize = true;
            cboTinhTrang.Location = new Point(115, 112);
            cboTinhTrang.Size = new Size(235, 28);
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;

            lblGhiChu.Text = "Ghi Chú";
            lblGhiChu.Location = new Point(15, 155);
            lblGhiChu.AutoSize = true;
            txtGhiChu.Location = new Point(115, 152);
            txtGhiChu.Size = new Size(235, 140);
            txtGhiChu.Multiline = true;
            txtGhiChu.ScrollBars = ScrollBars.Vertical;

            lblLayNhiemTu.Text = "Lây Nhiễm Từ";
            lblLayNhiemTu.Location = new Point(15, 312);
            lblLayNhiemTu.AutoSize = true;
            cboLayNhiemTu.Location = new Point(115, 309);
            cboLayNhiemTu.Size = new Size(235, 28);
            cboLayNhiemTu.DropDownStyle = ComboBoxStyle.DropDownList;

            grpThongTin.Controls.AddRange(new Control[]
            {
                lblMaBN, txtMaBN, lblTenBN, txtTenBN,
                lblTinhTrang, cboTinhTrang, lblGhiChu, txtGhiChu,
                lblLayNhiemTu, cboLayNhiemTu
            });

            // Nút Cập Nhật & Thoát
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.Location = new Point(127, 458);
            btnCapNhat.Size = new Size(105, 36);
            btnCapNhat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnThoat.Text = "Thoát";
            btnThoat.Location = new Point(242, 458);
            btnThoat.Size = new Size(105, 36);
            btnThoat.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            // DataGridView
            dgvBenhNhan.Location = new Point(395, 86);
            dgvBenhNhan.Size = new Size(640, 408);
            dgvBenhNhan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBenhNhan.AutoGenerateColumns = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.AllowUserToAddRows = false;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaBN", HeaderText = "Mã BN", DataPropertyName = "MaBN", Width = 95 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenBN", HeaderText = "Tên BN", DataPropertyName = "TenBN", Width = 210 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { Name = "TenTT", HeaderText = "Tình Trạng", DataPropertyName = "TenTT", Width = 140 });
            dgvBenhNhan.Columns.Add(new DataGridViewTextBoxColumn { Name = "F", HeaderText = "F", DataPropertyName = "F", Width = 80 });

            // Form
            ClientSize = new Size(1050, 512);
            Text = "Quản lý thông tin bệnh nhân";
            StartPosition = FormStartPosition.CenterScreen;
            Controls.AddRange(new Control[] { dgvBenhNhan, btnThoat, btnCapNhat, grpThongTin, lblTieuDe, menuStrip1 });

            // Events
            Load += frmBenhNhan_Load;
            btnCapNhat.Click += btnCapNhat_Click;
            btnThoat.Click += (s, e) => Close();
            mnuThoat.Click += (s, e) => Close();
            mnuThongKe.Click += mnuThongKe_Click;
            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}