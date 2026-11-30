using dataproduct.api.DTOs.NM.LC;
using dataproduct.api.Models;
using Microsoft.EntityFrameworkCore;

namespace dataproduct.api.Repositories.NM.LC
{
    public class LC_SiloRepository : ILC_SiloRepository
    {
        private readonly ProductFormContext _context;

        public LC_SiloRepository(ProductFormContext context)
        {
            _context = context;
        }

        public async Task<List<LcSiloDto>> GetListAsync(int? scope)
        {
            return await _context.LC_Silo
                .Where(x => !x.IsDelete && (scope == null || x.Scope == scope))
                .OrderBy(x => x.Scope).ThenBy(x => x.ThuTu ?? x.SiloSo).ThenBy(x => x.SiloSo)
                .Select(x => new LcSiloDto
                {
                    Id = x.ID,
                    Scope = x.Scope,
                    SiloSo = x.SiloSo,
                    TenSilo = x.TenSilo,
                    LoaiSilo = x.LoaiSilo,
                    ThuTu = x.ThuTu,
                    NgayTao = x.NgayTao,
                })
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<dataproduct.api.DTOs.PagedResult<LcSiloDto>> SearchPagedAsync(LcDanhMucSearchRequest request)
        {
            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 200);
            var query = _context.LC_Silo.AsNoTracking()
                .Where(x => !x.IsDelete && (request.Scope == null || x.Scope == request.Scope));
            if (!string.IsNullOrWhiteSpace(request.LoaiSilo)) query = query.Where(x => x.LoaiSilo == request.LoaiSilo);
            if (!string.IsNullOrWhiteSpace(request.SearchText))
            {
                var key = request.SearchText.Trim();
                var hasSiloNo = int.TryParse(key, out var siloNo);
                query = query.Where(x => (x.TenSilo != null && x.TenSilo.Contains(key)) || (hasSiloNo && x.SiloSo == siloNo));
            }
            var total = await query.CountAsync();
            var data = await query.OrderByDescending(x => x.NgayTao).ThenByDescending(x => x.ID)
                .Skip((page - 1) * pageSize).Take(pageSize)
                .Select(x => new LcSiloDto { Id = x.ID, Scope = x.Scope, SiloSo = x.SiloSo, TenSilo = x.TenSilo, LoaiSilo = x.LoaiSilo, ThuTu = x.ThuTu, NgayTao = x.NgayTao })
                .ToListAsync();
            return new dataproduct.api.DTOs.PagedResult<LcSiloDto> { Data = data, TotalRecords = total, Page = page, PageSize = pageSize };
        }

        public async Task<LC_Silo?> GetByIdAsync(int id)
            => await _context.LC_Silo.FirstOrDefaultAsync(x => x.ID == id && !x.IsDelete);

        public async Task<bool> ExistsSiloSoAsync(int scope, int siloSo, int? excludeId = null)
            => await _context.LC_Silo.AnyAsync(x => !x.IsDelete
                && x.Scope == scope
                && x.SiloSo == siloSo
                && (excludeId == null || x.ID != excludeId));

        public async Task<LC_Silo> AddAsync(LC_Silo entity)
        {
            entity.NgayTao = DateTime.Now;
            _context.LC_Silo.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<LC_Silo?> UpdateAsync(int id, LC_Silo entity)
        {
            var existing = await _context.LC_Silo.FirstOrDefaultAsync(x => x.ID == id && !x.IsDelete);
            if (existing == null) return null;

            existing.Scope = entity.Scope;
            existing.SiloSo = entity.SiloSo;
            existing.TenSilo = entity.TenSilo;
            existing.LoaiSilo = entity.LoaiSilo;
            existing.ThuTu = entity.ThuTu;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.LC_Silo.FirstOrDefaultAsync(x => x.ID == id && !x.IsDelete);
            if (existing == null) return false;
            existing.IsDelete = true; // xóa mềm — danh mục, không xóa vật lý
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
