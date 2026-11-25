namespace dataproduct.api.Models.NMLC
{
    // Tập Chi tiết (ID_DanhMucChiTiet) đang HIỂN THỊ cho 1 PHIẾU CỤ THỂ — mỗi phiếu giữ bản riêng,
    // KHÔNG còn tính động từ danh mục chung mỗi lần đọc (khác hẳn cách cũ, xem
    // LC_XuatCapRepository.EnsurePhieuLayoutAsync). Phiếu mở tab Cấp cốc LẦN ĐẦU sẽ lazy-copy từ
    // PHIẾU GẦN NHẤT TRƯỚC ĐÓ (cùng Scope, so theo NgaySX+Ca — không quan tâm phiếu đó đã chốt/
    // khóa hay chưa); nếu là phiếu đầu tiên của Scope thì lấy toàn bộ Chi tiết hiện có trong danh
    // mục. Xoá 1 Chi tiết khỏi layout (right-click "Xóa" ở TabXuatCapCoc.tsx) chỉ xoá đúng 1 dòng
    // ở đây — CHỈ ảnh hưởng phiếu hiện tại, phiếu đã tạo trước đó không đổi; phiếu tạo SAU sẽ copy
    // theo layout đã rút gọn này.
    public class LC_XuatCapPhieuLayout
    {
        public int ID { get; set; }

        public Guid IDPhieu { get; set; }

        public int ID_DanhMucChiTiet { get; set; } // FK logic LC_XuatCapDanhMucChiTiet.ID

        public DateTime NgayTao { get; set; }
    }
}
