namespace DomainContracts.Models
{
    // Conflict Info
    public record ContradictionReq
    (
        string Id,
        string TextA,
        string TextB,
        string Description,
        string Status,
        bool IsBlocking = true // block agent by default
    );
}
