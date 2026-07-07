namespace DomainContracts.Models
{
    public record PolicyAuditResult(
        bool IsBlocked,
        string Reason
    );
}
