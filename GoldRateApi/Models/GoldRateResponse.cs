using System.Text.Json.Serialization;
namespace GoldRateApi.Models
{
    public class GoldRateResponse
    {
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }

        [JsonPropertyName("metal")]
        public string Metal { get; set; } = string.Empty;

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = string.Empty;

        [JsonPropertyName("price")]
        public decimal Price { get; set; }

        [JsonPropertyName("price_gram_24k")]
        public decimal PriceGram24k { get; set; }

        [JsonPropertyName("price_gram_22k")]
        public decimal PriceGram22k { get; set; }

        [JsonPropertyName("price_gram_18k")]
        public decimal PriceGram18k { get; set; }

        [JsonPropertyName("ch")]
        public decimal Change { get; set; }

        [JsonPropertyName("chp")]
        public decimal ChangePercent { get; set; }
    }
}
