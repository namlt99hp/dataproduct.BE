using dataproduct.api.DTOs.NM.LC;
using dataproduct.api.Models.NMLC;
using dataproduct.api.Repositories.NM.LC;

namespace dataproduct.api.Services.NM.LC
{
    public class LC_XuatCapDanhMucService
    {
        private readonly ILC_XuatCapDanhMucRepository _repo;

        public LC_XuatCapDanhMucService(ILC_XuatCapDanhMucRepository repo)
        {
            _repo = repo;
        }

        public Task<List<LcXuatCapDanhMucCumDto>> GetCumListAsync(int? scope)
            => _repo.GetCumListAsync(scope);

        public Task<dataproduct.api.DTOs.PagedResult<LcXuatCapDanhMucCumDto>> SearchCumPagedAsync(LcDanhMucSearchRequest request)
            => _repo.SearchCumPagedAsync(request);

        public Task<List<LcPhongBanOptionDto>> GetPhongBanOptionsAsync()
            => _repo.GetPhongBanOptionsAsync();

        public Task<List<LcXuatCapCumDto>> GetCumOptionsAsync(int? scope)
            => _repo.GetCumOptionsAsync(scope);

        public Task<List<LcXuatCapLoaiDto>> GetLoaiCocOptionsAsync()
            => _repo.GetLoaiCocOptionsAsync();

        public Task<List<LcXuatCapLoaiDto>> GetLoaiNhanOptionsAsync()
            => _repo.GetLoaiNhanOptionsAsync();

        public Task<List<LcXuatCapNhomTongHopDto>> GetNhomTongHopOptionsAsync(int scope)
            => _repo.GetNhomTongHopOptionsAsync(scope);

        public async Task<(LC_XuatCapNhomTongHop? Result, string? Error)> AddNhomTongHopAsync(SaveLcXuatCapNhomTongHopDto dto)
        {
            var ma = dto.Ma.Trim();
            if (dto.Scope is not (1 or 2)) return (null, "Thành phẩm không hợp lệ.");
            if (string.IsNullOrWhiteSpace(ma) || ma.Length > 60) return (null, "Mã nhóm bắt buộc và tối đa 60 ký tự.");
            if (string.IsNullOrWhiteSpace(dto.Ten) || dto.Ten.Trim().Length > 100) return (null, "Tên nhóm bắt buộc và tối đa 100 ký tự.");
            if (await _repo.NhomTongHopExistsAsync(dto.Scope, ma)) return (null, "Mã nhóm đã tồn tại trong thành phẩm này.");
            return (await _repo.AddNhomTongHopAsync(new LC_XuatCapNhomTongHop { Scope = dto.Scope, Ma = ma, Ten = dto.Ten.Trim() }), null);
        }

        public Task<bool> DeleteNhomTongHopAsync(int id) => _repo.DeleteNhomTongHopAsync(id);

        public async Task<(LC_XuatCapDanhMucCum? Result, string? Error)> AddCumAsync(CreateLcXuatCapDanhMucCumDto dto)
        {
            var error = await ValidateCum(dto);
            if (error != null) return (null, error);

            var entity = new LC_XuatCapDanhMucCum
            {
                Scope = dto.Scope,
                ID_Cum = dto.IdCum,
                ThuTu = dto.ThuTu,
                TenCan = dto.TenCan.Trim(),
                NoiNhan = dto.NoiNhan.Trim(),
                ID_LoaiCoc = dto.IdLoaiCoc,
                NhomTongHop = dto.NhomTongHop.Trim(),
                NhomBaoCao = dto.NhomBaoCao,
                ID_PhongBan = dto.IdPhongBan,
                ID_CumSanXuat = dto.IdCumSanXuat,
                CheDoSanLuong = dto.CheDoSanLuong,
            };
            return (await _repo.AddCumAsync(entity), null);
        }

        public async Task<(LC_XuatCapDanhMucCum? Result, string? Error)> UpdateCumAsync(int id, UpdateLcXuatCapDanhMucCumDto dto)
        {
            var error = await ValidateCum(dto);
            if (error != null) return (null, error);

            var entity = new LC_XuatCapDanhMucCum
            {
                Scope = dto.Scope,
                ID_Cum = dto.IdCum,
                ThuTu = dto.ThuTu,
                TenCan = dto.TenCan.Trim(),
                NoiNhan = dto.NoiNhan.Trim(),
                ID_LoaiCoc = dto.IdLoaiCoc,
                NhomTongHop = dto.NhomTongHop.Trim(),
                NhomBaoCao = dto.NhomBaoCao,
                ID_PhongBan = dto.IdPhongBan,
                ID_CumSanXuat = dto.IdCumSanXuat,
                CheDoSanLuong = dto.CheDoSanLuong,
            };
            var result = await _repo.UpdateCumAsync(id, entity);
            return (result, result == null ? "Không tìm thấy Nơi nhận." : null);
        }

        public Task<bool> DeleteCumAsync(int id)
            => _repo.DeleteCumAsync(id);

        public async Task<(LC_XuatCapDanhMucChiTiet? Result, string? Error)> AddChiTietAsync(CreateLcXuatCapDanhMucChiTietDto dto)
        {
            if (await _repo.GetCumByIdAsync(dto.IdNoiNhan) == null) return (null, "Không tìm thấy Nơi nhận.");

            var entity = new LC_XuatCapDanhMucChiTiet
            {
                ID_NoiNhan = dto.IdNoiNhan,
                ThuTu = dto.ThuTu,
                ChiTietLo = string.IsNullOrWhiteSpace(dto.ChiTietLo) ? null : dto.ChiTietLo.Trim(),
                ID_LoaiNhan = dto.IdLoaiNhan,
            };
            return (await _repo.AddChiTietAsync(entity), null);
        }

        public async Task<(LC_XuatCapDanhMucChiTiet? Result, string? Error)> UpdateChiTietAsync(int id, UpdateLcXuatCapDanhMucChiTietDto dto)
        {
            var chiTietLo = string.IsNullOrWhiteSpace(dto.ChiTietLo) ? null : dto.ChiTietLo.Trim();
            var result = await _repo.UpdateChiTietAsync(id, dto.ThuTu, chiTietLo, dto.IdLoaiNhan);
            return (result, result == null ? "Không tìm thấy Chi tiết." : null);
        }

        public Task<bool> DeleteChiTietAsync(int id)
            => _repo.DeleteChiTietAsync(id);

        private async Task<string?> ValidateCum(CreateLcXuatCapDanhMucCumDto dto)
        {
            if (dto.CheDoSanLuong is not ("CHUA_CAU_HINH" or "KHONG_TINH" or "PHAN_BO" or "THEO_CUM"))
                return "Chế độ tính sản lượng không hợp lệ.";
            if (dto.CheDoSanLuong == "THEO_CUM" && dto.IdCumSanXuat == null)
                return "Vui lòng chọn Cụm sản xuất khi chọn chế độ Chỉ tính cho một cụm.";
            if (dto.CheDoSanLuong != "THEO_CUM" && dto.IdCumSanXuat != null)
                return "Chỉ chọn Cụm sản xuất khi chế độ là Chỉ tính cho một cụm.";
            if (string.IsNullOrWhiteSpace(dto.TenCan)) return "Tên cân không được để trống.";
            if (string.IsNullOrWhiteSpace(dto.NoiNhan)) return "Tên Nơi nhận không được để trống.";
            if (dto.IdCum <= 0) return "Vui lòng chọn Cụm.";
            if (dto.IdLoaiCoc <= 0) return "Vui lòng chọn Loại cốc.";
            if (string.IsNullOrWhiteSpace(dto.NhomTongHop)) return "Nhóm tổng hợp (Trong ca/Lũy kế) không được để trống.";
            if (!await _repo.NhomTongHopExistsAsync(dto.Scope, dto.NhomTongHop.Trim())) return "Nhóm chi tiết không tồn tại trong danh mục nhóm của thành phẩm.";
            if (dto.NhomBaoCao is not ("KHONG_TONG_HOP" or "NMLG1" or "KHO" or "NMLG2" or "XUAT_BAN")) return "Nhóm báo cáo không hợp lệ.";
            return null;
        }
    }
}

