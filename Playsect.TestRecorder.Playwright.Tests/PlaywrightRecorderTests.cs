using Playsect.Shared.Contracts;

namespace Playsect.TestRecorder.Playwright.Tests;

public class PlaywrightRecorderTests
{
    [Fact]
    public void CanCreate()
    {
        ITestRecorder testRecorder = new PlaywrightTestRecorder();

        Assert.NotNull(testRecorder);
    }

    [Fact]
    public void CanStartRecording()
    {
        ITestRecorder testRecorder = new PlaywrightTestRecorder();
        testRecorder.Record();
        Assert.NotNull(testRecorder);
    }

}

