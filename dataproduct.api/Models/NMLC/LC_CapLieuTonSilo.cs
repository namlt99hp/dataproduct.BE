using System.ComponentModel.DataAnnotations;

namespace dataproduct.api.Models
{
    // Tồn silo than cuối kíp (vật lý, gộp cả silo) — xem SECTION 4 lc_bcxs_xnl_tp.sql.
    // KLAmTonCuoi: CALCULATED (F05a, CHỈ TP1 — xem LC_CapLieuSiloRepository.ComputeKLAmTonCuoi_TP1;
    // TP2 dùng F05b, CHƯA triển khai, OQ-03 còn mở riêng cho TP2, giá trị NULL) — TRỪ KHI
    // KLAmTonCuoiIsManual=true, lúc đó backend lưu đúng giá trị người dùng sửa tay, không tính
    // lại nữa (FE tô vàng ô này khi IsManual=true — xem TabCapLieuSilo.tsx).
    // KLTonCuoiQuyKho: CALCULATED (F01 = KLAmTonCuoi × (100−DoAmSilo)/100) — tự NULL theo TP2
    // vì KLAmTonCuoi NULL ở đó. Luôn tính lại từ KLAmTonCuoi cuối cùng (manual hoặc công thức).
    public class LC_CapLieuTonSilo
    {
        [Key]
        public int ID { get; set; }
        public Guid IDPhieu { get; set; }
        public DateOnly? NgaySX { get; set; }
        public int? Ca { get; set; }
        public int Scope { get; set; }
        public int ID_Silo { get; set; }
        public int SiloSo { get; set; }
        public decimal? AmSiloCuoiKy { get; set; }
        public decimal? KLAmTonCuoi { get; set; }
        public bool KLAmTonCuoiIsManual { get; set; }
        public decimal? DoAmSilo { get; set; }
        public decimal? KLTonCuoiQuyKho { get; set; }
        public DateTime NgayTao { get; set; }
    }
}
