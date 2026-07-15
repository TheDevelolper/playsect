using Playsect.Shared.Contracts;
using Playsect.Shared.Services;

namespace Playsect.TestRecorder.Playwright;

public class PlaywrightTestRecorder(CliService cli) : ICommandLineTool, IRecordable
{

    public async Task<bool> IsInstalledAsync()
    {
        var result = await cli.IsInstalledAsync();
        return result;
    }

    public Task Record()
    {
        throw new NotImplementedException();
    }
}
