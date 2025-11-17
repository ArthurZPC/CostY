namespace CostY.AIService.API.Contracts
{
    public class STTResponse : APIResult
    {
        public string ParsedText { get; set; } = string.Empty;
    }
}
