using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace BabagieStore
{
    // Tầng 1: Mẫu Giày (Jordan 1, Vans...)
    public class SanPham
    {
        public string TenMau { get; set; } = ""; // Thêm = "" vào sau
        public decimal GiaBan { get; set; }
        public string DuongDanAnh { get; set; } = "";
        public ObservableCollection<BienTheMau> DanhSachMau { get; set; } = new ObservableCollection<BienTheMau>();
        public int TongTonKho => DanhSachMau.Sum(m => m.DanhSachSize.Sum(s => s.SoLuong));
    }

    public class BienTheMau
    {
        public string TenMau { get; set; } = "Màu mới";
        public ObservableCollection<BienTheSize> DanhSachSize { get; set; } = new ObservableCollection<BienTheSize>();
    }

    public class BienTheSize
    {
        public string TenSize { get; set; } = "40";
        public int SoLuong { get; set; } = 0;
    }
}
