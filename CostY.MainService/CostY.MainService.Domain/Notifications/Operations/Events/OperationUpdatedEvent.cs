using CostY.MainService.Database.Entities.Enums;
using MediatR;

namespace CostY.MainService.Domain.Notifications.Operations.Events
{
    public class OperationUpdatedEvent : INotification
    {
        public Guid Id { get; set; }

        public int OldAccountId { get; set; }
        public int? NewAccountId { get; set; }

        public int OldCategoryId { get; set; }
        public int? NewCategoryId { get; set; }
      
        public decimal OldAmount { get; set; }
        public decimal? NewAmount { get; set; }

        public CategoryType OldCategoryType { get; set; }
        public CategoryType? NewCategoryType { get; set; }
    }
}
