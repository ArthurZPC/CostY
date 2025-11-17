namespace CostY.MainService.Domain.DTOs
{
    public record OperationDto(Guid Id, decimal Amount, AccountDto Account, CategoryDto Category, DateTime CreatedDate);
}
