namespace dataproduct.api.DTOs.NM.LC
{
    public class LcDanhMucSearchRequest
    {
        public int? Scope { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SearchText { get; set; }
        public string? LoaiSilo { get; set; }
        public string? LoaiLieu { get; set; }
        public string? CheDoSanLuong { get; set; }
        public int? IdCum { get; set; }
        public int? IdLoaiCoc { get; set; }
        public string? NhomBaoCao { get; set; }
        public string? TenCan { get; set; }
        public string? NoiNhan { get; set; }
        public string? NhomTongHop { get; set; }
    }
}
