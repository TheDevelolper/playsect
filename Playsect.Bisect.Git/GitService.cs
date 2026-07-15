using CliWrap;
using CliWrap.Buffered;

using Playsect.Shared.Contracts;
using Playsect.Shared.Services;

namespace Playsect.Bisect.Git;

public class GitService : CliService, IBisectable
{
    public GitService() : base(Cli.Wrap("git")) { }

    public async Task<BufferedCommandResult> BisectStart()
    {
        var result = await RunCommandWithArgs("bisect start");
        return result;
    }

    public async Task<BufferedCommandResult> BisectReset()
    {
        var result = await RunCommandWithArgs("bisect reset");
        return result;
    }

    public async Task<BufferedCommandResult> BisectGood()
    {
        var result = await RunCommandWithArgs("bisect good");
        return result;
    }

    public async Task<BufferedCommandResult> BisectBad()
    {
        var result = await RunCommandWithArgs("bisect bad");
        return result;
    }

    public async Task<BufferedCommandResult> BisectSkip()
    {
        var result = await RunCommandWithArgs("bisect skip");
        return result;
    }

    public async Task<BufferedCommandResult> CheckoutCommit(string revision)
    {
        var result = await RunCommandWithArgs($"checkout {revision}");
        return result;
    }

    public async Task<BufferedCommandResult> GetCurrentBranchName()
    {
        var result = await RunCommandWithArgs($"branch --show-current");
        return result;
    }

    public async Task<BufferedCommandResult> GetRevisionHash(string revision = "HEAD")
    {
        var result = await RunCommandWithArgs($"rev-parse {revision}");
        return result;
    }
}

