namespace DataEntity.ViewModels
{
    public class CartViewModel
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }
    public class CartItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public int Quantity { get; set; }
    }
}
