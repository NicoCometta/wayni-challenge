using System.ComponentModel.DataAnnotations;

namespace Financial.Domain.Entities
{
    public class Debtor : IEntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Cuil { get; set; } = string.Empty;

        [Required]
        public string FinancialEntity { get; set; } = string.Empty;

        [Required]
        public string SituationCode { get; set; } = string.Empty;

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public DateTime Date { get; set; }
    }
}
