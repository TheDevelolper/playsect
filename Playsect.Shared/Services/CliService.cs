using CliWrap;
using CliWrap.Buffered;

using Playsect.Shared.Contracts;

namespace Playsect.Shared.Services;

public interface ICliService : ICommandLineTool
{
    Task<BufferedCommandResult> RunCommandWithArgs(string args);
}

public class CliService(Command command) : ICliService
{
    private Command Command { get; set; } = command;

    public virtual async Task<BufferedCommandResult> RunCommandWithArgs(string args)
    {
        var result = await Command
        .WithArguments(args)
        .ExecuteBufferedAsync();
        return result;
    }

    public virtual async Task<bool> IsInstalledAsync()
    {
        var result = await RunCommandWithArgs("--version");
        return result;
    }
}
