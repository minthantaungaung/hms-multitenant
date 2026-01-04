namespace Bim.Synapta.Ehr.Infrastructure.Expcetions.NotFound;

public sealed class ObjectNotFoundByFliterException : NotFoundException
{
    public ObjectNotFoundByFliterException(string objectName, string type, string value)
        : base($"{objectName} with {type}: {value} doesn't exist in this application.")
    {
    }
}