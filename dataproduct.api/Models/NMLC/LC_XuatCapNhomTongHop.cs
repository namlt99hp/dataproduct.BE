namespace dataproduct.api.Models.NMLC;

public class LC_XuatCapNhomTongHop
{
    public int ID { get; set; }
    public int Scope { get; set; }
    public string Ma { get; set; } = string.Empty;
    public string Ten { get; set; } = string.Empty;
    public bool IsDelete { get; set; }
    public DateTime NgayTao { get; set; }
}
