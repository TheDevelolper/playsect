namespace Playsect.Shared.Contracts;

public interface ICommandLineTool
{
    public Task<bool> IsInstalledAsync();
}
