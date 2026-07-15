using CliWrap;
using CliWrap.Buffered;

using Playsect.Shared.Contracts;

namespace Playsect.Shared.Services;

public class CliService : ICommandLineTool
{
    private Command Command { get; set; }
    public CliService(Command command)
    {
        Command = command;
    }

    protected async Task<BufferedCommandResult> RunCommandWithArgs(string args)
    {
        var result = await Command
        .WithArguments(args)
        .ExecuteBufferedAsync();
        return result;
    }

    public async Task<bool> IsInstalledAsync()
    {
        var result = await RunCommandWithArgs("--version");
        return result;
    }
}
