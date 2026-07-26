using Playsect.Shared.Contracts;
using Microsoft.Extensions.DependencyInjection;

using Playsect.Shared.Services;

namespace Playsect.TestRecorder.Playwright.Tests;

public class PlaywrightRecorderTests
{
    public required IPlaywrightTestRecorder TestRecorder;

    public PlaywrightRecorderTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<CliService>(_ => new CliService("playwright"));
        services.AddTransient<IPlaywrightTestRecorder, PlaywrightTestRecorder>();

        var provider = services.BuildServiceProvider();
        TestRecorder = provider.GetRequiredService<IPlaywrightTestRecorder>();
    }

    [Fact]
    public void CanCreate()
    {
        Assert.NotNull(TestRecorder);
    }

    [Fact]
    public async Task CanCheckInstalled()
    {
        using var cts = new CancellationTokenSource();
        await TestRecorder.Uninstall(cts.Token);

        Assert.False(await TestRecorder.IsInstalled());
        
        await TestRecorder.Install(cts.Token);
        Assert.True(await TestRecorder.IsInstalled());
        
    }
    
    [Fact]
    public async Task CanStartRecording()
    {
        await TestRecorder.Record(new Uri("https://www.hirekiran.com/resume/full-stack"));
    }

}
