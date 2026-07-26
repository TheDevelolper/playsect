namespace Playsect.Shared.Contracts;

public interface IRecordable
{
    Task Record(Uri startUrl);
}

