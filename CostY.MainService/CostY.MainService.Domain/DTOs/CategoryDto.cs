using CostY.MainService.Database.Entities.Enums;

namespace CostY.MainService.Domain.DTOs
{
    public record CategoryDto(int Id, string Name, CategoryType Type);
}
