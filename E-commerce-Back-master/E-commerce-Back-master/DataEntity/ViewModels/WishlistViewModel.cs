namespace DataEntity.ViewModels
{
    public class WishlistViewModel
    {
        public int ProductId { get; set; }
    }
    public class WishlistItemResponse
    {
        public int Id { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        public DateTime AddedDate { get; set; }
    }
}
