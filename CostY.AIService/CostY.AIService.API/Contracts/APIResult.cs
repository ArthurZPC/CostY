namespace CostY.AIService.API.Contracts
{
    public class APIResult
    {
        public bool Success { get; set; }
        public string? Error { get; set; }

        public static APIResult Ok() => new APIResult { Success = true };
        public static APIResult Fail(string error) => new APIResult { Success = false, Error = error };
    }
}
