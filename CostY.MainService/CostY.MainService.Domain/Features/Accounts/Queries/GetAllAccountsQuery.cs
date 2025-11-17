using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Queries
{
    public record GetAllAccountsQuery : IRequest<IEnumerable<AccountDto>>;
}
