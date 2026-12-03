namespace Bai3_QuanLySieuThi
{
    public class Product
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public Product()
        {
        }

        public Product(string id, string name, string category,
            decimal price, int quantity)
        {
            ProductId = id;
            ProductName = name;
            Category = category;
            Price = price;
            Quantity = quantity;
        }
    }
}
