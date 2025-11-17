using System.ComponentModel.DataAnnotations.Schema;

namespace CostY.MainService.Database.Entities
{
    public class Account
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,4)")]
        public decimal Balance { get; set; }
    }
}
