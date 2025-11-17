using CostY.MainService.Domain.DTOs;
using MediatR;

namespace CostY.MainService.Domain.Features.Accounts.Queries
{
    public record GetAccountByIdQuery(int Id) : IRequest<AccountDto?>;
}
