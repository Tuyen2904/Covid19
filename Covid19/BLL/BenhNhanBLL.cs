using System;
using System.Collections.Generic;
using System.Linq;
using Covid19.DAL;
using Covid19.DAL.Models;

namespace Covid19.BLL
{
    public class BenhNhanBLL
    {
        private readonly BenhNhanDAL _dal = new BenhNhanDAL();

        public List<BenhNhan> GetAll() => _dal.GetAll();

        public List<BenhNhan> GetByTinhTrang(int maTT) => _dal.GetByTinhTrang(maTT);

        public Dictionary<string, string> TinhDanhSachF(List<BenhNhan> ds)
        {
            var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var byId = ds
                .Where(x => !string.IsNullOrWhiteSpace(x.MaBN))
                .ToDictionary(x => x.MaBN.Trim(), x => x, StringComparer.OrdinalIgnoreCase);

            foreach (var bn in ds)
            {
                if (string.IsNullOrWhiteSpace(bn.MaBN)) continue;
                string ma = bn.MaBN.Trim();
                result[ma] = TinhFChoMotBenhNhan(ma, byId, new HashSet<string>(StringComparer.OrdinalIgnoreCase));
            }

            return result;
        }

        private static string TinhFChoMotBenhNhan(
            string ma,
            Dictionary<string, BenhNhan> byId,
            HashSet<string> visited)
        {
            if (!byId.TryGetValue(ma, out var current)) return string.Empty;
            if (string.IsNullOrWhiteSpace(current.BNTXG)) return "F0";

            if (!visited.Add(ma)) return string.Empty; // Vòng lặp lây nhiễm -> để trống

            string nguon = current.BNTXG.Trim();
            if (!byId.ContainsKey(nguon)) return string.Empty;

            string fNguon = TinhFChoMotBenhNhan(nguon, byId, visited);
            if (string.IsNullOrEmpty(fNguon) || !fNguon.StartsWith("F")) return string.Empty;

            if (int.TryParse(fNguon.AsSpan(1), out int level))
                return $"F{level + 1}";

            return string.Empty;
        }

        public (bool Success, string Message) ThemHoacCapNhat(BenhNhan entity)
        {
            string maBN = (entity.MaBN ?? string.Empty).Trim();
            string tenBN = (entity.TenBN ?? string.Empty).Trim();
            string? bntxg = string.IsNullOrWhiteSpace(entity.BNTXG) ? null : entity.BNTXG.Trim();

            if (string.IsNullOrEmpty(maBN) || string.IsNullOrEmpty(tenBN))
                return (false, "Vui lòng nhập đầy đủ thông tin bệnh nhân!");

            if (maBN.Length != 6)
                return (false, "Mã bệnh nhân phải có 6 kí tự!");

            if (bntxg != null && string.Equals(bntxg, maBN, StringComparison.OrdinalIgnoreCase))
                return (false, "Bệnh nhân không thể tự lây nhiễm từ chính mình!");

            var cleanEntity = new BenhNhan
            {
                MaBN = maBN,
                TenBN = tenBN,
                MaTT = entity.MaTT,
                GhiChu = string.IsNullOrWhiteSpace(entity.GhiChu) ? null : entity.GhiChu.Trim(),
                BNTXG = bntxg
            };

            if (_dal.Exists(maBN))
                _dal.Update(cleanEntity);
            else
                _dal.Add(cleanEntity);

            return (true, "Cập nhật dữ liệu thành công!");
        }
    }
}