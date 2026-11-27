namespace dataproduct.api.DTOs.NMLC
{
    public class DanhMucTieuHaoDto
    {
        public int Id { get; set; }
        public string Ten { get; set; } = string.Empty;
        public int? Scope { get; set; }
        public int? NhomId { get; set; }
        public string? TenNhom { get; set; }
        public string? DonVi { get; set; }
        public string? DonViTieuHao { get; set; }
        public bool TieuHaoTrenTanNhapTay { get; set; }
        public byte? ThuTu { get; set; }
    }

    public class TieuHaoDto
    {
        public int Id { get; set; }
        public Guid PhieuId { get; set; }
        public int Scope { get; set; }
        public int HangMucId { get; set; }
        public decimal? ChiSoDauCa { get; set; }
        public decimal? ChiSoCuoiCa { get; set; }
        public decimal? TrongCa { get; set; }
        public decimal? TongNhaMay { get; set; }
        public decimal? LuyKe { get; set; }
        public decimal? TieuHaoTrenTan { get; set; }
        public decimal? Cum12 { get; set; }
        public decimal? Cum5 { get; set; }
        public decimal? Cum34 { get; set; }
    }

    // Lũy kế luôn do repo tính; tiêu hao/tấn chỉ nhận tay ở hạng mục không có công thức trong template.
    public class TieuHaoSaveDto
    {
        public int HangMucId { get; set; }
        public decimal? ChiSoDauCa { get; set; }
        public decimal? ChiSoCuoiCa { get; set; }
        public decimal? TrongCa { get; set; }
        public decimal? TongNhaMay { get; set; }
        public decimal? TieuHaoTrenTan { get; set; }
        public decimal? Cum12 { get; set; }
        public decimal? Cum34 { get; set; }
    }
}
