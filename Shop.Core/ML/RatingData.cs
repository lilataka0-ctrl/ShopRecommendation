using Microsoft.ML.Data;

namespace Shop.Core.ML
{
    public class RatingData
    {
        [KeyType(10000)]
        public uint UserId { get; set; }

        [KeyType(10000)]
        public uint ProductId { get; set; }

        public float Rating { get; set; }
    }

    public class RatingPrediction
    {
        public float Score { get; set; }
    }
}