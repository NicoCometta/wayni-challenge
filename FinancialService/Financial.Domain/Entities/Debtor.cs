namespace Financial.Domain.Entities
{
    public class Debtor : IEntityBase
    {
        public Guid Id { get; set; }
        public string Cuil { get; set; } = string.Empty;
        public string FinancialEntity { get; set; } = string.Empty;
        public string SituationCode { get; set; } = string.Empty;
        public List<decimal> Values { get; set; } = new();
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
    }
}
