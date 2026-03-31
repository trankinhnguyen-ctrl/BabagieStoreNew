using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media.Imaging;
using System.Xml;

namespace BabagieStore
{
    public partial class MainWindow : Window
    {
        // Danh sách tổng của cả kho hàng
        public ObservableCollection<SanPham> KhoHang { get; set; } = new ObservableCollection<SanPham>();

        // Danh sách tạm để hiển thị trên Tab Nhập hàng
        public ObservableCollection<BienTheMau> DanhSachMauDangNhap { get; set; } = new ObservableCollection<BienTheMau>();

        string duongDanAnhTam = "";
        const string FILE_KHO = "kho_giay.json";

        public MainWindow()
        {
            InitializeComponent();

            // Kết nối dữ liệu với giao diện
            IcMauSac.ItemsSource = DanhSachMauDangNhap;

            // Tải dữ liệu cũ lên khi vừa mở App
            LoadDuLieu();
            IcTonKho.ItemsSource = KhoHang;
        }

        // --- LOGIC TAB NHẬP HÀNG ---

        private void BtnThemMau_Click(object sender, RoutedEventArgs e)
        {
            var mauMoi = new BienTheMau { TenMau = "Màu mới" };
            mauMoi.DanhSachSize.Add(new BienTheSize { TenSize = "40", SoLuong = 0 });
            DanhSachMauDangNhap.Add(mauMoi);
        }

        private void BtnThemSize_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement).DataContext is BienTheMau mau)
            {
                mau.DanhSachSize.Add(new BienTheSize { TenSize = "40", SoLuong = 0 });
            }
        }

        private void BtnXoaSize_Click(object sender, RoutedEventArgs e)
        {
            var sizeCanXoa = (sender as FrameworkElement).DataContext as BienTheSize;
            foreach (var mau in DanhSachMauDangNhap)
            {
                if (mau.DanhSachSize.Contains(sizeCanXoa))
                {
                    mau.DanhSachSize.Remove(sizeCanXoa);
                    break;
                }
            }
        }
        private void BtnXoaMau_Click(object sender, RoutedEventArgs e)
        {
            // Xác định cái màu cần xóa
            var mauCanXoa = (sender as FrameworkElement).DataContext as BienTheMau;

            if (mauCanXoa != null)
            {
                DanhSachMauDangNhap.Remove(mauCanXoa);
            }
        }

        private void BtnChonAnh_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog { Filter = "Images|*.jpg;*.png;*.jpeg" };
            if (dlg.ShowDialog() == true)
            {
                duongDanAnhTam = dlg.FileName;
                ImgPreview.Source = new BitmapImage(new Uri(duongDanAnhTam));
            }
        }

        // --- LOGIC LƯU TRỮ (BACKEND LOCAL) ---

        private void BtnLuu_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(TxtTenMau.Text))
            {
                MessageBox.Show("Nhập tên mẫu giày đã!"); return;
            }

            // Tạo đối tượng sản phẩm từ những gì đã nhập
            var spMoi = new SanPham
            {
                TenMau = TxtTenMau.Text,
                GiaBan = decimal.TryParse(TxtGiaBan.Text, out decimal gia) ? gia : 0,
                DuongDanAnh = duongDanAnhTam,
                DanhSachMau = new ObservableCollection<BienTheMau>(DanhSachMauDangNhap)
            };

            KhoHang.Add(spMoi);
            LuuDuLieu();

            MessageBox.Show("Đã thêm vào kho!");

            // Reset giao diện để nhập mẫu tiếp theo
            TxtTenMau.Clear(); TxtGiaBan.Clear();
            DanhSachMauDangNhap.Clear();
            ImgPreview.Source = null;
            duongDanAnhTam = "";
        }

        private void LuuDuLieu()
        {
            string json = JsonConvert.SerializeObject(KhoHang, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(FILE_KHO, json);
        }

        private void LoadDuLieu()
        {
            if (File.Exists(FILE_KHO))
            {
                string json = File.ReadAllText(FILE_KHO);
                var data = JsonConvert.DeserializeObject<ObservableCollection<SanPham>>(json);
                if (data != null) KhoHang = data;
            }
        }
        private void TxtTimKiem_TextChanged(object sender, TextChangedEventArgs e)
        {
            string filter = TxtTimKiem.Text.ToLower();
            ICollectionView view = CollectionViewSource.GetDefaultView(KhoHang);

            if (view != null)
            {
                view.Filter = item =>
                {
                    var sp = item as SanPham;
                    if (string.IsNullOrEmpty(filter)) return true;

                    // Tìm trong tên mẫu
                    bool matchTen = sp.TenMau.ToLower().Contains(filter);

                    // Tìm trong các màu sắc
                    bool matchMau = sp.DanhSachMau.Any(m => m.TenMau.ToLower().Contains(filter));

                    // Tìm trong size (nếu người dùng gõ đúng số size)
                    bool matchSize = sp.DanhSachMau.Any(m => m.DanhSachSize.Any(s => s.TenSize.Contains(filter)));

                    return matchTen || matchMau || matchSize;
                };
            }
        }
        private void MnuXoaSanPham_Click(object sender, RoutedEventArgs e)
        {
            var item = (sender as MenuItem).DataContext as SanPham;
            if (item != null)
            {
                var result = MessageBox.Show($"Bạn có chắc muốn xóa {item.TenMau} không?", "Xác nhận", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.Yes)
                {
                    KhoHang.Remove(item);
                    LuuDuLieu(); // Lưu lại file JSON ngay lập tức
                }
            }
        }

        // 2. Khi người dùng click vào ô số lượng
        private void TxtSoLuong_GotFocus(object sender, RoutedEventArgs e)
        {
            var txt = sender as TextBox;
            txt.SelectAll(); // Bôi đen hết để người dùng gõ số mới cho nhanh
        }

        // 3. Khi người dùng nhập xong và nhấn ra ngoài (LostFocus)
        private void TxtSoLuong_LostFocus(object sender, RoutedEventArgs e)
        {
            LuuDuLieu(); // Tự động lưu mọi thay đổi vào JSON
                         // Cập nhật lại giao diện để tính lại "Tổng tồn" ở góc card
            CollectionViewSource.GetDefaultView(IcTonKho.ItemsSource).Refresh();
        }

        // 4. Nút cập nhật chung
        private void BtnCapNhat_Click(object sender, RoutedEventArgs e)
        {
            LuuDuLieu();
            MessageBox.Show("Đã lưu mọi thay đổi vào kho!");
        }
        private void BtnDoiAnh_Click(object sender, RoutedEventArgs e)
        {
            // 1. Xác định cái Sản phẩm mà mình vừa bấm nút Đổi Ảnh
            var item = (sender as Button).DataContext as SanPham;
            if (item != null)
            {
                // 2. Mở hộp thoại chọn file ảnh giống như Tab Nhập hàng
                OpenFileDialog dlg = new OpenFileDialog { Filter = "Images|*.jpg;*.png;*.jpeg" };
                if (dlg.ShowDialog() == true)
                {
                    // 3. Cập nhật đường dẫn ảnh mới vào Object
                    item.DuongDanAnh = dlg.FileName;

                    // 4. Tự động lưu mọi thay đổi vào JSON để không bị mất khi tắt app
                    LuuDuLieu();

                    // 5. Cập nhật lại giao diện để hình ảnh mới hiện lên
                    CollectionViewSource.GetDefaultView(IcTonKho.ItemsSource).Refresh();
                }
            }
        }
        private void BtnXemChiTiet_Click(object sender, RoutedEventArgs e)
        {
            var sp = (sender as Button).DataContext as SanPham;
            if (sp != null)
            {
                PopTenMau.Text = sp.TenMau;
                PopGiaBan.Text = string.Format("{0:N0} VNĐ", sp.GiaBan);
                IcPopChiTiet.ItemsSource = sp.DanhSachMau;

                // Bật hiệu ứng mờ nền và hiện màn tối
                MainBlur.Radius = 15; // Độ mờ
                GridOverlay.Visibility = Visibility.Visible;
                PopChiTiet.IsOpen = true;
            }
        }

        private void BtnDongPopup_Click(object sender, RoutedEventArgs e)
        {
            PopChiTiet.IsOpen = false;
            // Làm mới danh sách bên ngoài để cập nhật lại "Tổng tồn" nếu có sửa số lượng bên trong
            CollectionViewSource.GetDefaultView(IcTonKho.ItemsSource).Refresh();
        }
        private void PopChiTiet_Closed(object sender, EventArgs e)
        {
            MainBlur.Radius = 0; // Hết mờ
            GridOverlay.Visibility = Visibility.Collapsed; // Ẩn màn tối
            CollectionViewSource.GetDefaultView(IcTonKho.ItemsSource).Refresh();
        }
    }
}