namespace DomainContracts.Models
{
    public class ContradictionScanResult
    {
        public List<Contradiction> Contradiction { get; set; } = new();
    }

    public record Contradiction(
        string TextA,
        string TextB,
        string Reason
   );
}
