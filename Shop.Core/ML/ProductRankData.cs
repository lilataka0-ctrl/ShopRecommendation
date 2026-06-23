namespace Shop.Core.ML
{
    public class ProductRankData
    {
        public float UserId { get; set; }
        public float ProductId { get; set; }
        public float Category { get; set; }
        public float Price { get; set; }
        public float AverageRating { get; set; }
        public float PurchaseCount { get; set; }
        public float IsFavorite { get; set; }
        public float Score { get; set; }
    }
}