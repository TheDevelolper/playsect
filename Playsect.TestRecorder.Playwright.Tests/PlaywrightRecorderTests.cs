using Playsect.Shared.Contracts;
using Playsect.TestRecorder.Playwright;
using Microsoft.Extensions.DependencyInjection;

using Playsect.Shared.Services;

namespace Playsect.TestRecorder.Playwright.Tests;

public class PlaywrightRecorderTests
{
    public required IRecordable TestRecorder;

    public PlaywrightRecorderTests()
    {
        var services = new ServiceCollection();
        services.AddTransient<CliWrap.Command>(_ => new("playwright"));
        services.AddTransient<CliService>();
        services.AddTransient<IRecordable, PlaywrightTestRecorder>();

        var provider = services.BuildServiceProvider();

        TestRecorder = provider.GetRequiredService<PlaywrightTestRecorder>();
    }

    [Fact]
    public void CanCreate()
    {
        Assert.NotNull(TestRecorder);
    }

    [Fact]
    public async Task CanStartRecording()
    {
        await TestRecorder.Record();

    }

}

