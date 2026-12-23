using System.Collections.Generic;
using System.Linq;
using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class BenhNhanDAL
    {
        public List<BenhNhan> GetAll()
        {
            using var db = new Covid19Context();
            return db.BenhNhans
                .Include(b => b.TinhTrang)
                .AsNoTracking()
                .OrderBy(b => b.MaBN)
                .ToList();
        }

        public List<BenhNhan> GetByTinhTrang(int maTT)
        {
            using var db = new Covid19Context();
            return db.BenhNhans
                .AsNoTracking()
                .Where(b => b.MaTT == maTT)
                .OrderBy(b => b.MaBN)
                .ToList();
        }

        public bool Exists(string maBN)
        {
            using var db = new Covid19Context();
            return db.BenhNhans.Any(b => b.MaBN == maBN);
        }

        public void Add(BenhNhan entity)
        {
            using var db = new Covid19Context();
            db.BenhNhans.Add(entity);
            db.SaveChanges();
        }

        public void Update(BenhNhan entity)
        {
            using var db = new Covid19Context();
            var existing = db.BenhNhans.FirstOrDefault(b => b.MaBN == entity.MaBN);
            if (existing == null) return;

            existing.TenBN = entity.TenBN;
            existing.MaTT = entity.MaTT;
            existing.GhiChu = entity.GhiChu;
            existing.BNTXG = entity.BNTXG;
            db.SaveChanges();
        }
    }
}