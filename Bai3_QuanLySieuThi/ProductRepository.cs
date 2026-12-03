using System.ComponentModel;

namespace Bai3_QuanLySieuThi
{
    // Danh sách dùng chung giữa các Form trong chương trình.
    public static class ProductRepository
    {
        public static BindingList<Product> Products { get; private set; }

        static ProductRepository()
        {
            Products = new BindingList<Product>();
            Products.Add(new Product("SP001", "Laptop Dell", "Máy tính", 15000000m, 10));
            Products.Add(new Product("SP002", "Máy in HP", "Máy in", 4500000m, 5));
            Products.Add(new Product("SP003", "Chuột Logitech", "Thiết bị ngoại vi", 350000m, 20));
            Products.Add(new Product("SP004", "Bàn phím cơ", "Thiết bị ngoại vi", 850000m, 15));
        }
    }
}
