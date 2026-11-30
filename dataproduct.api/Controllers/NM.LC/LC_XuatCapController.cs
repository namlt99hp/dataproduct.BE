using dataproduct.api.DTOs.NM.LC;
using dataproduct.api.Services.NM.LC;
using Microsoft.AspNetCore.Mvc;

namespace dataproduct.api.Controllers.NM.LC
{
    // API cho tab "Cấp cốc" (LcTabXuatCap, LC_BCSX_XNL_TP) — đọc/lưu LC_XuatCap theo phiếu +
    // liệt kê/gán-bỏ gán nguồn BBGN thô. Xem LC_XuatCapService, .claude/LuyenCoc/PhanTich_TabCapCoc.md §9.
    [ApiController]
    [Route("api/LC_XuatCap")]
    public class LC_XuatCapController : ControllerBase
    {
        private readonly LC_XuatCapService _service;

        public LC_XuatCapController(LC_XuatCapService service)
        {
            _service = service;
        }

        [HttpGet("by-phieu/{idPhieu:guid}")]
        public async Task<IActionResult> GetByPhieu(Guid idPhieu)
        {
            return Ok(await _service.GetTabAsync(idPhieu));
        }

        [HttpPut("by-phieu/{idPhieu:guid}")]
        public async Task<IActionResult> SaveByPhieu(Guid idPhieu, [FromBody] List<LcXuatCapSaveSlotDto> slots)
        {
            try
            {
                return Ok(await _service.SaveTabAsync(idPhieu, slots));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // "Làm mới" nguồn BBGN — danh sách chấm chuyến thô trong ngày/ca cho FE hiển thị bên
        // cạnh layout để người dùng tự gán tay (không auto-map). KHÔNG còn tham số Kip.
        [HttpGet("nguon-bbgn")]
        public async Task<IActionResult> GetNguonBbgn([FromQuery] DateTime ngay, [FromQuery] string ca, [FromQuery] int scope)
        {
            return Ok(await _service.GetNguonBbgnAsync(ngay, ca, scope));
        }

        [HttpPost("gan")]
        public async Task<IActionResult> Gan([FromBody] LcXuatCapGanRequest req)
        {
            try
            {
                return Ok(await _service.GanNguonAsync(req));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("gan/{idXuatCapNguon:int}")]
        public async Task<IActionResult> BoGan(int idXuatCapNguon)
        {
            try
            {
                return Ok(await _service.BoGanNguonAsync(idXuatCapNguon));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // "Đồng bộ" — cập nhật KhoiLuongGan/DoAmGan của 1 dòng đã gán theo số liệu BBGN mới nhất
        // (FE phát hiện lệch sau khi "Làm mới"), thay cho thao tác Bỏ gán rồi gán lại tay.
        [HttpPut("gan/{idXuatCapNguon:int}/dong-bo")]
        public async Task<IActionResult> DongBoNguon(int idXuatCapNguon, [FromBody] LcXuatCapDongBoRequest req)
        {
            try
            {
                return Ok(await _service.DongBoNguonAsync(idXuatCapNguon, req));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("by-phieu/{idPhieu:guid}/lam-moi")]
        public async Task<IActionResult> RefreshByPhieu(Guid idPhieu)
        {
            try
            {
                return Ok(await _service.RefreshLuyKeTuCaTruocAsync(idPhieu));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Right-click trên TabXuatCapCoc.tsx — sửa layout (tập Chi tiết hiển thị) của RIÊNG phiếu
        // này, không ảnh hưởng phiếu khác (xem LC_XuatCapPhieuLayout).
        [HttpDelete("by-phieu/{idPhieu:guid}/layout/chitiet/{idDanhMucChiTiet:int}")]
        public async Task<IActionResult> RemoveChiTietFromLayout(Guid idPhieu, int idDanhMucChiTiet)
        {
            try
            {
                return Ok(await _service.RemoveChiTietFromLayoutAsync(idPhieu, idDanhMucChiTiet));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("by-phieu/{idPhieu:guid}/layout/noinhan/{idNoiNhan:int}")]
        public async Task<IActionResult> RemoveNoiNhanFromLayout(Guid idPhieu, int idNoiNhan)
        {
            try
            {
                return Ok(await _service.RemoveNoiNhanFromLayoutAsync(idPhieu, idNoiNhan));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpDelete("by-phieu/{idPhieu:guid}/layout/loaicoc")]
        public async Task<IActionResult> RemoveLoaiCocFromLayout(Guid idPhieu, [FromQuery] int idCum, [FromQuery] int idLoaiCoc)
        {
            try
            {
                return Ok(await _service.RemoveLoaiCocFromLayoutAsync(idPhieu, idCum, idLoaiCoc));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("by-phieu/{idPhieu:guid}/layout/chitiet/{idDanhMucChiTiet:int}")]
        public async Task<IActionResult> AddChiTietToLayout(Guid idPhieu, int idDanhMucChiTiet)
        {
            try
            {
                return Ok(await _service.AddChiTietToLayoutAsync(idPhieu, idDanhMucChiTiet));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("by-phieu/{idPhieu:guid}/layout/noinhan/{idNoiNhan:int}")]
        public async Task<IActionResult> AddNoiNhanToLayout(Guid idPhieu, int idNoiNhan)
        {
            try
            {
                return Ok(await _service.AddNoiNhanToLayoutAsync(idPhieu, idNoiNhan));
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
