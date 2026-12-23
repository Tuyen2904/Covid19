using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Covid19.BLL;
using Covid19.DAL.Models;

namespace Covid19
{
    public partial class frmBenhNhan : Form
    {
        private readonly TinhTrangBLL _tinhTrangBLL = new TinhTrangBLL();
        private readonly BenhNhanBLL _benhNhanBLL = new BenhNhanBLL();
        private List<BenhNhan> _dsBenhNhan = new List<BenhNhan>();

        public frmBenhNhan()
        {
            InitializeComponent();
        }

        private void frmBenhNhan_Load(object sender, EventArgs e)
        {
            LoadDataAndResetForm();
        }

        private void LoadDataAndResetForm()
        {
            var dsTinhTrang = _tinhTrangBLL.GetAll();
            cboTinhTrang.DataSource = dsTinhTrang;
            cboTinhTrang.DisplayMember = "TenTT";
            cboTinhTrang.ValueMember = "MaTT";

            _dsBenhNhan = _benhNhanBLL.GetAll();
            var itemsLayNhiem = new List<ComboItem>
            {
                new ComboItem { Value = null, Text = string.Empty }
            };
            itemsLayNhiem.AddRange(_dsBenhNhan.Select(bn => new ComboItem
            {
                Value = bn.MaBN ?? string.Empty,
                Text = bn.MaBN ?? string.Empty
            }));

            cboLayNhiemTu.DataSource = itemsLayNhiem;
            cboLayNhiemTu.DisplayMember = "Text";
            cboLayNhiemTu.ValueMember = "Value";

            var mapF = _benhNhanBLL.TinhDanhSachF(_dsBenhNhan);
            var rows = _dsBenhNhan.Select(bn => new
            {
                bn.MaBN,
                bn.TenBN,
                TenTT = bn.TinhTrang?.TenTT ?? string.Empty,
                F = (!string.IsNullOrWhiteSpace(bn.MaBN) && mapF.TryGetValue(bn.MaBN.Trim(), out var f))
                    ? f
                    : string.Empty
            }).ToList();

            dgvBenhNhan.DataSource = rows;
            ResetInputs();
        }

        private void ResetInputs()
        {
            txtMaBN.Clear();
            txtTenBN.Clear();
            txtGhiChu.Clear();
            txtMaBN.ReadOnly = false;

            if (cboTinhTrang.Items.Count > 0) cboTinhTrang.SelectedIndex = 0;
            if (cboLayNhiemTu.Items.Count > 0) cboLayNhiemTu.SelectedIndex = 0;
            txtMaBN.Focus();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvBenhNhan.Rows.Count) return;

            var maBN = dgvBenhNhan.Rows[e.RowIndex].Cells["MaBN"].Value?.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(maBN)) return;

            var bn = _dsBenhNhan.FirstOrDefault(x =>
                string.Equals(x.MaBN?.Trim(), maBN, StringComparison.OrdinalIgnoreCase));
            if (bn == null) return;

            txtMaBN.Text = bn.MaBN ?? string.Empty;
            txtTenBN.Text = bn.TenBN ?? string.Empty;
            txtGhiChu.Text = bn.GhiChu ?? string.Empty;
            cboTinhTrang.SelectedValue = bn.MaTT;

            if (string.IsNullOrWhiteSpace(bn.BNTXG))
                cboLayNhiemTu.SelectedIndex = 0;
            else
                cboLayNhiemTu.SelectedValue = bn.BNTXG.Trim();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string maBN = txtMaBN.Text.Trim();
            string tenBN = txtTenBN.Text.Trim();

            if (string.IsNullOrEmpty(maBN) || string.IsNullOrEmpty(tenBN))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin bệnh nhân!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (maBN.Length != 6)
            {
                MessageBox.Show("Mã bệnh nhân phải có 6 kí tự!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboTinhTrang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn tình trạng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string? bntxg = cboLayNhiemTu.SelectedValue as string;

            var entity = new BenhNhan
            {
                MaBN = maBN,
                TenBN = tenBN,
                MaTT = Convert.ToInt32(cboTinhTrang.SelectedValue),
                GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim(),
                BNTXG = string.IsNullOrWhiteSpace(bntxg) ? null : bntxg.Trim()
            };

            var result = _benhNhanBLL.ThemHoacCapNhat(entity);
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadDataAndResetForm();
        }

        private void mnuThongKe_Click(object sender, EventArgs e)
        {
            using var frm = new frmThongKe();
            frm.ShowDialog(this);
        }
        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private sealed class ComboItem
        {
            public string? Value { get; set; }
            public string Text { get; set; } = string.Empty;
        }
    }
}