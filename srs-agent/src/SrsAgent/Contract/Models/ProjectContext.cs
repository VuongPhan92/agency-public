namespace DomainContracts.Models
{
    public record ProjectContext
    (
        string ProjectId,
        string ProjectName,
        string Version,
        string BasePath
    );
}
