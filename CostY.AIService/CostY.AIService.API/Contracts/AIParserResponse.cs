namespace CostY.AIService.API.Contracts
{
    public class AIParserResponse : APIResult
    {
        public decimal? Amount { get; set; }
        public string? CategoryType { get; set; }
        public int? CategoryId { get; set; }
        public int? AccountId { get; set; }
    }
}
