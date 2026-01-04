namespace Bim.Synapta.Ehr.Infrastructure.Expcetions.BadRequest;

public sealed class DuplicateEntryBadRequestException : BadRequestException
{
    public DuplicateEntryBadRequestException(string value, string? column)
        : base($"Db Error : Duplicate value {value} {(string.IsNullOrEmpty(column) ? string.Empty : "in"  + column)}")
    {
    }
}