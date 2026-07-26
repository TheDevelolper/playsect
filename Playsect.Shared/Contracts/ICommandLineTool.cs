namespace Playsect.Shared.Contracts;

public interface ICommandLineTool
{
    public Task<bool> IsInstalled(string executableName);
}
