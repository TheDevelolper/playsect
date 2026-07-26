using CliWrap;

using Playsect.Shared.Contracts;
using Playsect.Shared.Services;

namespace Playsect.TestRecorder.Playwright;

public interface IPlaywrightTestRecorder : ICommandLineTool, IRecordable, IInstallable;

public class PlaywrightTestRecorder(CliService cli) : IPlaywrightTestRecorder
{
    public async Task<bool> IsInstalled()
    {
        var result = await cli.IsInstalled();
        return result;
    }

    public Task Record(Uri startUrl) => cli.RunCommandWithArgs($"codegen {startUrl.AbsoluteUri}");
    public async Task Install(CancellationToken cancellationToken)
    {
        // todo: We could remove the need for the exec name in the ctor and just put it in runcommandwithargs
        // this would mean that we don't need to have separate class instances all over the place.
        // would make things understandable and possibly be more efficient too.
        CliService npmService = new("npm");
        await npmService.RunCommandWithArgs("install playwright");
        await cli.RunCommandWithArgs("install"); // installs playwright
    }
    
    public async Task Uninstall(CancellationToken cancellationToken)
    {
        await cli.RunCommandWithArgs("uninstall"); // installs playwright
        CliService npmService = new("npm");
        await npmService.RunCommandWithArgs("uninstall -g playwright");
    }
}
