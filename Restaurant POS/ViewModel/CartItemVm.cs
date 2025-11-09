namespace Restaurant_POS.ViewModel
{
    public class CartItemVm
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string? ImagePath { get; set; }
        public decimal SubTotal => UnitPrice * Quantity;
    }
}
