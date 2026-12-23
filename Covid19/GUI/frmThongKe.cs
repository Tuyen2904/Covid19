using Covid19.BLL;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Covid19
{
    public partial class frmThongKe : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new TinhTrangBLL();
        private readonly BenhNhanBLL _benhNhanBLL = new BenhNhanBLL();

        public frmThongKe()
        {
            InitializeComponent();
            Load += frmThongKe_Load;
            btnTimKiem.Click += btnTimKiem_Click;
        }

        private void frmThongKe_Load(object? sender, EventArgs e)
        {
            var dsTinhTrang = _tinhTrangBLL.GetAll();
            cboTinhTrang.DataSource = dsTinhTrang;
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";
            if (cboTinhTrang.Items.Count > 0)
                cboTinhTrang.SelectedIndex = 0;
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            if (cboTinhTrang.SelectedValue == null) return;

            int maTT = Convert.ToInt32(cboTinhTrang.SelectedValue);
            dgvThongKe.DataSource = _benhNhanBLL.GetByTinhTrang(maTT)
                .Select(bn => new
                {
                    bn.MaBN,
                    bn.TenBN,
                    GhiChu = bn.GhiChu ?? string.Empty
                })
                .ToList();
        }

        private void grpLoc_Enter(object sender, EventArgs e)
        {

        }
    }
}