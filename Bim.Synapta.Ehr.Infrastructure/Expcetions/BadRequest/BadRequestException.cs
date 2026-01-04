namespace Bim.Synapta.Ehr.Infrastructure.Expcetions.BadRequest;

public abstract class BadRequestException : Exception
{
    protected BadRequestException(string message)
        : base(message)
    {
    }
}