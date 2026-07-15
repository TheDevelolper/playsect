using CliWrap.Buffered;

using Playsect.Shared.Contracts;
using Playsect.Bisect.Git;

namespace Playsect.Git.Tests;

public partial class GitCliTests
{
    const string previousRevision = "HEAD~1";

    const string masterBranch = "master";

    [Fact]
    public void CreatesInstance()
    {
        ICommandLineTool git = new GitService();
        Assert.NotNull(git);
    }

    [Fact]
    public async Task ChecksGitInstalled()
    {
        ICommandLineTool git = new GitService();

        var actual = await git.IsInstalledAsync();

        Assert.True(actual);
    }

    [Fact]
    public async Task CanStartABisect()
    {
        IBisectable git = new GitService();
        await git.BisectReset();

        BufferedCommandResult result = await git.BisectStart();
        await git.BisectReset();

        string expected = $"status: waiting for both good and bad commits{Environment.NewLine}";
        string actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);

    }

    [Fact]
    public async Task CanResetABisect()
    {
        IBisectable git = new GitService();

        await git.BisectReset();
        string expectedRevisionHash = await git.GetRevisionHash();
        await git.BisectStart();

        BufferedCommandResult result = await git.BisectReset();
        string actualRevisionHash = await git.GetRevisionHash();

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRevisionHash, actualRevisionHash);
    }

    [Fact]
    public async Task CanMarkBisectBad()
    {
        IBisectable git = new GitService();
        await git.BisectReset();
        await git.BisectStart();

        BufferedCommandResult result = await git.BisectBad();
        await git.BisectReset();

        string expected = $"status: waiting for good commit(s), bad commit known{Environment.NewLine}";
        string actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task CanMarkBisectGood()
    {
        IBisectable git = new GitService();
        await git.BisectReset();
        await git.BisectStart();

        BufferedCommandResult result = await git.BisectGood();
        await git.BisectReset();

        string expected = $"status: waiting for bad commit, 1 good commit known{Environment.NewLine}";
        string actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }
    [Fact]
    public async Task CanGetCurrentBranchName()
    {
        IBisectable git = new GitService();

        string expected = string.Concat(masterBranch, Environment.NewLine);
        await git.CheckoutCommit(masterBranch);

        BufferedCommandResult result = await git.GetCurrentBranchName();
        var actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task CanCheckoutRevision()
    {
        IBisectable git = new GitService();
        await git.CheckoutCommit(masterBranch);
        string initialRevisionHash = await git.GetRevisionHash();
        string previousRevisionHash = await git.GetRevisionHash(previousRevision);

        // act
        BufferedCommandResult result = await git.CheckoutCommit(previousRevision);

        string actualRevisionHash = await git.GetRevisionHash();

        // assert
        Assert.True(result.IsSuccess);

        Assert.NotEqual(initialRevisionHash, previousRevisionHash);
        Assert.NotEqual(initialRevisionHash, actualRevisionHash);

        Assert.Equal(previousRevisionHash, actualRevisionHash);

        // cleanup
        await git.CheckoutCommit(masterBranch);
    }
}
