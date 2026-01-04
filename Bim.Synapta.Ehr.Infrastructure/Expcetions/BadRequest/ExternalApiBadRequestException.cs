namespace Bim.Synapta.Ehr.Infrastructure.Expcetions.BadRequest;

public sealed class ExternalApiBadRequestException : BadRequestException
{
    public ExternalApiBadRequestException(string message)
        : base(message)
    {
    }
}