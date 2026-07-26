using CliWrap.Buffered;

using Playsect.Shared.Contracts;
using Playsect.Shared.Services;

namespace Playsect.Bisect.Git;


public class GitService(CliService cli) : IBisectable
{
    const string executableName = "git";
    public async Task<BufferedCommandResult> BisectStart()
    {
        var result = await cli.RunCommandWithArgs(executableName, "bisect start");
        return result;
    }

    public async Task<BufferedCommandResult> BisectReset()
    {
        var result = await cli.RunCommandWithArgs(executableName, "bisect reset");
        return result;
    }

    public async Task<BufferedCommandResult> BisectGood()
    {
        var result = await cli.RunCommandWithArgs(executableName, "bisect good");
        return result;
    }

    public async Task<BufferedCommandResult> BisectBad()
    {
        var result = await cli.RunCommandWithArgs(executableName, "bisect bad");
        return result;
    }

    public async Task<BufferedCommandResult> BisectSkip()
    {
        var result = await cli.RunCommandWithArgs(executableName, "bisect skip");
        return result;
    }

    public async Task<BufferedCommandResult> CheckoutCommit(string revision)
    {
        var result = await cli.RunCommandWithArgs(executableName, $"checkout {revision}");
        return result;
    }

    public async Task<BufferedCommandResult> GetCurrentBranchName()
    {
        var result = await cli.RunCommandWithArgs(executableName, $"branch --show-current");
        return result;
    }

    public async Task<BufferedCommandResult> GetRevisionHash(string revision = "HEAD")
    {
        var result = await cli.RunCommandWithArgs(executableName, $"rev-parse {revision}");
        return result;
    }

}

