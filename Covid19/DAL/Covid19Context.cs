using Covid19.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Covid19.DAL
{
    public class Covid19Context : DbContext
    {
        public DbSet<TinhTrang> TinhTrangs { get; set; }
        public DbSet<BenhNhan> BenhNhans { get; set; }

        public Covid19Context()
        {
        }

        public Covid19Context(DbContextOptions<Covid19Context> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
                    @"Server=LAPTOP-NV6JGLF0;Database=Covid19;Trusted_Connection=True;TrustServerCertificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<TinhTrang>(entity =>
            {
                entity.ToTable("TinhTrang");
                entity.HasKey(e => e.MaTT);
                entity.Property(e => e.MaTT).ValueGeneratedNever();
                entity.Property(e => e.TenTT).IsRequired().HasMaxLength(150);

                entity.HasData(
                    new TinhTrang { MaTT = 1, TenTT = "Âm Tính" },
                    new TinhTrang { MaTT = 2, TenTT = "Dương Tính" },
                    new TinhTrang { MaTT = 3, TenTT = "Tái Nhiễm" }
                );
            });

            modelBuilder.Entity<BenhNhan>(entity =>
            {
                entity.ToTable("BenhNhan");
                entity.HasKey(e => e.MaBN);
                entity.Property(e => e.MaBN).HasMaxLength(6);
                entity.Property(e => e.TenBN).IsRequired().HasMaxLength(150);
                entity.Property(e => e.GhiChu).HasColumnType("nvarchar(max)").IsRequired(false);
                entity.Property(e => e.BNTXG).HasMaxLength(6).IsRequired(false);

                entity.HasOne(e => e.TinhTrang)
                      .WithMany(t => t.BenhNhans)
                      .HasForeignKey(e => e.MaTT)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasData(
                    new BenhNhan
                    {
                        MaBN = "BN1342",
                        TenBN = "Nguyễn Văn A",
                        MaTT = 2,
                        GhiChu = "Sau khi trở về từ khu cách ly tập trung để cách ly tại nhà, bệnh nhân 1342 - nam tiếp viên Vietnam Airlines đã không tuân thủ quy định, dẫn đến việc lây nhiễm cho người khác và khiến cho nhiều người phải cách ly, nhiều cơ sở kinh doanh và trường học phải tạm đóng cửa.",
                        BNTXG = null
                    },
                    new BenhNhan
                    {
                        MaBN = "BN1347",
                        TenBN = "Nguyễn Văn B",
                        MaTT = 2,
                        GhiChu = "-Nhập cảnh trên chuyến bay VN5301 từ Nhật – Cần Thơ – Sài Gòn\n-Cách ly tại khu cách ly của hãng hàng không Vietnam Airlines. Thành viên tổ bay được lấy mẫu xét nghiệm SARS-COV-2 lần 1 ngày 15/11/2020, lần 2 ngày 18/11/2020 và có kết quả xét nghiệm âm tính.",
                        BNTXG = "BN1342"
                    },
                    new BenhNhan
                    {
                        MaBN = "BN1515",
                        TenBN = "Nguyễn Văn C",
                        MaTT = 2,
                        GhiChu = "-Từ Qatar nhập cảnh Sân bay Tân Sơn Nhất trên chuyến bay QR970 ngày 9/1/2021\n- Cách ly ngay sau khi nhập cảnh tại TP. Hồ Chí Minh",
                        BNTXG = null
                    },
                    new BenhNhan
                    {
                        MaBN = "BN2222",
                        TenBN = "Nguyễn Văn D",
                        MaTT = 3,
                        GhiChu = "- Tiếp xúc gần với bệnh nhân 1347",
                        BNTXG = "BN1347"
                    }
                );
            });
        }
    }
}