using CostY.MainService.Database.Entities.Enums;
using MediatR;

namespace CostY.MainService.Domain.Notifications.Operations.Events
{
    public class OperationCreatedEvent : INotification
    {
        public Guid Id { get; set; }
        public int CategoryId { get; set; }
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public CategoryType CategoryType { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
