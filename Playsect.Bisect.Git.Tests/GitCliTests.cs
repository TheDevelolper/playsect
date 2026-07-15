using System.Resources;

using Microsoft.Extensions.DependencyInjection;

using CliWrap.Buffered;

using Playsect.Shared.Contracts;
using Playsect.Bisect.Git;
using Playsect.Shared.Services;

using Moq;

using Playsect.Shared.Services;

namespace Playsect.Bisect.Git.Tests;

public class GitCliTests
{
    const string PreviousRevision = "HEAD~1";
    const string MasterBranch = "master";

    public required GitService Git;

    public GitCliTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<CliWrap.Command>(_ => new("git"));
        services.AddTransient<CliService>();
        services.AddTransient<GitService>();

        var provider = services.BuildServiceProvider();

        Git = provider.GetRequiredService<GitService>();
    }

    [Fact]
    public void CreatesInstance()
    {
        Assert.NotNull(Git);
    }

    [Fact]
    public async Task ChecksGitInstalled()
    {
        var actual = await Git.IsInstalledAsync();
        Assert.True(actual);
    }

    [Fact]
    public async Task CanStartABisect()
    {
        try
        {
            await Git.BisectReset();

            BufferedCommandResult result = await Git.BisectStart();

            string expected = $"status: waiting for both good and bad commits{Environment.NewLine}";
            string actual = result.StandardOutput;

            Assert.True(result.IsSuccess);
            Assert.Equal(expected, actual);
        }
        finally
        {
            await Git.BisectReset();
        }
    }

    [Fact]
    public async Task CanResetABisect()
    {
        await Git.BisectReset();
        string expectedRevisionHash = await Git.GetRevisionHash();
        await Git.BisectStart();

        BufferedCommandResult result = await Git.BisectReset();
        string actualRevisionHash = await Git.GetRevisionHash();

        Assert.True(result.IsSuccess);
        Assert.Equal(expectedRevisionHash, actualRevisionHash);
    }

    [Fact]
    public async Task CanMarkBisectBad()
    {
        await Git.BisectReset();
        await Git.BisectStart();

        BufferedCommandResult result = await Git.BisectBad();
        await Git.BisectReset();

        string expected = $"status: waiting for good commit(s), bad commit known{Environment.NewLine}";
        string actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task CanMarkBisectGood()
    {
        await Git.BisectReset();
        await Git.BisectStart();

        BufferedCommandResult result = await Git.BisectGood();
        await Git.BisectReset();

        string expected = $"status: waiting for bad commit, 1 good commit known{Environment.NewLine}";
        string actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task CanGetCurrentBranchName()
    {
        string expected = string.Concat(MasterBranch, Environment.NewLine);
        await Git.CheckoutCommit(MasterBranch);

        BufferedCommandResult result = await Git.GetCurrentBranchName();
        var actual = result.StandardOutput;

        Assert.True(result.IsSuccess);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public async Task CanCheckoutRevision()
    {
        try
        {
            await Git.CheckoutCommit(MasterBranch);
            string initialRevisionHash = await Git.GetRevisionHash();
            string previousRevisionHash = await Git.GetRevisionHash(PreviousRevision);

            // act
            BufferedCommandResult result = await Git.CheckoutCommit(PreviousRevision);

            string actualRevisionHash = await Git.GetRevisionHash();

            // assert
            Assert.True(result.IsSuccess);

            Assert.NotEqual(initialRevisionHash, previousRevisionHash);
            Assert.NotEqual(initialRevisionHash, actualRevisionHash);

            Assert.Equal(previousRevisionHash, actualRevisionHash);
        }
        finally
        {
            // cleanup
            await Git.CheckoutCommit(MasterBranch);
        }
    }
}
