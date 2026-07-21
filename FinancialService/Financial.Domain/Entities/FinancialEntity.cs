namespace Financial.Domain.Entities
{
    public class FinancialEntity : IEntityBase
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public virtual List<Debtor> Debtors { get; set; } = new();
    }
}
