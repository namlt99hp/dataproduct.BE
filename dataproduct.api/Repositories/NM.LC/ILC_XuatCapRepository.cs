using dataproduct.api.DTOs.NM.LC;

namespace dataproduct.api.Repositories.NM.LC
{
    public interface ILC_XuatCapRepository
    {
        // Đọc FULL layout (mọi Nơi nhận×Chi tiết của Scope, từ danh mục) LEFT JOIN dữ liệu đã có
        // của phiếu (sparse) — slot chưa ai nhập/gán gì trả về với Id=0 (ảo). KHÔNG còn
        // InitializeLC_XuatCapAsync (bỏ 2026-10-26 — "mỗi phiếu chỉ gán thôi", xem
        // .claude/LuyenCoc/PhanTich_TabCapCoc.md §10/§11).
        Task<List<LcXuatCapSlotDto>> GetByPhieuAsync(Guid idPhieu);

        // Lưu giá trị nhập tay (KhoiLuongAm/DoAm/TyKhoi/GhiChu) theo IdDanhMucChiTiet — TẠO MỚI
        // (upsert) slot nếu chưa tồn tại và có ít nhất 1 giá trị cần lưu; CHỈ áp dụng KhoiLuongAm
        // nếu slot KHÔNG có Nguon nào đã gán. Tính lại F16/F17 (theo NhomTongHop)/LuyKe cho TOÀN
        // BỘ slot đã có của phiếu sau khi lưu.
        Task<List<LcXuatCapSlotDto>> SaveTabAsync(Guid idPhieu, List<LcXuatCapSaveSlotDto> slots);

        // Gán 1 dòng "chấm chuyến" BBGN vào 1 slot — xác định bằng (IdPhieu, IdDanhMucChiTiet),
        // TẠO MỚI slot nếu chưa tồn tại. Chặn gán trùng nếu ID_CT_BBGN đã gán ở slot khác (UNIQUE
        // ID_CT_BBGN). Tính lại KhoiLuongAm = SUM(Nguon.KhoiLuongGan) + F16/F17/LuyKe sau khi gán.
        Task<LcXuatCapSlotDto> GanNguonAsync(LcXuatCapGanRequest req);

        // Bỏ gán 1 dòng nguồn (theo ID của LC_XuatCapNguon) — tính lại KhoiLuongAm/F16/F17/LuyKe;
        // nếu slot sau đó không còn Nguon nào và không có giá trị nhập tay nào, XOÁ hẳn dòng
        // (giữ đúng triết lý sparse — "mỗi phiếu chỉ gán thôi").
        Task<LcXuatCapSlotDto> BoGanNguonAsync(int idXuatCapNguon);

        // Đồng bộ lại KhoiLuongGan/DoAmGan của 1 dòng đã gán (LC_XuatCapNguon) theo số liệu BBGN
        // mới nhất do FE gửi lên (không bỏ gán/gán lại) — tính lại KhoiLuongAm/F16/F17/LuyKe sau đó.
        Task<LcXuatCapSlotDto> DongBoNguonAsync(int idXuatCapNguon, LcXuatCapDongBoRequest req);

        // "Làm mới" — tính lại F16/F17/LuyKe của các dòng đã có theo kíp liền trước MỚI NHẤT,
        // không nhận dữ liệu nhập tay mới.
        Task<List<LcXuatCapSlotDto>> RefreshLuyKeTuCaTruocAsync(Guid idPhieu);

        // Right-click "Xóa" trên TabXuatCapCoc.tsx — bỏ 1 Chi tiết / cả khối Chi tiết của 1 Nơi
        // nhận / cả khối Loại cốc (mọi Nơi nhận cùng Loại cốc trong 1 Cụm) khỏi layout CỦA RIÊNG
        // PHIẾU NÀY (xem LC_XuatCapPhieuLayout). Chặn nếu slot đã có dữ liệu thật (đã nhập tay/đã
        // gán nguồn BBGN) — xoá theo Nơi nhận/Loại cốc thì bỏ qua (giữ lại) các Chi tiết đã có dữ
        // liệu, chỉ xoá các Chi tiết còn trống.
        Task<List<LcXuatCapSlotDto>> RemoveChiTietFromLayoutAsync(Guid idPhieu, int idDanhMucChiTiet);
        Task<List<LcXuatCapSlotDto>> RemoveNoiNhanFromLayoutAsync(Guid idPhieu, int idNoiNhan);
        Task<List<LcXuatCapSlotDto>> RemoveLoaiCocFromLayoutAsync(Guid idPhieu, int idCum, int idLoaiCoc);

        // Right-click "Thêm con" — thêm 1 Chi tiết ĐÃ CÓ trong danh mục (vd vừa tạo qua
        // LcXuatCapDanhMucApi.createChiTiet) vào layout của riêng phiếu này.
        Task<List<LcXuatCapSlotDto>> AddChiTietToLayoutAsync(Guid idPhieu, int idDanhMucChiTiet);

        // Thêm LẠI cả 1 Nơi nhận ĐÃ CÓ trong danh mục (mọi Chi tiết con của nó) vào layout của
        // riêng phiếu này — đối xứng với RemoveNoiNhanFromLayoutAsync. Bỏ qua (không lỗi) Chi tiết
        // đã có sẵn trong layout.
        Task<List<LcXuatCapSlotDto>> AddNoiNhanToLayoutAsync(Guid idPhieu, int idNoiNhan);
    }
}
