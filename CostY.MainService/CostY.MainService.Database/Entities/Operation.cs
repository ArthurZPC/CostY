using System.ComponentModel.DataAnnotations.Schema;

namespace CostY.MainService.Database.Entities
{
    public class Operation
    {
        public Guid Id { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; } = null!;

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public DateTime CreatedDate { get; set; }

    }
}
