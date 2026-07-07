namespace DomainContracts.Models
{
    // Missing Info
    public record OpenQuestion(
        string Id,
        string Description,
        string Type,
        bool IsBlocking,
        string Status
    );
}
