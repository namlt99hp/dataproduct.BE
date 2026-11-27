using dataproduct.api.DTOs.NMLC;
using dataproduct.api.Models.NMLC;
using dataproduct.api.Repositories;

namespace dataproduct.api.Services.NMLC
{
    public class LC_ThanhPhamService
    {
        private readonly ILC_ThanhPhamRepository _repo;

        public LC_ThanhPhamService(ILC_ThanhPhamRepository repo)
        {
            _repo = repo;
        }

        // ─── Nhóm tháp than ───

        public async Task<List<NhomThapThanDto>> GetAllNhomAsync(string? searchKey = null, int? scope = null)
        {
            var list = await _repo.GetAllNhomAsync(searchKey, scope);
            return list.Select(ToDto).ToList();
        }

        public async Task<NhomThapThanDto?> GetNhomByIdAsync(int id)
        {
            var entity = await _repo.GetNhomByIdAsync(id);
            return entity == null ? null : ToDto(entity);
        }

        public async Task<NhomThapThanDto> AddNhomAsync(NhomThapThanSaveDto dto)
        {
            var entity = await _repo.AddNhomAsync(new LC_CumThap
            {
                Scope = dto.Scope,
                Ma = dto.Ma,
                Ten = dto.Ten,
                ThuTu = dto.ThuTu
            });
            return ToDto(entity);
        }

        public async Task<NhomThapThanDto?> UpdateNhomAsync(int id, NhomThapThanSaveDto dto)
        {
            var entity = await _repo.UpdateNhomAsync(new LC_CumThap
            {
                ID = id,
                Scope = dto.Scope,
                Ma = dto.Ma,
                Ten = dto.Ten,
                ThuTu = dto.ThuTu
            });
            return entity == null ? null : ToDto(entity);
        }

        public Task<bool> DeleteNhomAsync(int id)
            => _repo.DeleteNhomAsync(id);

        // ─── Phễu ───

        public async Task<List<PheuDto>> GetAllPheuAsync(int? thapThanId = null, string? searchKey = null, int? scope = null)
        {
            var list = await _repo.GetAllPheuAsync(thapThanId, searchKey, scope);
            var tenNhom = await GetTenNhomMapAsync();
            return list.Select(x => ToDto(x, tenNhom)).ToList();
        }

        public async Task<PheuDto?> GetPheuByIdAsync(int id)
        {
            var entity = await _repo.GetPheuByIdAsync(id);
            if (entity == null) return null;
            return ToDto(entity, await GetTenNhomMapAsync());
        }

        // Trả null nếu nhóm tháp than không tồn tại
        public async Task<PheuDto?> AddPheuAsync(PheuSaveDto dto)
        {
            if (!await _repo.NhomExistsAsync(dto.ThapThanId)) return null;

            var entity = await _repo.AddPheuAsync(new LC_TP_ThapThan_Pheu
            {
                ThapThanId = dto.ThapThanId,
                TenPheu = dto.TenPheu,
                ThuTu = dto.ThuTu
            });
            return ToDto(entity, await GetTenNhomMapAsync());
        }

        // Trả null nếu phễu hoặc nhóm tháp than không tồn tại
        public async Task<PheuDto?> UpdatePheuAsync(int id, PheuSaveDto dto)
        {
            if (!await _repo.NhomExistsAsync(dto.ThapThanId)) return null;

            var entity = await _repo.UpdatePheuAsync(new LC_TP_ThapThan_Pheu
            {
                Id = id,
                ThapThanId = dto.ThapThanId,
                TenPheu = dto.TenPheu,
                ThuTu = dto.ThuTu
            });
            return entity == null ? null : ToDto(entity, await GetTenNhomMapAsync());
        }

        public Task<bool> DeletePheuAsync(int id)
            => _repo.DeletePheuAsync(id);

        // ─── Tab Tháp/Phễu — API by-phieu riêng, xem LC_ThanhPhamRepository ───

        public Task<ThapPheuTabDto> GetThapPheuTabAsync(Guid idPhieu)
            => _repo.GetThapPheuTabAsync(idPhieu);

        public Task<ThapPheuTabDto> SaveThapPheuTabAsync(Guid idPhieu, ThapPheuTabSaveDto dto)
            => _repo.SaveThapPheuTabAsync(idPhieu, dto);

        public Task<ThapPheuTabDto> RefreshThapPheuTuCaTruocAsync(Guid idPhieu)
            => _repo.RefreshThapPheuTuCaTruocAsync(idPhieu);

        // ─── Danh mục Nơi nhận (Bụi cốc) ───

        public async Task<List<BuiCocNoiNhanDto>> GetAllBuiCocNoiNhanAsync()
        {
            var list = await _repo.GetAllBuiCocNoiNhanAsync();
            return list.Select(ToDto).ToList();
        }

        public async Task<dataproduct.api.DTOs.PagedResult<BuiCocNoiNhanDto>> SearchBuiCocNoiNhanPagedAsync(string? searchText, int page, int pageSize)
        {
            var result = await _repo.SearchBuiCocNoiNhanPagedAsync(searchText, page, pageSize);
            return new dataproduct.api.DTOs.PagedResult<BuiCocNoiNhanDto>
            {
                Data = result.Data.Select(ToDto).ToList(), TotalRecords = result.TotalRecords,
                Page = result.Page, PageSize = result.PageSize,
            };
        }

        public async Task<BuiCocNoiNhanDto?> GetBuiCocNoiNhanByIdAsync(int id)
        {
            var entity = await _repo.GetBuiCocNoiNhanByIdAsync(id);
            return entity == null ? null : ToDto(entity);
        }

        public async Task<BuiCocNoiNhanDto> AddBuiCocNoiNhanAsync(BuiCocNoiNhanSaveDto dto)
        {
            var entity = await _repo.AddBuiCocNoiNhanAsync(new LC_TP_BuiCocNoiNhan
            {
                Ten = dto.Ten,
                ThuTu = dto.ThuTu
            });
            return ToDto(entity);
        }

        public async Task<BuiCocNoiNhanDto?> UpdateBuiCocNoiNhanAsync(int id, BuiCocNoiNhanSaveDto dto)
        {
            var entity = await _repo.UpdateBuiCocNoiNhanAsync(new LC_TP_BuiCocNoiNhan
            {
                Id = id,
                Ten = dto.Ten,
                ThuTu = dto.ThuTu
            });
            return entity == null ? null : ToDto(entity);
        }

        public Task<bool> DeleteBuiCocNoiNhanAsync(int id)
            => _repo.DeleteBuiCocNoiNhanAsync(id);

        private static BuiCocNoiNhanDto ToDto(LC_TP_BuiCocNoiNhan e) => new()
        {
            Id = e.Id,
            Ten = e.Ten,
            ThuTu = e.ThuTu,
            NgayTao = e.NgayTao
        };

        // ─── Tab Bụi cốc — API by-phieu riêng, TP1 only, xem LC_ThanhPhamRepository ───

        public Task<BuiCocTabDto> GetBuiCocTabAsync(Guid idPhieu)
            => _repo.GetBuiCocTabAsync(idPhieu);

        public Task<BuiCocTabDto> SaveBuiCocTabAsync(Guid idPhieu, BuiCocTabSaveDto dto)
            => _repo.SaveBuiCocTabAsync(idPhieu, dto);

        public Task<BuiCocTabDto> RefreshBuiCocTuCaTruocAsync(Guid idPhieu)
            => _repo.RefreshBuiCocTuCaTruocAsync(idPhieu);

        // ─── Lookup & mapping ───

        private async Task<Dictionary<int, string>> GetTenNhomMapAsync()
            => (await _repo.GetAllNhomAsync()).ToDictionary(x => x.ID, x => x.Ten ?? string.Empty);

        private static NhomThapThanDto ToDto(LC_CumThap e) => new()
        {
            Id = e.ID,
            Scope = e.Scope,
            Ma = e.Ma,
            Ten = e.Ten,
            ThuTu = e.ThuTu
        };

        private static PheuDto ToDto(LC_TP_ThapThan_Pheu e, Dictionary<int, string> tenNhom) => new()
        {
            Id = e.Id,
            ThapThanId = e.ThapThanId,
            TenThapThan = tenNhom.GetValueOrDefault(e.ThapThanId),
            TenPheu = e.TenPheu,
            ThuTu = e.ThuTu
        };

        // ─── Kết quả phân tích than ───

        public async Task<List<KetQuaPhanTichThanDto>> GetKetQuaPhanTichAsync(Guid phieuCaId, int scope)
        {
            var list = await _repo.GetKetQuaPhanTichAsync(phieuCaId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ kết quả phân tích của 1 phiếu ca + scope (xóa cũ, thêm mới)
        public async Task<List<KetQuaPhanTichThanDto>> SaveKetQuaPhanTichAsync(
            Guid phieuCaId, int scope, List<KetQuaPhanTichThanSaveDto> items)
        {
            var saved = await _repo.ReplaceKetQuaPhanTichAsync(
                phieuCaId, scope, items.Select(ToEntity).ToList());
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteKetQuaPhanTichAsync(Guid phieuCaId, int scope)
            => _repo.DeleteKetQuaPhanTichAsync(phieuCaId, scope);

        private static KetQuaPhanTichThanDto ToDto(LC_TP_KetQuaPhanTichThan e) => new()
        {
            Id = e.Id,
            PhieuCaId = e.PhieuCaId,
            Scope = e.Scope,
            ChiTieu = e.ChiTieu,
            Lan1 = e.Lan1,
            Lan2 = e.Lan2,
            Lan3 = e.Lan3,
            Lan4 = e.Lan4,
            Lan5 = e.Lan5,
            Lan6 = e.Lan6,
            GhiChu = e.GhiChu
        };

        private static LC_TP_KetQuaPhanTichThan ToEntity(KetQuaPhanTichThanSaveDto d) => new()
        {
            ChiTieu = d.ChiTieu.Trim(),
            Lan1 = d.Lan1,
            Lan2 = d.Lan2,
            Lan3 = d.Lan3,
            Lan4 = d.Lan4,
            Lan5 = d.Lan5,
            Lan6 = d.Lan6,
            GhiChu = d.GhiChu
        };

        // ─── Sự cố trong ca ───

        public async Task<List<SuCoTrongCaDto>> GetSuCoAsync(Guid phieuId, int scope)
        {
            var list = await _repo.GetSuCoAsync(phieuId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ sự cố của phiếu (xóa cũ, thêm mới); Stt theo thứ tự danh sách
        public async Task<List<SuCoTrongCaDto>> SaveSuCoAsync(
            Guid phieuId, int scope, List<SuCoTrongCaSaveDto> items)
        {
            var saved = await _repo.ReplaceSuCoAsync(phieuId, scope, items.Select(ToEntity).ToList());
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteSuCoAsync(Guid phieuId, int scope)
            => _repo.DeleteSuCoAsync(phieuId, scope);

        private static SuCoTrongCaDto ToDto(LC_TP_SuCoTrongCa e) => new()
        {
            Id = e.Id,
            PhieuId = e.PhieuId,
            Scope = e.Scope,
            Stt = e.Stt,
            TinhTrangSuCo = e.TinhTrangSuCo,
            TgPhatHienSuCo = e.TgPhatHienSuCo,
            CachKhacPhuc = e.CachKhacPhuc,
            TgBatDau = e.TgBatDau,
            TgKetThuc = e.TgKetThuc,
            NhanLuc = e.NhanLuc
        };

        private static LC_TP_SuCoTrongCa ToEntity(SuCoTrongCaSaveDto d) => new()
        {
            TinhTrangSuCo = d.TinhTrangSuCo,
            TgPhatHienSuCo = d.TgPhatHienSuCo,
            CachKhacPhuc = d.CachKhacPhuc,
            TgBatDau = d.TgBatDau,
            TgKetThuc = d.TgKetThuc,
            NhanLuc = d.NhanLuc
        };

        // ─── Tình hình nhân sự ───

        public async Task<List<NhanSuDto>> GetNhanSuAsync(Guid phieuId, int scope)
        {
            var list = await _repo.GetNhanSuAsync(phieuId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ nhân sự của phiếu (xóa cũ, thêm mới); Stt theo thứ tự danh sách
        public async Task<List<NhanSuDto>> SaveNhanSuAsync(
            Guid phieuId, int scope, List<NhanSuSaveDto> items)
        {
            var saved = await _repo.ReplaceNhanSuAsync(phieuId, scope, items.Select(ToEntity).ToList());
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteNhanSuAsync(Guid phieuId, int scope)
            => _repo.DeleteNhanSuAsync(phieuId, scope);

        private static NhanSuDto ToDto(LC_TP_NhanSu e) => new()
        {
            Id = e.Id,
            PhieuId = e.PhieuId,
            Scope = e.Scope,
            Stt = e.Stt,
            TenToNhom = e.TenToNhom,
            SoLuongDinhBien = e.SoLuongDinhBien,
            SoLuongHienCoDinhBien = e.SoLuongHienCoDinhBien,
            SoLuongTrongCa = e.SoLuongTrongCa,
            DienGiai = e.DienGiai,
            NoiDungTuDo = e.NoiDungTuDo
        };

        private static LC_TP_NhanSu ToEntity(NhanSuSaveDto d) => new()
        {
            TenToNhom = d.TenToNhom,
            SoLuongDinhBien = d.SoLuongDinhBien,
            SoLuongHienCoDinhBien = d.SoLuongHienCoDinhBien,
            SoLuongTrongCa = d.SoLuongTrongCa,
            DienGiai = d.DienGiai,
            NoiDungTuDo = d.NoiDungTuDo
        };

        // ─── 5S & Bàn giao (TP1 only) ───

        public async Task<List<GhiChuCaDto>> GetGhiChuCaAsync(Guid phieuId, int scope)
        {
            var list = await _repo.GetGhiChuCaAsync(phieuId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ (cả 5S + Bàn giao) của phiếu + scope; Stt đánh lại riêng theo mỗi Loai
        public async Task<List<GhiChuCaDto>> SaveGhiChuCaAsync(
            Guid phieuId, int scope, List<GhiChuCaSaveDto> items)
        {
            var saved = await _repo.ReplaceGhiChuCaAsync(phieuId, scope, items.Select(ToEntity).ToList());
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteGhiChuCaAsync(Guid phieuId, int scope)
            => _repo.DeleteGhiChuCaAsync(phieuId, scope);

        private static GhiChuCaDto ToDto(LC_TP_GhiChuCa e) => new()
        {
            Id = e.Id,
            PhieuId = e.PhieuId,
            Scope = e.Scope,
            Loai = e.Loai,
            Stt = e.Stt,
            NoiDung = e.NoiDung
        };

        private static LC_TP_GhiChuCa ToEntity(GhiChuCaSaveDto d) => new()
        {
            Loai = d.Loai,
            NoiDung = d.NoiDung
        };

        // ─── Chất lượng cốc ───

        private const int SoLanChatLuongCoc = 6;

        public async Task<ChatLuongCocDanhMucDto> GetDanhMucChatLuongCocAsync()
        {
            var chiTieu = await _repo.GetChiTieuCocAsync();
            var ids = chiTieu.Select(x => x.Id).ToHashSet();
            var tcnb = (await _repo.GetTcnbCocAsync()).Where(x => ids.Contains(x.ChiTieuId));

            return new ChatLuongCocDanhMucDto
            {
                ChiTieu = chiTieu.Select(x => new ChiTieuCocDto
                {
                    Id = x.Id,
                    Ten = x.Ten,
                    DonVi = x.DonVi,
                    CoPhanLoai = x.CoPhanLoai,
                    ThuTu = x.ThuTu
                }).ToList(),
                Tcnb = tcnb.Select(x => new TcnbCocDto
                {
                    ChiTieuId = x.ChiTieuId,
                    Loai = x.Loai,
                    GiaTriTCNB = x.GiaTriTCNB
                }).ToList()
            };
        }

        public async Task<List<ChatLuongCocDto>> GetChatLuongCocAsync(Guid phieuId, int scope)
        {
            var list = await _repo.GetChatLuongCocAsync(phieuId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ kết quả chất lượng cốc của phiếu + scope. Không tự đánh giá: DatYeuCau là
        // "Đánh giá" người dùng chọn cho từng chỉ tiêu (FE gửi kèm trên các dòng của chỉ tiêu đó).
        // Lỗi nghiệp vụ → InvalidOperationException.
        public async Task<List<ChatLuongCocDto>> SaveChatLuongCocAsync(
            Guid phieuId, int scope, List<ChatLuongCocSaveDto> items)
        {
            var chiTieuById = (await _repo.GetChiTieuCocAsync(includeDeleted: true)).ToDictionary(x => x.Id);

            for (var i = 0; i < items.Count; i++)
            {
                var it = items[i];
                if (!chiTieuById.ContainsKey(it.ChiTieuId))
                    throw new InvalidOperationException($"Dòng {i + 1}: chỉ tiêu {it.ChiTieuId} không tồn tại.");
                if (it.Lan < 1 || it.Lan > SoLanChatLuongCoc)
                    throw new InvalidOperationException(
                        $"Dòng {i + 1}: lần đo phải từ 1 đến {SoLanChatLuongCoc}.");
            }

            // Mỗi chỉ tiêu chỉ có 1 giá trị cho mỗi lần đo
            var trung = items.GroupBy(x => (x.ChiTieuId, x.Lan)).FirstOrDefault(g => g.Count() > 1);
            if (trung != null)
                throw new InvalidOperationException(
                    $"Trùng kết quả đo: chỉ tiêu {chiTieuById[trung.Key.ChiTieuId].Ten}, lần {trung.Key.Lan}.");

            // Loai (NOT NULL trong DB) không còn ý nghĩa vì không phân loại tự động → 0 = chưa phân loại
            var entities = items.Select(d => new LC_TP_ChatLuongCocCa
            {
                ChiTieuId = d.ChiTieuId,
                Loai = 0,
                Lan = d.Lan,
                GiaTri = d.GiaTri,
                DatYeuCau = d.DatYeuCau
            }).ToList();

            var saved = await _repo.ReplaceChatLuongCocAsync(phieuId, scope, entities);
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteChatLuongCocAsync(Guid phieuId, int scope) => _repo.DeleteChatLuongCocAsync(phieuId, scope);

        // ─── Cỡ hạt cốc (TP1 only) ───

        public Task<List<CoHatCocDto>> GetCoHatCocByPhieuAsync(Guid idPhieu) => _repo.GetCoHatCocByPhieuAsync(idPhieu);

        public Task<List<CoHatCocDto>> SaveCoHatCocByPhieuAsync(Guid idPhieu, List<CoHatCocSaveDto> items) =>
            _repo.SaveCoHatCocByPhieuAsync(idPhieu, items);

        private static ChatLuongCocDto ToDto(LC_TP_ChatLuongCocCa e) => new()
        {
            Id = e.Id,
            PhieuId = e.PhieuId,
            Scope = e.Scope,
            ChiTieuId = e.ChiTieuId,
            Loai = e.Loai,
            Lan = e.Lan,
            GiaTri = e.GiaTri,
            DatYeuCau = e.DatYeuCau
        };

        // ─── Tiêu hao ───

        public async Task<List<DanhMucTieuHaoDto>> GetDanhMucTieuHaoAsync(int scope)
        {
            var list = await _repo.GetDanhMucTieuHaoAsync(scope);
            var tenNhom = (await _repo.GetNhomTieuHaoAsync()).ToDictionary(n => n.Id, n => n.Ten);
            return list.Select(x => new DanhMucTieuHaoDto
            {
                Id = x.Id,
                Ten = x.Ten,
                Scope = x.Scope,
                NhomId = x.NhomId,
                TenNhom = x.NhomId.HasValue && tenNhom.TryGetValue(x.NhomId.Value, out var t) ? t : null,
                DonVi = x.DonVi,
                DonViTieuHao = x.DonViTieuHao,
                TieuHaoTrenTanNhapTay = x.Scope == 2 && (x.Ten == "Điện dùng cho dự án" || x.Ten == "LPG"),
                ThuTu = x.ThuTu
            }).ToList();
        }

        public async Task<List<TieuHaoDto>> GetTieuHaoAsync(Guid phieuId, int scope)
        {
            var list = await _repo.GetTieuHaoAsync(phieuId, scope);
            return list.Select(ToDto).ToList();
        }

        // Lưu toàn bộ tiêu hao của phiếu (xóa cũ, thêm mới). Lỗi nghiệp vụ → InvalidOperationException.
        public async Task<List<TieuHaoDto>> SaveTieuHaoAsync(Guid phieuId, int scope, List<TieuHaoSaveDto> items)
        {
            var trung = items.GroupBy(x => x.HangMucId).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            if (trung.Count > 0)
                throw new InvalidOperationException(
                    $"Hạng mục bị trùng trong phiếu: {string.Join(", ", trung)}.");

            var khongTonTai = await _repo.FindHangMucKhongTonTaiAsync(items.Select(x => x.HangMucId));
            if (khongTonTai.Count > 0)
                throw new InvalidOperationException(
                    $"Hạng mục không tồn tại trong danh mục: {string.Join(", ", khongTonTai)}.");

            // Calculated TP1/TP2 values are recomputed by the repository; manual exception cells are retained.
            var saved = await _repo.ReplaceTieuHaoAsync(phieuId, scope, items.Select(d => new LC_TP_TieuHao
            {
                HangMucId = d.HangMucId,
                ChiSoDauCa = d.ChiSoDauCa,
                ChiSoCuoiCa = scope == 1 ? d.Cum12 : d.ChiSoCuoiCa,
                TrongCa = scope == 1 ? null : d.TrongCa,
                TongNhaMay = d.TongNhaMay,
                TieuHaoTrenTan = scope == 1 ? d.Cum34 : d.TieuHaoTrenTan,
            }).ToList());
            return saved.Select(ToDto).ToList();
        }

        public Task<int> DeleteTieuHaoAsync(Guid phieuId, int scope) => _repo.DeleteTieuHaoAsync(phieuId, scope);

        private static TieuHaoDto ToDto(LC_TP_TieuHao e) => new()
        {
            Id = e.Id,
            PhieuId = e.PhieuId,
            Scope = e.Scope,
            HangMucId = e.HangMucId,
            ChiSoDauCa = e.ChiSoDauCa,
            ChiSoCuoiCa = e.ChiSoCuoiCa,
            TrongCa = e.TrongCa,
            TongNhaMay = e.TongNhaMay,
            LuyKe = e.LuyKe,
            TieuHaoTrenTan = e.Scope == 2 ? e.TieuHaoTrenTan : null,
            Cum12 = e.Scope == 1 ? e.ChiSoCuoiCa : null,
            Cum5 = e.Scope == 1 ? e.TrongCa : null,
            Cum34 = e.Scope == 1 ? e.TieuHaoTrenTan : null
        };
    }
}
