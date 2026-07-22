using System.ComponentModel.DataAnnotations;

namespace Financial.Domain.Entities
{
    public class FinancialEntity : IEntityBase
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Code { get; set; } = string.Empty;
    }
}
