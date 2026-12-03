
using System;

namespace Bai1_QuanLyThietBiDienTu
{
    public class Device
    {
        public string DeviceId { get; set; }
        public string DeviceName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Device()
        {
        }

        public Device(string id, string name, string category,
                      decimal price, int quantity)
        {
            DeviceId = id;
            DeviceName = name;
            Category = category;
            Price = price;
            Quantity = quantity;
        }
    }
}
