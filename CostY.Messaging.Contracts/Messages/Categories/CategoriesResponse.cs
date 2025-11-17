namespace CostY.Messaging.Contracts.Messages.Categories
{
    public interface CategoriesResponse
    {
        Guid RequestId { get; set; }
        IEnumerable<CategoryResponse> Categories { get; set; } 
    }
}
