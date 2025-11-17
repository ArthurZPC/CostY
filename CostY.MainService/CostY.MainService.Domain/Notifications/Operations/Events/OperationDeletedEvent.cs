using CostY.MainService.Database.Entities.Enums;
using MediatR;

namespace CostY.MainService.Domain.Notifications.Operations.Events
{
    public class OperationDeletedEvent : INotification
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public CategoryType Type { get; set; }
    }
}
