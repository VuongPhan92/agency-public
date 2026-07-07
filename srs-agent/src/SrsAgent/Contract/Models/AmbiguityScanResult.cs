namespace DomainContracts.Models
{
    public class AmbiguityScanResult
    {
        public List<OpenQuestionEvidence> Evidence { get; set; } = new();
    }

    public record OpenQuestionEvidence(
        string Text,
        string Reason
   );
}
