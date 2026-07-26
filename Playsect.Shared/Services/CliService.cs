using CliWrap;
using CliWrap.Buffered;

using Playsect.Shared.Contracts;

namespace Playsect.Shared.Services;

public interface ICliService : ICommandLineTool
{
    Task<BufferedCommandResult> RunCommandWithArgs(string executableName, string args);
}

public class CliService() : ICliService
{
    public virtual async Task<BufferedCommandResult> RunCommandWithArgs(string executableName, string args)
    {
        Command command = new(executableName);

        var result = await command
        .WithArguments(args)
        .ExecuteBufferedAsync();
        return result;
    }

    public virtual async Task<bool> IsInstalled(string executableName)
    {
        var result = await RunCommandWithArgs(executableName, "--version");
        return result;
    }
}
