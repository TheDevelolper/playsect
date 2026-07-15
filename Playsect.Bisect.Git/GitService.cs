using CliWrap.Buffered;

using Playsect.Shared.Contracts;
using Playsect.Shared.Services;

namespace Playsect.Bisect.Git;

public class GitService(CliService cli) : ICommandLineTool, IBisectable
{

    public async Task<BufferedCommandResult> BisectStart()
    {
        var result = await cli.RunCommandWithArgs("bisect start");
        return result;
    }

    public async Task<BufferedCommandResult> BisectReset()
    {
        var result = await cli.RunCommandWithArgs("bisect reset");
        return result;
    }

    public async Task<BufferedCommandResult> BisectGood()
    {
        var result = await cli.RunCommandWithArgs("bisect good");
        return result;
    }

    public async Task<BufferedCommandResult> BisectBad()
    {
        var result = await cli.RunCommandWithArgs("bisect bad");
        return result;
    }

    public async Task<BufferedCommandResult> BisectSkip()
    {
        var result = await cli.RunCommandWithArgs("bisect skip");
        return result;
    }

    public async Task<BufferedCommandResult> CheckoutCommit(string revision)
    {
        var result = await cli.RunCommandWithArgs($"checkout {revision}");
        return result;
    }

    public async Task<BufferedCommandResult> GetCurrentBranchName()
    {
        var result = await cli.RunCommandWithArgs($"branch --show-current");
        return result;
    }

    public async Task<BufferedCommandResult> GetRevisionHash(string revision = "HEAD")
    {
        var result = await cli.RunCommandWithArgs($"rev-parse {revision}");
        return result;
    }

    public async Task<bool> IsInstalledAsync()
    {
        var result = await cli.IsInstalledAsync();
        return result;
    }
}

